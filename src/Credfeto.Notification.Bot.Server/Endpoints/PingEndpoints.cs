using System.Threading.Tasks;
using Credfeto.Notification.Bot.Server.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Credfeto.Notification.Bot.Server.Endpoints;

internal static class PingEndpoints
{
    private static readonly PongDto PongModel = new("Pong!");

    public static IEndpointRouteBuilder MapPingEndpoints(this IEndpointRouteBuilder app)
    {
        // A RequestDelegate (not a Delegate) handler with a source-generated type: no reflection, trimming and AOT safe
        _ = app.MapGet(pattern: "/ping", requestDelegate: WritePongAsync);

        return app;
    }

    private static Task WritePongAsync(HttpContext context)
    {
        return context.Response.WriteAsJsonAsync(
            value: PongModel,
            jsonTypeInfo: AppJsonContexts.Default.PongDto,
            cancellationToken: context.RequestAborted
        );
    }
}
