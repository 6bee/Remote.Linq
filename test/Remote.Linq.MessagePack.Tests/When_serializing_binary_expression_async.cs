// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_binary_expression_async
{
    [Theory]
    [InlineData(RemoteLinq.BinaryOperator.Add)]
    [InlineData(RemoteLinq.BinaryOperator.Subtract)]
    [InlineData(RemoteLinq.BinaryOperator.GreaterThan)]
    [InlineData(RemoteLinq.BinaryOperator.AndAlso)]
    public async Task Should_preserve_operator_and_operands(RemoteLinq.BinaryOperator op)
    {
        var value = new RemoteLinq.BinaryExpression
        {
            BinaryOperator = op,
            LeftOperand = Payloads.Constant(1),
            RightOperand = Payloads.Constant(2),
            IsLiftedToNull = false,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.BinaryOperator.ShouldBe(op);
        result.LeftOperand.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        ((RemoteLinq.ConstantExpression)result.LeftOperand).Value.ShouldBe(1);
        result.RightOperand.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        ((RemoteLinq.ConstantExpression)result.RightOperand).Value.ShouldBe(2);
        result.IsLiftedToNull.ShouldBeFalse();
        result.Method.ShouldBeNull();
        result.Conversion.ShouldBeNull();
    }

    [Fact]
    public async Task Should_preserve_lifted_to_null_and_method()
    {
        var value = new RemoteLinq.BinaryExpression
        {
            BinaryOperator = RemoteLinq.BinaryOperator.Subtract,
            LeftOperand = Payloads.Constant(10),
            RightOperand = Payloads.Constant(3),
            IsLiftedToNull = true,
            Method = Payloads.Method("op_Subtraction", typeof(int), typeof(int), typeof(int), typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.IsLiftedToNull.ShouldBeTrue();
        result.Method.ShouldNotBeNull();
        result.Method!.Name.ShouldBe("op_Subtraction");
        result.Method!.DeclaringType!.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_conversion()
    {
        var value = new RemoteLinq.BinaryExpression
        {
            BinaryOperator = RemoteLinq.BinaryOperator.Coalesce,
            LeftOperand = Payloads.Constant(1),
            RightOperand = Payloads.Constant(2),
            Conversion = new RemoteLinq.LambdaExpression
            {
                Expression = Payloads.Constant(1),
                Parameters = [Payloads.Parameter(typeof(int), "x")],
                Type = Payloads.TypeInfoOf(typeof(int)),
            },
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Conversion.ShouldNotBeNull();
        result.Conversion!.Parameters!.Count.ShouldBe(1);
        result.Conversion.Parameters![0].ParameterName.ShouldBe("x");
    }
}
