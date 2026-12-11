// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Remote.Linq.DynamicQuery;

public class When_serializing_variable_query_argument_async
{
    [Fact]
    public async Task Should_preserve_type_and_value()
    {
        var value = new VariableQueryArgument
        {
            Type = Payloads.TypeInfoOf(typeof(int)),
            Value = 42,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(int));
        result.Value.ShouldBe(42);
    }

    [Fact]
    public async Task Should_preserve_null_value()
    {
        var value = new VariableQueryArgument
        {
            Type = Payloads.TypeInfoOf(typeof(string)),
            Value = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(string));
        result.Value.ShouldBeNull();
    }
}
