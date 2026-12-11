// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class ListInitExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, ListInitExpression?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, NewExpression?> _newExpressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, ElementInit?> _elementInitFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _newExpressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, NewExpression?>();
        _elementInitFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, ElementInit?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, ListInitExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _newExpressionFormatter.Serialize(ref buffer, ref state, value.NewExpression);
        FormatterHelpers.WriteElementInitList(ref buffer, ref state, _elementInitFormatter, value.Initializers);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref ListInitExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        NewExpression? newExpr = null;
        List<ElementInit> inits = [];

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _newExpressionFormatter.Deserialize(ref buffer, ref state, ref newExpr); break;
                case 1: inits = FormatterHelpers.ReadElementInitList(ref buffer, ref state, _elementInitFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new ListInitExpression { NewExpression = newExpr!, Initializers = inits };
    }
}
