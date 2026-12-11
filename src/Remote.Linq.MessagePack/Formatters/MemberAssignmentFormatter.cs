// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class MemberAssignmentFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberAssignment?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInfo?> _memberInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _memberInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberInfo?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MemberAssignment? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _memberInfoFormatter.Serialize(ref buffer, ref state, value.Member);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Expression);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MemberAssignment? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        MemberInfo? member = null;
        Expression? expr = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _memberInfoFormatter.Deserialize(ref buffer, ref state, ref member); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref expr); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new MemberAssignment { Member = member!, Expression = expr! };
    }
}
