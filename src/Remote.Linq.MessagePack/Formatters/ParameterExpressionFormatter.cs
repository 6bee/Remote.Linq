// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class ParameterExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
        => _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ParameterExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteString(value.ParameterName);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.ParameterType);
        buffer.WriteInt32(value.InstanceId);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ParameterExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        string? name = null;
        TypeInfo? paramType = null;
        int id = 0;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: name = buffer.ReadString(); break;
                case 1: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref paramType); break;
                case 2: id = buffer.ReadInt32(); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ParameterExpression { ParameterName = name, ParameterType = paramType!, InstanceId = id };
    }
}
