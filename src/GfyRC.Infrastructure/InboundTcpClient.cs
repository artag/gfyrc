using System.Net.Sockets;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Infrastructure;

/// <summary>
/// Inbound TCP client.
/// </summary>
/// <param name="client">
/// TCP services as a higher level of abstraction for sockets classes.
/// </param>
public class InboundTcpClient(
    TcpClient client)
    : IInboundTcpClient
{
    /// <inheritdoc />
    public Stream GetStream() =>
        client.GetStream();

    /// <inheritdoc />
    public void Dispose() =>
        client?.Dispose();
}
