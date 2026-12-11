// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_parameter_expression_async
{
    [Fact]
    public async Task Should_preserve_name_type_and_instance_id()
    {
        var value = new RemoteLinq.ParameterExpression
        {
            ParameterName = "x",
            ParameterType = Payloads.TypeInfoOf(typeof(int)),
            InstanceId = 3,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.ParameterName.ShouldBe("x");
        result.ParameterType.ToType().ShouldBe(typeof(int));
        result.InstanceId.ShouldBe(3);
    }

    [Fact]
    public async Task Should_preserve_null_name()
    {
        var value = new RemoteLinq.ParameterExpression
        {
            ParameterName = null,
            ParameterType = Payloads.TypeInfoOf(typeof(string)),
            InstanceId = 0,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.ParameterName.ShouldBeNull();
        result.ParameterType.ToType().ShouldBe(typeof(string));
        result.InstanceId.ShouldBe(0);
    }
}
