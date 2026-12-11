// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class NewArrayExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewArrayExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, NewArrayExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteInt32((int)value.NewArrayType);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.Expressions);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref NewArrayExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        NewArrayType arrayType = default;
        TypeInfo? type = null;
        List<Expression>? exprs = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: arrayType = (NewArrayType)buffer.ReadInt32(); break;
                case 1: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 2: exprs = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new NewArrayExpression { NewArrayType = arrayType, Type = type!, Expressions = exprs! };
    }
}
