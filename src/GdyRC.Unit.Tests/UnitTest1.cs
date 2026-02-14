using FluentAssertions;
using System;
using System.IO;

namespace GdyRC.Unit.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        var data = File.ReadAllBytes(@"d:\Git\NoDPI\src\1770922787444232100_in.bin");
        var exp = File.ReadAllBytes(@"d:\Git\NoDPI\src\1770922787444232100_out.bin");

        var offsets = new Queue<int>();
        offsets.Enqueue(598);
        offsets.Enqueue(580);
        offsets.Enqueue(551);
        offsets.Enqueue(16);
        offsets.Enqueue(12);
        offsets.Enqueue(58);
        offsets.Enqueue(6);
        offsets.Enqueue(5);
        offsets.Enqueue(4);
        offsets.Enqueue(1);
        offsets.Enqueue(1);
        var act = Change(data, offsets);

        //var e = new byte[]{ 1, 2, 3 };
        //var a = new byte[]{ 1, 2, 3 };

        act.Should().BeEquivalentTo(exp);
    }

    private byte[] Change(byte[] data, Queue<int> offsets)
    {
        var random = new Random();
        using var ms = new MemoryStream();

        // 1. Обработка части до нулевого байта (SNI/Host часть)
        int hostEnd = Array.IndexOf(data, (byte)0x00);
        int currentOffset = 0;

        if (hostEnd != -1)
        {
            int segmentLen = hostEnd + 1;
            WriteTlsPart(ms, data.AsSpan(0, segmentLen));
            currentOffset = segmentLen;
        }

        // 2. Фрагментация оставшейся части случайными кусками
        while (currentOffset < data.Length)
        {
            int remaining = data.Length - currentOffset;
            // Случайный размер чанка от 1 до остатка
            //int chunkLen = random.Next(1, remaining + 1);
            var chunkLen = offsets.Dequeue();

            WriteTlsPart(ms, data.AsSpan(currentOffset, chunkLen));
            currentOffset += chunkLen;
        }

        // 3. Отправка склеенного пакета одним махом
        byte[] combined = ms.ToArray();
        return combined;
    }

    // Вспомогательный метод для записи чанка в поток с TLS заголовком
    static void WriteTlsPart(MemoryStream ms, ReadOnlySpan<byte> payload)
    {
        // Заголовок: 16 (Handshake), 03 04 (Version)
        ms.Write(new byte[] { 0x16, 0x03, 0x04 }, 0, 3);

        // Длина чанка (2 байта, Big Endian)
        var len = (ushort)payload.Length;
        ms.WriteByte((byte)(len >> 8));
        ms.WriteByte((byte)(len & 0xFF));

        // Сами данные
        ms.Write(payload);
    }
}
