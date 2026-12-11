// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_switch_case_async
{
    [Fact]
    public async Task Should_preserve_body_and_test_values()
    {
        var value = new RemoteLinq.SwitchCase
        {
            Body = Payloads.Constant("matched"),
            TestValues = [Payloads.Constant(1), Payloads.Constant(2)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe("matched");
        result.TestValues.Count.ShouldBe(2);
        ((RemoteLinq.ConstantExpression)result.TestValues[0]).Value.ShouldBe(1);
    }

    [Fact]
    public async Task Should_preserve_empty_test_values()
    {
        var value = new RemoteLinq.SwitchCase
        {
            Body = Payloads.Constant("default"),
            TestValues = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe("default");
        result.TestValues.Count.ShouldBe(0);
    }
}
