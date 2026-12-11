// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Formatters;

using Aqua.TypeSystem;
using Remote.Linq.Expressions;

public sealed partial class SwitchExpressionFormatter<TWriteBuffer, TReadBuffer> : IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchExpression?>
{
    private const int FieldCount = 4;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, Expression?> _expressionFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, MethodInfo?> _methodFormatter = null!;
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, SwitchCase?> _switchCaseFormatter = null!;

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _expressionFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, Expression?>();
        _methodFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, MethodInfo?>();
        _switchCaseFormatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, SwitchCase?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, SwitchExpression? value)
    {
        if (value is null)
        {
            buffer.WriteNil();
            return;
        }

        state.Enter();
        buffer.WriteArrayHeader(FieldCount);
        _expressionFormatter.Serialize(ref buffer, ref state, value.SwitchValue);
        _methodFormatter.Serialize(ref buffer, ref state, value.Comparison);
        _expressionFormatter.Serialize(ref buffer, ref state, value.DefaultExpression);
        FormatterHelpers.WriteSwitchCaseList(ref buffer, ref state, _switchCaseFormatter, value.Cases);
        state.Exit();
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref SwitchExpression? value)
    {
        if (buffer.TryReadNil())
        {
            value = null;
            return;
        }

        Expression? switchVal = null;
        MethodInfo? comparison = null;
        Expression? defaultExpr = null;
        List<SwitchCase>? cases = null;

        state.Enter();
        var count = buffer.ReadArrayHeader(ref state);
        for (var i = 0; i < count; i++)
        {
            switch (i)
            {
                case 0: _expressionFormatter.Deserialize(ref buffer, ref state, ref switchVal); break;
                case 1: _methodFormatter.Deserialize(ref buffer, ref state, ref comparison); break;
                case 2: _expressionFormatter.Deserialize(ref buffer, ref state, ref defaultExpr); break;
                case 3: cases = FormatterHelpers.ReadSwitchCaseList(ref buffer, ref state, _switchCaseFormatter); break;
                default: buffer.Skip(); break;
            }
        }

        state.Exit();

        value = new SwitchExpression { SwitchValue = switchVal!, Comparison = comparison, DefaultExpression = defaultExpr, Cases = cases };
    }
}
