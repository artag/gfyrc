namespace GfyRC.Interfaces.Logger;

/// <summary>
/// Represents a log message being built.
/// </summary>
public interface ILogMessage : IDIMarker
{
    /// <summary>
    /// Appends a value of type string to the message.
    /// </summary>
    /// <param name="value">The value to append.</param>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage Append(string? value);

    /// <summary>Associates an exception with this message.</summary>
    /// <remarks>
    /// Only a single exception can be associated with a message.
    /// </remarks>
    /// <param name="exception">The exception to associate with the message.</param>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage WithException(Exception? exception);

    /// <summary>Logs this message.</summary>
    /// <remarks>
    /// The message instance should no longer be used after being logged.
    /// </remarks>
    void Log();
}
