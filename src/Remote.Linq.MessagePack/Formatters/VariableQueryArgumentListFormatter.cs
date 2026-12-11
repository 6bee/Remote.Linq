// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.DynamicQuery;

public sealed partial class VariableQueryArgumentListFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, VariableQueryArgumentList?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, object?> _objectFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
        _objectFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, object?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, VariableQueryArgumentList? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.ElementType);
        if (value.Values is null)
        {
            buffer.WriteNil();
        }
        else
        {
            buffer.WriteArrayHeader(value.Values.Count);
            foreach (var item in value.Values)
            {
                _objectFormatter.Serialize(ref buffer, ref state, item);
            }
        }

        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref VariableQueryArgumentList? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        TypeInfo? elementType = null;
        List<object?>? values = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref elementType); break;
                case 1:
                    if (!buffer.TryReadNil())
                    {
                        var valuesCount = buffer.ReadArrayHeader(ref state);
                        values = [with(valuesCount)];
                        for (var j = 0; j < valuesCount; j++)
                        {
                            object? item = null;
                            _objectFormatter.Deserialize(ref buffer, ref state, ref item);
                            values.Add(item);
                        }
                    }

                    break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new VariableQueryArgumentList { ElementType = elementType!, Values = values! };
    }
}
