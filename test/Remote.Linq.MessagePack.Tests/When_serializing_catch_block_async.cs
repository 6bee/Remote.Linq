// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_catch_block_async
{
    [Fact]
    public async Task Should_preserve_all_fields()
    {
        var value = new RemoteLinq.CatchBlock
        {
            Variable = Payloads.Parameter(typeof(Exception), "ex"),
            Filter = Payloads.Constant(true),
            Body = Payloads.Constant(0),
            Test = Payloads.TypeInfoOf(typeof(Exception)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Variable.ParameterName.ShouldBe("ex");
        result.Variable.ParameterType.ToType().ShouldBe(typeof(Exception));
        ((RemoteLinq.ConstantExpression)result.Filter).Value.ShouldBe(true);
        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe(0);
        result.Test.ToType().ShouldBe(typeof(Exception));
    }

    [Fact]
    public async Task Should_preserve_null_variable_and_filter()
    {
        var value = new RemoteLinq.CatchBlock
        {
            Variable = null,
            Filter = null,
            Body = Payloads.Constant("caught"),
            Test = Payloads.TypeInfoOf(typeof(InvalidOperationException)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Variable.ShouldBeNull();
        result.Filter.ShouldBeNull();
        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe("caught");
        result.Test.ToType().ShouldBe(typeof(InvalidOperationException));
    }
}
