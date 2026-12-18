using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Rows SC1 and RS1 (milestone SJL-15.5, commit 4; answers 132a, 164a and 165a): an identifier reference lowered
    // from the shared tree's node. Every route of the bridged lowering (VisitIdentifier) is taken in its order, each
    // fact read by the node's offset and name, which are its bridged partner's by construction (the bridge builds the
    // partner's token at the node's offset with its name); the storage stays the lowering's, found by name, and the
    // model's answer only chooses the route (row RS1).
    private BExpression LowerIdentifier(Lib.Identifier node)
        => LowerIdentifierCore(node.Span.Offset, sharedJoin.TokenNameOf(node), throwIfMissing: true);

    // Row SC1 (commit 4; answer 165a): `this`, which the bridge builds as an identifier named `this`: the same lowering,
    // whose `this` route it takes (the model holds no reference at its offset).
    private BExpression LowerThis(Lib.ThisExpression node)
        => LowerIdentifierCore(node.Span.Offset, sharedJoin.TokenNameOf(node), throwIfMissing: true);

    // Row SC1 (commit 4; answer 165a): `super` as an object, the receiver of a super property access, as the bridged
    // lowering (VisitSuper) gives it; reached once member access is lowered on the shared tree. A super call keeps the
    // bridged lowering.
    private BExpression LowerSuperObject() => scope.Top.ThisExpression;

    // Rows SC1 and RS1 (commit 4; answers 132a and 165a): the bridged lowering's identifier body, by offset and name:
    // the undefined fold, `this`, the arguments routes, then the resolution; `throwIfMissing` false is the no-throw
    // form a `typeof` operand takes.
    private BExpression LowerIdentifierCore(int offset, StringSpan name, bool throwIfMissing)
    {
        if (name.Equals("undefined"))
        {
            if (NameReferenceOf(offset, name, out var undefinedReference) && undefinedReference.Kind != NameReferenceKind.Inherited)
            {
                if (undefinedReference.Kind == NameReferenceKind.Global && !GlobalAnswerHasStorage(offset, name))
                    return JSUndefinedBuilder.Value;
            }
            else if (withBoundaries.Count == 0
                && !(TryGetStaticByWalk(name, out var undefinedBinding)
                    && undefinedBinding != null))
            {
                return JSUndefinedBuilder.Value;
            }
        }

        if (name.Equals("this"))
        {
            var thisExpression = scope.Top.ThisExpression;
            if (scope.Top.RootScope.MemberInits != null)
                return JSValueExtensionsBuilder.Coalesce(thisExpression, JSExceptionBuilder.Throw("Must call super constructor before accessing 'this'"));

            return thisExpression;
        }

        if (name.Equals("arguments"))
        {
            if (TryGetArgumentsRoute(offset, name, out var argumentsFacts, out var argumentsRoute))
            {
                var argumentsRead = throwIfMissing && argumentsRoute.ReadExpression != null ? argumentsRoute.ReadExpression : argumentsRoute.Expression;
                return argumentsFacts.InnermostIsWith ? WithObjectLookupOr(name, argumentsRead) : argumentsRead;
            }

            if (withBoundaries.Count == 0 && TryGetBlockScopedArguments(out var lexicalArguments))
                return lexicalArguments.Expression;

            if (isDirectEvalCompilation && scope.Top.RootScope.Function == null)
            {
                var inheritedArguments = throwIfMissing
                    ? JSContextBuilder.ResolveIdentifier(KeyOfName(name))
                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(name));

                if (evalArgumentsPlan != null
                    && NameReferenceOf(offset, name, out var argumentsReference)
                    && argumentsReference.Kind == NameReferenceKind.Inherited)
                {
                    return BExpression.Condition(
                        BExpression.NotEqual(evalArgumentsPlan, BExpression.Constant(null, evalArgumentsPlan.Type)),
                        BExpression.Call(null, ResolveInheritedArgumentsMethod, evalArgumentsPlan, BExpression.Constant(IsStrictMode)),
                        inheritedArguments,
                        typeof(JSValue));
                }

                return inheritedArguments;
            }

            if (isModuleCompilation && scope.Top.RootScope.Function == null)
                return throwIfMissing
                    ? JSContextBuilder.ResolveIdentifierStrict(KeyOfName(name))
                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(name));

            if (scope.Top.RootScope.Function == null && hostArgumentNames == null)
                return LowerIdentifierByResolution(offset, name, throwIfMissing);

            if (IsArrowOf(scope.Top.Function))
            {
                if (TryGetStaticIdentifierVariable(offset, name, out var arrowVariable) && arrowVariable != null)
                    return arrowVariable.Expression;

                if (scope.Top.RootScope.Function == null)
                    return throwIfMissing
                        ? JSContextBuilder.ResolveIdentifier(KeyOfName(name))
                        : JSContextBuilder.Index(KeyOfName(name));
            }

            if (withBoundaries.Count > 0)
            {
                var argumentsKey = KeyOfName(name);
                var argumentsBinding = MaterializeArgumentsBinding().Expression;
                using var withObjectTemp = scope.Top.GetTempVariable(typeof(JSObject));
                var hasWithObject = BExpression.NotEqual(withObjectTemp.Expression, BExpression.Constant(null, typeof(JSObject)));
                return BExpression.Block(
                    new Sequence<BParameterExpression> { withObjectTemp.Variable },
                    BExpression.Assign(withObjectTemp.Expression, JSContextBuilder.ResolveWithObject(argumentsKey)),
                    BExpression.Condition(
                        hasWithObject,
                        JSValueBuilder.Index(withObjectTemp.Expression, argumentsKey),
                        argumentsBinding,
                        typeof(JSValue)));
            }

            return MaterializeArgumentsBinding().Expression;
        }

        return LowerIdentifierByResolution(offset, name, throwIfMissing);
    }

    // Rows SC1 and RS1 (commit 4; answers 132a and 165a): the bridged lowering's resolution (VisitIdentifierByResolution)
    // by offset and name: an eval shadow, the static binding, else the run-time lookup.
    private BExpression LowerIdentifierByResolution(int offset, StringSpan name, bool throwIfMissing)
    {
        if (TryResolveEvalShadow(offset, name, out var shadow))
            return throwIfMissing && shadow.ReadExpression != null ? shadow.ReadExpression : shadow.Expression;

        if (TryGetStaticIdentifierVariable(offset, name, out var variable) && variable != null)
            return throwIfMissing && variable.ReadExpression != null ? variable.ReadExpression : variable.Expression;

        return throwIfMissing
            ? (IsStrictMode
                ? JSContextBuilder.ResolveIdentifierStrict(KeyOfName(name))
                : JSContextBuilder.ResolveIdentifier(KeyOfName(name)))
            : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(name));
    }
}
