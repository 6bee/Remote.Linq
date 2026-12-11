// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack;

using Remote.Linq.DynamicQuery;
using Remote.Linq.Expressions;
using Remote.Linq.MessagePack.Formatters;

/// <summary>
/// A <see cref="MessagePackFormatterFactory"/> that serves the Remote.Linq expression and
/// dynamic-query types.
/// </summary>
/// <remarks>
/// Compose it before <see cref="Aqua.MessagePack.AquaFormatterFactory"/> (via
/// <see cref="MessagePackFormatterFactory.Combine(MessagePackFormatterFactory[])"/>) so the
/// Remote.Linq formatters win for their types. <see langword="null"/> is returned for any other
/// type so the lookup falls through to the next factory in the chain.
/// </remarks>
public sealed class RemoteLinqFormatterFactory : MessagePackFormatterFactory
{
    /// <inheritdoc/>
    public override object? CreateFormatter(Type writeBufferType, Type readBufferType, Type valueType)
        => valueType switch
        {
            Type t when t == typeof(Expression) => Create(typeof(ExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(BinaryExpression) => Create(typeof(BinaryExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(BlockExpression) => Create(typeof(BlockExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ConditionalExpression) => Create(typeof(ConditionalExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ConstantExpression) => Create(typeof(ConstantExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(DefaultExpression) => Create(typeof(DefaultExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(GotoExpression) => Create(typeof(GotoExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(InvokeExpression) => Create(typeof(InvokeExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(LabelExpression) => Create(typeof(LabelExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(LambdaExpression) => Create(typeof(LambdaExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ListInitExpression) => Create(typeof(ListInitExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(LoopExpression) => Create(typeof(LoopExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberExpression) => Create(typeof(MemberExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberInitExpression) => Create(typeof(MemberInitExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MethodCallExpression) => Create(typeof(MethodCallExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(NewExpression) => Create(typeof(NewExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(NewArrayExpression) => Create(typeof(NewArrayExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ParameterExpression) => Create(typeof(ParameterExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(SwitchExpression) => Create(typeof(SwitchExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(TryExpression) => Create(typeof(TryExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(TypeBinaryExpression) => Create(typeof(TypeBinaryExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(UnaryExpression) => Create(typeof(UnaryExpressionFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(CatchBlock) => Create(typeof(CatchBlockFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(LabelTarget) => Create(typeof(LabelTargetFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(SwitchCase) => Create(typeof(SwitchCaseFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ElementInit) => Create(typeof(ElementInitFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberBinding) => Create(typeof(MemberBindingFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberAssignment) => Create(typeof(MemberAssignmentFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberListBinding) => Create(typeof(MemberListBindingFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(MemberMemberBinding) => Create(typeof(MemberMemberBindingFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(ConstantQueryArgument) => Create(typeof(ConstantQueryArgumentFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(VariableQueryArgument) => Create(typeof(VariableQueryArgumentFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(VariableQueryArgumentList) => Create(typeof(VariableQueryArgumentListFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(SubstitutionValue) => Create(typeof(SubstitutionValueFormatter<,>), writeBufferType, readBufferType),
            Type t when t == typeof(QueryableResourceDescriptor) => Create(typeof(QueryableResourceDescriptorFormatter<,>), writeBufferType, readBufferType),
            _ => null,
        };

#if NET9_0_OR_GREATER
    /// <inheritdoc/>
    public override object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
        where TWriteBuffer : struct
        where TReadBuffer : struct
        => type switch
        {
            Type t when t == typeof(Expression) => new ExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(BinaryExpression) => new BinaryExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(BlockExpression) => new BlockExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ConditionalExpression) => new ConditionalExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ConstantExpression) => new ConstantExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(DefaultExpression) => new DefaultExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(GotoExpression) => new GotoExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(InvokeExpression) => new InvokeExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(LabelExpression) => new LabelExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(LambdaExpression) => new LambdaExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ListInitExpression) => new ListInitExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(LoopExpression) => new LoopExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberExpression) => new MemberExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberInitExpression) => new MemberInitExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MethodCallExpression) => new MethodCallExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(NewExpression) => new NewExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(NewArrayExpression) => new NewArrayExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ParameterExpression) => new ParameterExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(SwitchExpression) => new SwitchExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(TryExpression) => new TryExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(TypeBinaryExpression) => new TypeBinaryExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(UnaryExpression) => new UnaryExpressionFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(CatchBlock) => new CatchBlockFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(LabelTarget) => new LabelTargetFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(SwitchCase) => new SwitchCaseFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ElementInit) => new ElementInitFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberBinding) => new MemberBindingFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberAssignment) => new MemberAssignmentFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberListBinding) => new MemberListBindingFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(MemberMemberBinding) => new MemberMemberBindingFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(ConstantQueryArgument) => new ConstantQueryArgumentFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(VariableQueryArgument) => new VariableQueryArgumentFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(VariableQueryArgumentList) => new VariableQueryArgumentListFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(SubstitutionValue) => new SubstitutionValueFormatter<TWriteBuffer, TReadBuffer>(),
            Type t when t == typeof(QueryableResourceDescriptor) => new QueryableResourceDescriptorFormatter<TWriteBuffer, TReadBuffer>(),
            _ => null,
        };
#endif

    /// <summary>
    /// Closes the open generic formatter type over the runtime buffer types and invokes its
    /// parameterless constructor (leaf formatters carry no state).
    /// </summary>
    /// <remarks>
    /// This is the netstandard2.0 path (and the reflection fallback); the net9+ slice constructs
    /// the formatters directly in the generic <c>CreateFormatter</c> override.
    /// </remarks>
    private static object? Create(Type openGenericFormatterType, Type writeBufferType, Type readBufferType)
    {
        var formatterType = openGenericFormatterType.MakeGenericType(writeBufferType, readBufferType);
        return formatterType
            .GetConstructor(Type.EmptyTypes)!
            .Invoke([]);
    }
}
