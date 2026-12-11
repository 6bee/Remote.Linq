// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_try_expression_async
{
    [Fact]
    public async Task Should_preserve_body_handlers_finally_fault_and_type()
    {
        var value = new RemoteLinq.TryExpression
        {
            Body = Payloads.Constant(0),
            Handlers =
            [
                new RemoteLinq.CatchBlock
                {
                    Variable = Payloads.Parameter(typeof(Exception), "ex"),
                    Body = Payloads.Constant(1),
                    Test = Payloads.TypeInfoOf(typeof(Exception)),
                },
            ],
            Finally = Payloads.Constant("finally"),
            Fault = Payloads.Constant("fault"),
            Type = Payloads.TypeInfoOf(typeof(int)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe(0);
        result.Handlers.Count.ShouldBe(1);
        result.Handlers[0].Variable.ParameterName.ShouldBe("ex");
        ((RemoteLinq.ConstantExpression)result.Finally).Value.ShouldBe("finally");
        ((RemoteLinq.ConstantExpression)result.Fault).Value.ShouldBe("fault");
        result.Type.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_null_handlers_finally_and_fault()
    {
        var value = new RemoteLinq.TryExpression
        {
            Body = Payloads.Constant(2),
            Handlers = null,
            Finally = null,
            Fault = null,
            Type = Payloads.TypeInfoOf(typeof(void)),
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        ((RemoteLinq.ConstantExpression)result.Body).Value.ShouldBe(2);
        result.Handlers.ShouldBeNull();
        result.Finally.ShouldBeNull();
        result.Fault.ShouldBeNull();
        result.Type.ToType().ShouldBe(typeof(void));
    }
}
