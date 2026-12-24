using System;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Docker.HealthCheck.Http.Client;
using Credfeto.Notification.Bot.Server.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace Credfeto.Notification.Bot.Server;

internal static class Program
{
    private const int MIN_THREADS = 32;

    // Must be shorter than the Dockerfile HEALTHCHECK --timeout, otherwise Docker kills the probe before the client can report failure.
    private static readonly TimeSpan HealthCheckTimeout = TimeSpan.FromSeconds(1.5);

    public static async Task<int> Main(string[] args)
    {
        if (HealthCheckClient.IsHealthCheck(args: args, out string? checkUrl))
        {
            return await RunHealthCheckAsync(checkUrl);
        }

        StartupBanner.Show();

        if (SelfTest.IsRequested(args))
        {
            return SelfTest.Run(
                createApp: () => ServerStartup.CreateSelfTestApp(SelfTest.WithoutSwitch(args)),
                output: Console.Out
            );
        }

        return await RunServerAsync(args);
    }

    private static async Task<int> RunHealthCheckAsync(string checkUrl)
    {
        using ILoggerFactory loggerFactory = LoggerFactory.Create(static builder => builder.AddConsole());

        return await HealthCheckClient.ExecuteAsync(
            targetUrl: checkUrl,
            timeout: HealthCheckTimeout,
            logger: loggerFactory.CreateLogger(nameof(HealthCheckClient)),
            cancellationToken: CancellationToken.None
        );
    }

    private static async Task<int> RunServerAsync(string[] args)
    {
        ServerStartup.SetThreads(MIN_THREADS);

        try
        {
            await using (WebApplication app = ServerStartup.CreateApp(args))
            {
                Console.WriteLine("App Created");

                await app.RunAsync();

                return 0;
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(exception.Message);
            Console.WriteLine(exception.StackTrace);

            return 1;
        }
    }
}
