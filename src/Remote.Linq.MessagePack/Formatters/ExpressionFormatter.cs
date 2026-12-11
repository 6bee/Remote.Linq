// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

/// <summary>Union formatter for <see cref="Expression"/> — writes <c>[NodeType_tag, concrete_array]</c>.</summary>
/// <typeparam name="TWriteBuffer">The write buffer type.</typeparam>
/// <typeparam name="TReadBuffer">The read buffer type.</typeparam>
public sealed partial class ExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?>
{
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, BinaryExpression?> _binaryExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, BlockExpression?> _blockExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConditionalExpression?> _conditionalExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConstantExpression?> _constantExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, DefaultExpression?> _defaultExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, GotoExpression?> _gotoExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, InvokeExpression?> _invokeExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LabelExpression?> _labelExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LambdaExpression?> _lambdaExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ListInitExpression?> _listInitExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, LoopExpression?> _loopExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberExpression?> _memberExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MemberInitExpression?> _memberInitExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodCallExpression?> _methodCallExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewArrayExpression?> _newArrayExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewExpression?> _newExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?> _parameterExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchExpression?> _switchExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TryExpression?> _tryExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeBinaryExpression?> _typeBinaryExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, UnaryExpression?> _unaryExpressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _binaryExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, BinaryExpression?>();
        _blockExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, BlockExpression?>();
        _conditionalExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ConditionalExpression?>();
        _constantExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ConstantExpression?>();
        _defaultExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, DefaultExpression?>();
        _gotoExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, GotoExpression?>();
        _invokeExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, InvokeExpression?>();
        _labelExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LabelExpression?>();
        _lambdaExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LambdaExpression?>();
        _listInitExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ListInitExpression?>();
        _loopExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, LoopExpression?>();
        _memberExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberExpression?>();
        _memberInitExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MemberInitExpression?>();
        _methodCallExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodCallExpression?>();
        _newArrayExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, NewArrayExpression?>();
        _newExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, NewExpression?>();
        _parameterExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ParameterExpression?>();
        _switchExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, SwitchExpression?>();
        _tryExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TryExpression?>();
        _typeBinaryExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeBinaryExpression?>();
        _unaryExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, UnaryExpression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, Expression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(2);
        buffer.WriteInt32((int)value.NodeType);
        switch (value.NodeType)
        {
            case ExpressionType.Binary:
                _binaryExpressionFormatter.Serialize(ref buffer, ref state, (BinaryExpression)value);
                break;
            case ExpressionType.Block:
                _blockExpressionFormatter.Serialize(ref buffer, ref state, (BlockExpression)value);
                break;
            case ExpressionType.Conditional:
                _conditionalExpressionFormatter.Serialize(ref buffer, ref state, (ConditionalExpression)value);
                break;
            case ExpressionType.Constant:
                _constantExpressionFormatter.Serialize(ref buffer, ref state, (ConstantExpression)value);
                break;
            case ExpressionType.Default:
                _defaultExpressionFormatter.Serialize(ref buffer, ref state, (DefaultExpression)value);
                break;
            case ExpressionType.Goto:
                _gotoExpressionFormatter.Serialize(ref buffer, ref state, (GotoExpression)value);
                break;
            case ExpressionType.Invoke:
                _invokeExpressionFormatter.Serialize(ref buffer, ref state, (InvokeExpression)value);
                break;
            case ExpressionType.Label:
                _labelExpressionFormatter.Serialize(ref buffer, ref state, (LabelExpression)value);
                break;
            case ExpressionType.Lambda:
                _lambdaExpressionFormatter.Serialize(ref buffer, ref state, (LambdaExpression)value);
                break;
            case ExpressionType.ListInit:
                _listInitExpressionFormatter.Serialize(ref buffer, ref state, (ListInitExpression)value);
                break;
            case ExpressionType.Loop:
                _loopExpressionFormatter.Serialize(ref buffer, ref state, (LoopExpression)value);
                break;
            case ExpressionType.MemberAccess:
                _memberExpressionFormatter.Serialize(ref buffer, ref state, (MemberExpression)value);
                break;
            case ExpressionType.MemberInit:
                _memberInitExpressionFormatter.Serialize(ref buffer, ref state, (MemberInitExpression)value);
                break;
            case ExpressionType.Call:
                _methodCallExpressionFormatter.Serialize(ref buffer, ref state, (MethodCallExpression)value);
                break;
            case ExpressionType.NewArray:
                _newArrayExpressionFormatter.Serialize(ref buffer, ref state, (NewArrayExpression)value);
                break;
            case ExpressionType.New:
                _newExpressionFormatter.Serialize(ref buffer, ref state, (NewExpression)value);
                break;
            case ExpressionType.Parameter:
                _parameterExpressionFormatter.Serialize(ref buffer, ref state, (ParameterExpression)value);
                break;
            case ExpressionType.Switch:
                _switchExpressionFormatter.Serialize(ref buffer, ref state, (SwitchExpression)value);
                break;
            case ExpressionType.Try:
                _tryExpressionFormatter.Serialize(ref buffer, ref state, (TryExpression)value);
                break;
            case ExpressionType.TypeIs:
                _typeBinaryExpressionFormatter.Serialize(ref buffer, ref state, (TypeBinaryExpression)value);
                break;
            case ExpressionType.Unary:
                _unaryExpressionFormatter.Serialize(ref buffer, ref state, (UnaryExpression)value);
                break;
            default: throw new MessagePackSerializationException($"Unsupported expression type: {value.NodeType}");
        }

        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref Expression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        state.Enter();
        var len = buffer.ReadArrayHeader(ref state);
        if (len < 1)
        {
            throw new MessagePackSerializationException("Empty expression array.");
        }

