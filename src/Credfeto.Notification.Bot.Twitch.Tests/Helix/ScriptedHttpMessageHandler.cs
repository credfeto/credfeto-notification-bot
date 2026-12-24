using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Credfeto.Notification.Bot.Twitch.Tests.Helix;

// Answers each request with the next scripted response and records what was sent
[DebuggerDisplay("Requests: {Requests.Count}")]
internal sealed class ScriptedHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<(HttpStatusCode Status, string Json)> _responses;

    public ScriptedHttpMessageHandler(params (HttpStatusCode Status, string Json)[] responses)
    {
        this._responses = new(responses);
        this.Requests = [];
    }

    public List<RecordedRequest> Requests { get; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        string body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(cancellationToken);

        this.Requests.Add(
            new(
                method: request.Method.Method,
                uri: request.RequestUri ?? throw new InvalidOperationException("Request has no URI"),
                clientId: request.Headers.TryGetValues(name: "Client-Id", out IEnumerable<string>? ids)
                    ? ids.FirstOrDefault()
                    : null,
                authorization: request.Headers.Authorization?.ToString(),
                body: body
            )
        );

        (HttpStatusCode status, string json) = this._responses.Dequeue();

        return new(status)
        {
            Content = new StringContent(content: json, encoding: Encoding.UTF8, mediaType: "application/json"),
        };
    }
}
