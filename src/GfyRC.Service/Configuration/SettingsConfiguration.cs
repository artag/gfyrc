using System.Diagnostics.CodeAnalysis;
using GfyRC.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Configuration <see cref="Settings"/>.
/// </summary>
internal static class SettingsConfiguration
{
    /// <summary>
    /// Read setting <see cref="Settings"/> from the configuration file.
    /// </summary>
    /// <param name="builder">Hosted application and services builder.</param>
    /// <returns>Settings.</returns>
    [RequiresDynamicCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    [RequiresUnreferencedCode(
        "Calls Microsoft.Extensions.Configuration.ConfigurationBinder.Get<T>()")]
    public static Settings ReadSettings(this IHostApplicationBuilder builder) =>
        builder.Configuration.Get<Settings>() ?? new Settings();

    /// <summary>
    /// Configure application settings.
    /// </summary>
    /// <param name="builder">Hosted application and services builder.</param>
    /// <returns>Hosted application and services builder with configured settings.</returns>
    [RequiresDynamicCode(
        "Calls GfyRC.Service.Configuration.SettingsConfiguration.ReadSettings()")]
    [RequiresUnreferencedCode(
        "Calls GfyRC.Service.Configuration.SettingsConfiguration.ReadSettings()")]
    public static IHostApplicationBuilder ConfigureSettings(
        this IHostApplicationBuilder builder)
    {
        builder.Configuration.AddJsonFile(
            path: "settings.json",
            optional: false,
            reloadOnChange: false);

        var settings = builder.ReadSettings();
        builder.Services.AddSingleton<Settings>(settings);

        return builder;
    }
}
