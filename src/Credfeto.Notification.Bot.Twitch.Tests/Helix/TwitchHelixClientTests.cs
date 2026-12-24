using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Credfeto.Date.Interfaces;
using Credfeto.Notification.Bot.Twitch.Configuration;
using Credfeto.Notification.Bot.Twitch.Helix;
using FunFair.Test.Common;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.Tests.Helix;

public sealed class TwitchHelixClientTests : TestBase
{
    private const string TOKEN_JSON = """{"access_token":"token-1","expires_in":5000000,"token_type":"bearer"}""";
    private const string SECOND_TOKEN_JSON =
        """{"access_token":"token-2","expires_in":5000000,"token_type":"bearer"}""";

    // Trimmed from the example response in the Twitch Helix "Get Users" reference
    private const string USERS_JSON = """
        {"data":[{"id":"141981764","login":"twitchdev","display_name":"TwitchDev","type":"",
        "broadcaster_type":"partner","description":"Supporting third-party developers","view_count":5980557,
        "created_at":"2016-12-14T20:32:28Z"}]}
        """;

    // Trimmed from the example response in the Twitch Helix "Get Streams" reference
    private const string STREAMS_JSON = """
        {"data":[{"id":"40952121085","user_id":"101051819","user_login":"afro","user_name":"Afro","game_id":"32982",
        "game_name":"Grand Theft Auto V","type":"live","title":"Jacob: Digital Den Laptops & Tablets","tags":[],
        "viewer_count":1490,"started_at":"2021-03-10T03:18:11Z","language":"en","is_mature":false}],
        "pagination":{"cursor":"eyJiIjp7IkN1cnNvciI6ImV5SnpJam8zT0RNMk5TNDBORFF4TlRjMU1UY3hOU3dpWkNJNlptRnNjMlVzSW5RaU9uUnlkV1Y5In0sImEiOnsiQ3Vyc29yIjoiZXlKeklqb3hOVGs0TkM0MU56RXhNekExTVRZNU1ESXNJbVFpT21aaGJITmxMQ0owSWpwMGNuVmxmUT09In19"}}
        """;

    private static readonly DateTimeOffset Now = new(
        year: 2026,
        month: 1,
        day: 1,
        hour: 0,
        minute: 0,
        second: 0,
        offset: TimeSpan.Zero
    );

    [Fact]
    public async Task GetUsersGetsAnAppTokenThenCallsHelixAsync()
    {
        using ScriptedHttpMessageHandler handler = new(
            (HttpStatusCode.OK, TOKEN_JSON),
            (HttpStatusCode.OK, USERS_JSON)
        );

        IReadOnlyList<HelixUser> users = await CallAsync(handler: handler, call: client =>
            client.GetUsersAsync(logins: ["twitchdev"], this.CancellationToken())
        );

        HelixUser user = Assert.Single(users);
        Assert.Equal(expected: "141981764", actual: user.Id);
        Assert.Equal(expected: "twitchdev", actual: user.Login);
        Assert.Equal(expected: "partner", actual: user.BroadcasterType);
        Assert.Equal(
            expected: new(year: 2016, month: 12, day: 14, hour: 20, minute: 32, second: 28, offset: TimeSpan.Zero),
            actual: user.CreatedAt
        );

        Assert.Equal(expected: 2, actual: handler.Requests.Count);
        RecordedRequest token = handler.Requests[0];
        Assert.Equal(expected: "POST", actual: token.Method);
        Assert.Equal(expected: "https://id.twitch.tv/oauth2/token", actual: token.Uri.ToString());
        Assert.Equal(
            expected: "client_id=client-id&client_secret=client-secret&grant_type=client_credentials",
            actual: token.Body
        );

        RecordedRequest helix = handler.Requests[1];
        Assert.Equal(expected: "GET", actual: helix.Method);
        Assert.Equal(expected: "https://api.twitch.tv/helix/users?login=twitchdev", actual: helix.Uri.ToString());
        Assert.Equal(expected: "client-id", actual: helix.ClientId);
        Assert.Equal(expected: "Bearer token-1", actual: helix.Authorization);
    }

