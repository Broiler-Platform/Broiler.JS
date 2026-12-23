using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Resolves <paramref name="reference"/> to an EvalShadowVariable binding when the
    // current position is inside a sloppy function whose parameter list contains a
    // direct eval (<see cref="evalShadowBoundary"/>) AND the name resolves to a
    // binding OUTSIDE that function. The shadow forwards to the outer binding until
    // the eval introduces the var, and — being an ordinary function-scope binding —
    // is captured by closures so they observe the eval-introduced value even after
    // the function returns. Returns false (use ordinary resolution) for names bound
    // inside the boundary function or names with no outer binding to forward to.
    // Row RS2 (commit 3a, answer 74a): the model's Dynamic/SloppyDirectEval answer selects this lowering. A reference gets
    // a shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built at the boundaries
    // the walk below crosses, which must be the boundaries those entries name (CheckCrossedBoundaries), and a walk that
    // crosses another boundary throws: the model and the lowering must not disagree on where a direct eval's var may land.
    // Compared are the SloppyDirectEval entries only, less one of the function whose Parameters scope binds the name (that
    // function's own body eval keeps the base's lowering: the walk returns false inside it). `arguments` keeps the base's
    // exclusion here: an arrow's `arguments` the model answers Dynamic is routed by TryGetArgumentsRoute, its own walk.
    // Commit 3b (design-3b 3.3, M5 restored; amendment of 2026-12-15, A-6): `arguments` is the only name test left; `this`
    // has no reference answer at its offset, so the gate below misses it, `super` is no identifier, and `eval` and
    // `undefined` take the model's answer like any name. Where the model's fallback is Global, the shadow forwards to a
    // binding outside the boundary only when this compiler holds that name's binding (M8, design-3b 3.5 site (b)).
    private bool TryResolveEvalShadow(NameUse reference, out FastFunctionScope.VariableScope shadow)
    {
        shadow = null;
        var boundary = evalShadowBoundary;
        if (boundary == null)
            return false;

        var name = reference.Name;
        if (name.Equals("arguments"))
            return false;

        if (!TryGetReferenceFacts(reference, out var facts) || !facts.HasSloppyDirectEvalEntry || NamesVariableBeyondCallersWith(reference))
            return false;

        // A `with` object between the reference and the binding may have the name, so the run-time lookup resolves it
        // (JSContext.ResolveWithObject). A `with` outside the binding has no part in the resolution.
        if (facts.WithEntryCount != 0)
            return false;

        var withinBoundary = true;
        FastFunctionScope.VariableScope outer = null;
        var outerIsGlobal = false;
        // The eval-boundary function scopes the reference crosses to reach `outer`,
        // collected innermost-first. A binding introduced by an eval in the inner
        // boundary must be able to shadow one introduced by an eval in an enclosing
        // boundary, which must in turn shadow the real outer binding — so a shadow is
        // created at EACH crossed boundary and chained (inner forwards to next-outer).
        var crossedBoundaries = new List<FastFunctionScope>();
        for (var s = scope.Top; s != null; s = s.Parent)
        {
            if (s.TryGetOwnVariable(name, out var v) && v.CaptureExpression != null)
            {
                if (v.IsEvalShadow)
                {
                    // An existing shadow at a crossed boundary already forwards correctly;
                    // reuse it as the outer binding for any (inner) boundaries still to chain.
                    outer = v;
                    outerIsGlobal = false;
                    break;
                }

                if (withinBoundary)
                    return false; // an ordinary binding declared inside the boundary function

                // Row RS3 (commit 3b; design-3b 3.3 M8, site (b)): a binding outside for a reference whose model fallback is
                // Global is forwarded to only where this compiler holds the name's binding (a host's argument, a Script's
                // Annex B alias); otherwise no shadow is made and the reference takes its route, the run-time lookup, which
                // finds the eval's frame binding.
                if (NameReferenceOf(reference, out var shadowReference)
                    && shadowReference.FallbackKind == NameReferenceKind.Global
                    && !GlobalAnswerHasStorage(reference))
                    return false;

                outer = v; // a binding in an enclosing scope: shadow it
                // Only a `var`/function global (a global-object-backed binding) is read
                // and written through JSVariable.GlobalValue. A top-level `let`/`const`
                // is a LEXICAL binding that is NOT a property of the global object — it is
                // its own JSVariable storage like a function local — so it must use
                // GetValue/SetValue. Treating it as global made the shadow read the
                // (absent) global-object property and observe undefined.
                //
                // A sloppy direct eval running in a FUNCTION's variable environment also has
                // Function == null on its program scope, but its top-level `var`s live in that
                // function's activation as ordinary JSVariable storage (VisitProgram →
                // JSContext.GetOrCreateDirectEvalLocalBinding), not on the global object.
                // Forwarding those through GlobalValue read and wrote the global property instead
                // of the caller's binding, and the getter's `_value = ctx[key]` write-back then
                // clobbered the caller's own cell with the global value (test262
                // staging/sm/eval/exhaustive-fun-normalcaller-direct-normalcode saw the global 17
                // where the eval's `var x = 4` had already reached the caller).
                outerIsGlobal = s.Function == null
                    && !v.IsLexical
                    && !v.IsFunctionName
                    && !(isDirectEvalCompilation && usesDirectEvalLocalVarEnvironment);
                break;
            }

            // Collect eval-boundary scopes the reference crosses. The innermost boundary
            // (evalShadowBoundary) is recorded here too; `withinBoundary` flips when we
            // pass it so a binding owned inside it falls back to ordinary resolution.
            if (s.IsEvalShadowBoundary)
                crossedBoundaries.Add(s);

            if (ReferenceEquals(s, boundary))
                withinBoundary = false;
        }

        if (outer == null)
            return false; // undeclared name: nothing to forward to

        CheckCrossedBoundaries(facts, crossedBoundaries, complete: !outer.IsEvalShadow);

        // Build the shadow chain outermost→innermost: the outermost crossed boundary
        // forwards to the real outer binding; each inner boundary forwards to the
        // shadow of the next-outer boundary. Reuse a boundary's existing shadow.
        var nextOuterVariable = outer.CaptureExpression;
        var nextOuterIsGlobal = outer.IsEvalShadow ? false : outerIsGlobal;
        FastFunctionScope.VariableScope created = null;
        for (var i = crossedBoundaries.Count - 1; i >= 0; i--)
        {
            var b = crossedBoundaries[i];
            if (b.TryGetOwnVariable(name, out var existing) && existing.IsEvalShadow)
            {
                created = existing;
            }
            else
            {
                created = b.CreateEvalShadow(name, nextOuterVariable, nextOuterIsGlobal);
            }

            nextOuterVariable = created.Variable;
            // Chained shadows forward to another JSVariable via GetValue/SetValue, never
            // through a global-object property.
            nextOuterIsGlobal = false;
        }

        if (created != null)
            shadow = created;                 // innermost shadow of the freshly built chain
        else if (outer.IsEvalShadow)
            shadow = outer;                   // existing shadow, no inner boundary to chain
        else
            // Defensive: no crossed boundary (shouldn't happen once the binding is found
            // outside the active boundary) — single shadow on the active boundary.
            shadow = boundary.CreateEvalShadow(name, outer.CaptureExpression, outerIsGlobal);
        return true;
    }

    protected override BExpression VisitIdentifier(AstIdentifier identifier)
        => TryLowerShared(identifier, out var lowered) ? lowered : VisitIdentifier(identifier, true);

    // Row RS2 (commit 3b): the plan's read, the run-time half in DirectEvalSupport.
    private static readonly System.Reflection.MethodInfo ResolveInheritedArgumentsMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.ResolveInheritedArguments))
        ?? throw new System.InvalidOperationException("DirectEvalSupport.ResolveInheritedArguments not found");

    private static bool IsScopeInsideWithBoundary(FastFunctionScope declarationScope, FastFunctionScope boundary)
    {
        if (ReferenceEquals(declarationScope, boundary))
            return false;

        for (var current = declarationScope.Parent; current != null; current = current.Parent)
        {
            if (ReferenceEquals(current, boundary))
                return true;
        }

        return false;
    }

    // Rows RS1 to RS3 (milestone SJL-15.5, commit 3b; design-3b 3.1 as amended): the model's answer chooses the route, and
    // the storage stays the lowering's (RS1 field 4). `arguments` keeps the base's walk at the head (amendment A-4), so commit
    // 3a's routes for it run first and its other reads and writes stay as 3a left them; so does a reference with no answer.
    // A Dynamic answer with a With entry takes the base's walk and with lookup (design-3b 3.4 item 1); any other Dynamic
    // answer takes its fallback's route.
    private bool TryGetStaticIdentifierVariable(NameUse identifier, out FastFunctionScope.VariableScope variable)
    {
        if (identifier.Name.Equals("arguments") || !NameReferenceOf(identifier, out var reference))
            return TryGetStaticByWalk(identifier, out variable);

        switch (reference.Kind)
        {
            case NameReferenceKind.Dynamic when reference.HasWithEntry:
                return TryGetStaticByWalk(identifier, out variable);
            case NameReferenceKind.Dynamic:
                return TryGetStorageByKind(identifier, reference.FallbackKind, out variable);
            default:
                return TryGetStorageByKind(identifier, reference.Kind, out variable);
        }
    }

    // Commit 3b (design-3b 3.1 and 3.5 site (a)): Static and Inherited take the walk's binding, the base's. Global takes the
    // run-time lookup (no binding), unless this compiler holds the name's binding (GlobalAnswerHasStorage); then the walk,
    // which finds it, and a walk that finds nothing gives no binding, the run-time lookup, never a throw.
    private bool TryGetStorageByKind(NameUse identifier, NameReferenceKind kind, out FastFunctionScope.VariableScope variable)
    {
        if (kind == NameReferenceKind.Global && !GlobalAnswerHasStorage(identifier))
        {
            variable = null;
            return false;
        }

        return TryGetStaticByWalk(identifier, out variable);
    }

    // Row RS3 (commit 3b; design-3b 3.1): a host's argument name, a parameter of the wrapper the module loader compiles (a
    // CommonJS module's exports, require, module, __filename, __dirname and import; an ES module's import and #module),
    // whose binding the constructor makes from its argsList while the model, reading a Script, answers Global.
    private bool IsHostArgumentName(NameUse identifier)
        => hostArgumentNames != null && hostArgumentNames.Contains(identifier.Name.Value);

    // Row RS3 (commit 3b; design-3b 3.5): the Global answers whose binding this compiler holds: a host's argument name, and
    // a Script's Annex B alias the model lists.
    private bool GlobalAnswerHasStorage(NameUse identifier)
        => IsHostArgumentName(identifier) || IsScriptAnnexBAliasName(identifier.Name);

    // Before the static lookup of a write's target. Where `arguments` is first used as that target, in a function or in an
    // arrow inside one, the lookup finds its binding only once a reference has made it, and the write would go to a global of
    // that name; so make it first, as a read does. At a program's root there is none to make.
    private void MakeArgumentsBindingFor(NameUse target)
    {
        if (target.Name.Equals("arguments") && scope.Top.RootScope.Function != null)
            VisitIdentifier(target, false);
    }

    // The base's walk (TryGetStaticIdentifierVariable's body until commit 3b, unchanged).
    private bool TryGetStaticByWalk(NameUse identifier, out FastFunctionScope.VariableScope variable)
    {
        variable = null;
        if (NamesVariableBeyondCallersWith(identifier))
            return false;

        if (withBoundaries.Count == 0)
        {
            variable = scope.Top.GetVariable(identifier.Name, true);
            return true;
        }

        var boundary = withBoundaries.Peek();
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (!current.TryGetOwnVariable(identifier.Name, out var ownVariable))
                continue;

            if (IsScopeInsideWithBoundary(current, boundary))
            {
                variable = ownVariable;
                return true;
            }

            return false;
        }

        return false;
    }

    private BExpression VisitIdentifierReference(AstIdentifier identifier)
    {
        if (identifier.Name.Equals("arguments")
            && IsArrowOf(scope.Top.Function))
        {
            if (parameterInitializerDepth > 0)
                return JSContextBuilder.Index(KeyOfName(identifier.Name));

            if (TryGetStaticIdentifierVariable(identifier, out var arrowVariable) && arrowVariable != null)
                return arrowVariable.Expression;

            return JSContextBuilder.Index(KeyOfName(identifier.Name));
        }

        if (TryGetStaticIdentifierVariable(identifier, out var variable) && variable != null)
            return variable.Expression;

        return JSContextBuilder.Index(KeyOfName(identifier.Name));
    }

    private BExpression VisitIdentifier(NameUse identifier, bool throwIfMissing)
    {
        if (identifier.Name.Equals("undefined"))
        {
            // `undefined` is a PROPERTY of the global object, not a keyword: non-writable,
            // non-enumerable and non-configurable, so a reference that resolves to it always
            // evaluates to the undefined value and can be folded to it. A BINDING of that name
            // shadows the property and cannot — `function f(undefined) { return undefined }`
            // returns its argument, and `let undefined = 1` is legal in both modes — nor can a
            // reference under a `with`, whose object may supply an `undefined` of its own.
            // Folding unconditionally made every such binding read as the undefined value.
            // Row RS3 (commit 3b; design-3b 3.2, M6 revised, site (c)): a Global answer is folded unless this compiler holds
            // the name's binding; a Static or Dynamic answer, and a Global one with such a binding, are not folded and take
            // their route; an Inherited answer (eval code) and a reference with no answer keep the base's fold by binding
            // presence.
            if (NameReferenceOf(identifier, out var undefinedReference) && undefinedReference.Kind != NameReferenceKind.Inherited)
            {
                if (undefinedReference.Kind == NameReferenceKind.Global && !GlobalAnswerHasStorage(identifier))
                    return JSUndefinedBuilder.Value;
            }
            else if (withBoundaries.Count == 0
                && !isEvalCodeInsideWith
                && !(TryGetStaticByWalk(identifier, out var undefinedBinding)
                    && undefinedBinding != null))
            {
                return JSUndefinedBuilder.Value;
            }
        }

        if (identifier.Name.Equals("this"))
        {
            var thisExpression = scope.Top.ThisExpression;
            if (scope.Top.RootScope.MemberInits != null)
                return JSValueExtensionsBuilder.Coalesce(thisExpression, JSExceptionBuilder.Throw("Must call super constructor before accessing 'this'"));

            return thisExpression;
        }

        if (identifier.Name.Equals("arguments"))
        {
            // Row EE1 (commit 2): `arguments` in a class field initializer (ClassFieldDefinition's ContainsArguments) is the
            // library's early error at the parse; the compiler's own check is deleted.

            // Row RS2 (commit 3a; design-3a 3.3 and 3.5 item 5, amendment A-6): an `arguments` reference the model answers
            // Dynamic is read through 3a's bindings, chosen by its first entry 3a lowers (With entries, and the binding
            // function's own entry, left out): BlockFunction through the holder's own binding; an arrow's SloppyDirectEval
            // through the eval shadow at that boundary, chained outward by the model's entries (in a holder that is its own
            // boundary, the holder's binding itself). Where a `with` lies between, its object is asked first, unless one of
            // those inside it has the name, and this binding is the fallback. It stands before
            // TryGetBlockScopedArguments, which would meet an enclosing holder's binding before a nested boundary's
            // shadow, and before the direct-eval check, so a holder at eval code's top level reads its binding.
            // With no such entry, or nothing outward to forward to, the base's branch below runs.
            if (TryGetArgumentsRoute(identifier, out var argumentsFacts, out var argumentsRoute))
            {
                if (argumentsFacts.WithEntryCount != 0 && TryResolveBeyondWiths(identifier, out var argumentsBeyondWiths))
                    return ReadBeyondWiths(identifier, argumentsBeyondWiths, isTypeof: !throwIfMissing);

                return throwIfMissing && argumentsRoute.ReadExpression != null ? argumentsRoute.ReadExpression : argumentsRoute.Expression;
            }

            // A lexical binding named `arguments` declared in an INNER block scope (a
            // `let`/`const`/`class` or a block-level function declaration) shadows the
            // function's arguments object within that block, so `arguments` there must
            // resolve to that binding — not the materialised arguments object. (A
            // `var arguments` instead lives in the function root and shares the arguments
            // binding, handled by MaterializeArgumentsBinding below.) Skipped under an
            // active `with`, whose object may dynamically provide `arguments`; that path
            // keeps the existing with-aware handling. (test262 annexB block-decl-func-skip-
            // arguments, language/.../arguments lexical-shadow cases.)
            if (withBoundaries.Count == 0 && TryGetBlockScopedArguments(out var lexicalArguments))
                return lexicalArguments.Expression;

            // A direct eval body has no `arguments` of its own — references resolve to the
            // ENCLOSING function's `arguments` binding via the scope chain at runtime
            // (test262 sm/extensions/function-caller-skips-eval-frames probes
            // `arguments.callee` inside an eval, which only works when it sees the outer
            // function's mapped arguments object — not a freshly materialised empty one).
            // The non-eval scope here would otherwise materialise an arguments binding in
            // the eval's program scope (which has no function / parameters), giving an
            // empty unmapped arguments object whose `callee` is the strict-mode poison.
            //
            // This applies ONLY to references lexically inside the eval program body
            // itself (RootScope.Function == null). An ordinary function DECLARED within
            // the eval (`eval('(function f(){ return arguments[0]; })(7)')`) has its own
            // arguments object — its RootScope is that function (Function != null) — and
            // must materialise it like any function, not leak to the enclosing frame's
            // arguments via dynamic resolution (test262 sm/strict/10.6 arguments index
            // writability/configurability under eval).
            if (isDirectEvalCompilation && scope.Top.RootScope.Function == null)
            {
                var inheritedArguments = throwIfMissing
                    ? JSContextBuilder.ResolveIdentifier(KeyOfName(identifier.Name))
                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));

                // Row RS2 (commit 3b; design-3b 3.4 item 3, amendment A-11 and A-12, correction-1 1.2 item 5): where the model
                // answers eval code's `arguments` Inherited, it reads the inherited-arguments plan its eval program took
                // (#evalArgumentsPlan, which arrows made here close over): the with objects that lie inside the function owning
                // `arguments`, innermost first, then the lookup without with scopes. With no plan, and for any other answer,
                // the base's run-time lookup.
                if (evalArgumentsPlan != null
                    && NameReferenceOf(identifier, out var argumentsReference)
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

            // Module code is not a function body: at its top level `arguments` is an ordinary
            // free reference (to a global of that name, if any), not an arguments object.
            if (isModuleCompilation && scope.Top.RootScope.Function == null)
                return throwIfMissing
                    ? JSContextBuilder.ResolveIdentifierStrict(KeyOfName(identifier.Name))
                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));

            // Row FF3 (commit 3e; answer 141a): a Script has no arguments binding (EnvironmentFacts.Arguments is null for a
            // Script, and an arrow has none of its own), so at a Script's program root, an arrow's at its top level among
            // them, a reference, read or written, leaves this branch and resolves as any other name: a Script's var or Annex
            // B binding of the name, a with object's property, the global object's, or none. A root the compiler was given
            // host argument names for (a module wrapper compiled as a Script, whose root binds its call's arguments) keeps
            // the object below.
            if (scope.Top.RootScope.Function == null && hostArgumentNames == null)
                return VisitIdentifierByResolution(identifier, throwIfMissing);

            if (IsArrowOf(scope.Top.Function))
            {
                // An arrow in a parameter initializer (`function g(h = () => arguments)`)
                // refers to the enclosing function's `arguments` exactly like an arrow in
                // the body. Fall through to the shared materialisation path (which targets
                // the arrow's RootScope — the enclosing function) instead of emitting a
                // runtime identifier lookup that finds no such binding and throws
                // "arguments is not defined".
                // The enclosing function's own name, `(function arguments() { return () => arguments })`, is outside its
                // arguments object, which may not be made yet.
                if (TryGetStaticIdentifierVariable(identifier, out var arrowVariable) && arrowVariable is { IsFunctionName: false })
                    return arrowVariable.Expression;

                // An arrow has no `arguments` of its own — it refers to the enclosing
                // function's. An arrow's RootScope IS that enclosing function's scope, so
                // fall through to materialise the binding there (the function may have
                // referenced `arguments` only from inside this arrow, so it does not exist
                // yet). At program scope there is no enclosing function, so `arguments`
                // stays an unbound free reference.
                if (scope.Top.RootScope.Function == null)
                    return throwIfMissing
                        ? JSContextBuilder.ResolveIdentifier(KeyOfName(identifier.Name))
                        : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));
            }

            // Inside a `with`, an unqualified `arguments` first resolves against the
            // with-object — whose own `arguments` property shadows the function's
            // arguments binding (`with ({ arguments: 42 }) { arguments }` is 42) — and
            // only falls back to that binding when the with-object does not provide it, or
            // to a binding of the name in a block or in an arrow's body between the two.
            // This mirrors the `delete arguments` with-aware path.
            if (withBoundaries.Count > 0)
            {
                var argumentsKey = KeyOfName(identifier.Name);
                var argumentsBinding = VisibleArgumentsBinding().Expression;
                using var withObjectTemp = scope.Top.GetTempVariable(typeof(JSObject));
                var hasWithObject = BExpression.NotEqual(withObjectTemp.Expression, BExpression.Constant(null, typeof(JSObject)));
                return BExpression.Block(
                    new Sequence<BParameterExpression> { withObjectTemp.Variable },
                    BExpression.Assign(withObjectTemp.Expression, ResolveWithObject(identifier)),
                    BExpression.Condition(
                        hasWithObject,
                        JSValueBuilder.Index(withObjectTemp.Expression, argumentsKey),
                        argumentsBinding,
                        typeof(JSValue)));
            }

            return MaterializeArgumentsBinding().Expression;
        }

        return VisitIdentifierByResolution(identifier, throwIfMissing);
    }

    // Whether a variable is one that sloppy eval code declares in a function's variable environment, whose reads and writes
    // look the name up again once `delete` has removed it (commit 8d; answer 200a).
    private static bool IsRemovableByDelete(FastFunctionScope.VariableScope variable)
        => variable.Expression is BPropertyExpression { PropertyInfo.Name: nameof(JSVariable.RemovableValue) };

    // The variable's own cell, removed or not, for a store that is no reference to its name.
    private static BExpression CellOf(FastFunctionScope.VariableScope variable)
        => IsRemovableByDelete(variable) ? JSVariable.ValueExpression(variable.Variable) : variable.Expression;

    // The resolution of a name the branches above leave (every name but `this`, a folded `undefined` and an `arguments`
    // the branch keeps; from commit 3e a Script's top-level `arguments` too): an eval shadow, the static binding, else the
    // run-time lookup.
    private BExpression VisitIdentifierByResolution(NameUse identifier, bool throwIfMissing)
    {
        if (TryResolveEvalShadow(identifier, out var shadow))
            // Same split as the static path below: a throwing read takes the dedicated read
            // expression, which raises ReferenceError once the forwarded-to global var has been
            // deleted; `typeof` (throwIfMissing == false) keeps the plain Expression, which must
            // answer undefined rather than throw.
            return throwIfMissing && shadow.ReadExpression != null ? shadow.ReadExpression : shadow.Expression;

        if (TryResolveBeyondWiths(identifier, out var beyondWiths))
            return ReadBeyondWiths(identifier, beyondWiths, isTypeof: !throwIfMissing);

        if (TryGetStaticIdentifierVariable(identifier, out var variable) && variable != null)
            // A throwing read prefers the binding's dedicated read expression when it has one
            // (an eval-introduced global var, whose read must throw once deleted); `typeof` and the
            // write path keep the plain Expression.
            return throwIfMissing
                ? variable.ReadExpression ?? variable.Expression
                : IsRemovableByDelete(variable) ? JSVariable.RemovableValueExpression(variable.Variable, orUndefined: true) : variable.Expression;

        return throwIfMissing
            // A strict reference resolving through an active `with` scope (a strict function nested
            // in a sloppy `with`) throws if the binding was deleted by @@unscopables; a sloppy one
            // yields undefined. Either form throws for a genuinely undeclared name.
            ? (IsStrictMode
                ? JSContextBuilder.ResolveIdentifierStrict(KeyOfName(identifier.Name))
                : JSContextBuilder.ResolveIdentifier(KeyOfName(identifier.Name)))
            : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));
    }

    // The binding `arguments` names here where no `with` object has the name: a block's or an arrow body's own, else the
    // function's object (commit 6e).
    private FastFunctionScope.VariableScope VisibleArgumentsBinding()
        => TryGetBlockScopedArguments(out var own) ? own : MaterializeArgumentsBinding();

    // Finds a lexical `arguments` binding declared in an inner block scope (a
    // `let`/`const`/`class` or a block-level function declaration) that shadows the
    // function's arguments object. Walks the block (and arrow) scopes from the current
    // position up to — but NOT including — the function root that owns the arguments
    // object (the unique scope where <c>s == s.RootScope</c>): a `var arguments` lives in
    // that root and must keep sharing the arguments binding via MaterializeArgumentsBinding.
    private bool TryGetBlockScopedArguments(out FastFunctionScope.VariableScope variable)
    {
        variable = null;
        for (var s = scope.Top; s != null && !ReferenceEquals(s, s.RootScope); s = s.Parent)
        {
            if (s.TryGetOwnVariable("arguments", out var v) && v.Variable != null)
            {
                variable = v;
                return true;
            }
        }

        return false;
    }

    // Creates (or returns) the ordinary function's own `arguments` binding in the
    // function (root) scope, initialized to the arguments object — mapped to the
    // parameters in sloppy mode with a simple parameter list, unmapped otherwise.
    // Both an `arguments` reference and a `var arguments` declaration resolve here so
    // they share one binding (test262 S13_A15_T2: `var arguments = x` overrides it).
    internal FastFunctionScope.VariableScope MaterializeArgumentsBinding()
    {
        var functionScope = scope.Top.RootScope;

        // Already materialized (an earlier reference or the var-hoisting pass).
        if (functionScope.TryGetOwnVariable("arguments", out var existing))
            return existing;

        var argumentsObject = JSArgumentsBuilder.New(functionScope.ArgumentsExpression);
        // Row FF3 (commit 3e; answer 141a): mapped where the model says the function's object is (ArgumentsMapped: needed,
        // and the function's own code sloppy with a simple parameter list), not by the strictness of the code where the
        // first reference is compiled.
        // Row SC1 (commit 6a): such a list holds names alone, so the parameters are the model's parameter names.
        if (functionScope.Function != null
            && FunctionFactsOf(functionScope.Function) is { ArgumentsMapped: true, ParameterNames: var parameterNames })
        {
            var parameterCount = parameterNames.Length;
            var mappedParameters = new BExpression[parameterCount];
            var seenNames = new HashSet<string>();

            for (var i = parameterCount - 1; i >= 0; i--)
            {
                var parameterName = parameterNames[i];
                if (!seenNames.Add(parameterName))
                {
                    mappedParameters[i] = BExpression.Constant(null, typeof(JSVariable));
                    continue;
                }

                mappedParameters[i] = functionScope.GetVariable(parameterName).Variable;
            }

            argumentsObject = JSArgumentsBuilder.NewMapped(functionScope.ArgumentsExpression, BExpression.NewArrayInit(typeof(JSVariable), mappedParameters));
        }

        return functionScope.CreateVariable("arguments", argumentsObject);
    }
}
