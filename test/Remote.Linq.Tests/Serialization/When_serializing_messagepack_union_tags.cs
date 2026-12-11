// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.Tests.Serialization;

using global::MessagePack;
using Remote.Linq.DynamicQuery;
using Remote.Linq.MessagePack;
using SerializerFoundation;
using Xunit;
using RemoteLinq = Remote.Linq.Expressions;

public class When_serializing_messagepack_union_tags
{
    private static readonly MessagePackSerializerOptions Options =
        MessagePackSerializerOptions.Default.ConfigureRemoteLinq();

    [Fact]
    public void Should_serialize_and_deserialize_expression()
    {
        // Arrange
        var expression = UnionTagExpressionFactory.Build(RemoteLinq.ExpressionType.MemberAccess);

        // Act
        var serialized = MessagePackSerializer.Serialize(expression, Options);
        var deserialized = MessagePackSerializer.Deserialize<RemoteLinq.Expression>(serialized, Options);

        // Assert
        deserialized.ShouldNotBeNull();
        deserialized.ShouldBeOfType<RemoteLinq.MemberExpression>();
    }

    [Fact]
    public void Should_throw_for_empty_expression_array()
    {
        // Arrange
        var bytes = new byte[] { 0x90 };

        // Act
        var ex = Should.Throw<MessagePackSerializationException>(() => MessagePackSerializer.Deserialize<RemoteLinq.Expression>(bytes, Options));

        // Assert
        ex.Message.ShouldBe("Empty expression array.");
    }

    [Fact]
    public void Should_throw_for_unknown_expression_type_tag()
    {
        // Arrange
        var bytes = new byte[] { 0x91, 0xD1, 0x03, 0xE7 };

        // Act
        var ex = Should.Throw<MessagePackSerializationException>(() => MessagePackSerializer.Deserialize<RemoteLinq.Expression>(bytes, Options));

        // Assert
        ex.Message.ShouldBe("Unknown expression type tag: 999");
    }

    [Fact]
    public void Should_serialize_and_deserialize_constant_value_42()
    {
        var value = RoundtripConstantValue(42);

        value.ShouldBe(42);
    }

    [Fact]
    public void Should_serialize_and_deserialize_constant_value_999()
    {
        var value = RoundtripConstantValue(999);

        value.ShouldBe(999);
    }

    [Fact]
    public void Should_serialize_and_deserialize_constant_value_string()
    {
        var value = RoundtripConstantValue("Hello");

        value.ShouldBe("Hello");
    }

    [Fact]
    public void Should_serialize_and_deserialize_constant_value_list()
    {
        var value = RoundtripConstantValue(new List<int> { 1, 2, 3 });

        value.ShouldBe(new List<int> { 1, 2, 3 });
    }

    [Fact]
    public void Should_deserialize_null_constant_value_for_empty_array()
    {
        // Arrange
        var bytes = new byte[] { 0x90 };

        // Act
        var expression = MessagePackSerializer.Deserialize<RemoteLinq.ConstantExpression>(bytes, Options);

        // Assert
        expression.ShouldNotBeNull();
        expression.Value.ShouldBeNull();
    }

    [Fact]
    public void Should_throw_for_empty_member_binding_array()
    {
        // Arrange
        var bytes = new byte[] { 0x90 };

        // Act
        var ex = Should.Throw<MessagePackSerializationException>(() => MessagePackSerializer.Deserialize<RemoteLinq.MemberBinding>(bytes, Options));

        // Assert
        ex.Message.ShouldBe("Empty member binding array.");
    }

    [Fact]
    public void Should_throw_for_unknown_member_binding_tag()
    {
        // Arrange
        var bytes = new byte[] { 0x91, 0xD1, 0x03, 0xE7 };

        // Act
        var ex = Should.Throw<MessagePackSerializationException>(() => MessagePackSerializer.Deserialize<RemoteLinq.MemberBinding>(bytes, Options));

        // Assert
        ex.Message.ShouldBe("Unknown MemberBindingType tag: 999");
    }

    [Theory]
    [MemberData(nameof(RegisteredFormatters))]
    public void Should_register_formatter_for_each_supported_type(Type type)
    {
        var factory = new RemoteLinqFormatterFactory();
        var formatter = factory.CreateFormatter(typeof(CompatibleArrayPoolListWriteBuffer), typeof(CompatibleReadOnlySpanReadBuffer), type);

        formatter.ShouldNotBeNull();
    }

    public static TheoryData<Type> RegisteredFormatters => new()
    {
        { typeof(RemoteLinq.Expression) },
        { typeof(RemoteLinq.BinaryExpression) },
        { typeof(RemoteLinq.BlockExpression) },
        { typeof(RemoteLinq.ConditionalExpression) },
        { typeof(RemoteLinq.ConstantExpression) },
        { typeof(RemoteLinq.DefaultExpression) },
        { typeof(RemoteLinq.GotoExpression) },
        { typeof(RemoteLinq.InvokeExpression) },
        { typeof(RemoteLinq.LabelExpression) },
        { typeof(RemoteLinq.LambdaExpression) },
        { typeof(RemoteLinq.ListInitExpression) },
        { typeof(RemoteLinq.LoopExpression) },
        { typeof(RemoteLinq.MemberExpression) },
        { typeof(RemoteLinq.MemberInitExpression) },
        { typeof(RemoteLinq.MethodCallExpression) },
        { typeof(RemoteLinq.NewExpression) },
        { typeof(RemoteLinq.NewArrayExpression) },
        { typeof(RemoteLinq.ParameterExpression) },
        { typeof(RemoteLinq.SwitchExpression) },
        { typeof(RemoteLinq.TryExpression) },
        { typeof(RemoteLinq.TypeBinaryExpression) },
        { typeof(RemoteLinq.UnaryExpression) },
        { typeof(RemoteLinq.CatchBlock) },
        { typeof(RemoteLinq.LabelTarget) },
        { typeof(RemoteLinq.SwitchCase) },
        { typeof(RemoteLinq.ElementInit) },
        { typeof(RemoteLinq.MemberBinding) },
        { typeof(RemoteLinq.MemberAssignment) },
        { typeof(RemoteLinq.MemberListBinding) },
        { typeof(RemoteLinq.MemberMemberBinding) },
        { typeof(ConstantQueryArgument) },
        { typeof(Remote.Linq.DynamicQuery.VariableQueryArgument) },
        { typeof(VariableQueryArgumentList) },
        { typeof(SubstitutionValue) },
        { typeof(QueryableResourceDescriptor) },
    };

    private static object RoundtripConstantValue(object value)
    {
        var expression = new RemoteLinq.ConstantExpression(value, value?.GetType() ?? typeof(object));
        var serialized = MessagePackSerializer.Serialize(expression, Options);
        var deserialized = MessagePackSerializer.Deserialize<RemoteLinq.ConstantExpression>(serialized, Options);

        return deserialized.Value;
    }
}
