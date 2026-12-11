// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class ElementInitFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ElementInit?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodInfo?> _methodFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _methodFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodInfo?>();
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ElementInit? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _methodFormatter.Serialize(ref buffer, ref state, value.AddMethod);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.Arguments);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ElementInit? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        MethodInfo? addMethod = null;
        List<Expression>? args = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _methodFormatter.Deserialize(ref buffer, ref state, ref addMethod); break;
                case 1: args = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ElementInit { AddMethod = addMethod!, Arguments = args! };
    }
}
