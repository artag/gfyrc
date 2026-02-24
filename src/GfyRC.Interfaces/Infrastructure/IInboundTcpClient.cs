namespace GfyRC.Interfaces.Infrastructure;

/// <summary>
/// Inbound TCP client.
/// </summary>
public interface IInboundTcpClient : IDIMarker, IDisposable
{
    /// <summary>
    /// Returns the stream used to read and write data to the listener.
    /// </summary>
    /// <returns>The stream used to read and write data.</returns>
    Stream GetStream();
}
