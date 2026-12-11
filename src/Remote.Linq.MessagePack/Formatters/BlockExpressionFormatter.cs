// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class BlockExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, BlockExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> _parameterExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
        _parameterExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, BlockExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        buffer.WriteArrayHeader(FieldCount);
        state.Enter();
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        FormatterHelpers.WriteParameterList(ref buffer, ref state, _parameterExpressionFormatter, value.Variables);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.Expressions);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref BlockExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        TypeInfo? type = null;
        List<ParameterExpression>? vars = null;
        List<Expression>? exprs = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                case 1: vars = FormatterHelpers.ReadParameterList(ref buffer, ref state, _parameterExpressionFormatter); break;
                case 2: exprs = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new BlockExpression { Type = type, Variables = vars, Expressions = exprs };
    }
}
