using System.Buffers.Binary;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Application;

/// <summary>
/// Command. Fragment input data to random chunks.
/// </summary>
/// <param name="generator">Random generator.</param>
public class HttpsHandshake(
    IRandomGenerator generator)
    : IHttpsHandshake
{
    /// <inheritdoc/>
#pragma warning disable SP2101 // Method is too long
    public byte[] FragmentData(byte[] data)
#pragma warning restore SP2101 // Method is too long
    {
        ArgumentNullException.ThrowIfNull(data);
        using var ms = new MemoryStream();

        // Processing the part before the null byte (SNI/Host part)
        var hostEnd = Array.IndexOf(data, (byte)0x00);
        var currentOffset = 0;

        if (hostEnd is not -1)
        {
            var segmentLen = hostEnd + 1;
            WriteTlsPart(ms, data.AsSpan(0, segmentLen));
            currentOffset = segmentLen;
        }

        // Splitting the remainder part into random fragments
        while (currentOffset < data.Length)
        {
            var remaining = data.Length - currentOffset;

            // Random chunk size between 1 and the remaining length
            var chunkLen = generator.GetRandomInt(1, remaining + 1);
            WriteTlsPart(ms, data.AsSpan(currentOffset, chunkLen));
            currentOffset += chunkLen;
        }

        return ms.ToArray();
    }

    /// <summary>
    /// Writes a data chunk to the stream, prepending a TLS header.
    /// </summary>
    /// <param name="stream">Stream.</param>
    /// <param name="payload">Payload.</param>
    private static void WriteTlsPart(Stream stream, ReadOnlySpan<byte> payload)
    {
        Span<byte> header = stackalloc byte[5];

        header[0] = 0x16; // Handshake
        header[1] = 0x03; // Version Major
        header[2] = 0x04; // Version Minor (TLS 1.3)

        var destination = header.Slice(start: 3);
        var payloadLength = (ushort)payload.Length;
        BinaryPrimitives.WriteUInt16BigEndian(destination, payloadLength);

        stream.Write(header);
        stream.Write(payload);
    }
}
