// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class CatchBlockFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, CatchBlock?>
{
    private const int FieldCount = 4;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> _parameterExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _parameterExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, CatchBlock? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _parameterExpressionFormatter.Serialize(ref buffer, ref state, value.Variable);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Filter);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Body);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Test);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref CatchBlock? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        ParameterExpression? variable = null;
        Expression? filter = null;
        Expression? body = null;
        TypeInfo? test = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _parameterExpressionFormatter.Deserialize(ref buffer, ref state, ref variable); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref filter); break;
                case 2: _expressionFormatter.Deserialize(ref buffer, ref state, ref body); break;
                case 3: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref test); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new CatchBlock { Variable = variable, Filter = filter, Body = body!, Test = test! };
    }
}
