// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class ConstantExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConstantExpression?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, object?> _objectFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();

        // ConstantValueFormatter is a private tagged-union helper, not served by the factory.
        _objectFormatter = new ConstantValueFormatter<TWriteBuffer, TReadBuffer>();
        _objectFormatter.Initialize(resolver);
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ConstantExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        _objectFormatter.Serialize(ref buffer, ref state, value.Value);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ConstantExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        TypeInfo? type = null;
        object? val = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 1: _objectFormatter.Deserialize(ref buffer, ref state, ref val); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ConstantExpression { Type = type!, Value = val };
    }
}
