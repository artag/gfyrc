using System.Text.Json;
using GfyRC.Application;
using GfyRC.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Configuration <see cref="Settings"/>.
/// </summary>
internal static class SettingsConfiguration
{
    private const string ErrorMessage = "Read empty settings from 'settings.json'";

    /// <summary>
    /// Read setting <see cref="Settings"/> from the configuration file.
    /// </summary>
    /// <param name="builder">Hosted application and services builder.</param>
    /// <returns>Settings.</returns>
    /// <exception cref="GfyRCException">Load settings error.</exception>
#pragma warning disable IDE0060 // Remove unused parameter
    public static Settings ReadSettings(this IHostApplicationBuilder builder)
#pragma warning restore IDE0060 // Remove unused parameter
    {
        var settings = Method.Try(
            GfyRCExceptionCode.ReadSettingsError,
            () => "Error on read settings from 'settings.json'",
            () =>
            {
                var json = File.ReadAllText("settings.json");
                return JsonSerializer.Deserialize(json, SourceGenerationContext.Default.Settings);
            });

        return settings is null
            ? throw new GfyRCException(GfyRCExceptionCode.ReadSettingsError, message: ErrorMessage)
            : settings;
    }

    /// <summary>
    /// Configure application settings.
    /// </summary>
    /// <param name="builder">Hosted application and services builder.</param>
    /// <returns>Hosted application and services builder with configured settings.</returns>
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
