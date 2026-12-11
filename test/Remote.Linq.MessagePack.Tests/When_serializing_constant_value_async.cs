// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Aqua.Dynamic;
using Remote.Linq.DynamicQuery;
using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_constant_value_async
{
    [Fact]
    public async Task Should_preserve_plain_object_value()
    {
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(int)), Value = 42 };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBe(42);
    }

    [Fact]
    public async Task Should_preserve_constant_query_argument_value()
    {
        var cqa = new ConstantQueryArgument { Value = new DynamicObject(new[] { new Property("Count", 42) }) };
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = cqa };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBeOfType<ConstantQueryArgument>();
        ((ConstantQueryArgument)result.Value).Value.Properties["Count"].ShouldBe(42);
    }

    [Fact]
    public async Task Should_preserve_variable_query_argument_value()
    {
        var vqa = new VariableQueryArgument { Type = Payloads.TypeInfoOf(typeof(int)), Value = 7 };
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = vqa };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBeOfType<VariableQueryArgument>();
        ((VariableQueryArgument)result.Value).Value.ShouldBe(7);
    }

    [Fact]
    public async Task Should_preserve_variable_query_argument_list_value()
    {
        var vqal = new VariableQueryArgumentList { ElementType = Payloads.TypeInfoOf(typeof(int)), Values = [1, 2] };
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = vqal };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBeOfType<VariableQueryArgumentList>();
        ((VariableQueryArgumentList)result.Value).Values.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_preserve_substitution_value()
    {
        var sv = new SubstitutionValue { Type = Payloads.TypeInfoOf(typeof(int)) };
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = sv };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBeOfType<SubstitutionValue>();
        ((SubstitutionValue)result.Value).Type.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_queryable_resource_descriptor()
    {
        var qrd = new QueryableResourceDescriptor { Type = Payloads.TypeInfoOf(typeof(string)) };
        var value = new RemoteLinq.ConstantExpression { Type = Payloads.TypeInfoOf(typeof(object)), Value = qrd };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Value.ShouldBeOfType<QueryableResourceDescriptor>();
        ((QueryableResourceDescriptor)result.Value).Type.ToType().ShouldBe(typeof(string));
    }
}
