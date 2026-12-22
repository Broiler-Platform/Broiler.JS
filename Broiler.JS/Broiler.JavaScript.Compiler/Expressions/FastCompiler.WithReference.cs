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
// cannot stop there: it asks every open `with` object, also the ones outside the variable's scope. The same holds of the
// functions between the two whose direct evals may introduce the name.
partial class FastCompiler
{
    // What a reference names beyond the withCount innermost `with` objects: a variable a direct eval introduced in the
    // function that begins at OutermostEvalFunction or in one inside it (-1 where none of them holds a direct eval), else
    // the binding. Where the binding is a shadow inside all the `with` objects, it comes before them once its name is
    // introduced.
    private readonly record struct BeyondWiths(
        int WithCount,
        int OutermostEvalFunction,
        FastFunctionScope.VariableScope Binding,
        bool IsShadowInsideWiths = false);

    // False where the run-time lookup has to resolve the name: no `with` lies between, nor, with orEvals, a direct eval's
    // function; or the variable is not this compile's, or is one of a global object's or eval code's own.
    private bool TryResolveBeyondWiths(NameUse reference, out BeyondWiths resolved, bool orEvals = false)
    {
        resolved = default;
        if (reference.Name.Equals("arguments"))
            return TryResolveArgumentsBeyondWiths(reference, out resolved, orEvals);

        if (!NameReferenceOf(reference, out var answer)
            || (answer.FallbackKind != NameReferenceKind.Static && !IsHostArgumentName(reference))
            || !TryGetReferenceFacts(reference, out var facts)
            || !(answer.HasWithEntry || (orEvals && facts.HasSloppyDirectEvalEntry)))
        {
            return false;
        }

        var outermostEvalFunction = -1;
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            // A shadow stands for the variable further out where the eval has not introduced the name.
            if (current.TryGetOwnVariable(reference.Name, out var own) && own.CaptureExpression != null && !own.IsEvalShadow)
            {
                if (own.ReadExpression != null
                    || (current.IsProgramScope && (own.IsDeletable || (!own.IsLexical && !own.IsFunctionName && !IsHostArgumentName(reference)))))
                {
                    return false;
                }

                // Asked for its record of a variable of another function, as for every static reference.
                scope.Top.GetVariable(reference.Name, true);
                resolved = new BeyondWiths(facts.WithEntryCount, outermostEvalFunction, own);
                return true;
            }

            if (current.IsEvalShadowBoundary)
                outermostEvalFunction = current.Function.Code.Offset;
        }

