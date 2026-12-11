// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_label_target_async
{
    [Fact]
    public async Task Should_preserve_name_type_and_instance_id()
    {
        var value = new RemoteLinq.LabelTarget
        {
            Name = "loop",
            Type = Payloads.TypeInfoOf(typeof(int)),
            InstanceId = 7,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Name.ShouldBe("loop");
        result.Type.ToType().ShouldBe(typeof(int));
        result.InstanceId.ShouldBe(7);
    }

    [Fact]
    public async Task Should_preserve_null_name_and_type()
    {
        var value = new RemoteLinq.LabelTarget
        {
            Name = null,
            Type = null,
            InstanceId = 0,
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Name.ShouldBeNull();
        result.Type.ShouldBeNull();
        result.InstanceId.ShouldBe(0);
    }
}
