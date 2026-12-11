// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class GotoExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, GotoExpression?>
{
    private const int FieldCount = 4;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelTarget?> _labelTargetFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _labelTargetFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LabelTarget?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, GotoExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteInt32((int)value.Kind);
        _labelTargetFormatter.Serialize(ref buffer, ref state, value.Target);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Value);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref GotoExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        GotoExpressionKind kind = default;
        LabelTarget? target = null;
        TypeInfo? type = null;
        Expression? val = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: kind = (GotoExpressionKind)buffer.ReadInt32(); break;
                case 1: _labelTargetFormatter.Deserialize(ref buffer, ref state, ref target); break;
                case 2: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 3: _expressionFormatter.Deserialize(ref buffer, ref state, ref val); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new GotoExpression { Kind = kind, Target = target!, Type = type, Value = val };
    }
}
