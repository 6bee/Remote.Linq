// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_assignment_async
{
    [Fact]
    public async Task Should_preserve_member_and_expression()
    {
        var value = new RemoteLinq.MemberAssignment
        {
            Member = Payloads.Property("Count", typeof(int), typeof(Item)),
            Expression = Payloads.Constant(5),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Member.Name.ShouldBe("Count");
        result.Member.DeclaringType.ToType().ShouldBe(typeof(Item));
        ((RemoteLinq.ConstantExpression)result.Expression).Value.ShouldBe(5);
    }

    [Fact]
    public async Task Should_preserve_field_assignment()
    {
        var value = new RemoteLinq.MemberAssignment
        {
            Member = Payloads.Field("Flag", typeof(Item)),
            Expression = Payloads.Constant(true),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Member.Name.ShouldBe("Flag");
        ((RemoteLinq.ConstantExpression)result.Expression).Value.ShouldBe(true);
    }

    private sealed class Item
    {
        public int Count { get; set; }

        public bool Flag { get; set; }
    }
}
