// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_block_expression_async
{
    [Fact]
    public async Task Should_preserve_type_variables_and_expressions()
    {
        var value = new RemoteLinq.BlockExpression
        {
            Type = Payloads.TypeInfoOf(typeof(int)),
            Variables = [Payloads.Parameter(typeof(int), "a"), Payloads.Parameter(typeof(string), "b")],
            Expressions = [Payloads.Constant(1), Payloads.Constant("hello")],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(int));
        result.Variables.Count.ShouldBe(2);
        result.Variables[0].ParameterName.ShouldBe("a");
        result.Variables[1].ParameterName.ShouldBe("b");
        result.Expressions.Count.ShouldBe(2);
        ((RemoteLinq.ConstantExpression)result.Expressions[0]).Value.ShouldBe(1);
        ((RemoteLinq.ConstantExpression)result.Expressions[1]).Value.ShouldBe("hello");
    }

    [Fact]
    public async Task Should_preserve_null_variables_and_empty_expressions()
    {
        var value = new RemoteLinq.BlockExpression
        {
            Type = Payloads.TypeInfoOf(typeof(void)),
            Variables = null,
            Expressions = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(void));
        result.Variables.ShouldBeNull();
        result.Expressions.Count.ShouldBe(0);
    }
}
