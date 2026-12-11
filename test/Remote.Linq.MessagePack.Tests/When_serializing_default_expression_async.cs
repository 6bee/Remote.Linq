// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_default_expression_async
{
    [Fact]
    public async Task Should_preserve_type()
    {
        var value = new RemoteLinq.DefaultExpression { Type = Payloads.TypeInfoOf(typeof(int)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_string_type()
    {
        var value = new RemoteLinq.DefaultExpression { Type = Payloads.TypeInfoOf(typeof(string)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(string));
    }
}
