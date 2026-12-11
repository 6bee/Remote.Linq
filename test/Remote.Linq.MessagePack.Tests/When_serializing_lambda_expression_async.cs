// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_lambda_expression_async
{
    [Fact]
    public async Task Should_preserve_expression_parameters_and_type()
    {
        var value = new RemoteLinq.LambdaExpression
        {
            Expression = new RemoteLinq.MemberExpression
            {
                Expression = Payloads.Parameter(typeof(int), "x"),
                Member = Payloads.Property("Length", typeof(int), typeof(string)),
            },
            Parameters = [Payloads.Parameter(typeof(int), "x"), Payloads.Parameter(typeof(string), "y")],
            Type = Payloads.TypeInfoOf(typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeOfType<RemoteLinq.MemberExpression>();
        result.Parameters.Count.ShouldBe(2);
        result.Parameters[0].ParameterName.ShouldBe("x");
        result.Parameters[1].ParameterName.ShouldBe("y");
        result.Type.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_null_parameters_and_type()
    {
        var value = new RemoteLinq.LambdaExpression
        {
            Expression = Payloads.Constant(1),
            Parameters = null,
            Type = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        result.Parameters.ShouldBeNull();
        result.Type.ShouldBeNull();
    }
}
