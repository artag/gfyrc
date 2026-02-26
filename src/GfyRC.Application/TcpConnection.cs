using System.Buffers;
using System.Net.Sockets;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Application;

/// <summary>
/// TCP connection.
/// </summary>
/// <param name="settings">Settings.</param>
/// <param name="inboundClientProvider">Inbound TCP client provider.</param>
/// <param name="outboundClientProvider">Outbound TCP client provider.</param>
/// <param name="http">HTTP connection.</param>
/// <param name="https">HTTPS connection.</param>
public class TcpConnection(
    Settings settings,
    IInboundTcpClientProvider inboundClientProvider,
    IOutboundTcpClientProvider outboundClientProvider,
    IHttpConnection http,
    IHttpsConnection https)
    : ITcpConnection
{
    private readonly int _bufferSize = settings.Proxy.BufferSizeBytes;

    /// <inheritdoc />
    public async Task Handle(Socket socket, CancellationToken ct)
    {
        using var inboundClient = inboundClientProvider.Get(socket);
        await using var inboundStream = inboundClient.GetStream();

        var buffer = ArrayPool<byte>.Shared.Rent(_bufferSize);

        try
        {
            await HandleInternal(inboundStream, buffer, ct);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private async Task HandleInternal(
        Stream inboundStream,
        byte[] buffer,
        CancellationToken ct)
    {
        var bytesRead = await inboundStream.ReadAsync(buffer, ct);
        if (bytesRead < 1)
        {
            return;
        }

        var headerData = TcpClientHeaderData.Extract(buffer, bytesRead);
        if (!headerData.HasValue)
        {
            return;
        }

        var host = headerData.Value.TargetHost;
        var port = headerData.Value.TargetPort;

        using var outboundClient = outboundClientProvider.Get();
        await outboundClient.Connect(host, port, ct);
        await using var outboundStream = outboundClient.GetStream();

        if (headerData.Value.Method is "CONNECT")
        {
            await https.Handle(inboundStream, outboundStream, ct);
        }
        else
        {
            await http.Handle(buffer, bytesRead, outboundStream, ct);
        }

        var inToOut = inboundStream.CopyToAsync(outboundStream, ct);
        var outToIn = outboundStream.CopyToAsync(inboundStream, ct);
        await Task.WhenAny(inToOut, outToIn);
    }
}
