// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class MemberMemberBindingFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberMemberBinding?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInfo?> _memberInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberBinding?> _memberBindingFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _memberInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberInfo?>();
        _memberBindingFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberBinding?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MemberMemberBinding? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _memberInfoFormatter.Serialize(ref buffer, ref state, value.Member);
        FormatterHelpers.WriteMemberBindingList(ref buffer, ref state, _memberBindingFormatter, value.Bindings);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MemberMemberBinding? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        MemberInfo? member = null;
        List<MemberBinding> bindings = [];

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _memberInfoFormatter.Deserialize(ref buffer, ref state, ref member); break;
                case 1: bindings = FormatterHelpers.ReadMemberBindingList(ref buffer, ref state, _memberBindingFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new MemberMemberBinding { Member = member!, Bindings = bindings };
    }
}
