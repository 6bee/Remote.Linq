// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_method_call_expression_async
{
    [Fact]
    public async Task Should_preserve_instance_method_and_arguments()
    {
        var value = new RemoteLinq.MethodCallExpression
        {
            Instance = Payloads.Parameter(typeof(string), "s"),
            Method = Payloads.Method("Substring", typeof(string), typeof(string), typeof(int), typeof(int)),
            Arguments = [Payloads.Constant(1), Payloads.Constant(3)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Instance.ShouldBeOfType<RemoteLinq.ParameterExpression>();
        result.Method.Name.ShouldBe("Substring");
        result.Method.DeclaringType.ToType().ShouldBe(typeof(string));
        result.Method.ReturnType.ToType().ShouldBe(typeof(string));
        result.Arguments.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_preserve_null_instance_and_arguments()
    {
        var value = new RemoteLinq.MethodCallExpression
        {
            Instance = null,
            Method = Payloads.Method("Parse", typeof(int), typeof(int), typeof(string)),
            Arguments = null,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Instance.ShouldBeNull();
        result.Method.Name.ShouldBe("Parse");
        result.Arguments.ShouldBeNull();
    }
}
