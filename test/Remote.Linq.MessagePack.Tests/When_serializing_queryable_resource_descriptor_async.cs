// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Remote.Linq.DynamicQuery;

public class When_serializing_queryable_resource_descriptor_async
{
    [Fact]
    public async Task Should_preserve_type()
    {
        var value = new QueryableResourceDescriptor { Type = Payloads.TypeInfoOf(typeof(ItemDto)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(ItemDto));
    }

    [Fact]
    public async Task Should_preserve_generic_type()
    {
        var value = new QueryableResourceDescriptor { Type = Payloads.TypeInfoOf(typeof(Dictionary<string, int>)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(Dictionary<string, int>));
    }

    private sealed class ItemDto
    {
        public int Count { get; set; }
    }
}
