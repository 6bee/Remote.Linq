// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Aqua.TypeSystem;
using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_expression_async
{
    [Fact]
    public async Task Should_preserve_expression_and_field_member()
    {
        var value = new RemoteLinq.MemberExpression
        {
            Expression = Payloads.Parameter(typeof(string), "s"),
            Member = Payloads.Field("Length", typeof(string)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeOfType<RemoteLinq.ParameterExpression>();
        result.Member.Name.ShouldBe("Length");
        result.Member.DeclaringType.ToType().ShouldBe(typeof(string));
    }

    [Fact]
    public async Task Should_preserve_null_expression_and_property_member()
    {
        var value = new RemoteLinq.MemberExpression
        {
            Expression = null,
            Member = Payloads.Property("MaxValue", typeof(int), typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Expression.ShouldBeNull();
        result.Member.Name.ShouldBe("MaxValue");
        result.Member.ShouldBeOfType<PropertyInfo>();
    }
}
