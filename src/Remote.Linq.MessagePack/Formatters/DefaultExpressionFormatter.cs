// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class DefaultExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, DefaultExpression?>
{
    private const int FieldCount = 1;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
        => _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, DefaultExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref DefaultExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        TypeInfo? type = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new DefaultExpression { Type = type! };
    }
}
