// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

/// <summary>Union formatter for <see cref="MemberBinding"/> — writes <c>[BindingType_tag, concrete_array]</c>.</summary>
/// <typeparam name="TWriteBuffer">The write buffer type.</typeparam>
/// <typeparam name="TReadBuffer">The read buffer type.</typeparam>
public sealed partial class MemberBindingFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberBinding?>
{
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberAssignment?> _memberAssignmentFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberMemberBinding?> _memberMemberBindingFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberListBinding?> _memberListBindingFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _memberAssignmentFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberAssignment?>();
        _memberMemberBindingFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberMemberBinding?>();
        _memberListBindingFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberListBinding?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MemberBinding? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(2);
        buffer.WriteInt32((int)value.BindingType);
        switch (value.BindingType)
        {
            case MemberBindingType.Assignment:
                _memberAssignmentFormatter.Serialize(ref buffer, ref state, (MemberAssignment)value);
                break;
            case MemberBindingType.MemberBinding:
                _memberMemberBindingFormatter.Serialize(ref buffer, ref state, (MemberMemberBinding)value);
                break;
            case MemberBindingType.ListBinding:
                _memberListBindingFormatter.Serialize(ref buffer, ref state, (MemberListBinding)value);
                break;
            default:
                throw new MessagePackSerializationException($"Unsupported MemberBindingType: {value.BindingType}");
        }

        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MemberBinding? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        state.Enter();
        var len = buffer.ReadArrayHeader(ref state);
        if (len < 1)
        {
            throw new MessagePackSerializationException("Empty member binding array.");
        }

        var tag = (MemberBindingType)buffer.ReadInt32();
        switch (tag)
        {
            case MemberBindingType.Assignment:
                {
                    MemberAssignment? x = null;
                    _memberAssignmentFormatter.Deserialize(ref buffer, ref state, ref x);
                    value = x;
                    break;
                }

            case MemberBindingType.MemberBinding:
                {
                    MemberMemberBinding? x = null;
                    _memberMemberBindingFormatter.Deserialize(ref buffer, ref state, ref x);
                    value = x;
                    break;
                }

            case MemberBindingType.ListBinding:
                {
                    MemberListBinding? x = null;
                    _memberListBindingFormatter.Deserialize(ref buffer, ref state, ref x);
                    value = x;
                    break;
                }

            default:
                throw new MessagePackSerializationException($"Unknown MemberBindingType tag: {(int)tag}");
        }

        for (var i = 2; i < len; i++)
        {
            buffer.Skip();
        }

        state.Exit();
    }
}