        var tag = (ExpressionType)buffer.ReadInt32();
        switch (tag)
        {
            case ExpressionType.Binary:
            {
                BinaryExpression? x = null;
                _binaryExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Block:
            {
                BlockExpression? x = null;
                _blockExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Conditional:
            {
                ConditionalExpression? x = null;
                _conditionalExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Constant:
            {
                ConstantExpression? x = null;
                _constantExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Default:
            {
                DefaultExpression? x = null;
                _defaultExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Goto:
            {
                GotoExpression? x = null;
                _gotoExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Invoke:
            {
                InvokeExpression? x = null;
                _invokeExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Label:
            {
                LabelExpression? x = null;
                _labelExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Lambda:
            {
                LambdaExpression? x = null;
                _lambdaExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.ListInit:
            {
                ListInitExpression? x = null;
                _listInitExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Loop:
            {
                LoopExpression? x = null;
                _loopExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.MemberAccess:
            {
                MemberExpression? x = null;
                _memberExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.MemberInit:
            {
                MemberInitExpression? x = null;
                _memberInitExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Call:
            {
                MethodCallExpression? x = null;
                _methodCallExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.NewArray:
            {
                NewArrayExpression? x = null;
                _newArrayExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.New:
            {
                NewExpression? x = null;
                _newExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Parameter:
            {
                ParameterExpression? x = null;
                _parameterExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Switch:
            {
                SwitchExpression? x = null;
                _switchExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Try:
            {
                TryExpression? x = null;
                _tryExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.TypeIs:
            {
                TypeBinaryExpression? x = null;
                _typeBinaryExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            case ExpressionType.Unary:
            {
                UnaryExpression? x = null;
                _unaryExpressionFormatter.Deserialize(ref buffer, ref state, ref x);
                value = x;
                break;
            }

            default:
                throw new MessagePackSerializationException($"Unknown expression type tag: {(int)tag}");
        }

        for (var i = 2; i < len; i++)
        {
            buffer.Skip();
        }

        state.Exit();
    }
}
