namespace GfyRC.Interfaces.Infrastructure;

/// <summary>
/// Outbound TCP client.
/// </summary>
public interface IOutboundTcpClient : IDIMarker, IDisposable
{
    /// <summary>
    /// Connects the client to a remote TCP host using the specified endpoint
    /// as an asynchronous operation.
    /// </summary>
    /// <param name="targetHost">The host to connect.</param>
    /// <param name="targetPort">The port to connect.</param>
    /// <param name="ct">Notification that operations should be canceled.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    ValueTask Connect(string targetHost, int targetPort, CancellationToken ct);

    /// <summary>
    /// Returns the stream used to read and write data to the remote host.
    /// </summary>
    /// <returns>The stream used to read and write data.</returns>
    Stream GetStream();
}
