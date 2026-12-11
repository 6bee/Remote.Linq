// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using global::MessagePack;
using System.IO.Pipelines;

/// <summary>
/// Round-trips values through the MessagePack v4 async serializer, exercising the two-pass
/// boundary-scanner deserialization path.
/// </summary>
internal static class AsyncRoundtrip
{
    private static readonly MessagePackSerializerOptions Options =
        MessagePackSerializerOptions.Default.ConfigureRemoteLinq();

    /// <summary>
    /// Serializes the value to a <see cref="Pipe"/> and deserializes it back.
    /// </summary>
    /// <remarks>
    /// The writer is deliberately left open when deserialization runs. The fast path inside
    /// <c>MessagePackSerializer.DeserializeAsync</c> only executes once the writer has completed, so an
    /// open writer forces the two-pass approach: the first pass walks every value header in the byte
    /// stream to measure the message size, which only terminates correctly when every multi-value
    /// structure is preceded by an array/map size header.
    /// </remarks>
    public static async Task<T> Roundtrip<T>(T value)
    {
        var pipe = new Pipe();
        await MessagePackSerializer.SerializeAsync(pipe.Writer, value, Options);

        T result = await MessagePackSerializer.DeserializeAsync<T>(pipe.Reader, Options);

        await pipe.Writer.CompleteAsync();
        await pipe.Reader.CompleteAsync();
        return result;
    }
}
