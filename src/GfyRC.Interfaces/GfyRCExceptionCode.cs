namespace GfyRC.Interfaces;

/// <summary>
/// Exception code.
/// </summary>
public enum GfyRCExceptionCode
{
    /// <summary>
    /// Unknown error.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Error on read settings.
    /// </summary>
    ReadSettingsError = 1,

    /// <summary>
    /// Invalid HTTP request.
    /// </summary>
    InvalidHttpRequest = 2,

    /// <summary>
    /// Invalid HTTP request first line.
    /// </summary>8
    InvalidHttpRequestFirstLine = 3,

    /// <summary>
    /// Missing 'Host' header.
    /// </summary>
    MissingHostHeader = 4,
}
