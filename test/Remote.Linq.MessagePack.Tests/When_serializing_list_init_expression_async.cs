// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_list_init_expression_async
{
    [Fact]
    public async Task Should_preserve_new_expression_and_initializers()
    {
        var value = new RemoteLinq.ListInitExpression
        {
            NewExpression = new RemoteLinq.NewExpression { Type = Payloads.TypeInfoOf(typeof(List<int>)) },
            Initializers =
            [
                new RemoteLinq.ElementInit
                {
                    AddMethod = Payloads.Method("Add", typeof(List<int>), typeof(void), typeof(int)),
                    Arguments = [Payloads.Constant(1)],
                },
            ],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.NewExpression.Type.ToType().ShouldBe(typeof(List<int>));
        result.Initializers.Count.ShouldBe(1);
        result.Initializers[0].AddMethod.Name.ShouldBe("Add");
    }

    [Fact]
    public async Task Should_preserve_empty_initializers()
    {
        var value = new RemoteLinq.ListInitExpression
        {
            NewExpression = new RemoteLinq.NewExpression { Type = Payloads.TypeInfoOf(typeof(List<string>)) },
            Initializers = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.NewExpression.Type.ToType().ShouldBe(typeof(List<string>));
        result.Initializers.Count.ShouldBe(0);
    }
}
