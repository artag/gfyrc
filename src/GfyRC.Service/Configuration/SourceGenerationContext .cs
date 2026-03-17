using System.Text.Json.Serialization;
using GfyRC.Application;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Deserialization context for <see cref="Settings"/>.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    WriteIndented = true)]
[JsonSerializable(typeof(Settings))]
internal partial class SourceGenerationContext : JsonSerializerContext
{
}
