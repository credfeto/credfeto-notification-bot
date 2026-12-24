using System;
using System.Diagnostics;

namespace Credfeto.Notification.Bot.Twitch.Tests.Helix;

[DebuggerDisplay("{Method} {Uri}")]
internal sealed class RecordedRequest
{
    public RecordedRequest(string method, Uri uri, string? clientId, string? authorization, string body)
    {
        this.Method = method;
        this.Uri = uri;
        this.ClientId = clientId;
        this.Authorization = authorization;
        this.Body = body;
    }

    public string Method { get; }

    public Uri Uri { get; }

    public string? ClientId { get; }

    public string? Authorization { get; }

    public string Body { get; }
}
