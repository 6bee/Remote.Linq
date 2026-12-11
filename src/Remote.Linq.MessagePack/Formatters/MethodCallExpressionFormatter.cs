// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class MethodCallExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodCallExpression?>
{
    private const int FieldCount = 3;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodInfo?> _methodFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _methodFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, MethodCallExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Instance);
        _methodFormatter.Serialize(ref buffer, ref state, value.Method);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.Arguments);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref MethodCallExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? instance = null;
        MethodInfo? method = null;
        List<Expression>? args = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref instance); break;
                case 1: _methodFormatter.Deserialize(ref buffer, ref state, ref method); break;
                case 2: args = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new MethodCallExpression { Instance = instance, Method = method!, Arguments = args };
    }
}
