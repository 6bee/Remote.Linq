// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Common;

using MessagePack;
using System.Buffers;
using System.Buffers.Binary;
using System.IO;
using System.IO.Pipelines;

public static class MessagePackFormatter
{
    private static readonly MessagePackSerializerOptions _options = MessagePackSerializerOptions.Default.ConfigureRemoteLinq();

    /// <summary>
    /// Write serialized object to stream using MessagePack serializer.
    /// </summary>
    public static async ValueTask WriteAsync<T>(this Stream stream, T obj, CancellationToken cancellationToken = default)
    {
        var writer = new ArrayBufferWriter<byte>();

        var datatype = obj is Exception ? (byte)1 : (byte)0;

        var payload = obj is Exception exception
            ? MessagePackSerializer.Serialize(exception.Message, _options)
            : MessagePackSerializer.Serialize(obj, _options);

        var header = writer.GetSpan(6);
        header[0] = datatype;
        header[1] = 4;

        BinaryPrimitives.WriteInt32LittleEndian(header[2..], payload.Length);
        writer.Advance(6);

        writer.Write(payload);

        await stream.WriteAsync(writer.WrittenMemory, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Read and deserialze object from stream using MessagePack serializer.
    /// </summary>
    public static async ValueTask<T> ReadAsync<T>(this Stream stream, CancellationToken cancellationToken = default)
    {
        var t = stream.ReadByte();
        bool isException = t is 1;

        var c = stream.ReadByte();
        var len = new byte[c];
        if (await stream.ReadAsync(len, 0, len.Length, cancellationToken).ConfigureAwait(false) != len.Length)
        {
            throw new IOException("Failed to read data");
        }

        var messageSize = BitConverter.ToInt32(len);
        if (messageSize is 0)
        {
            throw new IOException("Unexpected empty message");
        }

        var bin = new byte[messageSize];
        var buffer = new byte[512];
        var count = 0;
        do
        {
            var length = Math.Min(buffer.Length, messageSize - count);
            var size = await stream.ReadAsync(buffer, 0, length, cancellationToken).ConfigureAwait(false);
            Array.Copy(buffer, 0, bin, count, size);
            count += size;
        }
        while (count < messageSize);

        if (isException)
        {
            var exceptionMessage = MessagePackSerializer.Deserialize<string>(bin, _options);
            throw new Exception(exceptionMessage);
        }

        var obj = MessagePackSerializer.Deserialize<T>(bin, _options);
        return obj;
    }
}
