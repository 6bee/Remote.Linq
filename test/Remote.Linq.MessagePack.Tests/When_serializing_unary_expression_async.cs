// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_unary_expression_async
{
    [Theory]
    [InlineData(RemoteLinq.UnaryOperator.Negate)]
    [InlineData(RemoteLinq.UnaryOperator.Not)]
    [InlineData(RemoteLinq.UnaryOperator.Convert)]
    public async Task Should_preserve_operator_operand_and_type(RemoteLinq.UnaryOperator op)
    {
        var value = new RemoteLinq.UnaryExpression
        {
            UnaryOperator = op,
            Operand = Payloads.Constant(42),
            Type = Payloads.TypeInfoOf(typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.UnaryOperator.ShouldBe(op);
        ((RemoteLinq.ConstantExpression)result.Operand).Value.ShouldBe(42);
        result.Type.ToType().ShouldBe(typeof(int));
        result.Method.ShouldBeNull();
    }

    [Fact]
    public async Task Should_preserve_method()
    {
        var value = new RemoteLinq.UnaryExpression
        {
            UnaryOperator = RemoteLinq.UnaryOperator.Convert,
            Operand = Payloads.Constant(42),
            Type = Payloads.TypeInfoOf(typeof(double)),
            Method = Payloads.Method("op_Explicit", typeof(int), typeof(double), typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.UnaryOperator.ShouldBe(RemoteLinq.UnaryOperator.Convert);
        result.Type.ToType().ShouldBe(typeof(double));
        result.Method.Name.ShouldBe("op_Explicit");
    }
}
