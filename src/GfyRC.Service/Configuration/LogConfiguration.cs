using GfyRC.Application;
using GfyRC.Utils;
using Microsoft.Extensions.DependencyInjection;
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
    /// Configure logger.
    /// </summary>
    /// <param name="services">Sevices.</param>
    /// <param name="setting">Settings.</param>
    /// <returns>Services.</returns>
    public static IServiceCollection ConfigureLog(
        this IServiceCollection services, Settings setting)
    {
        var console = ConfigureConsoleAppender(setting);
        var config = CreateLogConfiguration(console);
        LogManager.Initialize(config);
        return services;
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

    private static ConsoleAppender ConfigureConsoleAppender(Settings setting) =>
        setting.Logger.PrefixFormat.IsNullOrWhiteSpace()
            ? new ConsoleAppender()
            : new ConsoleAppender
            {
                Formatter = new DefaultFormatter
                {
                    PrefixPattern = setting.Logger.PrefixFormat!,
                },
            };
}
