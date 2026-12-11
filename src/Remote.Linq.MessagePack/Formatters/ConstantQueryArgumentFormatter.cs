// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.Dynamic;
using Remote.Linq.DynamicQuery;

public sealed partial class ConstantQueryArgumentFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConstantQueryArgument?>
{
    private const int FieldCount = 1;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, DynamicObject?> _dynamicObjectFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _dynamicObjectFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, DynamicObject?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ConstantQueryArgument? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _dynamicObjectFormatter.Serialize(ref buffer, ref state, value.Value);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ConstantQueryArgument? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        DynamicObject? val = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _dynamicObjectFormatter.Deserialize(ref buffer, ref state, ref val); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ConstantQueryArgument { Value = val! };
    }
}
