// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Remote.Linq.Expressions;

public sealed partial class SwitchCaseFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchCase?>
{
    private const int FieldCount = 2;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
        => _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, SwitchCase? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.Body);
        FormatterHelpers.WriteExpressionList(ref buffer, ref state, _expressionFormatter, value.TestValues);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref SwitchCase? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? body = null;
        List<Expression>? testVals = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref body); break;
                case 1: testVals = FormatterHelpers.ReadExpressionList(ref buffer, ref state, _expressionFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new SwitchCase { Body = body!, TestValues = testVals! };
    }
}
