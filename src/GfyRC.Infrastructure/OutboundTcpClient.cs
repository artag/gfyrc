using System.Net.Sockets;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Infrastructure;

/// <summary>
/// Outbound TCP client.
/// </summary>
/// <param name="client">
/// TCP services as a higher level of abstraction for sockets classes.
/// </param>
public class OutboundTcpClient(
    TcpClient client)
    : IOutboundTcpClient
{
    /// <inheritdoc />
    public ValueTask Connect(
        string targetHost, int targetPort, CancellationToken ct) =>
        client.ConnectAsync(targetHost, targetPort, ct);

    /// <inheritdoc />
    public Stream GetStream() =>
        client.GetStream();

    /// <inheritdoc />
    public void Dispose() =>
        client?.Dispose();
}
