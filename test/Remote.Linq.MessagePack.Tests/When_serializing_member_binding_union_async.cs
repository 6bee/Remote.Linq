// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_binding_union_async
{
    [Fact]
    public async Task Should_preserve_member_assignment_through_union()
    {
        var value = new RemoteLinq.MemberAssignment
        {
            Member = Payloads.Property("Count", typeof(int), typeof(Item)),
            Expression = Payloads.Constant(5),
        };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.MemberBinding>(value);

        result.ShouldBeOfType<RemoteLinq.MemberAssignment>();
        ((RemoteLinq.MemberAssignment)result).Member.Name.ShouldBe("Count");
    }

    [Fact]
    public async Task Should_preserve_member_member_binding_through_union()
    {
        var value = new RemoteLinq.MemberMemberBinding
        {
            Member = Payloads.Property("Inner", typeof(int), typeof(Item)),
            Bindings = [],
        };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.MemberBinding>(value);

        result.ShouldBeOfType<RemoteLinq.MemberMemberBinding>();
        ((RemoteLinq.MemberMemberBinding)result).Member.Name.ShouldBe("Inner");
    }

    [Fact]
    public async Task Should_preserve_member_list_binding_through_union()
    {
        var value = new RemoteLinq.MemberListBinding
        {
            Member = Payloads.Property("Items", typeof(List<int>), typeof(Item)),
            Initializers = [],
        };

        var result = await AsyncRoundtrip.Roundtrip<RemoteLinq.MemberBinding>(value);

        result.ShouldBeOfType<RemoteLinq.MemberListBinding>();
        ((RemoteLinq.MemberListBinding)result).Member.Name.ShouldBe("Items");
    }

    private sealed class Item
    {
        public int Count { get; set; }

        public int Inner { get; set; }

        public List<int> Items { get; set; }
    }
}
