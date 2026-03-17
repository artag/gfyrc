using System.Text.Json.Serialization;
using GfyRC.Application;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Deserialization context for <see cref="Settings"/>.
/// </summary>
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Default,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    WriteIndented = true)]
[JsonSerializable(typeof(Settings))]
[JsonSerializable(typeof(ProxySettings))]
[JsonSerializable(typeof(LoggerSettings))]
internal partial class SourceGenerationContext : JsonSerializerContext
{
}
