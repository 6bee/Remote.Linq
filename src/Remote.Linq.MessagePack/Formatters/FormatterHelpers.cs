// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;
using SerializerFoundation;

#pragma warning disable SA1001 // Commas should not be preceded by whitespace

internal static class FormatterHelpers
{
    internal static void WriteExpressionList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> formatter,
        List<Expression>? list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (list is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<Expression>? ReadExpressionList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (buffer.TryReadNil())
        {
            return null;
        }

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<Expression>(count);
        for (var i = 0; i < count; i++)
        {
            Expression? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteParameterList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> formatter,
        List<ParameterExpression>? list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (list is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<ParameterExpression>? ReadParameterList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (buffer.TryReadNil())
        {
            return null;
        }

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<ParameterExpression>(count);
        for (var i = 0; i < count; i++)
        {
            ParameterExpression? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteMemberInfoList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, Aqua.TypeSystem.MemberInfo?> formatter,
        List<Aqua.TypeSystem.MemberInfo>? list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (list is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<Aqua.TypeSystem.MemberInfo>? ReadMemberInfoList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, Aqua.TypeSystem.MemberInfo?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (buffer.TryReadNil())
        {
            return null;
        }

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<Aqua.TypeSystem.MemberInfo>(count);
        for (var i = 0; i < count; i++)
        {
            Aqua.TypeSystem.MemberInfo? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteElementInitList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, ElementInit?> formatter,
        List<ElementInit> list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<ElementInit> ReadElementInitList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, ElementInit?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<ElementInit>(count);
        for (var i = 0; i < count; i++)
        {
            ElementInit? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteMemberBindingList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberBinding?> formatter,
        List<MemberBinding> list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<MemberBinding> ReadMemberBindingList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberBinding?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<MemberBinding>(count);
        for (var i = 0; i < count; i++)
        {
            MemberBinding? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteSwitchCaseList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchCase?> formatter,
        List<SwitchCase>? list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (list is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<SwitchCase>? ReadSwitchCaseList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchCase?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (buffer.TryReadNil())
        {
            return null;
        }

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<SwitchCase>(count);
        for (var i = 0; i < count; i++)
        {
            SwitchCase? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }

    internal static void WriteCatchBlockList<TWriteBuffer, TReadBuffer>(
        ref TWriteBuffer buffer,
        ref SerializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, CatchBlock?> formatter,
        List<CatchBlock>? list)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (list is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(list.Count);
        foreach (var item in list)
        {
            formatter.Serialize(ref buffer, ref state, item);
        }

        state.Exit();
    }

    internal static List<CatchBlock>? ReadCatchBlockList<TWriteBuffer, TReadBuffer>(
        ref TReadBuffer buffer,
        ref DeserializeState state,
        IMessagePackFormatter<TWriteBuffer, TReadBuffer, CatchBlock?> formatter)
        where TWriteBuffer : struct, IWriteBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        where TReadBuffer : struct, IReadBuffer
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
    {
        if (buffer.TryReadNil())
        {
            return null;
        }

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        var list = new List<CatchBlock>(count);
        for (var i = 0; i < count; i++)
        {
            CatchBlock? item = null;
            formatter.Deserialize(ref buffer, ref state, ref item);
            list.Add(item!);
        }

        state.Exit();

        return list;
    }
}

#pragma warning restore SA1001
