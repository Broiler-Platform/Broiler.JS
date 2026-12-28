using System;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static BExpression DoubleValue(BExpression exp) => JSValueBuilder.DoubleValue(exp);

    // `delete name`.
    private BExpression DeleteName(NameUse id)
    {
        if (id.Name == "this")
            return JSBooleanBuilder.True;

        if (id.Name == "arguments"
            && TryResolveBeyondWiths(id, out var argumentsBeyondWiths, orEvals: true))
        {
            return DeleteBeyondWiths(id, argumentsBeyondWiths);
        }

        if (id.Name == "arguments"
            && scope.Top.RootScope.Function is { } argumentsRootFunction
            && !IsArrowOf(argumentsRootFunction))
        {
            // Inside a `with`, an unqualified `arguments` first resolves
            // against the with-object — whose own `arguments` property
            // shadows the function's (non-deletable) arguments binding — so
            // `delete arguments` deletes that property (and may succeed).
            // Outside any `with` the arguments binding is the only target and
            // it is non-deletable, so the result is always false.
            if (withBoundaries.Count > 0)
                return JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));

            return JSBooleanBuilder.False;
        }

        // A closure reads an introduced variable through the shadow alone, also when the function that ran the eval has
        // returned and no frame has the variable, so the shadow is asked first.
        if (TryResolveEvalShadow(id, out var shadow))
            return BExpression.Condition(EvalShadowBuilder.DeleteIntroduced(shadow.Variable), JSBooleanBuilder.True, DeleteResolvedName(id), typeof(JSValue));

        return DeleteResolvedName(id);
    }

    private BExpression DeleteResolvedName(NameUse id)
    {
        // Where a direct eval may have introduced the name, only when it runs is it known which binding is meant, and among
        // the variables of a function only one that an eval introduced is deleted.
        if (TryResolveBeyondWiths(id, out var beyondWiths, orEvals: true))
            return DeleteBeyondWiths(id, beyondWiths);

        if (TryGetReferenceFacts(id, out var facts) && facts.HasSloppyDirectEvalEntry)
            return JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));

        var hasStaticVariable = TryGetStaticIdentifierVariable(id, out var variable);
        if (!hasStaticVariable || variable == null)
            return JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));

        if (!variable.IsDeletable)
        {
            var canDeleteCapturedDirectEvalBinding = isDirectEvalCompilation
                && variable.OwnerFunction != scope.Top.Function
                && variable.Expression is BPropertyExpression { PropertyInfo.Name: nameof(JSVariable.GlobalValue) };
            if (canDeleteCapturedDirectEvalBinding)
                return JSBooleanBuilder.True;

            // An eval-shadow binding (a name a sloppy direct eval may have introduced
            // a deletable `var` under, captured by a nested closure so both share one
            // EvalShadowVariable — `eval("var x=1"); var f=()=>x; delete x;`) has no
            // statically known deletability: when the eval owns it, `delete` removes
            // it and the name re-resolves to the outer binding the shadow forwards to;
            // otherwise it targets that outer binding. Defer to DeleteIdentifier,
            // which resolves the shadow and tears down only an owned one, rather than
            // folding to `false` the way a genuine non-deletable local does.
            if (!canDeleteCapturedDirectEvalBinding
                && !variable.IsEvalShadow
                && !variable.IsGlobalAlias
                && variable.Expression is not BPropertyExpression { PropertyInfo.Name: nameof(JSVariable.GlobalValue) })
                return JSBooleanBuilder.False;
        }

        return JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));
    }

    // `delete object.name` and `delete object[key]`.
    private BExpression DeleteMember(MemberUse me)
    {
        // delete of a SuperProperty reference is always a ReferenceError
        // (delete operator runtime semantics step 5a: IsSuperReference).
        // A computed key is still evaluated for its side effects first.
        if (me.IsSuper)
        {
            var refError = JSExceptionBuilder.ThrowReferenceError("Unsupported reference to 'super'");
            if (!me.Computed)
                return refError;

            // Evaluating the SuperProperty reference does GetThisBinding (step 2)
            // BEFORE the key Expression (step 3): in a derived constructor `this`
            // is in its TDZ until super() runs, so reading it must throw a
            // ReferenceError before any key side effect (`delete super[(super(),0)]`)
            // is evaluated. Read `this` first, then the key, then the
            // delete-of-super ReferenceError.
            using var thisTemp = scope.Top.GetTempVariable(typeof(JSValue));
            return BExpression.Block(
                BExpression.Assign(thisTemp.Expression, scope.Top.ThisExpression),
                VisitExpression(me.Key.Node),
                refError);
        }

        // Build `delete base.<key>` for an already-evaluated base expression.
        BExpression DeleteFrom(BExpression baseObj)
        {
            if (me.Computed)
                return JSValueBuilder.Delete(baseObj, VisitExpression(me.Key.Node));

            var key = me.Key;
            switch (key.Kind)
            {
                case KeyKind.Number:
                    return JSValueBuilder.Delete(baseObj, BExpression.Constant((uint)key.Number));

                case KeyKind.String:
                    return JSValueBuilder.Delete(baseObj, KeyOfName(key.Text));

                case KeyKind.Name:
                case KeyKind.PrivateName:
                case KeyKind.ComputedName:
                    return JSValueBuilder.Delete(baseObj, KeyOfName(key.Name));

                default:
                    return null;
            }
        }

        // `delete a?.b`: when the chain short-circuits (the base is nullish for a
        // `?.` link, or already-skipped for a trailing link) the delete is a no-op
        // that yields true; otherwise the property is deleted normally.
        if (me.InOptionalChain)
        {
            using var baseTemp = scope.Top.GetTempVariable(typeof(JSValue));
            var deleteExpr = DeleteFrom(baseTemp.Expression);
            if (deleteExpr != null)
            {
                return BExpression.Block(
                    BExpression.Assign(baseTemp.Expression, VisitExpression(me.Object)),
                    BExpression.Condition(
                        JSValueBuilder.OptionalChainGuard(baseTemp.Expression, me.Coalesce),
                        JSBooleanBuilder.True,
                        deleteExpr));
            }
        }
        else
        {
            var nonChainDelete = DeleteFrom(VisitExpression(me.Object));
            if (nonChainDelete != null)
                return nonChainDelete;
        }

        throw new InvalidOperationException();
    }
}
