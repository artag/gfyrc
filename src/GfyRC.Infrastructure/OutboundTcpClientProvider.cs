using System.Net.Sockets;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Infrastructure;

/// <summary>
/// Outbound TCP client <see cref="IOutboundTcpClient"/> provider.
/// </summary>
public class OutboundTcpClientProvider : IOutboundTcpClientProvider
{
#pragma warning disable CA2000 // Dispose objects before losing scope

    /// <inheritdoc/>
    public IOutboundTcpClient Get() =>
        new OutboundTcpClient(new TcpClient());

#pragma warning restore CA2000 // Dispose objects before losing scope
}
