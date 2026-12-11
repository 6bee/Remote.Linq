// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_element_init_async
{
    [Fact]
    public async Task Should_preserve_add_method_and_arguments()
    {
        var value = new RemoteLinq.ElementInit
        {
            AddMethod = Payloads.Method("Add", typeof(List<int>), typeof(void), typeof(int)),
            Arguments = [Payloads.Constant(1)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.AddMethod.Name.ShouldBe("Add");
        result.AddMethod.DeclaringType.ToType().ShouldBe(typeof(List<int>));
        result.Arguments.Count.ShouldBe(1);
        ((RemoteLinq.ConstantExpression)result.Arguments[0]).Value.ShouldBe(1);
    }

    [Fact]
    public async Task Should_preserve_multiple_arguments_and_parameter_types()
    {
        var value = new RemoteLinq.ElementInit
        {
            AddMethod = Payloads.Method("AddRange", typeof(List<int>), typeof(void), typeof(IEnumerable<int>)),
            Arguments = [Payloads.Constant(1), Payloads.Constant(2)],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.AddMethod.Name.ShouldBe("AddRange");
        result.AddMethod.ParameterTypes.Count.ShouldBe(1);
        result.AddMethod.ParameterTypes[0].ToType().ShouldBe(typeof(IEnumerable<int>));
        result.Arguments.Count.ShouldBe(2);
    }
}
