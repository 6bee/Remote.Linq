// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_type_binary_expression_async
{
    [Fact]
    public async Task Should_preserve_expression_and_type_operand()
    {
        var value = new RemoteLinq.TypeBinaryExpression
        {
            Expression = Payloads.Constant("a", typeof(string)),
            TypeOperand = Payloads.TypeInfoOf(typeof(string)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Expression).Value.ShouldBe("a");
        result.TypeOperand.ToType().ShouldBe(typeof(string));
    }

    [Fact]
    public async Task Should_preserve_nested_expression_and_type_operand()
    {
        var value = new RemoteLinq.TypeBinaryExpression
        {
            Expression = Payloads.Constant(42, typeof(int)),
            TypeOperand = Payloads.TypeInfoOf(typeof(object)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Expression).Value.ShouldBe(42);
        result.TypeOperand.ToType().ShouldBe(typeof(object));
    }
}
