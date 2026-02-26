using GfyRC.Interfaces.Logger;
using ZeroLog;

namespace GfyRC.Logger.ZeroLog;

/// <summary>
/// ZeroLog <see cref="LogMessage"/> adapter to <see cref="ILogMessage"/>.
/// </summary>
/// <param name="logMessage">Represents a log message being built.</param>
public record struct ZeroLogMessageAdapter(
    LogMessage logMessage)
    : ILogMessage
{
    /// <inheritdoc />
    public ILogMessage Append(string? value)
    {
        _ = logMessage.Append(value);
        return this;
    }

    /// <inheritdoc />
    public ILogMessage WithException(Exception? exception)
    {
        _ = logMessage.WithException(exception);
        return this;
    }

    /// <inheritdoc />
    public void Log()
    {
        logMessage.Log();
    }
}