        return false;
    }

    // `arguments` in an arrow whose variable environment may get one of its own: what a read takes is a shadow of that name
    // (TryGetArgumentsRoute), which knows itself whether an eval introduced the name, so only `delete` asks for the functions.
    private bool TryResolveArgumentsBeyondWiths(NameUse reference, out BeyondWiths resolved, bool orEvals)
    {
        resolved = default;
        if (!TryGetArgumentsRoute(reference, out var facts, out var binding) || (facts.WithEntryCount == 0 && !orEvals))
        {
            // An ordinary function's own, or a block's or an arrow body's, which only a `with` in the function lies before.
            if (withBoundaries.Count == 0
                || scope.Top.RootScope.Function == null
                || WithCountOf(reference) is not { } withCount
                || (withCount == 0 && !orEvals))
            {
                return false;
            }

            resolved = new BeyondWiths(withCount, -1, VisibleArgumentsBinding());
            return true;
        }

        var outermostEvalFunction = -1;
        for (var current = scope.Top; orEvals && current != null && !ReferenceEquals(current, current.RootScope); current = current.Parent)
        {
            if (current.IsEvalShadowBoundary)
                outermostEvalFunction = current.Function.Code.Offset;
        }

        resolved = new BeyondWiths(facts.WithEntryCount, outermostEvalFunction, binding, IsShadowInsideWiths: !facts.InnermostIsWith);
        return true;
    }

    // Such a reference resolved at run time, in temporaries that keep it while a right side or an operand's coercion runs.
    // They are taken when this is made, so it is made before that code is compiled.
    private sealed class WithReference : IDisposable
    {
        private readonly FastCompiler compiler;
        private readonly BeyondWiths resolved;
        private readonly FastFunctionScope.VariableScope evalVariable;

        // Where the binding is a shadow, whether an eval had introduced its name when the reference was resolved.
        private readonly FastFunctionScope.VariableScope isIntroduced;
        private readonly BExpression key;

        public WithReference(FastCompiler compiler, NameUse name, BeyondWiths resolved)
        {
            this.compiler = compiler;
            this.resolved = resolved;
            key = compiler.KeyOfName(name.Name);
            WithObject = compiler.scope.Top.GetTempVariable(typeof(JSObject));
            Variables = new Sequence<BParameterExpression> { WithObject.Variable };
            if (resolved.Binding.IsEvalShadow)
            {
                isIntroduced = compiler.scope.Top.GetTempVariable(typeof(bool));
                Variables.Add(isIntroduced.Variable);
            }

            if (resolved.OutermostEvalFunction < 0)
                return;

            evalVariable = compiler.scope.Top.GetTempVariable(typeof(JSVariable));
            Variables.Add(evalVariable.Variable);
        }

        public Sequence<BParameterExpression> Variables { get; }

        public FastFunctionScope.VariableScope WithObject { get; }

        private BExpression HasWithObject => BExpression.NotEqual(WithObject.Expression, BExpression.Constant(null, typeof(JSObject)));

        private BExpression HasEvalVariable => BExpression.NotEqual(evalVariable.Expression, BExpression.Constant(null, typeof(JSVariable)));

        public BExpression Resolve()
        {
            BExpression resolveWithObject = BExpression.Assign(WithObject.Expression, JSContextBuilder.ResolveWithObject(key, resolved.WithCount));
            if (isIntroduced != null)
            {
                resolveWithObject = BExpression.Block(
                    BExpression.Assign(isIntroduced.Expression, EvalShadowBuilder.CaptureReference(resolved.Binding.Variable)),
                    resolved.IsShadowInsideWiths
                        ? BExpression.Assign(
                            WithObject.Expression,
                            BExpression.Condition(
                                isIntroduced.Expression,
                                BExpression.Constant(null, typeof(JSObject)),
                                JSContextBuilder.ResolveWithObject(key, resolved.WithCount),
                                typeof(JSObject)))
                        : resolveWithObject);
            }

            return evalVariable == null
                ? resolveWithObject
                : BExpression.Block(
                    resolveWithObject,
                    BExpression.Assign(
                        evalVariable.Expression,
                        JSContextBuilder.ResolveDirectEvalVariable(key, resolved.OutermostEvalFunction)));
        }

        public BExpression Read(bool isStrict)
            => BExpression.Condition(
                HasWithObject,
                JSContextBuilder.GetWithObjectBindingValue(WithObject.Expression, key, isStrict),
                ReadVariable(),
                typeof(JSValue));

        // The read where no `with` object has the name.
        public BExpression ReadVariable()
            => isIntroduced != null
                ? EvalShadowBuilder.GetCaptured(resolved.Binding.Variable, isIntroduced.Expression)
                : evalVariable == null
                ? resolved.Binding.Expression
                : BExpression.Condition(
                    HasEvalVariable,
                    EvalShadowBuilder.GetValueChecked(evalVariable.Expression),
                    resolved.Binding.Expression,
                    typeof(JSValue));

        public BExpression Store(BExpression value)
        {
            var binding = resolved.Binding;
            var store = isIntroduced != null
                ? EvalShadowBuilder.SetCaptured(binding.Variable, isIntroduced.Expression, value)
                : BExpression.Block(
                    binding.IsLexical && binding.Variable.Type == typeof(JSVariable)
                        ? JSVariableBuilder.Assign(binding.Variable, value)
                        : AssignToVariable(binding, value),
                    value);
            return BExpression.Condition(
                HasWithObject,
                JSContextBuilder.AssignWithObjectIdentifier(WithObject.Expression, key, value, compiler.IsStrictMode),
                evalVariable == null
                    ? store
                    : BExpression.Condition(HasEvalVariable, EvalShadowBuilder.SetValue(evalVariable.Expression, value), store, typeof(JSValue)),
                typeof(JSValue));
        }

        public BExpression Delete()
            => BExpression.Condition(
                HasWithObject,
                JSValueBuilder.Delete(WithObject.Expression, key),
                evalVariable == null ? JSBooleanBuilder.False : JSContextBuilder.DeleteDirectEvalVariable(key, evalVariable.Expression),
                typeof(JSValue));

        public void Dispose()
        {
            WithObject.Dispose();
            isIntroduced?.Dispose();
            evalVariable?.Dispose();
        }
    }

    private BExpression ReadBeyondWiths(NameUse name, BeyondWiths resolved, bool isTypeof)
    {
        using var reference = new WithReference(this, name, resolved);
        return BExpression.Block(reference.Variables, reference.Resolve(), reference.Read(IsStrictMode && !isTypeof));
    }

    private BExpression DeleteBeyondWiths(NameUse name, BeyondWiths resolved)
    {
        using var reference = new WithReference(this, name, resolved);
        return BExpression.Block(reference.Variables, reference.Resolve(), reference.Delete());
    }

    private BExpression AssignBeyondWiths(NameUse name, BeyondWiths resolved, AstExpression right, TokenTypes assignmentOperator, string namedEvaluationName)
    {
        using var reference = new WithReference(this, name, resolved);
        using var value = scope.Top.GetTempVariable(typeof(JSValue));
        reference.Variables.Add(value.Variable);
        var isLogical = assignmentOperator is TokenTypes.AssignBooleanAnd or TokenTypes.AssignBooleanOr or TokenTypes.AssignCoalesce;
        var rightValue = Visit(right);
        if (namedEvaluationName != null)
            rightValue = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, rightValue, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
        else if (assignmentOperator == TokenTypes.Assign || isLogical)
            rightValue = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, rightValue, BExpression.Constant(""), BExpression.Constant(false));

        var statements = new Sequence<BExpression> { reference.Resolve() };
        if (assignmentOperator == TokenTypes.Assign)
        {
            statements.Add(BExpression.Assign(value.Expression, rightValue));
            statements.Add(reference.Store(value.Expression));
            return BExpression.Block(reference.Variables, statements);
        }

        statements.Add(BExpression.Assign(value.Expression, reference.Read(IsStrictMode)));
        if (!isLogical)
        {
            statements.Add(BExpression.Assign(
                value.Expression,
                BinaryOperation.Operation(value.Expression, rightValue, CompoundAssignmentToBinaryOperator(assignmentOperator))));
            statements.Add(reference.Store(value.Expression));
            return BExpression.Block(reference.Variables, statements);
        }

        var assigns = assignmentOperator switch
        {
            TokenTypes.AssignCoalesce => JSValueBuilder.IsNullOrUndefined(value.Expression),
            TokenTypes.AssignBooleanAnd => JSValueBuilder.BooleanValue(value.Expression),
            _ => BExpression.Not(JSValueBuilder.BooleanValue(value.Expression)),
        };
        statements.Add(BExpression.Condition(
            assigns,
            BExpression.Block(BExpression.Assign(value.Expression, rightValue), reference.Store(value.Expression)),
            value.Expression,
            typeof(JSValue)));
        return BExpression.Block(reference.Variables, statements);
    }

    private BExpression UpdateBeyondWiths(NameUse name, BeyondWiths resolved, bool isIncrement, bool isPrefix)
    {
        using var reference = new WithReference(this, name, resolved);
        using var current = scope.Top.GetTempVariable(typeof(JSValue));
        using var previous = isPrefix ? null : scope.Top.GetTempVariable(typeof(JSValue));
        reference.Variables.Add(current.Variable);
        var statements = new Sequence<BExpression>
        {
            reference.Resolve(),
            // Coerced to a Number or BigInt once: the postfix result is the coerced old value.
            BExpression.Assign(current.Expression, JSValueBuilder.ToNumeric(reference.Read(IsStrictMode)))
        };

        if (previous != null)
        {
            reference.Variables.Add(previous.Variable);
            statements.Add(BExpression.Assign(previous.Expression, current.Expression));
        }

        statements.Add(BExpression.Assign(
            current.Expression,
            isIncrement
                ? JSValueBuilder.Increment(current.Expression, ArithmeticOperandDiagnostics.UpdateTarget.GlobalOrWith)
                : JSValueBuilder.Decrement(current.Expression, ArithmeticOperandDiagnostics.UpdateTarget.GlobalOrWith)));
        statements.Add(reference.Store(current.Expression));
        statements.Add(previous?.Expression ?? current.Expression);
        return BExpression.Block(reference.Variables, statements);
    }

    // How many `with` objects a name declared here, or referenced, has between it and its binding; null where the model gives
    // no dynamic answer for it, or does not know of some, and every open one is asked.
    private int? WithCountOf(NameUse name)
    {
        if (NamesVariableBeyondCallersWith(name))
            return null;

        if (TryGetReferenceFacts(name, out var facts))
            return facts.WithEntryCount;

        return NameReferenceOf(name, out var answer) && answer.Kind == NameReferenceKind.Static ? 0 : null;
    }

    // Whether the name is a variable or function sloppy eval code declares at its top level, where the eval is called inside a
    // `with`. Such a variable belongs to the function that calls the eval, so the `with` object lies between the two, and the
    // run-time lookup finds which of them the name means (ECMA-262 19.2.1.3).
    private bool NamesVariableBeyondCallersWith(NameUse name)
    {
        if (!isEvalCodeInsideWith)
            return false;

        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (current.TryGetOwnVariable(name.Name, out var own) && own.CaptureExpression != null && !own.IsEvalShadow)
                return current.Function == null && own.IsDeletable && !own.IsLexical;
        }

        return false;
    }

    // A `var`'s name in a pattern or a `for` head, with its default or without, is resolved before its value is read (ECMA-262
    // 8.6.2, 8.6.3, 14.7.5.6). Adds that step and gives the temporary that keeps its `with` object, which the code of a default
    // must not reuse, so it is not released; gives null where no `with` object can have the name.
    private FastFunctionScope.VariableScope ResolveVarTarget(Sequence<BExpression> steps, AstExpression target)
        => ResolveVarTarget(steps, PatternOf(target));

    // Row SC1 (commit 5d): the same for a target of either tree.
    private FastFunctionScope.VariableScope ResolveVarTarget(Sequence<BExpression> steps, PatternUse target)
    {
        if (target.Kind == PatternKind.Default && target.IsAssignDefault)
            target = PatternTargetOf(target);

        if (target.Kind == PatternKind.Rest)
            target = PatternTargetOf(target);

        return target.Kind == PatternKind.Name ? ResolveVarTarget(steps, target.Name) : null;
    }

    private FastFunctionScope.VariableScope ResolveVarTarget(Sequence<BExpression> steps, NameUse id)
    {
        // Outside a `with` only eval code's own var can name a property of one: that the code calling the eval stands in. In
        // one, a variable of a function inside the `with` is inner to its object.
        if (withBoundaries.Count == 0
            ? !NamesVariableBeyondCallersWith(id)
            : TryGetStaticIdentifierVariable(id, out var variable) && variable != null)
        {
            return null;
        }

        var withObject = scope.Top.GetTempVariable(typeof(JSObject));
        steps.Add(BExpression.Assign(withObject.Expression, ResolveWithObject(id)));
        return withObject;
    }

    // Stores a `var`'s value where its name was resolved to; the value is a temporary.
    private BExpression StoreVar(FastFunctionScope.VariableScope withObject, BExpression key, FastFunctionScope.VariableScope variable, BExpression value)
        => BExpression.Condition(
            BExpression.NotEqual(withObject.Expression, BExpression.Constant(null, typeof(JSObject))),
            JSContextBuilder.AssignWithObjectIdentifier(withObject.Expression, key, value, IsStrictMode),
            AssignToVariable(variable, value),
            typeof(JSValue));

    private BExpression ResolveWithObject(NameUse name)
        => WithCountOf(name) is { } withCount
            ? JSContextBuilder.ResolveWithObject(KeyOfName(name.Name), withCount)
            : JSContextBuilder.ResolveWithObject(KeyOfName(name.Name));
}
