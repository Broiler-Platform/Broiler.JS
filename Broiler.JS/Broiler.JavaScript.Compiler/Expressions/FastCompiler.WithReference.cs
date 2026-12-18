using System;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.Utils;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

// A reference inside a `with` to a variable this compile holds. The model says how many `with` objects lie between the
// two, so only those are asked for the name, and where none has it the variable itself is used. The run-time lookup by name
// cannot stop there: it asks every open `with` object, also the ones outside the variable's scope.
partial class FastCompiler
{
    // The variable the reference names where none of the withCount innermost `with` objects has the name. False where the
    // run-time lookup has to resolve the name: no `with` lies between, the variable is not this compile's or is one of a
    // global object's or eval code's own, or a scope in between may gain the name from a direct eval.
    private bool TryResolveBeyondWiths(NameUse reference, out int withCount, out FastFunctionScope.VariableScope binding)
    {
        withCount = 0;
        binding = null;
        if (reference.Name.Equals("arguments")
            || !NameReferenceOf(reference, out var answer)
            || !answer.HasWithEntry
            || answer.FallbackKind != NameReferenceKind.Static
            || !TryGetReferenceFacts(reference, out var facts)
            || facts.HasSloppyDirectEvalEntry)
        {
            return false;
        }

        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (!current.TryGetOwnVariable(reference.Name, out var own) || own.Variable == null)
                continue;

            if (own.ReadExpression != null || own.IsDeletable || (current.Function == null && !own.IsLexical))
                return false;

            withCount = facts.WithEntryCount;
            binding = scope.Top.GetVariable(reference.Name, true);
            return binding != null;
        }

