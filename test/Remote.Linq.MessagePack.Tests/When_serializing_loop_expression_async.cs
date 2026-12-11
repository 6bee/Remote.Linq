// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_loop_expression_async
{
    [Fact]
    public async Task Should_preserve_body_and_labels()
    {
        var value = new RemoteLinq.LoopExpression
        {
            Body = Payloads.Constant(0),
            BreakLabel = Payloads.Label("break"),
            ContinueLabel = Payloads.Label("continue"),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Body.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        result.BreakLabel.Name.ShouldBe("break");
        result.ContinueLabel.Name.ShouldBe("continue");
    }

    [Fact]
    public async Task Should_preserve_null_labels()
    {
        var value = new RemoteLinq.LoopExpression
        {
            Body = Payloads.Constant(1),
            BreakLabel = null,
            ContinueLabel = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Body.ShouldBeOfType<RemoteLinq.ConstantExpression>();
        result.BreakLabel.ShouldBeNull();
        result.ContinueLabel.ShouldBeNull();
    }
}
