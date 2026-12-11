// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_new_expression_async
{
    [Fact]
    public async Task Should_preserve_constructor_arguments_and_members()
    {
        var value = new RemoteLinq.NewExpression
        {
            Constructor = Payloads.Constructor(typeof(Point), typeof(int), typeof(int)),
            Arguments = [Payloads.Constant(1), Payloads.Constant(2)],
            Members = [Payloads.Property("X", typeof(int), typeof(Point))],
            Type = Payloads.TypeInfoOf(typeof(Point)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Constructor.Name.ShouldBe(".ctor");
        result.Constructor.DeclaringType.ToType().ShouldBe(typeof(Point));
        result.Constructor.ParameterTypes.Count.ShouldBe(2);
        result.Arguments.Count.ShouldBe(2);
        result.Members.Count.ShouldBe(1);
        result.Members[0].Name.ShouldBe("X");
        result.Type.ToType().ShouldBe(typeof(Point));
    }

    [Fact]
    public async Task Should_preserve_null_constructor_arguments_and_members()
    {
        var value = new RemoteLinq.NewExpression
        {
            Constructor = null,
            Arguments = null,
            Members = null,
            Type = Payloads.TypeInfoOf(typeof(string)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Constructor.ShouldBeNull();
        result.Arguments.ShouldBeNull();
        result.Members.ShouldBeNull();
        result.Type.ToType().ShouldBe(typeof(string));
    }

    private sealed class Point
    {
        public int X { get; set; }
    }
}
