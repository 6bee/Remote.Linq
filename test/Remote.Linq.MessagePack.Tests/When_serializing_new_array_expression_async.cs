// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_new_array_expression_async
{
    [Theory]
    [InlineData(RemoteLinq.NewArrayType.NewArrayBounds)]
    [InlineData(RemoteLinq.NewArrayType.NewArrayInit)]
    public async Task Should_preserve_array_type_and_expressions(RemoteLinq.NewArrayType newArrayType)
    {
        var value = new RemoteLinq.NewArrayExpression
        {
            NewArrayType = newArrayType,
            Type = Payloads.TypeInfoOf(typeof(int[])),
            Expressions = [Payloads.Constant(1), Payloads.Constant(2)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.NewArrayType.ShouldBe(newArrayType);
        result.Type.ToType().ShouldBe(typeof(int[]));
        result.Expressions.Count.ShouldBe(2);
        ((RemoteLinq.ConstantExpression)result.Expressions[0]).Value.ShouldBe(1);
    }

    [Fact]
    public async Task Should_preserve_empty_expressions()
    {
        var value = new RemoteLinq.NewArrayExpression
        {
            NewArrayType = RemoteLinq.NewArrayType.NewArrayBounds,
            Type = Payloads.TypeInfoOf(typeof(string[])),
            Expressions = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(string[]));
        result.Expressions.Count.ShouldBe(0);
    }
}