        return false;
    }

    private static BExpression HasWithObject(BExpression withObject)
        => BExpression.NotEqual(withObject, BExpression.Constant(null, typeof(JSObject)));

    private static BExpression StoreBeyondWiths(FastFunctionScope.VariableScope binding, BExpression value)
        => binding.IsLexical && binding.Variable?.Type == typeof(JSVariable)
            ? JSVariableBuilder.Assign(binding.Variable, value)
            : AssignToVariable(binding, value);

    private BExpression StoreReference(NameUse reference, BExpression withObject, FastFunctionScope.VariableScope binding, BExpression value)
        => BExpression.Condition(
            HasWithObject(withObject),
            JSContextBuilder.AssignWithObjectIdentifier(withObject, KeyOfName(reference.Name), value, IsStrictMode),
            BExpression.Block(StoreBeyondWiths(binding, value), value),
            typeof(JSValue));

    private BExpression ReadReference(NameUse reference, BExpression withObject, FastFunctionScope.VariableScope binding, bool isStrict)
        => BExpression.Condition(
            HasWithObject(withObject),
            JSContextBuilder.GetWithObjectBindingValue(withObject, KeyOfName(reference.Name), isStrict),
            binding.Expression,
            typeof(JSValue));

    private BExpression ReadBeyondWiths(NameUse reference, int withCount, FastFunctionScope.VariableScope binding, bool isTypeof)
    {
        using var withObject = scope.Top.GetTempVariable(typeof(JSObject));
        return BExpression.Block(
            withObject.Variable.AsSequence(),
            BExpression.Assign(withObject.Expression, JSContextBuilder.ResolveWithObject(KeyOfName(reference.Name), withCount)),
            ReadReference(reference, withObject.Expression, binding, IsStrictMode && !isTypeof));
    }

    // The reference is resolved before the right side runs, and both temporaries hold a value while it does, so they are
    // taken before it is compiled.
    private BExpression AssignBeyondWiths(
        NameUse reference,
        int withCount,
        FastFunctionScope.VariableScope binding,
        AstExpression right,
        TokenTypes assignmentOperator,
        string namedEvaluationName)
    {
        using var withObject = scope.Top.GetTempVariable(typeof(JSObject));
        using var value = scope.Top.GetTempVariable(typeof(JSValue));
        var isLogical = assignmentOperator is TokenTypes.AssignBooleanAnd or TokenTypes.AssignBooleanOr or TokenTypes.AssignCoalesce;
        var rightValue = Visit(right);
        if (namedEvaluationName != null)
            rightValue = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, rightValue, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
        else if (assignmentOperator == TokenTypes.Assign || isLogical)
            rightValue = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, rightValue, BExpression.Constant(""), BExpression.Constant(false));

        var variables = new Sequence<BParameterExpression> { withObject.Variable, value.Variable };
        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(withObject.Expression, JSContextBuilder.ResolveWithObject(KeyOfName(reference.Name), withCount))
        };
        var store = StoreReference(reference, withObject.Expression, binding, value.Expression);

        if (assignmentOperator == TokenTypes.Assign)
        {
            statements.Add(BExpression.Assign(value.Expression, rightValue));
            statements.Add(store);
            return BExpression.Block(variables, statements);
        }

        statements.Add(BExpression.Assign(value.Expression, ReadReference(reference, withObject.Expression, binding, IsStrictMode)));
        if (!isLogical)
        {
            statements.Add(BExpression.Assign(
                value.Expression,
                BinaryOperation.Operation(value.Expression, rightValue, CompoundAssignmentToBinaryOperator(assignmentOperator))));
            statements.Add(store);
            return BExpression.Block(variables, statements);
        }

        var assigns = assignmentOperator switch
        {
            TokenTypes.AssignCoalesce => JSValueBuilder.IsNullOrUndefined(value.Expression),
            TokenTypes.AssignBooleanAnd => JSValueBuilder.BooleanValue(value.Expression),
            _ => BExpression.Not(JSValueBuilder.BooleanValue(value.Expression)),
        };
        statements.Add(BExpression.Condition(
            assigns,
            BExpression.Block(BExpression.Assign(value.Expression, rightValue), store),
            value.Expression,
            typeof(JSValue)));
        return BExpression.Block(variables, statements);
    }

    private BExpression UpdateBeyondWiths(NameUse reference, int withCount, FastFunctionScope.VariableScope binding, bool isIncrement, bool isPrefix)
    {
        using var withObject = scope.Top.GetTempVariable(typeof(JSObject));
        using var current = scope.Top.GetTempVariable(typeof(JSValue));
        using var previous = isPrefix ? null : scope.Top.GetTempVariable(typeof(JSValue));
        var variables = new Sequence<BParameterExpression> { withObject.Variable, current.Variable };
        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(withObject.Expression, JSContextBuilder.ResolveWithObject(KeyOfName(reference.Name), withCount)),
            // Coerced to a Number or BigInt once: the postfix result is the coerced old value.
            BExpression.Assign(current.Expression, JSValueBuilder.ToNumeric(ReadReference(reference, withObject.Expression, binding, IsStrictMode)))
        };

        if (previous != null)
        {
            variables.Add(previous.Variable);
            statements.Add(BExpression.Assign(previous.Expression, current.Expression));
        }

        statements.Add(BExpression.Assign(
            current.Expression,
            isIncrement
                ? JSValueBuilder.Increment(current.Expression, ArithmeticOperandDiagnostics.UpdateTarget.GlobalOrWith)
                : JSValueBuilder.Decrement(current.Expression, ArithmeticOperandDiagnostics.UpdateTarget.GlobalOrWith)));
        statements.Add(StoreReference(reference, withObject.Expression, binding, current.Expression));
        statements.Add(previous?.Expression ?? current.Expression);
        return BExpression.Block(variables, statements);
    }

    private BExpression DeleteBeyondWiths(NameUse reference, int withCount)
    {
        using var withObject = scope.Top.GetTempVariable(typeof(JSObject));
        var key = KeyOfName(reference.Name);
        return BExpression.Block(
            withObject.Variable.AsSequence(),
            BExpression.Assign(withObject.Expression, JSContextBuilder.ResolveWithObject(key, withCount)),
            BExpression.Condition(
                HasWithObject(withObject.Expression),
                JSValueBuilder.Delete(withObject.Expression, key),
                JSBooleanBuilder.False,
                typeof(JSValue)));
    }

    // How many `with` objects a name declared here, or referenced, has between it and its binding; null where the model gives
    // no dynamic answer for it, and every open one is asked.
    private int? WithCountOf(NameUse name)
        => TryGetReferenceFacts(name, out var facts) ? facts.WithEntryCount : null;

    private BExpression ResolveWithObject(NameUse name)
        => WithCountOf(name) is { } withCount
            ? JSContextBuilder.ResolveWithObject(KeyOfName(name.Name), withCount)
            : JSContextBuilder.ResolveWithObject(KeyOfName(name.Name));
}
