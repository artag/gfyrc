#pragma warning disable CA1032 // Implement standard exception constructors
#pragma warning disable RCS1194 // Implement exception constructors

using System.Globalization;

namespace GfyRC.Interfaces;

/// <summary>
/// GfyRC exception.
/// </summary>
public class GfyRCException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GfyRCException"/> class.
    /// </summary>
    /// <param name="code">Exception code.</param>
    /// <param name="format">Formatted message.</param>
    /// <param name="args">Items for the message.</param>
    public GfyRCException(GfyRCExceptionCode code, string format, params object[] args)
        : this(code, string.Format(CultureInfo.InvariantCulture, format, args))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GfyRCException"/> class.
    /// </summary>
    /// <param name="code">Exception code.</param>
    /// <param name="innerException">Inner exception.</param>
    /// <param name="format">Formatted message.</param>
    /// <param name="args">Items for the message.</param>
    public GfyRCException(
        GfyRCExceptionCode code, Exception innerException, string format, params object[] args)
        : this(code, string.Format(CultureInfo.InvariantCulture, format, args), innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GfyRCException"/> class.
    /// </summary>
    /// <param name="code">Exception code.</param>
    /// <param name="message">Error message.</param>
    public GfyRCException(GfyRCExceptionCode code, string message)
        : base(message)
    {
        Code = code;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GfyRCException"/> class.
    /// </summary>
    /// <param name="code">Exception code.</param>
    /// <param name="message">Error message.</param>
    /// <param name="innerException">Inner exception.</param>
    public GfyRCException(GfyRCExceptionCode code, string message, Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }

    /// <summary>
    /// Exception code.
    /// </summary>
    public GfyRCExceptionCode Code { get; } = GfyRCExceptionCode.Unknown;
}

#pragma warning restore CA1032 // Implement standard exception constructors
#pragma warning restore RCS1194 // Implement exception constructors
