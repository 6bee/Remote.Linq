// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_member_binding_async
{
    [Fact]
    public async Task Should_preserve_member_and_bindings()
    {
        var value = new RemoteLinq.MemberMemberBinding
        {
            Member = Payloads.Property("Inner", typeof(Inner), typeof(Outer)),
            Bindings =
            [
                new RemoteLinq.MemberAssignment
                {
                    Member = Payloads.Property("Value", typeof(int), typeof(Inner)),
                    Expression = Payloads.Constant(9),
                },
            ],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Member.Name.ShouldBe("Inner");
        result.Bindings.Count.ShouldBe(1);
        result.Bindings[0].ShouldBeOfType<RemoteLinq.MemberAssignment>();
        ((RemoteLinq.MemberAssignment)result.Bindings[0]).Member.Name.ShouldBe("Value");
    }

    [Fact]
    public async Task Should_preserve_empty_bindings()
    {
        var value = new RemoteLinq.MemberMemberBinding
        {
            Member = Payloads.Property("Inner", typeof(Inner), typeof(Outer)),
            Bindings = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Member.Name.ShouldBe("Inner");
        result.Bindings.Count.ShouldBe(0);
    }

    private sealed class Inner
    {
        public int Value { get; set; }
    }

    private sealed class Outer
    {
        public Inner Inner { get; set; }
    }
}
