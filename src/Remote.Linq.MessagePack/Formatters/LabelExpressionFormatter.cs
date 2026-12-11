// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class LabelExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelExpression?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelTarget?> _labelTargetFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _labelTargetFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LabelTarget?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LabelExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _labelTargetFormatter.Serialize(ref buffer, ref state, value.Target);
        _expressionFormatter.Serialize(ref buffer, ref state, value.DefaultValue);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LabelExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        LabelTarget? target = null;
        Expression? defaultVal = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _labelTargetFormatter.Deserialize(ref buffer, ref state, ref target); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref defaultVal); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new LabelExpression { Target = target!, DefaultValue = defaultVal };
    }
}
