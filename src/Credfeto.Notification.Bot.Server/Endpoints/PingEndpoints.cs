using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Credfeto.Notification.Bot.Server.Endpoints;

public static class PingEndpoints
{
    private static readonly PongDto PongModel = new("Pong!");

    public static IEndpointRouteBuilder MapPingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(pattern: "/ping", handler: static () => Results.Ok(PongModel));

        return app;
    }
}
