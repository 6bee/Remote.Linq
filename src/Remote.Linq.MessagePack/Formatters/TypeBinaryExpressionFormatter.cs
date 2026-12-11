// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class TypeBinaryExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeBinaryExpression?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, TypeBinaryExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Expression);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.TypeOperand);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref TypeBinaryExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? expr = null;
        TypeInfo? typeOp = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref expr); break;
                case 1: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref typeOp); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new TypeBinaryExpression { Expression = expr!, TypeOperand = typeOp! };
    }
}
