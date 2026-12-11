// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_label_expression_async
{
    [Fact]
    public async Task Should_preserve_target_and_default_value()
    {
        var value = new RemoteLinq.LabelExpression
        {
            Target = Payloads.Label("label", typeof(int)),
            DefaultValue = Payloads.Constant(0),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Target.Name.ShouldBe("label");
        result.Target.Type.ToType().ShouldBe(typeof(int));
        ((RemoteLinq.ConstantExpression)result.DefaultValue).Value.ShouldBe(0);
    }

    [Fact]
    public async Task Should_preserve_null_default_value()
    {
        var value = new RemoteLinq.LabelExpression
        {
            Target = Payloads.Label("label"),
            DefaultValue = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Target.Name.ShouldBe("label");
        result.DefaultValue.ShouldBeNull();
    }
}
