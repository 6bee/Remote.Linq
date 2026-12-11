// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_conditional_expression_async
{
    [Fact]
    public async Task Should_preserve_test_and_both_branches()
    {
        var value = new RemoteLinq.ConditionalExpression
        {
            Test = new RemoteLinq.BinaryExpression
            {
                BinaryOperator = RemoteLinq.BinaryOperator.GreaterThan,
                LeftOperand = Payloads.Constant(1),
                RightOperand = Payloads.Constant(0),
            },
            IfTrue = Payloads.Constant("positive"),
            IfFalse = Payloads.Constant("non-positive"),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Test.ShouldBeOfType<RemoteLinq.BinaryExpression>();
        ((RemoteLinq.BinaryExpression)result.Test).BinaryOperator.ShouldBe(RemoteLinq.BinaryOperator.GreaterThan);
        ((RemoteLinq.ConstantExpression)result.IfTrue).Value.ShouldBe("positive");
        ((RemoteLinq.ConstantExpression)result.IfFalse).Value.ShouldBe("non-positive");
    }

    [Fact]
    public async Task Should_preserve_nested_conditionals()
    {
        var inner = new RemoteLinq.ConditionalExpression
        {
            Test = Payloads.Constant(true),
            IfTrue = Payloads.Constant(1),
            IfFalse = Payloads.Constant(2),
        };
        var value = new RemoteLinq.ConditionalExpression
        {
            Test = Payloads.Constant(false),
            IfTrue = inner,
            IfFalse = Payloads.Constant(3),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.IfTrue.ShouldBeOfType<RemoteLinq.ConditionalExpression>();
        ((RemoteLinq.ConditionalExpression)result.IfTrue).IfTrue.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        ((RemoteLinq.ConstantExpression)result.IfFalse).Value.ShouldBe(3);
    }
}
