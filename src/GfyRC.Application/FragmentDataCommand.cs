using System.Buffers.Binary;
using GfyRC.Interfaces;

namespace GfyRC.Application;

/// <summary>
/// Command. Fragment input data to random chunks.
/// </summary>
public class FragmentDataCommand : IFragmentDataCommand
{
    private readonly IRandomGenerator _generator;

    /// <summary>
    /// Initializes a new instance of the <see cref="FragmentDataCommand"/> class.
    /// </summary>
    /// <param name="generator">Random generator.</param>
    public FragmentDataCommand(IRandomGenerator generator)
    {
        _generator = generator;
    }

    /// <inheritdoc/>
    public byte[] Execute(byte[] data)
    {
        using var ms = new MemoryStream();

        // 1. Обработка части до нулевого байта (SNI/Host часть)
        var hostEnd = Array.IndexOf(data, (byte)0x00);
        var currentOffset = 0;

        if (hostEnd is not -1)
        {
            var segmentLen = hostEnd + 1;
            WriteTlsPart(ms, data.AsSpan(0, segmentLen));
            currentOffset = segmentLen;
        }

        // 2. Фрагментация оставшейся части случайными кусками
        while (currentOffset < data.Length)
        {
            var remaining = data.Length - currentOffset;

            // Случайный размер чанка от 1 до остатка
            var chunkLen = _generator.GetRandomInt(1, remaining + 1);

            WriteTlsPart(ms, data.AsSpan(currentOffset, chunkLen));
            currentOffset += chunkLen;
        }

        // 3. Отправка склеенного пакета одним махом
        byte[] combined = ms.ToArray();
        return combined;
    }

    /// <summary>
    /// Writes a data chunk to the stream, prepending a TLS header.
    /// </summary>
    /// <param name="ms">Memory stream.</param>
    /// <param name="payload">Payload.</param>
    private static void WriteTlsPart(
        MemoryStream ms, ReadOnlySpan<byte> payload)
    {
        Span<byte> header = stackalloc byte[5];

        header[0] = 0x16; // Handshake
        header[1] = 0x03; // Version Major
        header[2] = 0x04; // Version Minor (TLS 1.3)

        var destination = header.Slice(start: 3);
        var payloadLength = (ushort)payload.Length;
        BinaryPrimitives.WriteUInt16BigEndian(destination, payloadLength);

        ms.Write(header);
        ms.Write(payload);

        /*
        // Header: 16 (Handshake), 03 04 (Version)
        ms.Write(new byte[] { 0x16, 0x03, 0x04 }, 0, 3);

        // Chunk length (2 bytes, Big Endian)
        var len = (ushort)payload.Length;
        ms.WriteByte((byte)(len >> 8));
        ms.WriteByte((byte)(len & 0xFF));

        // Сами данные
        ms.Write(payload);
        */
    }
}
