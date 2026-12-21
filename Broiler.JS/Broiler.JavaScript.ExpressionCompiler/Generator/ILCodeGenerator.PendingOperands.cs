#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.ExpressionCompiler.Generator;

public partial class ILCodeGenerator
{
    // The types of the values that the expressions being emitted have left on the evaluation stack for an instruction that
    // is still to come: a call's target and the arguments before the one being visited, an array and the index an element
    // goes to, and so on. A visitor that visits an expression on top of such a value records the value first (Pend) and
    // drops its records (Unpend) before it emits the instruction that takes the values.
    //
    // The CLR enters a protected region only with an empty evaluation stack, and `leave` empties it. A try statement can
    // stand anywhere in an expression (an array pattern closes its iterator in one), so VisitTryCatchFinally stores these
    // values in locals ahead of the region and loads them again behind it. Nothing else reads the record, and an
    // expression with no try in it is emitted as if there were none.
    private readonly List<Type> pendingOperands = [];

    // An expression of type void leaves no value; its record keeps the count right.
    private void Pend(Type type) => pendingOperands.Add(type);

    private void Unpend(int count) => pendingOperands.RemoveRange(pendingOperands.Count - count, count);

    private void VisitPending(BExpression expression)
    {
        Visit(expression);
        Pend(expression.Type);
    }

    /// <summary>
    /// Stores the pending operands in locals and leaves the evaluation stack empty. Returns what
    /// <see cref="ReloadPendingOperands"/> needs, or null where nothing is pending.
    /// </summary>
    private (Type type, int local)[]? SpillPendingOperands()
    {
        var count = pendingOperands.Count;
        if (count == 0)
            return null;

        var spilled = new (Type type, int local)[count];
        for (var i = count - 1; i >= 0; i--)
        {
            var type = pendingOperands[i];
            if (type == typeof(void))
            {
                spilled[i] = (type, -1);
                continue;
            }

            // The caller's temporaries scope keeps the local from being handed out again before the reload.
            var local = tempVariables[type].LocalIndex;
            il.EmitSaveLocal(local);
            spilled[i] = (type, local);
        }

        pendingOperands.Clear();
        return spilled;
    }

    private void ReloadPendingOperands((Type type, int local)[]? spilled)
    {
        if (spilled == null)
            return;

        foreach (var (type, local) in spilled)
        {
            if (local >= 0)
                il.EmitLoadLocal(local);
            Pend(type);
        }
    }
}
