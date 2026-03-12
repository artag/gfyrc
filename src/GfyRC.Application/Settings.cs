using System.ComponentModel.DataAnnotations;

namespace GfyRC.Application;

/// <summary>
/// Settings.
/// </summary>
public record Settings
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Settings"/> class.
    /// </summary>
    public Settings()
    {
        Proxy = new ProxySettings();
        Logger = new LoggerSettings();
    }

    /// <summary>
    /// Proxy settings.
    /// </summary>
    [Required]
    public ProxySettings Proxy { get; init; }

    /// <summary>
    /// Logger settings.
    /// </summary>
    [Required]
    public LoggerSettings Logger { get; init; }
}

/// <summary>
/// Proxy settings.
/// </summary>
public record ProxySettings
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProxySettings"/> class.
    /// </summary>
    public ProxySettings()
    {
    }

    /// <summary>
    /// Proxy listening port.
    /// </summary>
    /// <remarks>
    /// By default, 8882.
    /// </remarks>
    [Range(
        1024,
        65535,
        ErrorMessage = "Port must be between 1024 and 65535.")]
    public int Port { get; init; } = 8882;

    /// <summary>
    /// Buffer size in bytes for TCP connection.
    /// </summary>
    /// <remarks>
    /// By default, 8192.
    /// </remarks>
    [Range(
        1024,
        65535,
        ErrorMessage = "Buffer size in bytes must be between 1024 and 65535.")]
    public int BufferSizeBytes { get; init; } = 8192;
}

/// <summary>
/// Logger settings.
/// </summary>
public record LoggerSettings
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerSettings"/> class.
    /// </summary>
    public LoggerSettings()
    {
    }

    /// <summary>
    /// Prefix format to logging message.
    /// </summary>
    /// <remarks>
    /// Can be null.
    /// </remarks>
    public string? PrefixFormat { get; init; }

    /// <summary>
    /// Logger pool size (buffer size for a messages queue).
    /// </summary>
    /// <remarks>
    /// By default, 2048.
    /// </remarks>
    [Range(
        1,
        65535,
        ErrorMessage = "Log message pool size must be between 1 and 65535.")]
    public int PoolSize { get; init; } = 2048;
}
