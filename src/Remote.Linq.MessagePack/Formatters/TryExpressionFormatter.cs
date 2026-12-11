// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class TryExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, TryExpression?>
{
    private const int FieldCount = 5;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, CatchBlock?> _catchBlockFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, TypeInfo?> _typeInfoFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _catchBlockFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, CatchBlock?>();
        _typeInfoFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, TypeInfo?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, TryExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Body);
        FormatterHelpers.WriteCatchBlockList(ref buffer, ref state, _catchBlockFormatter, value.Handlers);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Finally);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Fault);
        _typeInfoFormatter.Serialize(ref buffer, ref state, value.Type);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref TryExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? body = null;
        List<CatchBlock>? handlers = null;
        Expression? @finally = null;
        Expression? fault = null;
        TypeInfo? type = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref body); break;
                case 1: handlers = FormatterHelpers.ReadCatchBlockList(ref buffer, ref state, _catchBlockFormatter); break;
                case 2: _expressionFormatter.Deserialize(ref buffer, ref state, ref @finally); break;
                case 3: _expressionFormatter.Deserialize(ref buffer, ref state, ref fault); break;
                case 4: _typeInfoFormatter.Deserialize(ref buffer, ref state, ref type); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new TryExpression { Body = body!, Handlers = handlers, Finally = @finally, Fault = fault, Type = type! };
    }
}
