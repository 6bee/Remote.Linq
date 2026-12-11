// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.DynamicQuery;

/// <summary>Tagged-union formatter for <c>ConstantExpression.Value</c> — not registered in the factory.</summary>
/// <remarks>Tags: 0=Aqua fallback, 1=ConstantQueryArgument, 2=VariableQueryArgument,
/// 3=VariableQueryArgumentList, 4=SubstitutionValue, 5=QueryableResourceDescriptor.</remarks>
/// <typeparam name="TWriteBuffer">The write buffer type.</typeparam>
/// <typeparam name="TReadBuffer">The read buffer type.</typeparam>
public sealed partial class ConstantValueFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, object?>
{
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, object?> _objectFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ConstantQueryArgument?> _constantQueryArgumentFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, VariableQueryArgument?> _variableQueryArgumentFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, VariableQueryArgumentList?> _variableQueryArgumentListFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, SubstitutionValue?> _substitutionValueFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, QueryableResourceDescriptor?> _queryableResourceDescriptorFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _objectFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, object?>();
        _constantQueryArgumentFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ConstantQueryArgument?>();
        _variableQueryArgumentFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, VariableQueryArgument?>();
        _variableQueryArgumentListFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, VariableQueryArgumentList?>();
        _substitutionValueFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, SubstitutionValue?>();
        _queryableResourceDescriptorFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, QueryableResourceDescriptor?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, object? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(2);
        switch (value)
        {
            case ConstantQueryArgument cqa:
                buffer.WriteByte(1);
                _constantQueryArgumentFormatter.Serialize(ref buffer, ref state, cqa);
                break;
            case VariableQueryArgument vqa:
                buffer.WriteByte(2);
                _variableQueryArgumentFormatter.Serialize(ref buffer, ref state, vqa);
                break;
            case VariableQueryArgumentList vqal:
                buffer.WriteByte(3);
                _variableQueryArgumentListFormatter.Serialize(ref buffer, ref state, vqal);
                break;
            case SubstitutionValue sv:
                buffer.WriteByte(4);
                _substitutionValueFormatter.Serialize(ref buffer, ref state, sv);
                break;
            case QueryableResourceDescriptor qrd:
                buffer.WriteByte(5);
                _queryableResourceDescriptorFormatter.Serialize(ref buffer, ref state, qrd);
                break;
            default:
                buffer.WriteByte(0);
                _objectFormatter.Serialize(ref buffer, ref state, value);
                break;
        }

        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref object? value)
    {
        value = null;
        if (buffer.TryReadNil())
        {
            return;
        }

        state.Enter();
        var len = buffer.ReadArrayHeader(ref state);
        if (len > 0)
        {
            var tag = buffer.ReadByte();
            switch (tag)
            {
                case 0:
                    {
                        object? x = null;
                        _objectFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                case 1:
                    {
                        ConstantQueryArgument? x = null;
                        _constantQueryArgumentFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                case 2:
                    {
                        VariableQueryArgument? x = null;
                        _variableQueryArgumentFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                case 3:
                    {
                        VariableQueryArgumentList? x = null;
                        _variableQueryArgumentListFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                case 4:
                    {
                        SubstitutionValue? x = null;
                        _substitutionValueFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                case 5:
                    {
                        QueryableResourceDescriptor? x = null;
                        _queryableResourceDescriptorFormatter.Deserialize(ref buffer, ref state, ref x);
                        value = x;
                        break;
                    }

                default:
                    throw new MessagePackSerializationException($"Unknown constant value tag: {tag}");
            }

            for (var i = 2; i < len; i++)
            {
                buffer.Skip();
            }
        }

        state.Exit();
    }
}
