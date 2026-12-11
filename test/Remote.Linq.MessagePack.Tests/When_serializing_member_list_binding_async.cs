// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_member_list_binding_async
{
    [Fact]
    public async Task Should_preserve_member_and_initializers()
    {
        var value = new RemoteLinq.MemberListBinding
        {
            Member = Payloads.Property("Items", typeof(List<int>), typeof(Container)),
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

        result.Member.Name.ShouldBe("Items");
        result.Initializers.Count.ShouldBe(1);
        result.Initializers[0].AddMethod.Name.ShouldBe("Add");
    }

    [Fact]
    public async Task Should_preserve_empty_initializers()
    {
        var value = new RemoteLinq.MemberListBinding
        {
            Member = Payloads.Property("Items", typeof(List<int>), typeof(Container)),
            Initializers = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Member.Name.ShouldBe("Items");
        result.Initializers.Count.ShouldBe(0);
    }

    private sealed class Container
    {
        public List<int> Items { get; set; }
    }
}
