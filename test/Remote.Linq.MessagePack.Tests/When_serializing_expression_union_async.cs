// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_expression_union_async
{
    [Fact]
    public async Task Should_preserve_binary_expression_through_union()
    {
        var value = new RemoteLinq.BinaryExpression
        {
            BinaryOperator = RemoteLinq.BinaryOperator.Add,
            LeftOperand = Payloads.Constant(1),
            RightOperand = Payloads.Constant(2),
        };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.Expression>(value);

        result.ShouldBeOfType<RemoteLinq.BinaryExpression>();
        ((RemoteLinq.BinaryExpression)result).BinaryOperator.ShouldBe(RemoteLinq.BinaryOperator.Add);
        ((RemoteLinq.BinaryExpression)result).LeftOperand.ShouldBeOfType<RemoteLinq.ConstantExpression>();
    }

    [Fact]
    public async Task Should_preserve_constant_expression_through_union()
    {
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(int)), Value = 7 };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.Expression>(value);

        result.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        ((RemoteLinq.ConstantExpression)result).Value.ShouldBe(7);
    }

    [Fact]
    public async Task Should_preserve_try_expression_through_union()
    {
        var value = new RemoteLinq.TryExpression
        {
            Body = Payloads.Constant(0),
            Type = Payloads.TypeInfoOf(typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.Expression>(value);

        result.ShouldBeOfType<RemoteLinq.TryExpression>();
        ((RemoteLinq.TryExpression)result).Type.ToType().ShouldBe(typeof(int));
    }
}
