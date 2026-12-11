// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class LambdaExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, LambdaExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> _parameterExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _parameterExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, LambdaExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Expression);
        FormatterHelpers.WriteParameterList(ref buffer, ref state, _parameterExpressionFormatter, value.Parameters);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref LambdaExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? expr = null;
        List<ParameterExpression>? parameters = null;
        TypeInfo? type = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref expr); break;
                case 1: parameters = FormatterHelpers.ReadParameterList(ref buffer, ref state, _parameterExpressionFormatter); break;
                case 2: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new LambdaExpression { Expression = expr!, Parameters = parameters, Type = type };
    }
}
