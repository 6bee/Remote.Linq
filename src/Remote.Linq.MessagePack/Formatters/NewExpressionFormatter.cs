// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class NewExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewExpression?>
{
    private const int FieldCount = 4;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConstructorInfo?> _constructorInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInfo?> _memberInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _constructorInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ConstructorInfo?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _memberInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberInfo?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, NewExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _constructorInfoFormatter.Serialize(ref buffer, ref state, value.Constructor);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.Arguments);
        FormatterHelpers.WriteMemberInfoList(ref buffer, ref state, _memberInfoFormatter, value.Members);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref NewExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        ConstructorInfo? ctor = null;
        List<Expression>? args = null;
        List<MemberInfo>? members = null;
        TypeInfo? type = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _constructorInfoFormatter.Deserialize(ref buffer, ref state, ref ctor); break;
                case 1: args = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                case 2: members = FormatterHelpers.ReadMemberInfoList(ref buffer, ref state, _memberInfoFormatter); break;
                case 3: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new NewExpression { Constructor = ctor, Arguments = args, Members = members, Type = type! };
    }
}
