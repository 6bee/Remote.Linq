// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class ConditionalExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConditionalExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
        => _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ConditionalExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Test);
        _expressionFormatter.Serialize(ref buffer, ref state, value.IfTrue);
        _expressionFormatter.Serialize(ref buffer, ref state, value.IfFalse);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ConditionalExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? test = null;
        Expression? ifTrue = null;
        Expression? ifFalse = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref test); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref ifTrue); break;
                case 2: _expressionFormatter.Deserialize(ref buffer, ref state, ref ifFalse); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ConditionalExpression { Test = test!, IfTrue = ifTrue!, IfFalse = ifFalse! };
    }
}
