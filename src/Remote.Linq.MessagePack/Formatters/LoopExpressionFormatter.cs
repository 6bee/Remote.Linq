// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class LoopExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LoopExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelTarget?> _labelTargetFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _labelTargetFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LabelTarget?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LoopExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Body);
        _labelTargetFormatter.Serialize(ref buffer, ref state, value.BreakLabel);
        _labelTargetFormatter.Serialize(ref buffer, ref state, value.ContinueLabel);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LoopExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? body = null;
        LabelTarget? breakLabel = null;
        LabelTarget? continueLabel = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref body); break;
                case 1: _labelTargetFormatter.Deserialize(ref buffer, ref state, ref breakLabel); break;
                case 2: _labelTargetFormatter.Deserialize(ref buffer, ref state, ref continueLabel); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new LoopExpression { Body = body!, BreakLabel = breakLabel, ContinueLabel = continueLabel };
    }
}
