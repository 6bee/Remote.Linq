// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Remote.Linq.DynamicQuery;

public class When_serializing_substitution_value_async
{
    [Fact]
    public async Task Should_preserve_type()
    {
        var value = new SubstitutionValue { Type = Payloads.TypeInfoOf(typeof(int)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(int));
    }

    [Fact]
    public async Task Should_preserve_generic_type()
    {
        var value = new SubstitutionValue { Type = Payloads.TypeInfoOf(typeof(List<string>)) };

        var result = await AsyncRoundtrip.Roundtrip(value);

        result.Type.ToType().ShouldBe(typeof(List<string>));
    }
}
