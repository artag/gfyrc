using System.Net.Sockets;

namespace GfyRC.Interfaces.Infrastructure;

/// <summary>
/// Inbound TCP client <see cref="IInboundTcpClient"/> provider.
/// </summary>
public interface IInboundTcpClientProvider : IDIMarker
{
#pragma warning disable CA1716 // Identifiers should not match keywords

    /// <summary>
    /// Create inbound TCP client <see cref="IInboundTcpClient"/>.
    /// </summary>
    /// <param name="socket">The Berkeley sockets interface.</param>
    /// <returns>Inbound TCP client.</returns>
    IInboundTcpClient Get(Socket socket);

#pragma warning restore CA1716 // Identifiers should not match keywords
}
