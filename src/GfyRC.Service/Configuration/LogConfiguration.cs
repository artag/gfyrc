using System.Diagnostics.CodeAnalysis;
using GfyRC.Utils;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ZeroLog;
using ZeroLog.Appenders;
using ZeroLog.Configuration;
using ZeroLog.Formatting;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Log configuration.
/// </summary>
internal static class LogConfiguration
{
    /// <summary>
    /// Configure default logger.
    /// </summary>
    public static void ConfigureDefaultLog()
    {
        LogManager.Initialize(
            new ZeroLogConfiguration
            {
                RootLogger =
                {
                    Appenders =
                    {
                        new ConsoleAppender(),
                    },
                },
            });
    }

    /// <summary>
    /// Configure logger.
    /// </summary>
    /// <param name="builder">Hosted application and services builder.</param>
    /// <returns>Hosted application and services builder with configured logger.</returns>
    [RequiresDynamicCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    [RequiresUnreferencedCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    public static IHostApplicationBuilder ConfigureLog(
        this IHostApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        var console = ConfigureConsoleAppender(builder);
        var config = CreateLogConfiguration(console);
        LogManager.Initialize(config);
        return builder;
    }

    private static ZeroLogConfiguration CreateLogConfiguration(
        ConsoleAppender console)
    {
        return new ZeroLogConfiguration
        {
            LogMessagePoolSize = 1024,
            RootLogger =
            {
                Appenders =
                {
                    console,
                },
            },
        };
    }

    [RequiresDynamicCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    [RequiresUnreferencedCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    private static ConsoleAppender ConfigureConsoleAppender(
        IHostApplicationBuilder builder)
    {
        var settings = builder.ReadSettings();
        return settings.Logger.PrefixFormat.IsNullOrWhiteSpace()
            ? new ConsoleAppender()
            : new ConsoleAppender
            {
                Formatter = new DefaultFormatter
                {
                    PrefixPattern = settings.Logger.PrefixFormat!,
                },
            };
    }
}
