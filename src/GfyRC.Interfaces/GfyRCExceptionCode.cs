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
    /// Invalid HTTP request.
    /// </summary>
    InvalidHttpRequest = 1,

    /// <summary>
    /// Invalid HTTP request first line.
    /// </summary>8
    InvalidHttpRequestFirstLine = 2,

    /// <summary>
    /// Missing 'Host' header.
    /// </summary>
    MissingHostHeader = 3,
}
