// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_constant_expression_async
{
    [Fact]
    public async Task Should_preserve_int_constant()
    {
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(int)), Value = 42 };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(int));
        result.Value.ShouldBe(42);
    }

    [Fact]
    public async Task Should_preserve_string_constant()
    {
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(string)), Value = "payload" };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(string));
        result.Value.ShouldBe("payload");
    }

    [Fact]
    public async Task Should_preserve_null_value()
    {
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = null };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(object));
        result.Value.ShouldBeNull();
    }
}