    [Fact]
    public async Task GetStreamsAsksForEveryLoginAsync()
    {
        using ScriptedHttpMessageHandler handler = new(
            (HttpStatusCode.OK, TOKEN_JSON),
            (HttpStatusCode.OK, STREAMS_JSON)
        );

        IReadOnlyList<HelixStreamInfo> streams = await CallAsync(handler: handler, call: client =>
            client.GetStreamsAsync(logins: ["afro", "other user"], this.CancellationToken())
        );

        HelixStreamInfo stream = Assert.Single(streams);
        Assert.Equal(expected: "101051819", actual: stream.UserId);
        Assert.Equal(expected: "afro", actual: stream.UserLogin);
        Assert.Equal(expected: "Jacob: Digital Den Laptops & Tablets", actual: stream.Title);
        Assert.Equal(expected: "Grand Theft Auto V", actual: stream.GameName);
        Assert.Equal(
            expected: new(year: 2021, month: 3, day: 10, hour: 3, minute: 18, second: 11, kind: DateTimeKind.Utc),
            actual: stream.StartedAt
        );
        Assert.Equal(expected: DateTimeKind.Utc, actual: stream.StartedAt.Kind);

        Assert.Equal(
            expected: "https://api.twitch.tv/helix/streams?first=2&user_login=afro&user_login=other%20user",
            actual: handler.Requests[1].Uri.AbsoluteUri
        );
    }

    [Fact]
    public async Task TokenIsReusedWhileValidAsync()
    {
        using ScriptedHttpMessageHandler handler = new(
            (HttpStatusCode.OK, TOKEN_JSON),
            (HttpStatusCode.OK, USERS_JSON),
            (HttpStatusCode.OK, USERS_JSON)
        );

        await CallAsync(handler: handler, call: async client =>
        {
            await client.GetUsersAsync(logins: ["twitchdev"], this.CancellationToken());

            return await client.GetUsersAsync(logins: ["twitchdev"], this.CancellationToken());
        });

        Assert.Equal(expected: 3, actual: handler.Requests.Count);
        Assert.Equal(expected: "Bearer token-1", actual: handler.Requests[2].Authorization);
    }

    [Fact]
    public async Task UnauthorisedResponseGetsANewTokenAndRetriesOnceAsync()
    {
        using ScriptedHttpMessageHandler handler = new(
            (HttpStatusCode.OK, TOKEN_JSON),
            (HttpStatusCode.Unauthorized, "{}"),
            (HttpStatusCode.OK, SECOND_TOKEN_JSON),
            (HttpStatusCode.OK, USERS_JSON)
        );

        IReadOnlyList<HelixUser> users = await CallAsync(handler: handler, call: client =>
            client.GetUsersAsync(logins: ["twitchdev"], this.CancellationToken())
        );

        Assert.Single(users);
        Assert.Equal(expected: "Bearer token-2", actual: handler.Requests[3].Authorization);
    }

    [Fact]
    public async Task FailedResponseThrowsAsync()
    {
        using ScriptedHttpMessageHandler handler = new(
            (HttpStatusCode.OK, TOKEN_JSON),
            (HttpStatusCode.InternalServerError, "{}")
        );

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            CallAsync(handler: handler, call: client =>
                client.GetUsersAsync(logins: ["twitchdev"], this.CancellationToken())
            )
        );
    }

    private static async Task<T> CallAsync<T>(ScriptedHttpMessageHandler handler, Func<TwitchHelixClient, Task<T>> call)
    {
        IOptions<TwitchBotOptions> options = GetSubstitute<IOptions<TwitchBotOptions>>();
        options.Value.Returns(
            new TwitchBotOptions
            {
                Authentication = new()
                {
                    Api = new() { ClientId = "client-id", ClientSecret = "client-secret" },
                },
                ChatCommands = [],
            }
        );

        ICurrentTimeSource currentTimeSource = GetSubstitute<ICurrentTimeSource>();
        currentTimeSource.UtcNow().Returns(Now);

        using (SingleHttpClientFactory httpClientFactory = new(handler))
        {
            using (
                TwitchHelixClient client = new(
                    options: options,
                    httpClientFactory: httpClientFactory,
                    currentTimeSource: currentTimeSource
                )
            )
            {
                return await call(client);
            }
        }
    }
}
