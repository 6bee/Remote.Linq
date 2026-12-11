// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class BinaryExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, BinaryExpression?>
{
    private const int FieldCount = 6;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodInfo?> _methodFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LambdaExpression?> _lambdaExpressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _methodFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodInfo?>();
        _lambdaExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LambdaExpression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, BinaryExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        buffer.WriteInt32((int)value.BinaryOperator);
        _expressionFormatter.Serialize(ref buffer, ref state, value.LeftOperand);
        _expressionFormatter.Serialize(ref buffer, ref state, value.RightOperand);
        buffer.WriteBoolean(value.IsLiftedToNull);
        _methodFormatter.Serialize(ref buffer, ref state, value.Method);
        _lambdaExpressionFormatter.Serialize(ref buffer, ref state, value.Conversion);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref BinaryExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        var op = default(BinaryOperator);
        Expression? left = null;
        Expression? right = null;
        var isLifted = false;
        MethodInfo? method = null;
        LambdaExpression? conversion = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: op = (BinaryOperator)buffer.ReadInt32(); break;
                case 1: _expressionFormatter.Deserialize(ref buffer, ref state, ref left); break;
                case 2: _expressionFormatter.Deserialize(ref buffer, ref state, ref right); break;
                case 3: isLifted = buffer.ReadBoolean(); break;
                case 4: _methodFormatter.Deserialize(ref buffer, ref state, ref method); break;
                case 5: _lambdaExpressionFormatter.Deserialize(ref buffer, ref state, ref conversion); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new BinaryExpression
        {
            BinaryOperator = op,
            LeftOperand = left!,
            RightOperand = right!,
            IsLiftedToNull = isLifted,
            Method = method,
            Conversion = conversion,
        };
    }
}
