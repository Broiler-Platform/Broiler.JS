using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.Utils;
using Broiler.JavaScript.Runtime;
using System;
using System.Reflection;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static readonly MethodInfo RequireObjectCoercibleMethod = typeof(JSObjectStatic)
        .InternalMethod(nameof(JSObjectStatic.RequireObjectCoercible), typeof(JSValue))
        ?? throw new InvalidOperationException("JSObjectStatic.RequireObjectCoercible(JSValue) not found");
    private static readonly MethodInfo CloseIteratorMethod = typeof(FastCompiler)
        .GetMethod(nameof(CloseIterator), BindingFlags.NonPublic | BindingFlags.Static, [typeof(IReturnableEnumerator)])
        ?? throw new InvalidOperationException("FastCompiler.CloseIterator(IReturnableEnumerator) not found");
    private static readonly MethodInfo CloseIteratorIgnoringErrorsMethod = typeof(FastCompiler)
        .GetMethod(nameof(CloseIteratorIgnoringErrors), BindingFlags.NonPublic | BindingFlags.Static, [typeof(IReturnableEnumerator)])
        ?? throw new InvalidOperationException("FastCompiler.CloseIteratorIgnoringErrors(IReturnableEnumerator) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForDestructuringMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForDestructuring), [typeof(JSValue), typeof(string), typeof(bool)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForDestructuring(JSValue, string, bool) not found");
    private static readonly MethodInfo NormalizePropertyKeyMethod = typeof(JSValue)
        .GetMethod("NormalizePropertyKey", BindingFlags.NonPublic | BindingFlags.Static, [typeof(JSValue)])
        ?? throw new InvalidOperationException("JSValue.NormalizePropertyKey(JSValue) not found");

    private static readonly MethodInfo ThrowInvalidAssignmentReferenceMethod = typeof(FastCompiler)
        .GetMethod(nameof(ThrowInvalidAssignmentReference), BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("FastCompiler.ThrowInvalidAssignmentReference() not found");

    private static JSValue ThrowInvalidAssignmentReference() =>
        throw JSEngine.NewReferenceError("Invalid left-hand side in assignment");


    private static void CloseIterator(IReturnableEnumerator returnable)
    {
        returnable?.Return();
    }

    private static void CloseIteratorIgnoringErrors(IReturnableEnumerator returnable)
    {
        try
        {
            returnable?.Return();
        }
        catch
        {
        }
    }

    /// <summary>
    /// One-shot hint set by a statement position (an ExpressionStatement, or a `for` update
    /// clause) whose expression IS this assignment: its value is thrown away, so a numeric
    /// local's store can stay an unboxed double. Read and cleared at the top of
    /// <see cref="VisitAssignmentExpression"/>, before any subexpression is visited, so a
    /// nested assignment (`a = (b = 1)`) never inherits it.
    /// </summary>
    private bool discardAssignmentResult;

    /// <summary>
    /// Gives a numeric local's store the type its consumer expects.
    /// </summary>
    /// <remarks>
    /// A scalar-replaced numeric local lives in a raw <c>double</c>, so assigning to it
    /// produces a <c>double</c>-typed expression. In statement position that is the whole
    /// point — no boxing on the hot path. But an assignment is an expression, and its value
    /// is the assigned value: `var r = (n = 5)`, `f(n = 5)`, `return (n = 5)` and
    /// `if ((n = 5))` all consume it. Handing those a raw double produced a method the CLR
    /// rejected outright — `System.InvalidProgramException` at the first call, or a
    /// NullReferenceException where the mismatch reached a null local instead. Box the
    /// result, and only the result, exactly as InternalVisitUpdateExpression does for
    /// `++`/`--`. Non-numeric bindings already yield a JSValue and pass through untouched.
    /// </remarks>
    private static BExpression NumericStoreResult(BExpression store, bool discardResult)
        => discardResult || store.Type != typeof(double) ? store : JSNumberBuilder.New(store, NumberBoxingConversionSite.AssignmentResult);

    // An assignment to a target read from either tree.
    private BExpression VisitAssignmentExpression(TargetUse target, TokenTypes assignmentOperator, AstExpression right)
    {
        var left = target.Node;

        // Consume the statement-position hint first: everything below may visit a
        // subexpression, and a nested assignment must see it cleared.
        var discardResult = discardAssignmentResult;
        discardAssignmentResult = false;

        // A function call (or other invalid reference) used as an assignment
        // target is a runtime ReferenceError. The target is still evaluated for
        // its side effects, but the right-hand side is not, matching the
        // behaviour already used for update expressions such as `f()++`.
        if (target.Kind == TargetKind.Call)
        {
            return BExpression.Block(
                Visit(left),
                BExpression.Call(null, ThrowInvalidAssignmentReferenceMethod));
        }

        switch (target.Kind)
        {
            case TargetKind.Pattern:
                // Row SC1 (commit 5d; answer 177a): a target of the library's tree is destructured from the library's pattern.
                return CreateAssignment(target.SharedPattern != null ? SharedPatternOf(target.SharedPattern, left) : PatternOf(left), Visit(right),
                    suppressAnonymousFunctionNameInference: true);

            case TargetKind.Name:
                // `this` is a ThisExpression, not a binding: assigning to it (`this = x`,
                // `this += x`) is always an early SyntaxError, in sloppy mode too. The
                // parser surfaces it as an identifier named "this", so reject it here
                // rather than silently writing to the captured this-binding.
                if (target.Name.Name.Equals("this"))
                    throw new FastParseException(left.Start, "Invalid left-hand side in assignment");
                left.VerifyIdentifierForUpdate(IsStrictMode);
                break;
        }


        // we need to rewrite left side if it is computed expression with member assignment...
        if (assignmentOperator != TokenTypes.Assign && target.Kind == TargetKind.Member)
        {
            var mem = target.Member;
            var isSuperCompound = mem.IsSuper;
            using var objectTemp = scope.Top.GetTempVariable(typeof(JSValue));

            if (isSuperCompound)
            {
                // `super[key] op= rhs` / `super.x op= rhs`: build a single
                // SuperProperty Reference. GetSuperBase is resolved (and captured)
                // before ToPropertyKey, and the captured base plus the converted
                // key drive both the read and the write. Resolving this as an
                // ordinary member would drop the super base and operate on `this`,
                // reading/writing the wrong object.
                using var superBaseTemp = scope.Top.GetTempVariable(typeof(JSValue));

                if (mem.Computed)
                {
                    using var propertyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                    using var keyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                    var leftExp = JSValueBuilder.Index(objectTemp.Expression, superBaseTemp.Expression, keyTemp.Expression);
                    return BExpression.Block(
                        BExpression.Assign(objectTemp.Expression, Visit(mem.Object)),
                        BExpression.Assign(propertyTemp.Expression, Visit(mem.Key.Node)),
                        BExpression.Assign(superBaseTemp.Expression, scope.Top.Super),
                        BExpression.Assign(keyTemp.Expression, BExpression.Call(null, NormalizePropertyKeyMethod, propertyTemp.Expression)),
                        Assign(leftExp, right, assignmentOperator));
                }

                var superLeftExp = JSValueBuilder.Index(objectTemp.Expression, superBaseTemp.Expression, PropertyKey(mem.Key));
                return BExpression.Block(
                    BExpression.Assign(objectTemp.Expression, Visit(mem.Object)),
                    BExpression.Assign(superBaseTemp.Expression, scope.Top.Super),
                    Assign(superLeftExp, right, assignmentOperator));
            }

            if (mem.Computed)
            {
                using var propertyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                using var keyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                var leftExp = JSValueBuilder.Index(objectTemp.Expression, keyTemp.Expression);
                return BExpression.Block(
                    BExpression.Assign(objectTemp.Expression, Visit(mem.Object)),
                    BExpression.Assign(propertyTemp.Expression, Visit(mem.Key.Node)),
                    BExpression.Call(null, RequireObjectCoercibleMethod, objectTemp.Expression),
                    BExpression.Assign(keyTemp.Expression, BExpression.Call(null, NormalizePropertyKeyMethod, propertyTemp.Expression)),
                    Assign(leftExp, right, assignmentOperator));
            }

            // `obj.name op= rhs` on a constant key takes both inline caches, the same way
            // `obj.name++` does (item 2-4). The base is already evaluated once into objectTemp
            // above, which is the only thing the read and the write have to agree on.
            var cachedKey = IsArithmeticCompoundAssignment(assignmentOperator)
                ? TryCreateCachedUpdateKey(mem)
                : null;
            if (cachedKey != null)
            {
                return BExpression.Block(
                    BExpression.Assign(objectTemp.Expression, Visit(mem.Object)),
                    CachedCompoundAssign(objectTemp.Expression, cachedKey, right, assignmentOperator, mem));
            }

            var memberExp = CreateMemberExpression(objectTemp.Expression, mem.Key);
            return BExpression.Block(
                BExpression.Assign(objectTemp.Expression, Visit(mem.Object)),
                Assign(memberExp, right, assignmentOperator));
        }

        if (target.Kind == TargetKind.Name)
        {
            var identifier = target.Name;
            // Row NE1 (commit 3f; answers 131a, 132a and 148a): the name the model's named evaluation passes the right
            // side of an `=` or a logical assignment to this identifier, through its parentheses; null for a compound
            // operator, a parenthesised target and a right side that is no anonymous definition.
            var namedEvaluationName = assignmentOperator is TokenTypes.Assign or TokenTypes.AssignBooleanAnd or TokenTypes.AssignBooleanOr or TokenTypes.AssignCoalesce
                ? NamedEvaluationNameOf(right)
                : null;

            // Row RS2 (commit 3a; design-3a 3.3 and 3.5 item 5): an assignment to `arguments` the model answers Dynamic
            // writes through the binding the read takes (TryGetArgumentsRoute): the holder's own binding, or the eval shadow
            // at an arrow's boundary, each forwarding the write outward until it is initialised. Where a `with` lies between,
            // its object is asked first (TryResolveBeyondWiths below).
            if (identifier.Name.Equals("arguments")
                && TryGetArgumentsRoute(identifier, out var argumentsTargetFacts, out var argumentsTarget)
                && argumentsTargetFacts.WithEntryCount == 0)
                return ShadowAssign(argumentsTarget, identifier, right, assignmentOperator, namedEvaluationName);

            // A name that resolves outside a sloppy parameter-eval function is routed
            // through an EvalShadowVariable: writes go through SetValue so they forward
            // to the outer binding until the eval introduces the var.
            if (TryResolveEvalShadow(identifier, out var shadowVariable))
                return ShadowAssign(shadowVariable, identifier, right, assignmentOperator, namedEvaluationName);

            if (TryResolveBeyondWiths(identifier, out var beyondWiths))
                return AssignBeyondWiths(identifier, beyondWiths, right, assignmentOperator, namedEvaluationName);

            MakeArgumentsBindingFor(identifier);

            if (!TryGetStaticIdentifierVariable(identifier, out var variable) || variable == null)
            {
                if (assignmentOperator == TokenTypes.Assign && namedEvaluationName == null)
                {
                    var initExpr = Visit(right);
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                    return AssignIdentifier(identifier, initExpr);
                }
                return AssignIdentifier(identifier, right, assignmentOperator, namedEvaluationName);
            }

            if (assignmentOperator == TokenTypes.Assign && variable.IsLexical && variable.Variable?.Type == typeof(JSVariable))
            {
                var initExpr = Visit(right);
                if (namedEvaluationName == null)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else
                    // NamedEvaluation names the function with the model's name (row NE1) here
                    // rather than relying on the binding setter: a read-only binding (a
                    // named function expression's own name, `namedLambda = function(){}`)
                    // rejects the write, so the setter never runs — yet the assignment's
                    // value must still be the named function (test262
                    // sm/Function/function-name-assignment). For a writable binding named after the source
                    // binding this equals the setter's own inference.
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
                return JSVariableBuilder.Assign(variable.Variable, initExpr);
            }

            if (assignmentOperator == TokenTypes.Assign)
            {
                // `x = <numeric>` into a numeric local: keep the right-hand side unboxed all
                // the way into storage. Visiting it generically would box the value and then
                // immediately unbox it again, which is one allocation per execution.
                if (variable.NumericStorage != null)
                {
                    var (_, isNativeNumber, nativeRight) = ToNativeExpression(right);
                    if (isNativeNumber)
                        return NumericStoreResult(BExpression.Assign(variable.NumericStorage, nativeRight), discardResult);
                }

                // Item 3-1's raw arm: a guarded tree storing into a speculative local writes the
                // raw half and the flag itself, so no root box is minted for the very store the
                // widening was selected to remove. Statement position only — in expression
                // position the assignment's value is consumed and there is no JSValue to hand
                // back, which is the same line NumericStoreResult draws.
                if (discardResult
                    && TryCreateSpeculativeTreeStore(variable, right) is { } speculativeTreeStore)
                {
                    return speculativeTreeStore;
                }

                // The destination may ALREADY have raw double storage: the numeric tier admitted
                // it on the whole-function proof, and we are here only because the static prover
                // above could not type this particular right-hand side. AssignToVariable then
                // unboxes whatever it is handed, so a guarded tree's root box is minted and
                // discarded in consecutive instructions — counted apart, because that is a seam
                // to close rather than a tier to widen (item 3-1, `0106`).
                var initExpr = VisitConsumedBy(
                    UseOf(right),
                    variable.NumericStorage != null
                        ? NumberBoxingConversionSite.GuardedTreeRootIntoNumericLocal
                        : NumberBoxingConversionSite.GuardedTreeRootIntoLocal,
                    MissFor(identifier.Name.Value));
                if (namedEvaluationName == null)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else if (!IsDestructuringAssignmentExpression(right))
                    // NamedEvaluation with the model's name (row NE1; see the lexical branch above):
                    // a read-only binding such as a named function expression's own name rejects
                    // the write, so name the function here rather than via the assignment setter.
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
                if (IsDestructuringAssignmentExpression(right))
                    return AssignMaterializedValue(variable.Expression, initExpr);
                return NumericStoreResult(AssignToVariable(variable, initExpr), discardResult);
            }

            // Answer 198a (commit 8b): a short-circuit assignment (`||=` / `&&=` / `??=`) names its value only where the
            // right side is an anonymous function definition and the target an unparenthesised name, as a plain `=` does.
            // The JSVariable setter would otherwise infer the variable's name for any unnamed function, that of
            // `x ??= (0, () => {})` among them, so clear the placeholder to "" as part of evaluating the RHS (which only
            // runs when the assignment is actually performed). Plain `=` is handled above.
            if (namedEvaluationName == null
                && variable.NumericStorage == null
                && MayBeUnnamedFunction(right)
                && assignmentOperator is TokenTypes.AssignBooleanOr or TokenTypes.AssignBooleanAnd or TokenTypes.AssignCoalesce)
            {
                var suppressedRight = WithoutInferredName(Visit(right));
                // Item 3-8a: the binding is not an assignable JSValue while its raw half is live,
                // so the slot is materialized, written in place, and the halves resynchronized.
                if (variable.SpeculativeNumericFlag != null)
                    return ThroughSpeculativeSlot(variable,
                        slot => BinaryOperation.Assign(slot, suppressedRight, assignmentOperator));

                return BinaryOperation.Assign(variable.Expression, suppressedRight, assignmentOperator);
            }

            // Row NE1 (commit 3f; answers 131a and 148a): a logical assignment to an unparenthesised name passes the
            // model's name to an anonymous right side, named explicitly as part of evaluating it (which runs only when
            // the assignment is performed), in the parenthesised arm's form, so that a store that infers no name (an
            // eval code's root variable, a plain local or parameter) still names it. A numeric local holds only
            // numbers, so no definition reaches the numeric arm below.
            if (namedEvaluationName != null)
            {
                var namedRight = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                    Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
                if (variable.SpeculativeNumericFlag != null)
                    return ThroughSpeculativeSlot(variable,
                        slot => BinaryOperation.Assign(slot, namedRight, assignmentOperator));

                return BinaryOperation.Assign(variable.Expression, namedRight, assignmentOperator);
            }

            // `x op= v` on a numeric local: the store targets the raw double.
            // BinaryOperation.Assign would write through the binding's boxing read.
            if (variable.NumericStorage != null)
                return NumericStoreResult(
                    CreateNumericCompoundAssignment(variable, right, assignmentOperator), discardResult);

            if (variable.SpeculativeNumericFlag != null)
                return ThroughSpeculativeSlot(variable, slot => Assign(slot, right, assignmentOperator));

            return Assign(variable.Expression, right, assignmentOperator, NumberBoxingConversionSite.GuardedTreeRootIntoLocal, MissFor(identifier.Name.Value));
        }

        // A `super[key]` assignment target must be an assignable super-index expression.
        // VisitMemberExpression spills the key into a temp (and returns a Block) so a READ
        // observes the spec key-before-GetSuperBase order; a Block is not assignable, so
        // build the index node directly here for the write path. (The write path already
        // evaluates the key as part of the index target, so the spilling reorder is not
        // needed to make the existing super-assignment tests pass.)
        if (target.Kind == TargetKind.Member && target.Member is { Computed: true, IsSuper: true } superMember)
        {
            var superTarget = JSValueBuilder.Index(
                scope.Top.ThisExpression, scope.Top.Super, VisitExpression(superMember.Key.Node), superMember.Coalesce);
            return Assign(superTarget, right, assignmentOperator);
        }

        // Identifiers, member expressions, array/object patterns and call expressions
        // are handled above. Any other left-hand side (a literal, `this`, a
        // binary/conditional/sequence expression, a function/arrow, ...) has an invalid
        // AssignmentTargetType, which is an early SyntaxError. Without this guard the
        // target lowers to an Expression.Assign onto a non-assignable node, which the IL
        // backend rejects with a leaked CLR NotImplementedException / InvalidProgramException.
        if (target.Kind != TargetKind.Member)
            throw new FastParseException(left.Start, "Invalid left-hand side in assignment");

        var simpleMember = target.Member;

        // A simple `obj.name = value` goes through the store inline cache; anything the cache
        // cannot key (a computed or private key, super, an optional chain) keeps the ordinary
        // assignable index reference. A compound assignment never reaches here — it returned
        // above, where the target has to stay assignable because it is read as well as written.
        if (assignmentOperator == TokenTypes.Assign
            && TryCreateCachedMemberStore(simpleMember, () => VisitConsumedBy(UseOf(right), NumberBoxingConversionSite.GuardedTreeRootIntoProperty)) is { } cachedStore)
        {
            return cachedStore;
        }

        // Item 3-0's write half: `a[i] = v` with `i` held unboxed writes through the raw double
        // instead of boxing a JSNumber to name the slot. A plain assignment only — a compound
        // one has to keep an assignable target because it is read as well as written.
        if (assignmentOperator == TokenTypes.Assign
            && TryCreateNumericIndexStore(simpleMember, () => VisitConsumedBy(UseOf(right), NumberBoxingConversionSite.GuardedTreeRootIntoElement)) is { } numericStore)
        {
            return numericStore;
        }

        return Assign(
            CreateMemberAssignmentTarget(simpleMember),
            right,
            assignmentOperator,
            simpleMember.Computed
                ? NumberBoxingConversionSite.GuardedTreeRootIntoElement
                : NumberBoxingConversionSite.GuardedTreeRootIntoProperty);
    }

    // A value that a store must not name: an unnamed function keeps the empty name (answer 198a).
    private static BExpression WithoutInferredName(BExpression value)
        => BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, value, BExpression.Constant(""), BExpression.Constant(false));

    // Whether an expression's value can be a function no evaluation has named. A literal's, a unary operator's and a new
    // array's or object's cannot.
    private static bool MayBeUnnamedFunction(AstExpression expression) => expression is not
        (AstLiteral or AstTemplateExpression or AstUnaryExpression or AstArrayExpression or AstObjectLiteral);

    // Compiles an assignment whose target is an EvalShadowVariable. Reads/writes use
    // GetValue/SetValue (the binding may forward to its outer binding), so the target
    // cannot be used as an ordinary assignable expression. Row NE1 (commit 3f; answers 131a and 148a):
    // namedEvaluationName is the name the model's named evaluation passes the right side, or null.
    private BExpression ShadowAssign(FastFunctionScope.VariableScope shadow, NameUse identifier, AstExpression right, TokenTypes assignmentOperator, string namedEvaluationName)
    {
        var target = shadow.Variable;

        if (assignmentOperator == TokenTypes.Assign)
        {
            // A simple assignment resolves its target Reference once, BEFORE the RHS
            // runs, and the write uses that same Reference even if a direct eval in
            // the RHS introduces a more local binding (§13.15.2 / S11.13.1_A6):
            // `x = (eval("var x"), 1)` must write to the outer binding the reference
            // observed, not the eval-introduced local. Capture which binding the
            // shadow forwards to first, then evaluate the RHS, then write through the
            // captured reference.
            var simpleReferenceTemp = scope.Top.GetTempVariable(typeof(bool));
            var simpleCaptureReference = BExpression.Assign(simpleReferenceTemp.Expression, EvalShadowBuilder.CaptureReference(target));
            var initExpr = Visit(right);
            if (namedEvaluationName == null)
                initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(identifier.Name.Value), BExpression.Constant(false));
            else
                // Row NE1 (commit 3f): named explicitly, so that the name does not depend on the forwarded write's
                // store.
                initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
            var simpleResult = BExpression.Block(
                simpleReferenceTemp.Variable.AsSequence(),
                simpleCaptureReference,
                EvalShadowBuilder.SetCaptured(target, simpleReferenceTemp.Expression, initExpr));
            simpleReferenceTemp.Dispose();
            return simpleResult;
        }

        // A compound assignment resolves its target Reference once, before the RHS
        // runs. Capture which binding the shadow's read observes so a direct eval in
        // the RHS that introduces a local var cannot redirect the write (§13.15.2).
        var referenceTemp = scope.Top.GetTempVariable(typeof(bool));
        var captureReference = BExpression.Assign(referenceTemp.Expression, EvalShadowBuilder.CaptureReference(target));
        var current = EvalShadowBuilder.GetCaptured(target, referenceTemp.Expression);

        switch (assignmentOperator)
        {
            case TokenTypes.AssignCoalesce:
            case TokenTypes.AssignBooleanAnd:
            case TokenTypes.AssignBooleanOr:
            {
                using var currentTemp = scope.Top.GetTempVariable(typeof(JSValue));
                var condition = assignmentOperator switch
                {
                    TokenTypes.AssignCoalesce => JSValueBuilder.IsNullOrUndefined(currentTemp.Expression),
                    TokenTypes.AssignBooleanAnd => JSValueBuilder.BooleanValue(currentTemp.Expression),
                    _ => BExpression.Not(JSValueBuilder.BooleanValue(currentTemp.Expression)),
                };
                // Row NE1 (commit 3f): the right side named explicitly where the model passes a name.
                var logical = BExpression.Block(
                    new Sequence<BParameterExpression> { referenceTemp.Variable, currentTemp.Variable },
                    captureReference,
                    BExpression.Assign(currentTemp.Expression, current),
                    BExpression.Condition(
                        condition,
                        EvalShadowBuilder.SetCaptured(target, referenceTemp.Expression, namedEvaluationName == null
                            ? WithoutInferredName(Visit(right))
                            : BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                                Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true))),
                        currentTemp.Expression,
                        typeof(JSValue)));
                referenceTemp.Dispose();
                return logical;
            }
        }

        var rhs = Visit(right);
        var computed = BinaryOperation.Operation(current, rhs, CompoundAssignmentToBinaryOperator(assignmentOperator));
        var result = BExpression.Block(
            referenceTemp.Variable.AsSequence(),
            captureReference,
            EvalShadowBuilder.SetCaptured(target, referenceTemp.Expression, computed));
        referenceTemp.Dispose();
        return result;
    }

    /// <summary>
    /// Whether this compound assignment always reads, computes and writes — as opposed to the
    /// three logical forms, which short-circuit and may not write at all.
    /// </summary>
    /// <remarks>
    /// Exactly the set <see cref="CompoundAssignmentToBinaryOperator"/> maps; it throws for
    /// `&amp;&amp;=`, `||=` and `??=`, whose semantics are a conditional around the write rather
    /// than an operator applied to it. Those keep the ordinary assignable reference: they are
    /// rare in a hot loop, and the part a cache would have to preserve is the part that makes
    /// them different.
    /// </remarks>
    private static bool IsArithmeticCompoundAssignment(TokenTypes assignmentOperator) => assignmentOperator
        is TokenTypes.AssignAdd
        or TokenTypes.AssignSubtract
        or TokenTypes.AssignMultiply
        or TokenTypes.AssignDivide
        or TokenTypes.AssignMod
        or TokenTypes.AssignBitwideAnd
        or TokenTypes.AssignBitwideOr
        or TokenTypes.AssignXor
        or TokenTypes.AssignLeftShift
        or TokenTypes.AssignRightShift
        or TokenTypes.AssignUnsignedRightShift
        or TokenTypes.AssignPower;

    /// <summary>
    /// Emits `target[key] op= rhs` as a cached read, the operator, and a cached write.
    /// </summary>
    /// <remarks>
    /// The order §13.15.2 requires is the order this builds: the base is already in a temp, the
    /// old value is read, then the right-hand side is evaluated, then the operator is applied,
    /// then the result is written. `CachedStore` takes the computed value as its last argument,
    /// so the read stays inside it and cannot float past the right-hand side.
    /// <para>
    /// The `+= &lt;literal&gt;` shapes keep the specialized helpers <see cref="Assign"/> uses for
    /// them; the only difference here is which expression supplies the old value and which
    /// performs the write.
    /// </para>
    /// </remarks>
    /// <param name="member">
    /// The access being compounded, so both emitted sites can be described against its source
    /// text — a nullish base fails on the READ here, before the operator or the write
    /// (<see cref="NullishAccess"/>).
    /// </param>
    private BExpression CachedCompoundAssign(
        BExpression target,
        BExpression key,
        AstExpression right,
        TokenTypes assignmentOperator,
        in MemberUse member)
    {
        var access = AccessCodeOf(member);
        var property = member.Key.PropertyText;
        var read = JSValueBuilder.CachedIndex(target, key, in access, in property);

        BExpression computed = null;
        if (assignmentOperator == TokenTypes.AssignAdd && right.Type == FastNodeType.Literal && right is AstLiteral literal)
        {
            if (literal.TokenType == TokenTypes.String)
                computed = JSValueBuilder.AddString(read, BExpression.Constant(literal.StringValue));
            else if (literal.TokenType == TokenTypes.Number)
                computed = JSValueBuilder.AddDouble(read, BExpression.Constant(literal.NumericValue));
        }

        computed ??= BinaryOperation.Operation(
            read,
            Visit(right),
            CompoundAssignmentToBinaryOperator(assignmentOperator));

        return JSValueBuilder.CachedStore(target, key, computed, in access, in property);
    }

    private static TokenTypes CompoundAssignmentToBinaryOperator(TokenTypes assignmentOperator) => assignmentOperator switch
    {
        TokenTypes.AssignAdd => TokenTypes.Plus,
        TokenTypes.AssignSubtract => TokenTypes.Minus,
        TokenTypes.AssignMultiply => TokenTypes.Multiply,
        TokenTypes.AssignDivide => TokenTypes.Divide,
        TokenTypes.AssignMod => TokenTypes.Mod,
        TokenTypes.AssignBitwideAnd => TokenTypes.BitwiseAnd,
        TokenTypes.AssignBitwideOr => TokenTypes.BitwiseOr,
        TokenTypes.AssignXor => TokenTypes.Xor,
        TokenTypes.AssignLeftShift => TokenTypes.LeftShift,
        TokenTypes.AssignRightShift => TokenTypes.RightShift,
        TokenTypes.AssignUnsignedRightShift => TokenTypes.UnsignedRightShift,
        TokenTypes.AssignPower => TokenTypes.Power,
        _ => throw new NotSupportedException($"Unsupported compound assignment {assignmentOperator}"),
    };

    // Row NE1 (commit 3f; answers 131a and 148a): namedEvaluationName is the name the model's named evaluation passes
    // the right side, which the caller gives for `=` and the logical operators only, or null.
    private BExpression AssignIdentifier(NameUse identifier, AstExpression right, TokenTypes assignmentOperator, string namedEvaluationName)
    {
        if (assignmentOperator == TokenTypes.Assign)
        {
            var value = Visit(right);
            // NamedEvaluation: `target = function(){}` where `target` is an
            // IdentifierReference resolved dynamically (e.g. through a `with` scope, or a
            // global binding with no static slot) still infers the anonymous function's
            // name from the target identifier. The static-binding path names it via the
            // JSVariable setter; the dynamic path has no setter to do so, so name it here
            // (test262 sm/Function/function-name-assignment). The caller only routes a
            // non-parenthesized anonymous RHS to this overload, with the model's name (row NE1).
            if (namedEvaluationName != null)
                value = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                    value, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
            return AssignIdentifier(identifier, value);
        }

        // Row NE1 (commit 3f; answers 131a and 148a): a logical assignment's right side, named explicitly where the
        // model passes a name, and kept from a store's inference where it passes none.
        var isLogical = assignmentOperator is TokenTypes.AssignBooleanAnd or TokenTypes.AssignBooleanOr or TokenTypes.AssignCoalesce;

        var key = KeyOfName(identifier.Name);
        using var withObjectTemp = scope.Top.GetTempVariable(typeof(JSObject));
        using var valueTemp = scope.Top.GetTempVariable(typeof(JSValue));
        // Taken before the right side is compiled, as it holds its value while that side runs.
        using var evalVariableTemp = MayNameDirectEvalVariable(identifier) ? scope.Top.GetTempVariable(typeof(JSVariable)) : null;

        // The right side is compiled once, between a read and a store that each choose their route by whether a `with` object
        // holds the name (commit 9c). A copy of it for each route doubled the code of every assignment nested in it.
        var namedRight = namedEvaluationName == null
            ? isLogical ? WithoutInferredName(Visit(right)) : Visit(right)
            : BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
        var variables = new Sequence<BParameterExpression> { withObjectTemp.Variable, valueTemp.Variable };
        var body = new Sequence<BExpression> { BExpression.Assign(withObjectTemp.Expression, JSContextBuilder.ResolveWithObject(key)) };
        BExpression HasWithObject() => BExpression.NotEqual(withObjectTemp.Expression, BExpression.Constant(null, typeof(JSObject)));

        if (evalVariableTemp != null)
        {
            variables.Add(evalVariableTemp.Variable);
            body.Add(BExpression.Assign(evalVariableTemp.Expression, BExpression.Condition(
                HasWithObject(),
                BExpression.Constant(null, typeof(JSVariable)),
                JSContextBuilder.ResolveDirectEvalVariable(key),
                typeof(JSVariable))));
        }

        // §9.1.1.2.6 GetBindingValue re-probes HasProperty (step 2) before the Get (step 4),
        // so the compound-assignment read observes its own `has` after HasBinding's
        // @@unscopables `get` (test262 with/set-mutable-binding-idref-compound-assign-with-proxy-env).
        // ResolveWithObject above already walked the with scopes; when it found no
        // binding, the read and the write resolve the remaining scopes directly. Re-running
        // the with-aware resolvers here would fire extra `has` traps on the binding object,
        // so a compound assignment observes a single HasBinding probe like the spec.
        body.Add(BExpression.Assign(valueTemp.Expression, BExpression.Condition(
            HasWithObject(),
            JSContextBuilder.GetWithObjectBindingValue(withObjectTemp.Expression, key, IsStrictMode),
            JSContextBuilder.ResolveIdentifierWithoutWithScopes(key),
            typeof(JSValue))));
        var store = BExpression.Condition(
            HasWithObject(),
            JSContextBuilder.AssignWithObjectIdentifier(withObjectTemp.Expression, key, valueTemp.Expression, IsStrictMode),
            evalVariableTemp == null
                ? JSContextBuilder.AssignIdentifierWithoutWith(key, valueTemp.Expression, IsStrictMode)
                : JSContextBuilder.AssignResolvedIdentifier(key, evalVariableTemp.Expression, valueTemp.Expression, IsStrictMode),
            typeof(JSValue));
        if (!isLogical)
        {
            body.Add(BinaryOperation.Assign(valueTemp.Expression, namedRight, assignmentOperator));
            body.Add(store);
            return BExpression.Block(variables, body);
        }

        // A logical assignment that does not assign stores nothing: no setter runs, and a read-only name does not throw
        // (ECMA-262 13.15.2; commit 9h).
        var assigns = assignmentOperator switch
        {
            TokenTypes.AssignCoalesce => JSValueBuilder.IsNullOrUndefined(valueTemp.Expression),
            TokenTypes.AssignBooleanAnd => JSValueBuilder.BooleanValue(valueTemp.Expression),
            _ => BExpression.Not(JSValueBuilder.BooleanValue(valueTemp.Expression)),
        };
        body.Add(BExpression.Condition(
            assigns,
            BExpression.Block(BExpression.Assign(valueTemp.Expression, namedRight), store),
            valueTemp.Expression,
            typeof(JSValue)));

        return BExpression.Block(variables, body);
    }

    private BExpression AssignIdentifier(NameUse identifier, BExpression value)
    {
        var key = KeyOfName(identifier.Name);
        // Variables of this block's own and no pooled ones: the value is compiled already, so it may hold a pooled one it released,
        // and the store reads these after it has run.
        var withObject = BExpression.Parameter(typeof(JSObject), "#with");
        var assigned = BExpression.Parameter(typeof(JSValue), "#assigned");
        var evalVariable = MayNameDirectEvalVariable(identifier) ? BExpression.Parameter(typeof(JSVariable), "#evalVariable") : null;
        BExpression HasWithObject() => BExpression.NotEqual(withObject, BExpression.Constant(null, typeof(JSObject)));

        // The target Reference is resolved BEFORE the RHS (value) runs. Where that found no with-object property, the write goes
        // to the lexical/global binding directly: re-running the with resolution after the value would observe a property the RHS
        // added to a with object and wrongly redirect the write (S11.13.1_A6_T3). Nor does a direct eval in the RHS that
        // introduces the name redirect it, so what an earlier one introduced is resolved first too. The value stands once,
        // between the two (commit 9h): a copy of it for each route doubled the code of every assignment nested in it.
        var variables = new Sequence<BParameterExpression> { withObject, assigned };
        var body = new Sequence<BExpression> { BExpression.Assign(withObject, JSContextBuilder.ResolveWithObject(key)) };
        if (evalVariable != null)
        {
            variables.Add(evalVariable);
            body.Add(BExpression.Assign(evalVariable, BExpression.Condition(
                HasWithObject(),
                BExpression.Constant(null, typeof(JSVariable)),
                JSContextBuilder.ResolveDirectEvalVariable(key),
                typeof(JSVariable))));
        }

        body.Add(BExpression.Assign(assigned, value));
        body.Add(BExpression.Condition(
            HasWithObject(),
            JSContextBuilder.AssignWithObjectIdentifier(withObject, key, assigned, IsStrictMode),
            evalVariable == null
                ? JSContextBuilder.AssignIdentifierWithoutWith(key, assigned, IsStrictMode)
                : JSContextBuilder.AssignResolvedIdentifier(key, evalVariable, assigned, IsStrictMode),
            typeof(JSValue)));
        return BExpression.Block(variables, body);
    }

    // Whether a direct eval may have introduced the name somewhere between the reference and the binding it resolves to, with
    // `with` objects between them too, so that the run-time lookup finds it.
    private bool MayNameDirectEvalVariable(NameUse identifier)
        => isEvalCodeInsideWith
            || (TryGetReferenceFacts(identifier, out var facts) && facts.HasSloppyDirectEvalEntry && facts.WithEntryCount != 0);

    /// <summary>
    /// Builds `local op= value` for a numeric local, storing back into its raw double.
    /// </summary>
    /// <remarks>
    /// Covers every operator the analysis is willing to call numeric, not just the ones with
    /// a native form: the four that map straight onto a CLR double operator take it, and the
    /// rest keep the ordinary JSValue operator and unbox its result on the way back into
    /// storage. Leaving an operator uncovered here would fall through to an assignment
    /// against the binding's boxing read, which the IL backend rejects — the short-circuit
    /// forms (`||=`, `&amp;&amp;=`, `??=`) never arrive because the analysis refuses to call
    /// their result numeric in the first place.
    /// </remarks>
    private BExpression CreateNumericCompoundAssignment(
        FastFunctionScope.VariableScope variable, AstExpression right, TokenTypes assignmentOperator)
    {
        var storage = variable.NumericStorage;
        var (_, isRightNumber, rightExp) = ToNativeExpression(right);

        if (isRightNumber)
        {
            BExpression native = assignmentOperator switch
            {
                TokenTypes.AssignAdd => BExpression.Add(storage, rightExp),
                TokenTypes.AssignSubtract => BExpression.Subtract(storage, rightExp),
                TokenTypes.AssignMultiply => BExpression.Multiply(storage, rightExp),
                TokenTypes.AssignDivide => BExpression.Divide(storage, rightExp),
                _ => null,
            };

            if (native != null)
                return BExpression.Assign(storage, native);
        }

        var combined = BinaryOperation.Operation(
            ToJSValueExpression(storage),
            ToJSValueExpression(rightExp),
            CompoundAssignmentToBinaryOperator(assignmentOperator));
        return BExpression.Assign(storage, ToDoubleExpression(combined));
    }

    /// <param name="consumer">
    /// What will consume a guarded arithmetic tree at the root of <paramref name="right"/>, for a
    /// PLAIN assignment only (docs/performance-roadmap.md item 3-1, `0105`). Under a compound
    /// operator the right-hand side is an operand of that operator rather than the value stored,
    /// so the store is not its consumer and the default residual is the honest answer.
    /// </param>
    private BExpression Assign(BExpression exp, AstExpression right, TokenTypes assignmentOperator,
        NumberBoxingConversionSite consumer = NumberBoxingConversionSite.GuardedTreeRoot,
        NumericLocalMiss miss = NumericLocalMiss.Unknown)
    {
        if (assignmentOperator == TokenTypes.AssignAdd && right.Type == FastNodeType.Literal && right is AstLiteral literal)
        {
            if (literal.TokenType == TokenTypes.String)
                return BExpression.Assign(exp, JSValueBuilder.AddString(exp, BExpression.Constant(literal.StringValue)));

            if (literal.TokenType == TokenTypes.Number)
                return BExpression.Assign(exp, JSValueBuilder.AddDouble(exp, BExpression.Constant(literal.NumericValue)));
        }

        return BinaryOperation.Assign(
            exp,
            assignmentOperator == TokenTypes.Assign ? VisitConsumedBy(UseOf(right), consumer, miss) : Visit(right),
            assignmentOperator);
    }

    private BExpression CreateAssignment(AstExpression pattern, BExpression init, bool createVariable = false, bool newScope = false,
        bool suppressAnonymousFunctionNameInference = false, bool initializeVariable = true, bool readOnlyAfterAssign = false,
        bool forceDynamicAssignment = false, FastFunctionScope.VariableScope varWithObject = null)
        => CreateAssignment(PatternOf(pattern), init, createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable,
            readOnlyAfterAssign, forceDynamicAssignment, varWithObject);

    // Row SC1 (commit 5d; answer 177a): the destructuring engine reads a pattern of either tree (PatternUse).
    private BExpression CreateAssignment(PatternUse pattern, BExpression init, bool createVariable = false, bool newScope = false,
        bool suppressAnonymousFunctionNameInference = false, bool initializeVariable = true, bool readOnlyAfterAssign = false,
        bool forceDynamicAssignment = false, FastFunctionScope.VariableScope varWithObject = null)
    {
        using var temp = scope.Top.GetTempVariable(typeof(JSValue));
        var inits = new Sequence<BExpression>
        {
            BExpression.Assign(temp.Variable, init)
        };
        CreateAssignment(inits, pattern, temp.Expression, createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, varWithObject);
        inits.Add(temp.Expression);

        return BExpression.Block(new Sequence<BParameterExpression> { temp.Variable }, inits);
    }

    private void CreateAssignment(Sequence<BExpression> inits, AstExpression pattern, BExpression init, bool createVariable = false, bool newScope = false,
        bool suppressAnonymousFunctionNameInference = false, bool initializeVariable = true, bool readOnlyAfterAssign = false,
        bool forceDynamicAssignment = false, FastFunctionScope.VariableScope varWithObject = null)
        => CreateAssignment(inits, PatternOf(pattern), init, createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable,
            readOnlyAfterAssign, forceDynamicAssignment, varWithObject);

    // Row SC1 (commit 5d; answer 177a): the engine's one body. It reads the pattern's kind and its parts from the view, so a
    // pattern of the library's tree and a bridged one are destructured alike; every key, default and member target is
    // entered through its bridged node.
    private void CreateAssignment(Sequence<BExpression> inits, PatternUse pattern, BExpression init, bool createVariable = false, bool newScope = false,
        bool suppressAnonymousFunctionNameInference = false, bool initializeVariable = true, bool readOnlyAfterAssign = false,
        bool forceDynamicAssignment = false, FastFunctionScope.VariableScope varWithObject = null)
    {
        BExpression target;

        switch (pattern.Kind)
        {
            case PatternKind.Name:
                {
                    var id = pattern.Name;
                    if (createVariable)
                    {
                        if (!newScope)
                            varWithObject ??= ResolveVarTarget(inits, pattern);

                        var v = scope.Top.CreateVariable(id.Name.Value, null, newScope, initialize: initializeVariable);
                        target = v.Expression;
                        if (suppressAnonymousFunctionNameInference)
                        {
                            init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                        }

                        if (varWithObject != null)
                        {
                            using var varValue = scope.Top.GetTempVariable(typeof(JSValue));
                            inits.Add(BExpression.Assign(varValue.Expression, init));
                            inits.Add(StoreVar(varWithObject, KeyOfName(id.Name), v, varValue.Expression));
                            return;
                        }

                        inits.Add(BExpression.Assign(target, init));
                        if (readOnlyAfterAssign)
                            inits.Add(JSVariableBuilder.SetReadOnly(v.Variable, true));
                        return;
                    }
                    else
                    {
                        // Row RS2 (commit 3a): a destructuring target `arguments` the model answers Dynamic, as above.
                        if (!forceDynamicAssignment
                            && id.Name.Equals("arguments")
                            && TryGetArgumentsRoute(id, out var argumentsPatternFacts, out var argumentsPatternTarget)
                            && argumentsPatternFacts.WithEntryCount == 0)
                        {
                            if (suppressAnonymousFunctionNameInference)
                                init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                            inits.Add(EvalShadowBuilder.SetValue(argumentsPatternTarget.Variable, init));
                            return;
                        }

                        if (!forceDynamicAssignment && TryResolveEvalShadow(id, out var shadowVar))
                        {
                            if (suppressAnonymousFunctionNameInference)
                                init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                            inits.Add(EvalShadowBuilder.SetValue(shadowVar.Variable, init));
                            return;
                        }

                        if (!forceDynamicAssignment && TryResolveBeyondWiths(id, out var beyondWiths))
                        {
                            if (suppressAnonymousFunctionNameInference)
                                init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                            using var reference = new WithReference(this, id, beyondWiths);
                            using var value = scope.Top.GetTempVariable(typeof(JSValue));
                            reference.Variables.Add(value.Variable);
                            inits.Add(BExpression.Block(
                                reference.Variables,
                                BExpression.Assign(value.Expression, init),
                                reference.Resolve(),
                                reference.Store(value.Expression)));
                            return;
                        }

                        MakeArgumentsBindingFor(id);

                        if (forceDynamicAssignment || !TryGetStaticIdentifierVariable(id, out var variable) || variable == null)
                        {
                            if (suppressAnonymousFunctionNameInference)
                            {
                                init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                            }

                            inits.Add(AssignIdentifier(id, init));
                            return;
                        }

                        if (suppressAnonymousFunctionNameInference)
                        {
                            init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                        }

                        if (!newScope && variable.IsLexical && variable.Variable?.Type == typeof(JSVariable))
                        {
                            inits.Add(JSVariableBuilder.Assign(variable.Variable, init));
                            return;
                        }

                        // A numeric local is written through its raw storage; Expression is
                        // a boxing read and cannot be assigned to.
                        if (variable.NumericStorage != null)
                        {
                            inits.Add(AssignToVariable(variable, init));
                            return;
                        }

                        target = variable.Expression;
                    }

                    if (suppressAnonymousFunctionNameInference)
                    {
                        init = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, init, BExpression.Constant(id.Name.Value), BExpression.Constant(false));
                    }
                    inits.Add(BExpression.Assign(target, init));
                }
                return;

            case PatternKind.Member:
                var memberPattern = pattern.Member;
                inits.Add(TryCreateCachedMemberStore(memberPattern, () => init)
                    ?? BinaryOperation.Assign(
                        CreateMemberAssignmentTarget(memberPattern),
                        init,
                        TokenTypes.Assign));
                return;

            case PatternKind.Object:
                {
                    using var tempValue = scope.Top.GetTempVariable(typeof(JSValue));
                    inits.Add(BExpression.Assign(tempValue.Variable, BExpression.Call(null, RequireObjectCoercibleMethod, init)));
                    init = tempValue.Expression;

                    var excludedKeys = new Sequence<BExpression>();

                    foreach (var property in PropertiesOf(pattern))
                    {
                        BExpression start = null;
                        FastFunctionScope.VariableScope propertyWithObject = null;
                        // A rest: the bridged tree holds a binding pattern's as a spread in the entry's key and a cover's as
                        // the entry's value; the view gives the target of both.
                        if (property.IsRest)
                        {
                            if (createVariable && !newScope)
                                propertyWithObject = ResolveVarTarget(inits, property.Value);

                            CreateAssignment(inits, property.Value, CreateObjectRest(init, excludedKeys), createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, propertyWithObject);
                            continue;
                        }

                        var id = property.Key;
                        var propertyInit = property.Init;

                        // Determine the member access expression `init[key]` and the key to
                        // exclude when collecting an object rest.
                        BExpression memberAccess;
                        if (property.Computed
                            && id.Type != FastNodeType.Literal)
                        {
                            // A computed key (e.g. `{ ['x' + 'y']: t }`, `{ [a.b]: t }`,
                            // `{ [fn()]: t }`, or a bare `{ [k]: t }`). Evaluate it exactly once
                            // and normalize it to a property key so its observable side effects —
                            // ToPropertyKey on an object key calls its toString/valueOf — occur in
                            // spec order: the PropertyName is evaluated before the destructuring
                            // target reference and before the value is read from the source.
                            // (A computed *literal* key has no observable coercion, so it stays on
                            // the lighter path below.)
                            var keyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                            inits.Add(BExpression.Assign(
                                keyTemp.Variable,
                                BExpression.Call(null, NormalizePropertyKeyMethod, Visit(id))));
                            excludedKeys.Add(keyTemp.Expression);
                            memberAccess = JSValueBuilder.Index(init, keyTemp.Expression);
                        }
                        else
                        {
                            var key = CreatePropertyKeyExpression(id, property.Computed);
                            excludedKeys.Add(key);
                            memberAccess = CreateMemberExpression(init, id, property.Computed);
                        }

                        // §13.15.5.4 KeyedDestructuringAssignmentEvaluation: when the
                        // DestructuringAssignmentTarget is a property reference (e.g.
                        // `{ [k]: obj[key] = d } = src`), its reference — the base object and
                        // the property-key *expression* — is evaluated BEFORE the value is read
                        // from the source and before the default Initializer; only ToPropertyKey
                        // is deferred to the PutValue. Pre-spill the base/key here so the
                        // observable order is target-base, target-key, GetV(source), default,
                        // ToPropertyKey, set — rather than reading the source first.
                        BExpression preEvaluatedTargetRef = null;
                        var targetMember = property.Value.Kind == PatternKind.Member ? property.Value.Member : null;
                        if (targetMember != null
                            && targetMember.Object?.Type != FastNodeType.Super)
                        {
                            var objectTemp = scope.Top.GetTempVariable(typeof(JSValue));
                            inits.Add(BExpression.Assign(objectTemp.Variable, Visit(targetMember.Object)));
                            if (targetMember.Computed)
                            {
                                var propertyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                                inits.Add(BExpression.Assign(propertyTemp.Variable, Visit(targetMember.Property)));
                                preEvaluatedTargetRef = JSValueBuilder.Index(objectTemp.Expression,
                                    BExpression.Call(null, NormalizePropertyKeyMethod, propertyTemp.Expression));
                            }
                            else
                            {
                                preEvaluatedTargetRef = CreateMemberExpression(objectTemp.Expression, targetMember.Property, false);
                            }
                        }
                        else if (!newScope && NameTargetOf(property.Value) is { } identTarget)
                        {
                            // §13.15.5.4 KeyedDestructuringAssignmentEvaluation / KeyedBindingInitialization:
                            // ResolveBinding(target) is evaluated BEFORE GetV reads the value from the
                            // source. For a var-scoped binding or an assignment target inside a `with`,
                            // that resolution probes the with object's [[HasProperty]] — observable via a
                            // Proxy `has` trap — so the order is target, GetV, default (test262
                            // destructuring/binding/keyed-...-target-evaluation-order-with-bindings). A
                            // fresh lexical (let/const, newScope) target resolves in its own inner
                            // declarative environment and never reaches the with object, so it is excluded;
                            // outside a `with` this is a cheap no-op.
                            if (createVariable)
                                propertyWithObject = ResolveVarTarget(inits, identTarget);
                            else
                                inits.Add(ResolveWithObject(identTarget));
                        }

                        if (propertyInit != null)
                        {
                           var defaultValue = Visit(propertyInit);
                           if (suppressAnonymousFunctionNameInference)
                           {
                               defaultValue = PrepareDestructuringInitializer(property.Value, propertyInit, defaultValue);
                           }

                           var piTemp = scope.Top.GetTempVariable(typeof(JSValue));
                           inits.Add(BExpression.Assign(
                               piTemp.Variable,
                               memberAccess));
                           inits.Add(AssignDestructuringDefault(
                               piTemp.Expression,
                               defaultValue));
                           start = piTemp.Expression;
                        }
                        else
                        {
                           start = memberAccess;
                        }

                        switch (property.Value.Kind)
                        {
                            case PatternKind.Member when preEvaluatedTargetRef != null:
                                // GetV(source) (and any default, already folded into `start`) must
                                // be observed before the target key's ToPropertyKey, which the final
                                // PutValue performs. Spill the value first, then assign — yielding
                                // target-base, target-key, GetV, ToPropertyKey(target-key), set.
                                var valueTemp = scope.Top.GetTempVariable(typeof(JSValue));
                                inits.Add(BExpression.Assign(valueTemp.Variable, start));
                                inits.Add(BinaryOperation.Assign(preEvaluatedTargetRef, valueTemp.Expression, TokenTypes.Assign));
                                break;
                            case PatternKind.Name:
                            case PatternKind.Member:
                            case PatternKind.Array:
                            case PatternKind.Object:
                                CreateAssignment(inits, property.Value, start, createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, propertyWithObject);
                                break;
                            // TODO
                            case PatternKind.Default:
                                var ap = property.Value;
                                var defaultValue = Visit(DefaultValueOf(ap));
                                if (suppressAnonymousFunctionNameInference)
                                {
                                    defaultValue = PrepareDestructuringInitializer(PatternTargetOf(ap), DefaultValueOf(ap), defaultValue);
                                }
                                // Spill the extracted value into a temp and apply the
                                // default as a statement (see AssignDestructuringDefault)
                                // so a `yield`/`await` in the default stays at a statement
                                // boundary instead of inside a value-position coalesce.
                                var apTemp = scope.Top.GetTempVariable(typeof(JSValue));
                                inits.Add(BExpression.Assign(apTemp.Variable, start));
                                inits.Add(AssignDestructuringDefault(apTemp.Expression, defaultValue));
                                CreateAssignment(inits, PatternTargetOf(ap),
                                    apTemp.Expression,
                                    suppressAnonymousFunctionNameInference: suppressAnonymousFunctionNameInference,
                                    initializeVariable: initializeVariable,
                                    readOnlyAfterAssign: readOnlyAfterAssign,
                                    forceDynamicAssignment: forceDynamicAssignment);
                                break;
                            default:
                                throw new NotImplementedException();
                        }
                    }
                }
                return;

            case PatternKind.Array:
                using (var enVar = scope.Top.GetTempVariable(typeof(IElementEnumerator)))
                using (var returnableVar = scope.Top.GetTempVariable(typeof(IReturnableEnumerator)))
                using (var iterDoneTemp = scope.Top.GetTempVariable(typeof(bool)))
                {
                    var destExp = enVar.Expression;
                    var iterDoneVar = iterDoneTemp.Expression;
                    inits.Add(BExpression.Assign(destExp, IElementEnumeratorBuilder.Get(init)));
                    inits.Add(BExpression.Assign(returnableVar.Expression, BExpression.TypeAs(destExp, typeof(IReturnableEnumerator))));
                    inits.Add(BExpression.Assign(iterDoneVar, BExpression.Constant(false)));
                    var arrayInits = new Sequence<BExpression>();

                    foreach (var element in ElementsOf(pattern))
                    {
                        // Resolved before the iterator is stepped for it.
                        var elementWithObject = createVariable && !newScope ? ResolveVarTarget(arrayInits, element) : null;
                        switch (element.Kind)
                        {
                            case PatternKind.Hole:
                                // Elision: advance iterator without assigning, track done
                                using (var skipTemp = scope.Top.GetTempVariable(typeof(JSValue)))
                                {
                                    arrayInits.Add(BExpression.IfThen(
                                        BExpression.Not(iterDoneVar),
                                        BExpression.IfThen(
                                            BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, skipTemp.Expression)),
                                            BExpression.Block(
                                                BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                                BExpression.Empty))));
                                }
                                break;
                            case PatternKind.Name:
                                using (var moveTemp = scope.Top.GetTempVariable(typeof(JSValue)))
                                {
                                    arrayInits.Add(BExpression.IfThen(
                                        BExpression.OrElse(iterDoneVar,
                                            BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, moveTemp.Expression))),
                                        BExpression.Block(
                                            BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                            CreateAssignment(element, JSUndefinedBuilder.Value, createVariable, newScope,
                                                suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, elementWithObject),
                                            BExpression.Empty),
                                        BExpression.Block(
                                            CreateAssignment(element, moveTemp.Expression, createVariable, newScope,
                                                suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, elementWithObject),
                                            BExpression.Empty)));
                                }
                                break;
                            case PatternKind.Member:
                                var member = element.Member;
                                using (var objectTemp = scope.Top.GetTempVariable(typeof(JSValue)))
                                using (var moveTemp = scope.Top.GetTempVariable(typeof(JSValue)))
                                {
                                    arrayInits.Add(BExpression.Assign(objectTemp.Variable, Visit(member.Object)));
                                    BExpression memberTarget;
                                    if (member.Computed)
                                    {
                                        var propertyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                                        var keyTemp = scope.Top.GetTempVariable(typeof(JSValue));
                                        arrayInits.Add(BExpression.Assign(propertyTemp.Variable, Visit(member.Property)));
                                        memberTarget = JSValueBuilder.Index(objectTemp.Expression, keyTemp.Expression);
                                        arrayInits.Add(BExpression.IfThen(
                                            BExpression.OrElse(iterDoneVar,
                                                BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, moveTemp.Expression))),
                                            BExpression.Block(
                                                BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                                BExpression.Assign(moveTemp.Expression, JSUndefinedBuilder.Value),
                                                BExpression.Empty)));
                                        arrayInits.Add(BExpression.Call(null, RequireObjectCoercibleMethod, objectTemp.Expression));
                                        arrayInits.Add(BExpression.Assign(keyTemp.Variable, BExpression.Call(null, NormalizePropertyKeyMethod, propertyTemp.Expression)));
                                        arrayInits.Add(BinaryOperation.Assign(memberTarget, moveTemp.Expression, TokenTypes.Assign));
                                        keyTemp.Dispose();
                                        propertyTemp.Dispose();
                                    }
                                    else
                                    {
                                        memberTarget = CreateMemberExpression(objectTemp.Expression, member.Property, false);
                                        arrayInits.Add(BExpression.IfThen(
                                            BExpression.OrElse(iterDoneVar,
                                                BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, moveTemp.Expression))),
                                            BExpression.Block(
                                                BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                                BExpression.Assign(moveTemp.Expression, JSUndefinedBuilder.Value),
                                                BExpression.Empty)));
                                        arrayInits.Add(BinaryOperation.Assign(memberTarget, moveTemp.Expression, TokenTypes.Assign));
                                    }
                                }
                                break;
                            case PatternKind.Default:
                                var be = element;
                                using (var moveTemp2 = scope.Top.GetTempVariable(typeof(JSValue)))
                                {
                                    arrayInits.Add(BExpression.IfThen(
                                        BExpression.OrElse(iterDoneVar,
                                            BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, moveTemp2.Expression))),
                                        BExpression.Block(
                                            BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                            BExpression.Assign(moveTemp2.Expression, JSUndefinedBuilder.Value),
                                            BExpression.Empty)));
                                    var identifierDefaultValue = Visit(DefaultValueOf(be));
                                    if (suppressAnonymousFunctionNameInference)
                                    {
                                        identifierDefaultValue = PrepareDestructuringInitializer(PatternTargetOf(be), DefaultValueOf(be), identifierDefaultValue);
                                    }

                                    arrayInits.Add(AssignDestructuringDefault(moveTemp2.Expression, identifierDefaultValue));
                                    arrayInits.Add(CreateAssignment(PatternTargetOf(be), moveTemp2.Expression, createVariable, newScope,
                                        suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, elementWithObject));
                                }
                                break;

                            case PatternKind.Rest:
                                var spe = element;
                                // Per IteratorBindingInitialization for BindingRestElement
                                // (and the analogous AssignmentRestElement runtime semantics),
                                // the rest array is only filled while iteratorRecord.[[Done]]
                                // is false. If a preceding element already exhausted the
                                // iterator, the rest is the empty array and next() must NOT
                                // be called again (test262 destructuring-array-done covers
                                // exactly that observable).
                                CreateAssignment(arrayInits, PatternTargetOf(spe),
                                    BExpression.Condition(
                                        iterDoneVar,
                                        JSArrayBuilder.New(),
                                        JSArrayBuilder.NewFromElementEnumerator(destExp),
                                        typeof(JSValue)),
                                    createVariable, newScope,
                                    suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment, elementWithObject);
                                arrayInits.Add(BExpression.Assign(iterDoneVar, BExpression.Constant(true)));
                                break;

                            case PatternKind.Object:
                            case PatternKind.Array:
                                var ape = element;
                                // nested array ...
                                // nested object ...
                                using (var te = scope.Top.GetTempVariable(typeof(JSValue)))
                                {
                                    arrayInits.Add(BExpression.IfThen(
                                        BExpression.OrElse(iterDoneVar,
                                            BExpression.Not(IElementEnumeratorBuilder.MoveNext(destExp, te.Expression))),
                                        BExpression.Block(
                                            BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                            BExpression.Assign(te.Expression, JSUndefinedBuilder.Value),
                                            BExpression.Empty)));
                                    CreateAssignment(arrayInits, ape, te.Expression, createVariable, newScope, suppressAnonymousFunctionNameInference, initializeVariable, readOnlyAfterAssign, forceDynamicAssignment);
                                }
                                break;

                            default:
                                throw new NotSupportedException($"{TypeNameOf(element)}");
                        }
                    }

                    arrayInits.Add(BExpression.Empty);
                    var arrayInitBlock = BExpression.Block(arrayInits);
                    // Build a void finally body – only close iterator if NOT exhausted.
                    var closeIterator = BExpression.Block(
                        BExpression.IfThen(
                            BExpression.Not(iterDoneVar),
                            BExpression.Block(
                                BExpression.Call(null, CloseIteratorMethod, returnableVar.Expression),
                                BExpression.Empty)),
                        BExpression.Empty);
                    var caughtException = scope.Top.CreateException("#arrayDestructuringIteratorClose");
                    var closeIteratorAfterThrow = BExpression.Block(
                        BExpression.IfThen(
                            BExpression.Not(iterDoneVar),
                            BExpression.Block(
                                BExpression.Call(null, CloseIteratorIgnoringErrorsMethod, returnableVar.Expression),
                                BExpression.Assign(iterDoneVar, BExpression.Constant(true)),
                                BExpression.Empty)),
                        BExpression.Throw(caughtException.Expression));

                    inits.Add(BExpression.TryCatchFinally(
                        arrayInitBlock,
                        closeIterator,
                        BExpression.Catch(caughtException.Variable, closeIteratorAfterThrow)));
                }

                return;
        }

        throw new NotImplementedException();
    }

    private BExpression CreateObjectRest(BExpression source, Sequence<BExpression> excludedKeys)
    {
        var restTemp = scope.Top.GetTempVariable(typeof(JSObject));
        var restInits = new Sequence<BExpression>
        {
            BExpression.Assign(restTemp.Variable, JSObjectBuilder.New()),
        };

        if (excludedKeys.Count == 0)
        {
            restInits.Add(JSObjectBuilder.AddRange(restTemp.Expression, source));
            restInits.Add(restTemp.Expression);
            return BExpression.Block(restTemp.Variable.AsSequence(), restInits);
        }

        // CopyDataProperties with the already-destructured keys excluded. Passing the keys into
        // the copy (rather than copying everything and deleting them afterwards) means an
        // excluded key's descriptor/value is never read — so a Proxy source's traps and an
        // ordinary accessor's getter do not fire for excluded keys (§7.3.25). The excluded keys
        // are stored as the own keys of a scratch object via the ordinary indexer, which
        // normalises every key form (string/index/symbol) exactly as the source's keys are.
        var excludedTemp = scope.Top.GetTempVariable(typeof(JSObject));
        restInits.Add(BExpression.Assign(excludedTemp.Variable, JSObjectBuilder.New()));
        var keyEnumerator = excludedKeys.GetFastEnumerator();
        while (keyEnumerator.MoveNext(out var excludedKey))
            restInits.Add(BExpression.Assign(
                JSValueBuilder.Index(excludedTemp.Expression, excludedKey),
                JSBooleanBuilder.True));
        restInits.Add(JSObjectBuilder.AddRange(restTemp.Expression, source, excludedTemp.Expression));
        restInits.Add(restTemp.Expression);
        return BExpression.Block(
            new Sequence<BParameterExpression> { restTemp.Variable, excludedTemp.Variable },
            restInits);
    }

    private static bool IsAnonymousFunctionDefinition(AstExpression expression) =>
        expression switch
        {
            AstFunctionExpression { Id: null } => true,
            AstClassExpression { Identifier: null } => true,
            _ => false
        };

    private static bool IsDestructuringAssignmentExpression(AstExpression expression) =>
        expression is AstBinaryExpression
        {
            Operator: TokenTypes.Assign,
            Left.Type: FastNodeType.ArrayPattern or FastNodeType.ObjectPattern
        };

    private BExpression AssignMaterializedValue(BExpression target, BExpression value)
    {
        using var temp = scope.Top.GetTempVariable(typeof(JSValue));
        return BExpression.Block(
            temp.Variable.AsSequence(),
            BExpression.Assign(temp.Expression, value),
            BExpression.Assign(target, temp.Expression),
            temp.Expression);
    }

    // Apply a destructuring default ("= initializer") to a temp holding the
    // extracted value, when that value is `undefined`. Emitted as a void IfThen
    // statement (`if (temp === undefined) temp = default;`) rather than the
    // value-position coalesce `temp = temp ?? default`. The two are behaviourally
    // identical (the default is evaluated lazily, only on undefined), but the
    // statement form keeps a `yield`/`await` inside the default at a statement
    // boundary. The generator/async state-machine rewriter suspends by emitting a
    // mid-stream `return`, which corrupts the IL evaluation stack if it occurs
    // inside a value-position sub-expression (e.g. the right operand of `??`).
    private static BExpression AssignDestructuringDefault(BExpression temp, BExpression defaultValue)
        => BExpression.IfThen(
            JSValueBuilder.IsUndefined(temp),
            // The if-body must be void (the assigned value is discarded); leaving a
            // value on the stack would unbalance the then/else branches.
            BExpression.Block(BExpression.Assign(temp, defaultValue), BExpression.Empty));

    private BExpression PrepareDestructuringInitializer(AstExpression target, AstExpression initializer, BExpression value)
        => PrepareDestructuringInitializer(PatternOf(target), initializer, value);

    // Row SC1 (commit 5d): the same for a target of either tree; the initializer is its bridged node.
    // Row NE1 (commit 6f; answer 185a): whether the target names the initializer is the model's answer, which a parenthesised
    // target, `[(f) = function () { }]`, does not.
    private BExpression PrepareDestructuringInitializer(in PatternUse target, AstExpression initializer, BExpression value)
    {
        if (target.Kind != PatternKind.Name)
            return value;

        return BExpression.Call(
            null,
            PrepareAnonymousFunctionNameForDestructuringMethod,
            value,
            BExpression.Constant(target.InferenceName),
            BExpression.Constant(NamedEvaluationNameOf(initializer) != null));
    }

    // A name an object pattern's entry assigns to, with its default or without, whose binding is resolved before the value
    // is read; null for any other target.
    private NameUse? NameTargetOf(in PatternUse value)
    {
        if (value.Kind == PatternKind.Name)
            return value.Name;

        if (value.Kind == PatternKind.Default && value.IsAssignDefault && PatternTargetOf(value) is { Kind: PatternKind.Name } target)
            return target.Name;

        return null;
    }

    // The node type the engine names when it refuses an element.
    private static string TypeNameOf(in PatternUse element)
        => element.Bridged?.Type.ToString() ?? element.Shared?.Kind.ToString();
}
