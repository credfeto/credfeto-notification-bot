using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Date.Interfaces;
using Credfeto.Notification.Bot.Twitch.Configuration;
using Microsoft.Extensions.Options;

namespace Credfeto.Notification.Bot.Twitch.Helix;

// Minimal Twitch Helix client with an app access token (client credentials), replacing TwitchLib.Api, whose
// Newtonsoft.Json use cannot be trimmed or AOT compiled safely.
[DebuggerDisplay("ClientId: {_clientId}")]
public sealed class TwitchHelixClient : ITwitchHelixClient, IDisposable
{
    public const string HTTP_CLIENT_NAME = "TwitchHelix";

    private const int MAX_ITEMS_PER_REQUEST = 100;

    private static readonly Uri HelixBaseUri = new("https://api.twitch.tv/helix/");
    private static readonly Uri TokenUri = new("https://id.twitch.tv/oauth2/token");
    private static readonly TimeSpan TokenExpiryMargin = TimeSpan.FromMinutes(5);

    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly ICurrentTimeSource _currentTimeSource;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly SemaphoreSlim _tokenLock;

    private string? _accessToken;
    private DateTimeOffset _accessTokenRenewAt;

    public TwitchHelixClient(
        IOptions<TwitchBotOptions> options,
        IHttpClientFactory httpClientFactory,
        ICurrentTimeSource currentTimeSource
    )
    {
        TwitchAuthenticationApi api = options.Value.Authentication.Api;
        this._clientId = api.ClientId;
        this._clientSecret = api.ClientSecret;
        this._httpClientFactory = httpClientFactory;
        this._currentTimeSource = currentTimeSource;
        this._tokenLock = new(initialCount: 1, maxCount: 1);
    }

    public void Dispose()
    {
        this._tokenLock.Dispose();
    }

    public async Task<IReadOnlyList<HelixUser>> GetUsersAsync(
        IReadOnlyList<string> logins,
        CancellationToken cancellationToken
    )
    {
        List<HelixUser> users = [];

        foreach (string[] chunk in logins.Chunk(MAX_ITEMS_PER_REQUEST))
        {
            string query = BuildQuery(name: "login", values: chunk);
            HelixUsersResponse response = await this.GetAsync(
                relativeUri: "users?" + query,
                typeInfo: HelixJsonContext.Default.HelixUsersResponse,
                cancellationToken: cancellationToken
            );

            users.AddRange(response.Data);
        }

        return users;
    }

    public async Task<IReadOnlyList<HelixStreamInfo>> GetStreamsAsync(
        IReadOnlyList<string> logins,
        CancellationToken cancellationToken
    )
    {
        List<HelixStreamInfo> streams = [];

        foreach (string[] chunk in logins.Chunk(MAX_ITEMS_PER_REQUEST))
        {
            // Each login has at most one live stream, so asking for chunk-length results needs no paging
            HelixStreamsResponse response = await this.GetAsync(
                relativeUri: $"streams?first={chunk.Length}&{BuildQuery(name: "user_login", values: chunk)}",
                typeInfo: HelixJsonContext.Default.HelixStreamsResponse,
                cancellationToken: cancellationToken
            );

            streams.AddRange(response.Data);
        }

        return streams;
    }

    private static string BuildQuery(string name, IEnumerable<string> values)
    {
        return string.Join(separator: '&', values.Select(value => name + "=" + Uri.EscapeDataString(value)));
    }

    private async Task<T> GetAsync<T>(string relativeUri, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
    {
        Uri requestUri = new(baseUri: HelixBaseUri, relativeUri: relativeUri);
        HttpClient client = this._httpClientFactory.CreateClient(HTTP_CLIENT_NAME);

        using (HttpResponseMessage response = await this.SendAsync(client, requestUri, false, cancellationToken))
        {
            if (response.StatusCode != HttpStatusCode.Unauthorized)
            {
                return await ReadAsync(response: response, typeInfo: typeInfo, cancellationToken: cancellationToken);
            }
        }

        // The app access token was revoked or expired early: get a new one and try once more
        using (HttpResponseMessage response = await this.SendAsync(client, requestUri, true, cancellationToken))
        {
            return await ReadAsync(response: response, typeInfo: typeInfo, cancellationToken: cancellationToken);
        }
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpClient client,
        Uri requestUri,
        bool renewToken,
        CancellationToken cancellationToken
    )
    {
        string accessToken = await this.GetAccessTokenAsync(
            client: client,
            renew: renewToken,
            cancellationToken: cancellationToken
        );

        using (HttpRequestMessage request = new(method: HttpMethod.Get, requestUri: requestUri))
        {
            request.Headers.Add(name: "Client-Id", value: this._clientId);
            request.Headers.Authorization = new AuthenticationHeaderValue(scheme: "Bearer", parameter: accessToken);

            return await client.SendAsync(request: request, cancellationToken: cancellationToken);
        }
    }

    private static async Task<T> ReadAsync<T>(
        HttpResponseMessage response,
        JsonTypeInfo<T> typeInfo,
        CancellationToken cancellationToken
    )
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                message: $"Twitch returned {(int)response.StatusCode} {response.ReasonPhrase}",
                inner: null,
                statusCode: response.StatusCode
            );
        }

        T? result = await response.Content.ReadFromJsonAsync(
            jsonTypeInfo: typeInfo,
            cancellationToken: cancellationToken
        );

        return result ?? throw new InvalidOperationException("Twitch returned an empty response");
    }

    private async Task<string> GetAccessTokenAsync(HttpClient client, bool renew, CancellationToken cancellationToken)
    {
        await this._tokenLock.WaitAsync(cancellationToken);

        try
        {
            if (!renew && this._accessToken is not null && this._currentTimeSource.UtcNow() < this._accessTokenRenewAt)
            {
                return this._accessToken;
            }

            HelixTokenResponse token = await this.RequestAccessTokenAsync(
                client: client,
                cancellationToken: cancellationToken
            );

            this._accessToken = token.AccessToken;
            this._accessTokenRenewAt = this
                ._currentTimeSource.UtcNow()
                .AddSeconds(token.ExpiresIn)
                .Subtract(TokenExpiryMargin);

            return token.AccessToken;
        }
        finally
        {
            _ = this._tokenLock.Release();
        }
    }

    private async Task<HelixTokenResponse> RequestAccessTokenAsync(
        HttpClient client,
        CancellationToken cancellationToken
    )
    {
        using (
            FormUrlEncodedContent content = new([
                new(key: "client_id", value: this._clientId),
                new(key: "client_secret", value: this._clientSecret),
                new(key: "grant_type", value: "client_credentials"),
            ])
        )
        {
            using (
                HttpResponseMessage response = await client.PostAsync(
                    requestUri: TokenUri,
                    content: content,
                    cancellationToken: cancellationToken
                )
            )
            {
                return await ReadAsync(
                    response: response,
                    typeInfo: HelixJsonContext.Default.HelixTokenResponse,
                    cancellationToken: cancellationToken
                );
            }
        }
    }
}
