namespace GfyRC.Interfaces.Logger;

/// <summary>
/// Logger.
/// </summary>
public interface ILog : IDIMarker
{
    /// <summary>
    /// Returns a log message builder of debug level.
    /// </summary>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage Debug();

    /// <summary>
    /// Returns a log message builder of info level.
    /// </summary>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage Info();

    /// <summary>
    /// Returns a log message builder of warning level.
    /// </summary>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage Warn();

#pragma warning disable CA1716 // Identifiers should not match keywords

    /// <summary>
    /// Returns a log message builder of error level.
    /// </summary>
    /// <returns>Represents a log message being built.</returns>
    ILogMessage Error();

#pragma warning restore CA1716 // Identifiers should not match keywords

    /// <summary>
    /// Logs a message of info level.
    /// </summary>
    /// <param name="message">The message to log.</param>
    void Info(string? message);
}
