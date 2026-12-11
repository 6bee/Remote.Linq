// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class UnaryExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, UnaryExpression?>
{
    private const int FieldCount = 4;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodInfo?> _methodFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
        _methodFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, UnaryExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteInt32((int)value.UnaryOperator);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Operand);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        _methodFormatter.Serialize(ref buffer, ref state, value.Method);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref UnaryExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        UnaryOperator op = default;
        Expression? operand = null;
        TypeInfo? type = null;
        MethodInfo? method = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: op = (UnaryOperator)buffer.ReadInt32(); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref operand); break;
                case 2: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 3: _methodFormatter.Deserialize(ref buffer, ref state, ref method); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new UnaryExpression { UnaryOperator = op, Operand = operand!, Type = type!, Method = method };
    }
}
