// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_goto_expression_async
{
    [Theory]
    [InlineData(RemoteLinq.GotoExpressionKind.Break)]
    [InlineData(RemoteLinq.GotoExpressionKind.Continue)]
    [InlineData(RemoteLinq.GotoExpressionKind.Goto)]
    [InlineData(RemoteLinq.GotoExpressionKind.Return)]
    public async Task Should_preserve_kind_target_type_and_value(RemoteLinq.GotoExpressionKind kind)
    {
        var value = new RemoteLinq.GotoExpression
        {
            Kind = kind,
            Target = Payloads.Label("target", typeof(int)),
            Type = Payloads.TypeInfoOf(typeof(int)),
            Value = Payloads.Constant(1),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Kind.ShouldBe(kind);
        result.Target.Name.ShouldBe("target");
        result.Type.ToType().ShouldBe(typeof(int));
        ((RemoteLinq.ConstantExpression)result.Value).Value.ShouldBe(1);
    }

    [Fact]
    public async Task Should_preserve_null_type_and_value()
    {
        var value = new RemoteLinq.GotoExpression
        {
            Kind = RemoteLinq.GotoExpressionKind.Break,
            Target = Payloads.Label("loop-end"),
            Type = null,
            Value = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Kind.ShouldBe(RemoteLinq.GotoExpressionKind.Break);
        result.Target.Name.ShouldBe("loop-end");
        result.Type.ShouldBeNull();
        result.Value.ShouldBeNull();
    }
}
