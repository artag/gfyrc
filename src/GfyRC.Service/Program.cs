using System.Diagnostics.CodeAnalysis;
using GfyRC.Application;
using GfyRC.Interfaces.Logger;
using GfyRC.Service.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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
    [RequiresDynamicCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    [RequiresUnreferencedCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    [SuppressMessage(
        "Maintainability",
        "SP2101:Method is too long",
        Justification = "It is hard to make a short main method")]
    internal static async Task Main(string[] args)
    {
        var defaultLog = LogManager.GetLogger<Program>();
        ILog? log = null;

        try
        {
            var builder = Host.CreateApplicationBuilder(args);
            builder.Configuration.AddJsonFile(
                path: "settings.json",
                optional: false,
                reloadOnChange: false);

            var settings = builder.Configuration.Get<Settings>() ?? new Settings();
            builder.Logging.ClearProviders();

            builder.Services
                .ConfigureLog(settings)
                .AddHostedService<ProxyService>()
                .AddSingleton<Settings>(settings)
                .RegisterAllServices();

            using var host = builder.Build();

            log = host.Services.GetRequiredService<ILog>();
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                defaultLog.Info("\nCancel signal received. Shutting down...");
                e.Cancel = true;
                cts.Cancel();
            };

            await host.RunAsync(cts.Token).ConfigureAwait(false);
        }
        finally
        {
            log?.Info($"Proxy {AppName} stopped.");
            LogManager.Shutdown();
        }
    }
}
