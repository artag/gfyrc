using System.Net.Sockets;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Infrastructure;

/// <summary>
/// Inbound TCP client <see cref="IInboundTcpClient"/> provider.
/// </summary>
public class InboundTcpClientProvider : IInboundTcpClientProvider
{
#pragma warning disable CA2000 // Dispose objects before losing scope

    /// <inheritdoc />
    public IInboundTcpClient Get(Socket socket) =>
        new InboundTcpClient(new TcpClient { Client = socket });

#pragma warning restore CA2000 // Dispose objects before losing scope
}
