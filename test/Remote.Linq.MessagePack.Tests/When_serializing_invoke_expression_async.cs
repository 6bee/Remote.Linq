// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_invoke_expression_async
{
    [Fact]
    public async Task Should_preserve_expression_and_arguments()
    {
        var value = new RemoteLinq.InvokeExpression
        {
            Expression = new RemoteLinq.LambdaExpression
            {
                Expression = Payloads.Constant(0),
                Parameters = [Payloads.Parameter(typeof(int), "x")],
            },
            Arguments = [Payloads.Constant(5)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeOfType<RemoteLinq.LambdaExpression>();
        ((RemoteLinq.LambdaExpression)result.Expression).Parameters.Count.ShouldBe(1);
        result.Arguments.Count.ShouldBe(1);
        ((RemoteLinq.ConstantExpression)result.Arguments[0]).Value.ShouldBe(5);
    }

    [Fact]
    public async Task Should_preserve_null_arguments()
    {
        var value = new RemoteLinq.InvokeExpression
        {
            Expression = Payloads.Constant(1),
            Arguments = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        result.Arguments.ShouldBeNull();
    }
}
