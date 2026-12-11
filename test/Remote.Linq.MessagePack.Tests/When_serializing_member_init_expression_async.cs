// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_init_expression_async
{
    [Fact]
    public async Task Should_preserve_new_expression_and_bindings()
    {
        var value = new RemoteLinq.MemberInitExpression
        {
            NewExpression = new RemoteLinq.NewExpression { Type = Payloads.TypeInfoOf(typeof(Point)) },
            Bindings =
            [
                new RemoteLinq.MemberAssignment
                {
                    Member = Payloads.Property("X", typeof(int), typeof(Point)),
                    Expression = Payloads.Constant(1),
                },
            ],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.NewExpression.Type.ToType().ShouldBe(typeof(Point));
        result.Bindings.Count.ShouldBe(1);
        result.Bindings[0].ShouldBeOfType<RemoteLinq.MemberAssignment>();
        ((RemoteLinq.MemberAssignment)result.Bindings[0]).Member.Name.ShouldBe("X");
    }

    [Fact]
    public async Task Should_preserve_empty_bindings()
    {
        var value = new RemoteLinq.MemberInitExpression
        {
            NewExpression = new RemoteLinq.NewExpression { Type = Payloads.TypeInfoOf(typeof(string)) },
            Bindings = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.NewExpression.Type.ToType().ShouldBe(typeof(string));
        result.Bindings.Count.ShouldBe(0);
    }

    private sealed class Point
    {
        public int X { get; set; }
    }
}
