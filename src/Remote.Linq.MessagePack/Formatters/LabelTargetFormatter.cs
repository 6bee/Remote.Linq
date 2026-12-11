// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class LabelTargetFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelTarget?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LabelTarget? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteString(value.Name);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        buffer.WriteInt32(value.InstanceId);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LabelTarget? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        string? name = null;
        TypeInfo? type = null;
        int id = 0;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: name = buffer.ReadString(); break;
                case 1: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 2: id = buffer.ReadInt32(); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new LabelTarget { Name = name, Type = type, InstanceId = id };
    }
}
