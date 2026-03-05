using GfyRC.Interfaces.Logger;
using ZeroLog;

namespace GfyRC.Logger.ZeroLog;

/// <summary>
/// ZeroLog adapter to <see cref="ILog"/>.
/// </summary>
internal sealed class ZeroLogAdapter : ILog
{
    private static readonly Log Log =
        LogManager.GetLogger<ZeroLogAdapter>();

    /// <inheritdoc />
    public ILogMessage Debug() =>
        new ZeroLogMessageAdapter(Log.Debug());

    /// <inheritdoc />
    public ILogMessage Info() =>
        new ZeroLogMessageAdapter(Log.Info());

    /// <inheritdoc />
    public ILogMessage Warn() =>
        new ZeroLogMessageAdapter(Log.Warn());

    /// <inheritdoc />
    public ILogMessage Error() =>
        new ZeroLogMessageAdapter(Log.Error());

    /// <inheritdoc />
    public void Info(string? message) =>
        Log.Info(message);
}
