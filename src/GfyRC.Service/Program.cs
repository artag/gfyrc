using System.Diagnostics.CodeAnalysis;
using GfyRC.Interfaces;
using GfyRC.Interfaces.Logger;
using GfyRC.Service.Configuration;
using GfyRC.Service.Usage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZeroLog;

using static GfyRC.Service.Constants;

namespace GfyRC.Service;

/// <summary>
/// Application.
/// </summary>
internal class Program
{
    /// <summary>
    /// Main method.
    /// </summary>
    /// <param name="args">Input arguments from a CLI.</param>
    /// <returns>An asynchronous operation.</returns>
    [SuppressMessage(
        "Maintainability",
        "SP2101:Method is too long",
        Justification = "It is hard to make a short main method")]
    internal static async Task Main(string[] args)
    {
        Log? defaultLog = null;
        ILog? log = null;

        try
        {
#if WINDOWS
            ConsoleConfiguration.EnableAnsiSupportInWindowsConsole();
#endif

            LogConfiguration.ConfigureDefaultLog();
            defaultLog = LogManager.GetLogger<Program>();

            var builder = Host.CreateApplicationBuilder(args);
            builder
                .ConfigureSettings()
                .ConfigureLog()
                .Services
                    .AddHostedService<ProxyService>()
                    .RegisterAllServices();

            using var host = builder.Build();

            log = host.Services.GetRequiredService<ILog>();
            host.LogSettings(log);

            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                defaultLog.Info("\nCancel signal received. Shutting down...");
                e.Cancel = true;
                cts.Cancel();
            };

            await host.RunAsync(cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            LogMessage(log, defaultLog, LogLevel.Warn, $"Stopping proxy {AppName}...");
        }
        catch (GfyRCException ex)
        {
            LogMessage(log, defaultLog, LogLevel.Error, ex.Message);
        }
        finally
        {
            LogMessage(log, defaultLog, LogLevel.Info, $"Proxy {AppName} stopped.");
            LogManager.Flush();
            LogManager.Shutdown();
        }
    }

    private static void LogMessage(ILog? log, Log? defaultLog, LogLevel logLevel, string message)
    {
        if (log is not null)
        {
            LogByConfiguredLogger(log, logLevel, message);
            return;
        }

        if (defaultLog is not null)
        {
            LogByDefaultLogger(defaultLog, logLevel, message);
        }
    }

    private static void LogByConfiguredLogger(ILog log, LogLevel logLevel, string message)
    {
        switch (logLevel)
        {
            case LogLevel.Error:
                log.Error().Append(message).Log();
                break;
            case LogLevel.Warn:
                log.Warn().Append(message).Log();
                break;
            case LogLevel.Info:
                log.Info().Append(message).Log();
                break;
        }
    }

    private static void LogByDefaultLogger(Log log, LogLevel logLevel, string message)
    {
        switch (logLevel)
        {
            case LogLevel.Error:
                log.Error().Append(message).Log();
                break;
            case LogLevel.Warn:
                log.Warn().Append(message).Log();
                break;
            case LogLevel.Info:
                log.Info().Append(message).Log();
                break;
        }
    }
}
