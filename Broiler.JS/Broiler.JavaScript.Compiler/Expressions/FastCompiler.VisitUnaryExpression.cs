using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using System;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static BExpression DoubleValue(BExpression exp) => JSValueBuilder.DoubleValue(exp);

    private BExpression DoubleValue(AstExpression exp) => JSValueBuilder.DoubleValue(VisitExpression(exp));

    private BExpression BooleanValue(AstExpression exp) => JSValueBuilder.BooleanValue(VisitExpression(exp));

    protected override BExpression VisitUnaryExpression(AstUnaryExpression unaryExpression)
    {
        if (TryLowerShared(unaryExpression, out var lowered))
            return lowered;

        var target = unaryExpression.Argument;

        switch (unaryExpression.Operator)
        {
            case UnaryOperator.Plus:
                return JSNumberBuilder.New(BExpression.UnaryPlus(DoubleValue(target)), NumberBoxingConversionSite.UnaryOperator);

            case UnaryOperator.Minus:
                if (target.Type == FastNodeType.Literal)
                {
                    AstLiteral l = unaryExpression.Argument as AstLiteral;

                    if (l.TokenType == TokenTypes.Number)
                        return JSNumberBuilder.New(BExpression.Constant(-l.NumericValue), NumberBoxingConversionSite.UnaryOperator);

                    if (l.TokenType == TokenTypes.BigInt)
                        return JSBigIntBuilder.New("-" + l.StringValue);

                    if (l.TokenType == TokenTypes.String)
                        return JSNumberBuilder.New(BExpression.Negate(DoubleValue(target)), NumberBoxingConversionSite.UnaryOperator);
                }

                return JSValueBuilder.Negate(Visit(target));

            case UnaryOperator.BitwiseNot:
                return JSValueBuilder.BitwiseNot(Visit(target));

            case UnaryOperator.Negate:
                return BExpression.Condition(BooleanValue(target), JSBooleanBuilder.False, JSBooleanBuilder.True);

            case UnaryOperator.delete:
                // delete expression...
                // `delete a?.b` is a DeleteExpression over an optional chain: unwrap the
                // chain marker and let the member path apply the delete with short-circuit.
                if (target is AstOptionalChain deleteChain)
                    target = deleteChain.Expression;

                switch (target.Type)
                {
                    case FastNodeType.Literal:
                        return JSBooleanBuilder.True;

                    case FastNodeType.Identifier:
                        return DeleteName(target as AstIdentifier);

                    case FastNodeType.MemberExpression:
                        return DeleteMember(target as AstMemberExpression);

                    default:
                        return BExpression.Block(Visit(target), JSBooleanBuilder.True);
                }

            case UnaryOperator.@void:
                if (target != null && target.Type != FastNodeType.Literal)
                    return BExpression.Condition(BExpression.Equal(BExpression.Null, Visit(target)), JSUndefinedBuilder.Value, JSUndefinedBuilder.Value);

                return JSUndefinedBuilder.Value;

            case UnaryOperator.@typeof:
                if (target is AstIdentifier identifier)
                    return JSValueBuilder.TypeOf(VisitIdentifier(identifier, false));

                return JSValueBuilder.TypeOf(VisitExpression(target));

            case UnaryOperator.Increment:
                return InternalVisitUpdateExpression(unaryExpression);

            case UnaryOperator.Decrement:
                return InternalVisitUpdateExpression(unaryExpression);
        }

        throw new InvalidOperationException();
    }

    // `delete name`, the name read from either tree.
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
            return JSContextBuilder.DeleteIdentifierBesideDirectEval(KeyOfName(id.Name));

        // Inside a `with` of eval code's own, the overlay of the statement also holds the variables the code declares, which
        // `delete` removes.
        var hasStaticVariable = TryGetStaticIdentifierVariable(id, out var variable);
        if (!hasStaticVariable || variable == null)
            return IsEvalCode ? JSContextBuilder.DeleteIdentifierBesideDirectEval(KeyOfName(id.Name)) : JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));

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
                && variable.Expression is not BPropertyExpression { PropertyInfo.Name: nameof(JSVariable.GlobalValue) })
                return JSBooleanBuilder.False;
        }

        return JSContextBuilder.DeleteIdentifier(KeyOfName(id.Name));
    }

    // `delete object.name` and `delete object[key]`.
    private BExpression DeleteMember(AstMemberExpression me)
    {
        // delete of a SuperProperty reference is always a ReferenceError
        // (delete operator runtime semantics step 5a: IsSuperReference).
        // A computed key is still evaluated for its side effects first.
        if (me.Object.Type == FastNodeType.Super)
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
                VisitExpression(me.Property),
                refError);
        }

        // Build `delete base.<key>` for an already-evaluated base expression.
        BExpression DeleteFrom(BExpression baseObj)
        {
            if (me.Computed)
                return JSValueBuilder.Delete(baseObj, VisitExpression(me.Property));

            var mep = me.Property;
            switch (mep.Type)
            {
                case FastNodeType.Literal:
                    AstLiteral l = mep as AstLiteral;
                    if (l.TokenType == TokenTypes.Number)
                        return JSValueBuilder.Delete(baseObj, BExpression.Constant((uint)l.NumericValue));
                    if (l.TokenType == TokenTypes.String)
                        return JSValueBuilder.Delete(baseObj, KeyOfName(l.StringValue));
                    return null;

                case FastNodeType.Identifier:
                    AstIdentifier id = mep as AstIdentifier;
                    return JSValueBuilder.Delete(baseObj, KeyOfName(id.Name));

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
