using System;
using System.Diagnostics;
using System.Net.Http;

namespace Credfeto.Notification.Bot.Twitch.Tests.Helix;

[DebuggerDisplay("{_client.BaseAddress}")]
internal sealed class SingleHttpClientFactory : IHttpClientFactory, IDisposable
{
    private readonly HttpClient _client;

    public SingleHttpClientFactory(HttpMessageHandler handler)
    {
        this._client = new(handler: handler, disposeHandler: false);
    }

    public void Dispose()
    {
        this._client.Dispose();
    }

    public HttpClient CreateClient(string name)
    {
        return this._client;
    }
}
