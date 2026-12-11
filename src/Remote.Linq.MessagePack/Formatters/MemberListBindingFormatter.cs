// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class MemberListBindingFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberListBinding?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInfo?> _memberInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ElementInit?> _elementInitFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _memberInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberInfo?>();
        _elementInitFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ElementInit?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MemberListBinding? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _memberInfoFormatter.Serialize(ref buffer, ref state, value.Member);
        FormatterHelpers.WriteElementInitList(ref buffer, ref state, _elementInitFormatter, value.Initializers);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MemberListBinding? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        MemberInfo? member = null;
        List<ElementInit> inits = [];

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _memberInfoFormatter.Deserialize(ref buffer, ref state, ref member); break;
                case 1: inits = FormatterHelpers.ReadElementInitList(ref buffer, ref state, _elementInitFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new MemberListBinding { Member = member!, Initializers = inits };
    }
}
