// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class MemberInitExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInitExpression?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewExpression?> _newExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberBinding?> _memberBindingFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _newExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, NewExpression?>();
        _memberBindingFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberBinding?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MemberInitExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _newExpressionFormatter.Serialize(ref buffer, ref state, value.NewExpression);
        FormatterHelpers.WriteMemberBindingList(ref buffer, ref state, _memberBindingFormatter, value.Bindings);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MemberInitExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        NewExpression? newExpr = null;
        List<MemberBinding> bindings = [];

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _newExpressionFormatter.Deserialize(ref buffer, ref state, ref newExpr); break;
                case 1: bindings = FormatterHelpers.ReadMemberBindingList(ref buffer, ref state, _memberBindingFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new MemberInitExpression { NewExpression = newExpr!, Bindings = bindings };
    }
}
