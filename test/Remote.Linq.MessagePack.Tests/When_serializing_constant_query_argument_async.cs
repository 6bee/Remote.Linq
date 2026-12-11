// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Aqua.Dynamic;
using Remote.Linq.DynamicQuery;

public class When_serializing_constant_query_argument_async
{
    [Fact]
    public async Task Should_preserve_dynamic_object_value()
    {
        var value = new ConstantQueryArgument
        {
            Value = new DynamicObject(new[] { new Property("Count", 42), new Property("Name", "typed") }),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.Properties.Count.ShouldBe(2);
        result.Value.Properties["Count"].ShouldBe(42);
        result.Value.Properties["Name"].ShouldBe("typed");
    }

    [Fact]
    public async Task Should_preserve_empty_dynamic_object()
    {
        var value = new ConstantQueryArgument
        {
            Value = new DynamicObject(new Property[0]),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.Properties.Count.ShouldBe(0);
    }
}
