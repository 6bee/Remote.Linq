// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Remote.Linq.DynamicQuery;

public class When_serializing_variable_query_argument_list_async
{
    [Fact]
    public async Task Should_preserve_element_type_and_values()
    {
        var value = new VariableQueryArgumentList
        {
            ElementType = Payloads.TypeInfoOf(typeof(int)),
            Values = [1, 2, 3],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.ElementType.ToType().ShouldBe(typeof(int));
        result.Values.Count.ShouldBe(3);
        result.Values[0].ShouldBe(1);
        result.Values[2].ShouldBe(3);
    }

    [Fact]
    public async Task Should_preserve_empty_values()
    {
        var value = new VariableQueryArgumentList
        {
            ElementType = Payloads.TypeInfoOf(typeof(string)),
            Values = [],
        };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.ElementType.ToType().ShouldBe(typeof(string));
        result.Values.Count.ShouldBe(0);
    }
}
