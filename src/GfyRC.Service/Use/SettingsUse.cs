using GfyRC.Application;
using GfyRC.Interfaces.Logger;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GfyRC.Service.Usage;

/// <summary>
/// Settings <see cref="Settings"/> use.
/// </summary>
internal static class SettingsUse
{
    /// <summary>
    /// Display application settings in log (info).
    /// </summary>
    /// <param name="host">A program abstraction.</param>
    /// <param name="log">Logger.</param>
    /// <returns>A program abstraction without changes.</returns>
    public static IHost LogSettings(
        this IHost host, ILog log)
    {
        var settings = host.Services.GetRequiredService<Settings>();
        log.Info().Append(settings.ToLog()).Log();
        return host;
    }
}
