using System.Buffers;

namespace GfyRC.Application;

/// <summary>
/// HTTPS connection.
/// </summary>
/// <param name="handshake">Handshake on HTTPS connection.</param>
public class HttpsConnection(
    IHttpsHandshake handshake)
    : IHttpsConnection
{
    private readonly byte[] _okResponse =
        "HTTP/1.1 200 Connection Established\r\n\r\n"u8.ToArray();

    /// <inheritdoc/>
    public async Task Handle(Stream downStream, Stream upStream, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(downStream);
        ArgumentNullException.ThrowIfNull(upStream);
        await downStream.WriteAsync(_okResponse, ct).ConfigureAwait(false);
        await downStream.FlushAsync(ct).ConfigureAwait(false);
        await HandleInitialTlsData(downStream, upStream, ct);
    }

    private async Task HandleInitialTlsData(
        Stream downStream, Stream upStream, CancellationToken ct)
    {
        var headBuf = ArrayPool<byte>.Shared.Rent(5);
        var dataBuf = ArrayPool<byte>.Shared.Rent(2048);
        try
        {
            await downStream.ReadExactlyAsync(headBuf.AsMemory(0, 5), ct);
            var dataRead = await downStream.ReadAsync(dataBuf.AsMemory(0, 2048), ct);
            var processed = handshake.FragmentData(dataBuf.AsSpan(0, dataRead).ToArray());
            await upStream.WriteAsync(processed, ct).ConfigureAwait(false);
            await upStream.FlushAsync(ct).ConfigureAwait(false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(headBuf);
            ArrayPool<byte>.Shared.Return(dataBuf);
        }
    }
}
