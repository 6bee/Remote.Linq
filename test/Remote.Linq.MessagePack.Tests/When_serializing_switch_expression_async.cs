// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_switch_expression_async
{
    [Fact]
    public async Task Should_preserve_all_fields()
    {
        var value = new RemoteLinq.SwitchExpression
        {
            SwitchValue = Payloads.Constant(1),
            Comparison = Payloads.Method("op_Equality", typeof(int), typeof(bool), typeof(int), typeof(int)),
            DefaultExpression = Payloads.Constant(-1),
            Cases =
            [
                new RemoteLinq.SwitchCase
                {
                    Body = Payloads.Constant("one"),
                    TestValues = [Payloads.Constant(1)],
                },
            ],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.SwitchValue).Value.ShouldBe(1);
        result.Comparison.Name.ShouldBe("op_Equality");
        ((RemoteLinq.ConstantExpression)result.DefaultExpression).Value.ShouldBe(-1);
        result.Cases.Count.ShouldBe(1);
        ((RemoteLinq.ConstantExpression)result.Cases[0].Body).Value.ShouldBe("one");
    }

    [Fact]
    public async Task Should_preserve_null_comparison_default_and_cases()
    {
        var value = new RemoteLinq.SwitchExpression
        {
            SwitchValue = Payloads.Constant("x"),
            Comparison = null,
            DefaultExpression = null,
            Cases = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.SwitchValue).Value.ShouldBe("x");
        result.Comparison.ShouldBeNull();
        result.DefaultExpression.ShouldBeNull();
        result.Cases.ShouldBeNull();
    }
}
