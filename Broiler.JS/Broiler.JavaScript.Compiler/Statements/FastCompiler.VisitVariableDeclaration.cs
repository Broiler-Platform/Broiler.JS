using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.LinqExpressions.LambdaGen;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitVariableDeclaration(AstVariableDeclaration variableDeclaration)
    {
        if (TryLowerShared(variableDeclaration, out var lowered))
            return lowered;

        var declarators = new Sequence<DeclaratorUse>(variableDeclaration.Declarators.Count);
        var en = variableDeclaration.Declarators.GetFastEnumerator();
        while (en.MoveNext(out var declarator))
        {
            declarators.Add(declarator.Identifier is AstIdentifier name
                ? new DeclaratorUse(name, null, declarator.Init)
                : new DeclaratorUse(null, declarator.Identifier, declarator.Init));
        }

        return VariableDeclaration(variableDeclaration.Kind, variableDeclaration.Using, variableDeclaration.AwaitUsing, declarators);
    }

    // Row SC1 (commit 5b): one declarator in either tree: its name, or its pattern as a bridged node, which the destructuring
    // engine reads; and its initializer as a bridged node, or null.
    private readonly record struct DeclaratorUse(NameUse? Name, AstExpression Pattern, AstExpression Init);

    // Row SC1 (commit 5b): the body of both paths, given the declaration's kind and its declarators.
    private BExpression VariableDeclaration(FastVariableKind kind, bool dispose, bool async, Sequence<DeclaratorUse> declarators)
    {
        var readOnlyAfterAssign = kind == FastVariableKind.Const;
        var list = new Sequence<BExpression>();
        var top = scope.Top;
        // Record that this scope's disposal must be awaited (an `await using` resource).
        // A sync-only `using` scope disposes synchronously and must not be Yield-wrapped.
        if (dispose && async)
            top.HasAsyncDisposable = true;
        var newScope = kind == FastVariableKind.Const || kind == FastVariableKind.Let;
        var isInsideWith = withBoundaries.Count > 0 || isEvalCodeInsideWith;
        foreach (var d in declarators)
        {
            switch (d.Name != null ? FastNodeType.Identifier : d.Pattern.Type)
            {
                case FastNodeType.Identifier:
                    var id = d.Name.Value;
                    // Only the eval program's OWN top-level `var` belongs to the eval
                    // var environment. A `var` inside a function the eval code declares
                    // is an ordinary function local, and routing it to the eval root
                    // binding broke it twice over: the hoisted local (VisitBlock) is what
                    // reads resolve to, so the initializer store went to a *different*
                    // binding — leaving `eval("(function(){ var x = 42; return x; })()")`
                    // 0 (numeric local) or undefined — and that binding is indexed off the
                    // global object, so the value leaked out as a global `x`. Every other
                    // direct-eval root-hoisting site guards on the same `Function == null`
                    // (VisitBlock, VisitSwitchStatement, VisitProgram); this one did not.
                    var v = isDirectEvalCompilation && top.Function == null && !IsStrictMode && !newScope && !usesDirectEvalLocalVarEnvironment
                        ? GetOrCreateDirectEvalRootVariable(id.Name)
                        : top.CreateVariable(id.Name, JSVariableBuilder.New(id.Name.Value), newScope);
                    if (d.Init == null)
                    {
                        // A fresh lexical binding (let/const) is initialized to undefined. A
                        // bare, already-hoisted `var x;` initializes nothing and produces no
                        // value, so its read is NOT evaluated here: for a direct-eval var whose
                        // name is an existing global accessor that read would fire the getter
                        // (test262 staging/sm/global/bug-320887).
                        // A numeric local never reaches here: the analysis rejects a declarator
                        // with no initializer, since the binding would be observably undefined.
                        if (newScope && v.NumericStorage == null)
                            list.Add(AssignToVariable(v, JSUndefinedBuilder.Value));
                    }
                    else
                    {
                        // Row NE1 (commit 3f; answers 131a, 132a and 148a): the name the model's named evaluation
                        // passes the initializer at this declarator, through its parentheses, or null where it passes
                        // none (a named function or class, a comma, any other expression). It is the source binding's
                        // name, also where the for-loop pass put a temporary in the declarator's place.
                        var namedEvaluationName = NamedEvaluationNameOf(d.Init);
                        // NamedEvaluation: an anonymous class adopts the binding name
                        // during ClassDefinitionEvaluation (before static initializers
                        // run), so thread the name in via the hint consumed by CreateClass.
                        if (d.Init is AstClassExpression && namedEvaluationName != null)
                            anonymousClassNameHint = namedEvaluationName;
                        // Item 3-1's raw arm, on the declarator that produces most of the
                        // population: `var t = a[0] * b + i` inside a loop. The initializer's
                        // value is never consumed here, so the tree can store directly.
                        if (TryCreateSpeculativeTreeStore(v, d.Init) is { } speculativeTreeStore)
                        {
                            list.Add(speculativeTreeStore);
                            break;
                        }

                        // Inside a `with` the declaration's with object is resolved before the initializer
                        // runs and used after it, so its temporary is taken before the initializer is
                        // compiled. Taken afterwards it was the one an identifier write in the initializer
                        // had just released, and `with (o) { var a = x++; }` stored into the object the
                        // write had resolved `x` to.
                        using var resolvedTargetTemp = !newScope && isInsideWith
                            ? top.GetTempVariable(typeof(JSObject))
                            : null;

                        var initExpr = VisitConsumedBy(
                            d.Init,
                            v.NumericStorage != null
                                ? NumberBoxingConversionSite.GuardedTreeRootIntoNumericLocal
                                : NumberBoxingConversionSite.GuardedTreeRootIntoLocal,
                            MissFor(id.Name.Value));
                        // Row NE1 (commit 3f; answers 131a, 148a and 152a): where the model passes no name, a pending
                        // name is cleared as before; where it passes one, a function or arrow is named with it
                        // explicitly, so that the name no longer depends on the store below inferring it (an eval
                        // code's root variable, a plain local, a with object's property and a for-loop temporary do
                        // not). A class is not: the hint above named it when it was created, before its static
                        // elements, and the runtime's placeholder test would only read its name field again.
                        if (namedEvaluationName == null)
                            initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                        else if (d.Init is not AstClassExpression)
                            initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForFieldMethod, initExpr, BExpression.Constant(namedEvaluationName, typeof(string)));
                        if (v.NumericStorage != null)
                        {
                            // Tested BEFORE the lexical branch below, not after. A numeric
                            // local's Expression is a BOXING READ of its raw double, so
                            // assigning through it is an assignment to a method call — which
                            // the IL backend rejects with a NotImplementedException that kills
                            // compilation of the whole script. A numeric local also exists only
                            // in a function with no `with` and no direct eval, so neither the
                            // lexical spill nor the with-object resolution below can apply to
                            // it (docs/performance-roadmap.md item 3-3).
                            list.Add(AssignToVariable(v, initExpr));
                        }
                        else if (newScope)
                        {
                            // The initializer may lower to a value-producing try/finally —
                            // e.g. an array-destructuring assignment `let z = [a] = [5]`,
                            // whose iterator-close runs in a finally. Assigning such a value
                            // directly into the lexical binding's value setter (a method call)
                            // emits invalid IL, since no value can cross the finally to the
                            // call. Spill into a plain local first (which the backend assigns
                            // inside the try), then store that into the binding.
                            using var lexicalInitTemp = top.GetTempVariable(typeof(JSValue));
                            list.Add(BExpression.Block(
                                new Sequence<BParameterExpression> { lexicalInitTemp.Variable },
                                BExpression.Assign(lexicalInitTemp.Expression, initExpr),
                                AssignToVariable(v, lexicalInitTemp.Expression)));
                        }
                        else if (top.Function != null && withBoundaries.Count == 0)
                        {
                            // A function's own variable with no `with` between. The lookup below would ask a caller's `with`
                            // objects in a context that is not a script host's, and those around the function in eval code.
                            list.Add(AssignToVariable(v, initExpr));
                        }
                        else if (isInsideWith
                            && TryGetStaticIdentifierVariable(id, out var staticVar) && staticVar != null)
                        {
                            // The name statically resolves to a local declared inside the
                            // active `with` boundary, so the local shadows any same-named
                            // with-object property. Reads resolve to this local
                            // (TryGetStaticIdentifierVariable), so the initializer must too —
                            // otherwise a `var x = init` whose name collides with a
                            // with-object property would store into the object and leave the
                            // local undefined.
                            list.Add(AssignToVariable(v, initExpr));
                        }
                        else
                        {
                            var key = KeyOfName(id.Name);
                            // Only a `with` in the function that declares the variable lies between the two.
                            using var outsideWithTemp = resolvedTargetTemp == null ? top.GetTempVariable(typeof(JSObject)) : null;
                            var withObjectTemp = resolvedTargetTemp ?? outsideWithTemp;
                            using var initTemp = top.GetTempVariable(typeof(JSValue));
                            var resolveStep = BExpression.Assign(withObjectTemp.Expression, isInsideWith ? ResolveWithObject(id) : JSContextBuilder.ResolveWithObject(key));
                            var initStep = BExpression.Assign(initTemp.Expression, initExpr);
                            // Inside a `with`, ResolveBinding (which with-object, if any, holds
                            // the name) happens BEFORE the Initializer runs, per VariableDeclaration
                            // semantics: the reference is resolved, then the Initializer runs, then
                            // PutValue stores into that already-resolved reference. So
                            // `with (o) { var x = delete o.x; }` resolves the target to o.x first,
                            // and the later assignment re-creates o.x even though the initializer
                            // deleted it. Outside any `with` (the common global/function-scope var),
                            // keep the original init-then-resolve order — ResolveWithObject only
                            // matters at global scope there, and reordering it is a needless change.
                            var first = isInsideWith ? resolveStep : initStep;
                            var second = isInsideWith ? initStep : resolveStep;
                            list.Add(
                                BExpression.Block(
                                    new Sequence<BParameterExpression> { withObjectTemp.Variable, initTemp.Variable },
                                    first,
                                    second,
                                    StoreVar(withObjectTemp, key, v, initTemp.Expression)));
                        }
                    }

                    // Read-only is a property of the JSVariable cell, and a numeric local has
                    // none. It needs none either: NumericLocalAnalysis rejects a const that is
                    // written anywhere, so a name that reached a raw double has no assignment
                    // whose TypeError could go missing.
                    if (readOnlyAfterAssign && v.NumericStorage == null)
                        list.Add(JSVariableBuilder.SetReadOnly(v.Variable, true));

                    if (dispose)
                    {
                        list.Add(top.Disposable.CallExpression<IJSDisposableStack, JSValue, bool>(() => (j, v, b) => 
                        j.AddDisposableResource(v, b), v.Expression, BExpression.Constant(async)));
                    }
                    break;

                case FastNodeType.ObjectPattern:
                    var objectPattern = d.Pattern as AstObjectPattern;
                    using (var temp = top.GetTempVariable())
                    {
                        if (d.Init != null)
                            list.Add(BExpression.Assign(temp.Variable, Visit(d.Init)));

                        CreateAssignment(list, objectPattern, temp.Expression, true, newScope, suppressAnonymousFunctionNameInference: true, readOnlyAfterAssign: readOnlyAfterAssign);

                        if (dispose)
                        {
                            list.Add(top.Disposable.CallExpression<IJSDisposableStack, JSValue, bool>(() => (j, v, b) => 
                            j.AddDisposableResource(v, b), temp.Variable, BExpression.Constant(async)));
                        }
                    }
                    break;

                case FastNodeType.ArrayPattern:
                    var arrayPattern = d.Pattern as AstArrayPattern;
                    using (var temp = scope.Top.GetTempVariable())
                    {
                        if (d.Init != null)
                            list.Add(BExpression.Assign(temp.Variable, Visit(d.Init)));

                        CreateAssignment(list, arrayPattern, temp.Expression, true, newScope, suppressAnonymousFunctionNameInference: true, readOnlyAfterAssign: readOnlyAfterAssign);
                        if (dispose)
                        {
                            list.Add(top.Disposable.CallExpression<IJSDisposableStack, JSValue, bool>(() => (j, v, b) => 
                            j.AddDisposableResource(v, b), temp.Variable, BExpression.Constant(async)));
                        }
                    }
                    break;

                default:
                    throw new FastParseException(d.Pattern.Start, $"Invalid pattern {d.Pattern.Type}");
            }
        }

        if (list.Count == 1)
        {
            var e = list[0];
            return e;
        }
        var r = BExpression.Block(list);
        return r;
    }
}
