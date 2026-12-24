using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using Credfeto.Date;
using Credfeto.Notification.Bot.Server.Endpoints;
using Credfeto.Notification.Bot.Shared;
using Credfeto.Notification.Bot.Twitch;
using Credfeto.Notification.Bot.Twitch.Configuration;
using Credfeto.Services.Startup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Extensions.Logging;

namespace Credfeto.Notification.Bot.Server.Helpers;

public static class ServerStartup
{
    // Plain HTTP on loopback only: nothing outside the container needs it, only the --health-check probe
    private const int HTTP_PORT = 8080;

    public static void SetThreads(int minThreads)
    {
        ThreadPool.GetMinThreads(out int minWorker, out int minIoc);
        Console.WriteLine($"Min worker threads {minWorker}, Min IOC threads {minIoc}");

        if (minWorker < minThreads && minIoc < minThreads)
        {
            Console.WriteLine($"Setting min worker threads {minThreads}, Min IOC threads {minThreads}");
            ThreadPool.SetMinThreads(workerThreads: minThreads, completionPortThreads: minThreads);
        }
        else if (minWorker < minThreads)
        {
            Console.WriteLine($"Setting min worker threads {minThreads}, Min IOC threads {minIoc}");
            ThreadPool.SetMinThreads(workerThreads: minThreads, completionPortThreads: minIoc);
        }
        else if (minIoc < minThreads)
        {
            Console.WriteLine($"Setting min worker threads {minWorker}, Min IOC threads {minThreads}");
            ThreadPool.SetMinThreads(workerThreads: minWorker, completionPortThreads: minThreads);
        }

        ThreadPool.GetMaxThreads(out int maxWorker, out int maxIoc);
        Console.WriteLine($"Max worker threads {maxWorker}, Max IOC threads {maxIoc}");
    }

    internal static WebApplication CreateApp(string[] args)
    {
        return BuildApp(CreateBuilder(args));
    }

    public static IHost CreateSelfTestApp(IReadOnlyList<string> args)
    {
        WebApplicationBuilder builder = CreateBuilder([.. args]);
        _ = builder.Host.UseDefaultServiceProvider(static options =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });

        return BuildApp(builder);
    }

    private static WebApplication BuildApp(WebApplicationBuilder builder)
    {
        WebApplication app = builder.Build();

        _ = app.MapPingEndpoints();

        return app;
    }

    public static IServiceCollection AddValidatedTwitchOptions(
        this IServiceCollection services,
        IConfiguration twitchSection
    )
    {
        services.AddOptions<TwitchBotOptions>().Bind(twitchSection).ValidateOnStart();

        return services.AddSingleton<IValidateOptions<TwitchBotOptions>, TwitchBotOptionsValidator>();
    }

    private static WebApplicationBuilder CreateBuilder(string[] args)
    {
        string configPath = ApplicationConfigLocator.ConfigurationFilesPath;

        return WebApplication
            .CreateSlimBuilder(args)
            .ConfigureSettings(configPath)
            .ConfigureServices()
            .ConfigureWebHost()
            .ConfigureLogging();
    }

    public static LoggerConfiguration ApplyConfiguredLogLevels(
        LoggerConfiguration loggerConfiguration,
        IConfiguration configuration
    )
    {
        return loggerConfiguration.ApplyLogLevels(configuration);
    }

    public static bool TryConvertLogLevel(string? value, out LogEventLevel level)
    {
        return LogLevelConfiguration.TryConvert(value: value, level: out level);
    }

    private static WebApplicationBuilder ConfigureLogging(this WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;

        // Serilog applies the Logging:LogLevel levels (LogLevelConfiguration), so let every level through to it.
        // The container owns the provider, and disposing the provider disposes the logger.
        _ = builder
            .Logging.ClearProviders()
            .SetMinimumLevel(LogLevel.Trace)
            .Services.AddSingleton<ILoggerProvider>(_ => new SerilogLoggerProvider(
                logger: CreateLogger(configuration),
                dispose: true
            ));

        return builder;
    }

    private static WebApplicationBuilder ConfigureSettings(this WebApplicationBuilder builder, string configPath)
    {
        builder.Configuration.Sources.Clear();
        builder
            .Configuration.SetBasePath(configPath)
            .AddJsonFile(path: "appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile(path: "appsettings-local.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        return builder;
    }

    private static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder)
    {
        IConfigurationSection twitchSection = builder.Configuration.GetSection("Twitch");

        builder
            .Services.AddValidatedTwitchOptions(twitchSection)
            .AddMediator()
            .AddDate()
            .AddResources()
            .AddRunOnStartupServices()
            .AddTwitch();

        return builder;
    }

    private static WebApplicationBuilder ConfigureWebHost(this WebApplicationBuilder builder)
    {
        _ = builder
            .WebHost.UseKestrel(options: SetKestrelOptions)
            .UseSetting(key: WebHostDefaults.SuppressStatusMessagesKey, value: "True");

        return builder;
    }

    private static void SetKestrelOptions(KestrelServerOptions options)
    {
        options.AddServerHeader = false;
        options.Listen(address: IPAddress.Loopback, port: HTTP_PORT, configure: SetH1ListenOptions);
    }

    private static void SetH1ListenOptions(ListenOptions listenOptions)
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    }

    private static Logger CreateLogger(IConfiguration configuration)
    {
        return new LoggerConfiguration()
            .ApplyLogLevels(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithProcessId()
            .Enrich.WithThreadId()
            .Enrich.WithProperty(name: "ServerVersion", value: VersionInformation.Version)
            .Enrich.WithProperty(name: "ProcessName", value: VersionInformation.Product)
            .WriteToDebuggerAwareOutput()
            .CreateLogger();
    }

    private static LoggerConfiguration WriteToDebuggerAwareOutput(this LoggerConfiguration configuration)
    {
        LoggerSinkConfiguration writeTo = configuration.WriteTo;

        return Debugger.IsAttached ? writeTo.Debug() : writeTo.Console();
    }
}
