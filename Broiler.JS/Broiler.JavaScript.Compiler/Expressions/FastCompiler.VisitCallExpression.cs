using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.LambdaGen;
using Broiler.JavaScript.Runtime;
using System;
using System.Collections.Generic;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Rows DE3 and FF6 (commit 1): the overload with the caller's records and the inherited context, the captured
    // bindings' positions and the derived class's field initializer, before tailCall.
    private static readonly System.Reflection.MethodInfo DirectEvalMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.Execute), [typeof(Arguments), typeof(JSValue), typeof(JSValue), typeof(FrameToken), typeof(bool), typeof(bool), typeof(string[]), typeof(JSVariable[]), typeof(JSVariable[]), typeof(string[]), typeof(string[]), typeof(string[]), typeof(bool), typeof(bool), typeof(bool), typeof(JSValue), typeof(bool), typeof(bool), typeof(JSValue), typeof(JSVariable), typeof(string[]), typeof(JSValue), typeof(string[]), typeof(int), typeof(bool), typeof(string[]), typeof(int), typeof(int[]), typeof(JSValue), typeof(bool)])
        ?? throw new InvalidOperationException("DirectEvalSupport.Execute(Arguments, JSValue, JSValue, FrameToken, bool, bool, string[], JSVariable[], JSVariable[], string[], string[], string[], bool, bool, bool, JSValue, bool, bool, JSValue, JSVariable, string[], JSValue, string[], int, bool, string[], int, int[], JSValue, bool) not found");

    protected override BExpression VisitCallExpression(AstCallExpression callExpression)
    {
        var ce = VisitCallExpression(callExpression.Callee, callExpression.Arguments, callExpression.Coalesce, callExpression.InOptionalChain);
        return ce;
    }

    protected (IFastEnumerable<BExpression> args, bool hasSpread) VisitArguments(IFastEnumerable<AstExpression> arguments)
    {
        var args = new Sequence<BExpression>(arguments.Count);
        bool hasSpread = false;
        var e = arguments.GetFastEnumerator();

        while (e.MoveNext(out var ae))
        {
            if (ae.Type != FastNodeType.SpreadElement)
            {
                args.Add(VisitConsumedBy(ae, NumberBoxingConversionSite.GuardedTreeRootIntoArgument));
                continue;
            }

            // spread....
            var sae = (ae as AstSpreadElement)!.Argument;
            args.Add(JSSpreadValueBuilder.New(Visit(sae)));
            hasSpread = true;
        }

        var result = args.Any() ? (args, hasSpread) : (Sequence<BExpression>.Empty, false);
        return result;
    }

    protected BExpression VisitArguments(BExpression? thisArg, IFastEnumerable<AstExpression> arguments, BExpression? newTarget = null)
    {
        var args = new Sequence<BExpression>(arguments.Count);
        bool hasSpread = false;
        var e = arguments.GetFastEnumerator();

        while (e.MoveNext(out var ae))
        {
            if (ae.Type != FastNodeType.SpreadElement)
            {
                args.Add(VisitConsumedBy(ae, NumberBoxingConversionSite.GuardedTreeRootIntoArgument));
                continue;
            }

            // spread....
            var sae = (ae as AstSpreadElement)!.Argument;
            args.Add(JSSpreadValueBuilder.New(Visit(sae)));
            hasSpread = true;
        }

        if (!args.Any())
        {
            if (thisArg == null)
                return ArgumentsBuilder.Empty();

            return ArgumentsBuilder.NewEmpty(thisArg);
        }

        thisArg ??= JSUndefinedBuilder.Value;
        if (hasSpread)
        {
            var r = ArgumentsBuilder.Spread(thisArg, args);
            return r;
        }

        var result = ArgumentsBuilder.New(thisArg, args);
        return result;
    }

    protected BExpression VisitCallExpression(AstExpression callee, IFastEnumerable<AstExpression> arguments, bool coalesce = false, bool inChain = false)
    {
        if (!coalesce
            && callee is AstIdentifier identifier
            && identifier.Name.Equals("eval"))
        {
            // `eval(...)` is a *direct* eval candidate whenever the callee is the
            // IdentifierReference "eval" — regardless of whether that name resolves to a
            // local binding (a parameter, `var eval = …`, or a `with`-object property) or
            // the global. Whether it is actually a direct eval is decided at RUNTIME by
            // DirectEvalSupport.Execute, which compares the resolved callee to %eval% and
            // falls back to an ordinary call when it differs. So a shadowed `eval` that
            // still holds the real %eval% (test262 sm/global/eval-02 directArg/directVar)
            // must run as a direct eval, evaluating its source in the caller's scope —
            // hence resolve the callee through the static binding when there is one rather
            // than skipping the direct-eval path entirely.
            // Row RS2 (commit 3b; design-3b 3.4 item 2 as amended): where the walk finds no binding of `eval` and the callee's
            // answer has a With entry, the callee is probed once, before the arguments, as the with-callee branch below
            // probes (ResolveWithObject, then the with object's binding value, else the lookup without with scopes), and the
            // argument list's `this` is the with object that supplies the callee, else undefined (EvaluateCall's
            // WithBaseObject). Only the `this` an ordinary call of a callee that is not %eval% receives changes; a direct
            // eval's own `this` (thisArg below) never does.
            var hasEvalReference = NameReferenceOf(identifier, out var evalReference);
            FastFunctionScope.VariableScope evalWithObject = null;
            FastFunctionScope.VariableScope evalCalleeValue = null;
            BExpression evalCalleeProbe = null;
            BExpression evalThis = null;
            BExpression evalCallee;
            if (TryGetStaticIdentifierVariable(identifier, out var evalVariable) && evalVariable != null)
            {
                evalCallee = evalVariable.Expression;
            }
            else if (hasEvalReference && evalReference.HasWithEntry)
            {
                var evalKey = KeyOfName(identifier.Name);
                evalWithObject = scope.Top.GetTempVariable(typeof(JSObject));
                evalCalleeValue = scope.Top.GetTempVariable(typeof(JSValue));
                var hasEvalWithObject = BExpression.NotEqual(evalWithObject.Expression, BExpression.Constant(null, typeof(JSObject)));
                evalThis = BExpression.Condition(
                    hasEvalWithObject,
                    BExpression.Convert(evalWithObject.Expression, typeof(JSValue)),
                    JSUndefinedBuilder.Value,
                    typeof(JSValue));
                evalCalleeProbe = BExpression.Block(
                    BExpression.Assign(evalWithObject.Expression, JSContextBuilder.ResolveWithObject(evalKey)),
                    BExpression.Assign(
                        evalCalleeValue.Expression,
                        BExpression.Condition(
                            hasEvalWithObject,
                            JSContextBuilder.GetWithObjectBindingValue(evalWithObject.Expression, evalKey, IsStrictMode),
                            JSContextBuilder.ResolveIdentifierWithoutWithScopes(evalKey),
                            typeof(JSValue))));
                evalCallee = evalCalleeValue.Expression;
            }
            else
            {
                evalCallee = JSContextBuilder.ResolveIdentifier(KeyOfName(identifier.Name));
            }

            var paramArray = VisitArguments(evalThis, arguments);
            // Row RS2 (commit 3b; design-3b 3.4 item 3, the plan's last step "then the function's arguments binding";
            // the dated remake text of 2026-12-15, item 2): the plan's count is read before the call's captured
            // bindings, and where there is a plan the function that owns arguments makes its binding now
            // (MaterializeArgumentsBinding works on the call's root scope, which is that function's, and returns the
            // binding where it is made already). The call then passes it and the plan's last step finds it, also
            // where the function's eval detector misses the call (a catch parameter's or an arrow parameter's pattern
            // default) and where the call stands in the function's own parameter list, which is compiled before the
            // function makes the binding for its body.
            var planWithCount = hasEvalReference && evalReference.HasWithEntry ? InheritedArgumentsPlanWithCount(identifier) : 0;
            // So it does where every `with` is outside the function: the eval code then finds the binding before their objects.
            if (planWithCount > 0 || (withBoundaries.Count > 0 && scope.Top.RootScope.Function != null))
                MaterializeArgumentsBinding();
            var lexicalBindings = CaptureDirectEvalLexicalBindings();
            var capturedBindings = CaptureDirectEvalBindings();
            var capturedBindingPositions = CaptureDirectEvalBindingPositions();
            var capturedBindingLexicalNames = CaptureDirectEvalBindingLexicalNames();
            var parameterBindings = CaptureDirectEvalParameterBindings();
            // Rows DE3, FF6 and PN1 (commit 1): the call's entry of the direct-eval map, by the callee's offset, gives the
            // eval code's requests the caller's records, the inherited flags and the visible private names the caller's
            // model gives (an empty list where no class holds the call), in place of the compiler's own private names.
            var directEvalEntry = DirectEvalEntryFor(identifier);
            var privateNames = ConstantStrings(directEvalEntry.PrivateNames);
            var callerScopes = ConstantStrings(directEvalEntry.CallerScopes);
            var disallowArgumentsDeclaration = scope.Top.Function != null && !IsArrowOf(scope.Top.Function);
            var allowSuperProperty = scope.Top.Super != null;
            // A SuperCall is only permitted in a direct eval inside the derived
            // constructor body, not inside a class field initializer (which is
            // compiled within the same constructor scope). See test262
            // class/elements/*-direct-eval-err-contains-supercall.
            // super() is permitted in the eval when the eval sits (transitively through
            // arrow functions) in a derived constructor before super(): the pending
            // member inits live on the root (constructor) scope, not an enclosing arrow's
            // own scope, so consult RootScope — matching the non-eval super() lowering.
            // When we are ourselves compiling a direct-eval body that was already granted
            // super-call capability by its outer context (the constructor or another
            // eval that wrapped it), forward that capability to a NESTED eval so that
            // `eval("eval('super()')")` resolves super() at the innermost site
            // (test262 sm/class/derivedConstructorArrowEvalNestedSuperCall).
            var nestedEvalInheritsSuperCall = isDirectEvalCompilation
                && JSEngine.Current is JSContext nestedCtx
                && nestedCtx.HasDirectEvalSuperCall;
            var allowSuperCall = allowSuperProperty
                && !inMemberInitializer
                && (scope.Top.RootScope.InstanceFieldInits != null || nestedEvalInheritsSuperCall);
            // MemberInits is set in every class constructor's scope, a base class's included, so allowSuperCall does not
            // tell a derived constructor from a base one. The class's heritage does: only a derived constructor's scope
            // has a superclass constructor binding (CreateClass). Window W2 (decision D44; row R24) passes it to the
            // eval, whose super() is then an early error in a base class's constructor, as the specification has it,
            // and not a TypeError at run time. A nested eval inherits it from the binding its outer eval shares: the
            // innermost on the context's stack, which a base class's constructor pushes too, so that an enclosing derived
            // constructor's grant does not reach the eval code of the base constructor its super() runs.
            var inDerivedConstructor = allowSuperCall
                && (nestedEvalInheritsSuperCall
                    ? ((JSContext)JSEngine.Current).DirectEvalSuperCallInDerivedConstructor
                    : scope.Top.RootScope.SuperConstructor != null);
            // Rule (b) (rows RS2/FF5, commit 3a; design-3a 3.4): an arrow's sloppy direct eval, in its parameters or its
            // body, declares into the arrow's own frame, the variable environment EnvironmentOf(arrow) says it may add to.
            // The arrow's own facts decide (the call stands in its parameters or its body), not the compiler-wide
            // parameterInitializerDepth, which an arrow nested in another function's parameter initialiser inherits;
            // strict code is tested first, so the per-function map's eval facts are not read for it. Rule (b) changes the
            // activation, not the caller's records, so no early error moves through it.
            var evalArrow = IsArrowOf(scope.Top.Function) ? scope.Top.Function : null;
            var useActivationBinding = evalArrow != null && !IsStrictMode
                && FunctionFactsOf(evalArrow) is var evalArrowFacts
                && (evalArrowFacts.DirectEvalInParameters || evalArrowFacts.DirectEvalInBody);
            var activationOwner = disallowArgumentsDeclaration || useActivationBinding
                ? scope.Top.StackItem
                : NewLambdaExpression.StaticFieldExpression<FrameToken>(() => () => FrameToken.None);
            // Pass the lexical [[HomeObject]] super reference so super.x inside the
            // eval body resolves against the enclosing method/initializer's super.
            var superValue = scope.Top.Super ?? BExpression.Constant(null, typeof(JSValue));
            // new.target is only legal in the eval body when the direct eval is
            // (transitively, through arrow functions) inside ordinary function
            // code. In global code it is a SyntaxError (PerformEval early error).
            // A class field initializer counts as ordinary function code even when
            // the class has no explicit constructor (so scope.Top is not itself a
            // function scope), so new.target is permitted there too.
            // When we are ourselves compiling a direct-eval body (a NESTED eval such
            // as `eval('eval("new.target")')`) the local scope chain no longer carries
            // the enclosing ordinary function, so inherit the outer eval's legality
            // decision rather than recomputing it — matching how VisitMeta defers to
            // DirectEvalSupport for new.target placed directly in an eval body.
            var rejectNewTarget = isDirectEvalCompilation
                ? (JSEngine.Current as JSContext)?.DirectEvalRejectsNewTarget ?? true
                : !inMemberInitializer && !EnclosedByOrdinaryFunction(scope.Top);

            // When a `super(...)` call is permitted in the eval body (a derived
            // constructor before super()), share the constructor's `this` binding and
            // superclass constructor so the eval's super() runs the superclass
            // [[Construct]] and initializes that same binding. The `this` value is then
            // read lazily through the binding instead of eagerly here, where it would
            // throw "Cannot access 'this' before initialization" merely for hosting the
            // super() call. Falls back to the prior behaviour when `this` is not a
            // JSVariable-backed binding.
            var thisArg = scope.Top.ThisExpression;
            BExpression directEvalSuperConstructor = BExpression.Constant(null, typeof(JSValue));
            BExpression directEvalThisBinding = BExpression.Constant(null, typeof(JSVariable));
            BExpression directEvalFieldInitializer = BExpression.Constant(null, typeof(JSValue));
            // Every class constructor's eval shares the binding, a base class's included, whose `this` is initialised
            // before any of its code runs: the eval code then reads its own constructor's binding, the innermost one the
            // context holds, and not that of a derived constructor whose eval's super() reached this constructor. Only a
            // derived constructor's eval can call super() since window W2 (row R24); inDerivedConstructor says which.
            if (allowSuperCall && (scope.Top.ThisExpression as BPropertyExpression)?.Target is { } thisBindingTarget
                && thisBindingTarget.Type == typeof(JSVariable))
            {
                directEvalThisBinding = thisBindingTarget;
                directEvalSuperConstructor = scope.Top.SuperConstructor ?? scope.Top.Super ?? directEvalSuperConstructor;
                // The function that installs the derived class's fields and private methods, which the eval's super() calls
                // on the object it binds: the constructor's (CreateClass makes it where a direct eval stands in it), or the
                // one an enclosing eval was handed.
                directEvalFieldInitializer = scope.Top.RootScope.FieldInitializer ?? directEvalFieldInitializer;
                thisArg = BExpression.Constant(null, typeof(JSValue));
            }

            var evalVarEnvNames = CaptureEvalVarEnvNames();
            var catchParameterNames = CaptureDirectEvalCatchParameterNames();
            // The caller's new.target, threaded so `new.target` in the eval body
            // (PerformEval shares the calling context's [[NewTarget]]) resolves to it.
            // Inside an enclosing direct-eval compilation read the already-threaded
            // value so a nested eval inherits it.
            var directEvalNewTarget = CurrentNewTarget();
            // The eval code is compiled one direct-eval level deeper than this program, a constant of the
            // call, so a function compiled here names its eval code's temporaries apart from its own
            // whenever it is called (decision D22). tailCall, the last parameter, is left to the IL
            // generator, which passes true in a tail position.
            // Row RS2 (commit 3b; design-3b 3.4 item 3 as amended, correction-1 1.2 items 1 and 6): the inherited-arguments
            // plan this call hands to Execute is stored by the last argument, after every other argument is evaluated, so the
            // call keeps its shape for the tail-call re-emit. A call with a plan of its own stores it; a call at eval code's
            // own top level (no function around it, and the eval program's own root scope, not the scope in which a
            // class's implicit constructor compiles its field initializers) passes on its eval program's plan where its
            // callee's answer has no With entry; any other call stores none, and Execute's take finds the slot cleared
            // by the last Execute.
            BExpression inheritedContextArgument = BExpression.Constant(directEvalEntry.InheritedContext);
            var handsOverPlan = false;
            if (planWithCount > 0)
            {
                inheritedContextArgument = BExpression.Block(
                    BExpression.Call(null, StoreInheritedArgumentsPlanMethod, BExpression.Constant(planWithCount)),
                    inheritedContextArgument);
                handsOverPlan = true;
            }
            else if (evalArgumentsPlan != null && scope.Top.Function == null
                && ReferenceEquals(scope.Top.RootScope, evalArgumentsPlanScope)
                && hasEvalReference && !evalReference.HasWithEntry)
            {
                inheritedContextArgument = BExpression.Block(
                    BExpression.Call(null, PassOnInheritedArgumentsPlanMethod, evalArgumentsPlan),
                    inheritedContextArgument);
                handsOverPlan = true;
            }

            // Row RS2 (commit 3b; correction-1 1.2 item 1's stated order, "the store follows every argument's
            // evaluation", as the dated remake text of 2026-12-15 item 1 reads it): in a body with a state machine
            // (scope.Top.Generator, the test MayHoist's callers ask first) the generator rewrite's FlattenBlocks lifts
            // the last argument's Block, the store, out ahead of the call and leaves the operands that are no Block
            // inline, so the store would run before the argument list, and a direct eval an argument runs would take
            // this call's plan. Where this call stores or passes on a plan there, the operands that can run code before
            // the store (the argument list, and the callee where it is not the probe's temp) are assigned in their
            // present order to locals of this call's own Block ahead of the Call (locals, not pooled temps, as
            // InvokeChainBoundaryCall's are); the Call reads the locals and the store stays its last argument's Block,
            // which FlattenBlocks then lifts after those assignments. Every other call keeps its form.
            BParameterExpression argumentsLocal = null;
            BParameterExpression calleeLocal = null;
            BExpression spilledArguments = null;
            BExpression spilledCallee = null;
            if (handsOverPlan && scope.Top.Generator != null)
            {
                argumentsLocal = BExpression.Parameter(paramArray.Type, "#evalArgs");
                spilledArguments = BExpression.Assign(argumentsLocal, paramArray);
                paramArray = argumentsLocal;
                if (evalCalleeProbe == null)
                {
                    calleeLocal = BExpression.Parameter(evalCallee.Type, "#evalCallee");
                    spilledCallee = BExpression.Assign(calleeLocal, evalCallee);
                    evalCallee = calleeLocal;
                }
            }

            BExpression directEvalCall = BExpression.Call(null, DirectEvalMethod, paramArray, evalCallee, thisArg, activationOwner, BExpression.Constant(IsStrictMode), BExpression.Constant(disallowArgumentsDeclaration), lexicalBindings, capturedBindings, BExpression.Constant(null, typeof(JSVariable[])), capturedBindingLexicalNames, parameterBindings, privateNames, BExpression.Constant(allowSuperProperty), BExpression.Constant(allowSuperCall), BExpression.Constant(useActivationBinding), superValue, BExpression.Constant(inMemberInitializer), BExpression.Constant(rejectNewTarget), directEvalSuperConstructor, directEvalThisBinding, evalVarEnvNames, directEvalNewTarget, catchParameterNames, BExpression.Constant(directEvalDepth + 1), BExpression.Constant(inDerivedConstructor), callerScopes, inheritedContextArgument, capturedBindingPositions, directEvalFieldInitializer);
            if (argumentsLocal == null)
            {
                if (evalCalleeProbe == null)
                    return directEvalCall;

                evalWithObject.Dispose();
                evalCalleeValue.Dispose();
                return BExpression.Block(
                    new Sequence<BParameterExpression> { evalWithObject.Variable, evalCalleeValue.Variable },
                    evalCalleeProbe,
                    directEvalCall);
            }

            var spillLocals = new Sequence<BParameterExpression>();
            var spillBody = new Sequence<BExpression>();
            if (evalCalleeProbe != null)
            {
                evalWithObject.Dispose();
                evalCalleeValue.Dispose();
                spillLocals.Add(evalWithObject.Variable);
                spillLocals.Add(evalCalleeValue.Variable);
                spillBody.Add(evalCalleeProbe);
            }

            spillLocals.Add(argumentsLocal);
            spillBody.Add(spilledArguments);
            if (calleeLocal != null)
            {
                spillLocals.Add(calleeLocal);
                spillBody.Add(spilledCallee);
            }

            spillBody.Add(directEvalCall);
            return BExpression.Block(spillLocals, spillBody);
        }

        // A parenthesized optional chain closes the chain at the parens (per spec ECMAScript
        // §13.3.5 Optional Chains), but the inner MemberExpression still carries a Reference
        // whose base is the `this` value for the surrounding call: `(a?.b)()` must invoke
        // `a.b` with `this = a`, just as `(a.b)()` does. Unwrap the AstOptionalChain wrapper
        // here so the member-call path threads the correct receiver; InvokeChainBoundaryCall
        // lowers the call, including where the chain short-circuits. Without this, the
        // outer call falls into the no-this branch below and the function runs with the
        // surrounding `this` (test262 optional-chaining/optional-call-preserves-this).
        var chainBoundary = false;
        if (callee is AstOptionalChain wrapped && wrapped.Expression is AstMemberExpression)
        {
            callee = wrapped.Expression;
            chainBoundary = true;
        }

        if (callee.Type == FastNodeType.MemberExpression && callee is AstMemberExpression me)
        {
            BExpression name;
            var isPrivateMethodKey = false;

            switch (me.Property.Type)
            {
                case FastNodeType.Identifier:
                    var id = (me.Property as AstIdentifier)!;
                    if (!me.Computed && id.Name.Length > 0 && id.Name.Value[0] == '#')
                    {
                        name = KeyOfPrivateName(id.Name);
                        isPrivateMethodKey = true;
                    }
                    else
                    {
                        name = me.Computed ? VisitExpression(id) : KeyOfName(id.Name);
                    }
                    break;

                case FastNodeType.Literal:
                    var l = (me.Property as AstLiteral)!;
                    if (l.TokenType == TokenTypes.String)
                        name = KeyOfName(l.Start.CookedText);
                    else if (l.TokenType == TokenTypes.Number)
                        name = GetLiteralPropertyKey(l);
                    else
                        // null / bigint / regexp / etc. literal key: evaluate the
                        // literal and coerce it to a property key at runtime
                        // (mirrors VisitMemberExpression's read path).
                        name = VisitLiteral(l);
                    break;

                case FastNodeType.MemberExpression:
                    name = VisitMemberExpression(me.Property as AstMemberExpression);
                    break;

                default:
                    name = Visit(me.Property);
                    break;
            }

            bool isSuper = me.Object.Type == FastNodeType.Super;
            var super = isSuper ? scope.Top.Super : null;
            var target = isSuper ? scope.Top.ThisExpression : VisitExpression(me.Object);

            if (isSuper)
            {
                // The super method runs with the caller's `this`. Use the lexical
                // this binding (ThisExpression) rather than the current activation's
                // Arguments.This: inside an arrow function the arrow has its own
                // Arguments whose This is not the enclosing method's receiver, but
                // ThisExpression resolves to the captured lexical this in both cases.
                var paramArray = VisitArguments(target, arguments);
                var superMethod = JSValueBuilder.Index(super, name, me.Coalesce);

                return JSFunctionBuilder.InvokeFunction(superMethod, paramArray, me.Coalesce);
            }

            var (args, spread) = VisitArguments(arguments);
            if (chainBoundary)
                return InvokeChainBoundaryCall(target, name, isPrivateMethodKey, args, spread, me.Coalesce, coalesce);

            using var te = scope.Top.GetTempVariable(typeof(JSValue));
            using var te2 = scope.Top.GetTempVariable(typeof(JSValue));

            // InvokeMethod reads the receiver and the resolved method into these two temps
            // BEFORE it evaluates the arguments, because that is the order CallExpression
            // evaluation requires. The temps come from a pool, and a nested call inside those
            // same arguments is handed the very same two back — which is safe only because
            // ordinary code has both values on the evaluation stack by the time an argument
            // runs.
            //
            // Inside a generator or async body that is no longer true, because FlattenBlocks
            // (the generator rewrite's last pass) hoists an operand with a suspension in it
            // out to statement level and passes a spilled temp in its place. A nested member
            // call compiles to exactly such a block — `Assign(recv, target); Assign(callee,
            // recv[name]); Invoke(callee, …)` — so once it is hoisted, ITS two assignments run
            // between this call's two assignments and this call's invocation. Sharing the pool
            // then means the outer call invokes the inner call's callee on the inner call's
            // receiver: `trace.push(items.join('+'))` re-ran `items.join` and dropped the
            // `trace.push` the source asked for, silently, because the wrong callee returns a
            // value nobody looks at. Locals declared on this call's own block cannot be handed
            // to another call, so they cannot be clobbered.
            //
            // The test is made against the COMPILED operands rather than against the source,
            // because "does this hoist?" is a property of what it compiled to. An operand that
            // compiled to a bare parameter or a constant emits no statements at all, so there
            // is nothing FlattenBlocks can hoist out of it and the pool stays safe; anything
            // else is treated as hoistable. That cannot under-approximate, which an AST-level
            // scan for `await`/`yield` did: it was written for `obj.hit(await p)` and answered
            // "no" for the far more common `obj.hit(a.b())`, which needs the same locals for
            // the same reason and had the same bug.
            //
            // Asked of the enclosing body first, so an ordinary function pays nothing: nothing
            // hoists there, and `Generator` is the scope's own record of having a state machine
            // at all.
            var operandsHoist = scope.Top.Generator != null && (spread || MayHoist(name) || MayHoist(args));

            // A computed key needs no hoist to get into that window, because it is already inside
            // it in ordinary code. The key is evaluated after the receiver is assigned, but the
            // invocation reads the receiver back from its temp only afterwards, when it builds
            // the call's `this` -- unlike an argument, it is not on the evaluation stack yet. So
            // a nested member call in the key, handed the same pooled pair, leaves its own
            // receiver there: `M[(F.f(), 'm')]()` called `M.m` with `this` being `F`. That is the
            // shape a transpiled generator body ends a state with --
            // `ctx[(done ? next() : 0, 'jumpToEnd')]()` -- so the jump landed on the wrong
            // object, the state never changed, and the body ran the same state forever. The key
            // is tested the same conservative way as the operands above.
            var keyRunsInWindow = me.Computed && MayHoist(name);
            var ownTemps = operandsHoist || keyRunsInWindow;
            var receiver = ownTemps
                ? BExpression.Parameter(typeof(JSValue), "#recv")
                : te.Variable;
            var resolvedMethod = ownTemps
                ? BExpression.Parameter(typeof(JSValue), "#callee")
                : te2.Variable;

            // A private name resolves to a per-evaluation key captured from the class
            // scope. InvokeMethod takes the key as an `in KeyString` (by-address)
            // argument, and a captured closure variable cannot be loaded by address;
            // copy it into a method-local temp (which can) first.
            BExpression invocation;
            BParameterExpression privateKeyLocal = null;
            if (isPrivateMethodKey)
            {
                // Pooled like the two above, and clobbered the same way: `this.#a(this.#b())`
                // in an async body hoists the inner call's key assignment between this one's
                // and its use. Same remedy — a local on this call's own block.
                using var keyTemp = scope.Top.GetTempVariable(typeof(KeyString));
                privateKeyLocal = operandsHoist
                    ? BExpression.Parameter(typeof(KeyString), "#key")
                    : null;
                var key = privateKeyLocal ?? keyTemp.Variable;
                invocation = BExpression.Block(
                [
                    BExpression.Assign(key, name),
                    JSValueBuilder.InvokeMethod(receiver, resolvedMethod, target, key, args, spread, me.Coalesce, coalesce, inChain || me.InOptionalChain),
                ]);
            }
            else
            {
                // `me` is the callee's member access; describing its read site is what lets
                // `config.server.connect()` on a nullish `config.server` name the expression
                // rather than only the property (NullishAccess).
                invocation = JSValueBuilder.InvokeMethod(
                    receiver, resolvedMethod, target, name, args, spread, me.Coalesce, coalesce,
                    inChain || me.InOptionalChain, allowCache: true,
                    access: me.AccessCode(), accessProperty: PropertyNameText(me.Property));
            }

            if (ownTemps)
            {
                var locals = new Sequence<BParameterExpression>
                {
                    (BParameterExpression)receiver,
                    (BParameterExpression)resolvedMethod,
                };

                if (privateKeyLocal != null)
                    locals.Add(privateKeyLocal);

                invocation = BExpression.Block(locals, invocation);
            }

            return invocation;
        }
        else
        {
            bool isSuper = callee.Type == FastNodeType.Super;
            var @this = scope.Top.ThisExpression;

            if (isSuper)
            {
                // check if there are pending member inits...
                var paramArray1 = VisitArguments(ArgumentsBuilder.This(scope.Top.ArgumentsExpression), arguments);
                FastFunctionScope top = scope.Top;
                var root = top.RootScope;
                // super(...) targets the superclass constructor, not the home-object prototype.
                var super = top.SuperConstructor ?? top.Super;

                // Row EE1 (commit 2): a SuperCall outside a derived class constructor (or an arrow nested in one) is
                // the library's early error at the parse; the compiler's own check is deleted.

                // super(...) performs BindThisValue: the derived constructor's
                // `this` binding may be initialized only once, so a second
                // super() call (or a super() after `this` is already bound) is a
                // ReferenceError. The superclass [[Construct]] runs on every call
                // (it precedes the bind), and the bind throws when the binding is
                // already initialized. `@this` is the `this` binding's value read
                // (a property over the underlying JSVariable parameter); bind that
                // parameter directly when available, else fall back to a plain
                // assignment for non-JSVariable `this` representations.
                var thisBinding = (@this as BPropertyExpression)?.Target;
                // Thread the lexically-captured new.target (inherited correctly across
                // arrow functions) so a super() nested in an arrow allocates the instance
                // with the most-derived prototype. The arrow's own call-stack item carries
                // no new target, so the runtime fallback would otherwise be undefined.
                var superNewTarget = scope.Top.NewTargetExpression ?? JSContextBuilder.NewTarget();
                BExpression BindSuperResult() => thisBinding != null
                    ? JSVariableBuilder.BindThis(thisBinding, JSFunctionBuilder.ConstructSuper(super, superNewTarget, paramArray1))
                    : JSFunctionBuilder.InvokeSuperConstructor(super, superNewTarget, @this, paramArray1);

                // The object super() binds gets the class's private methods and fields right after the binding, before
                // anything after the call runs (ECMA-262 13.3.7.1, step 11, InitializeInstanceElements), and the call's
                // value is that object. Every super() of the constructor installs them, in whichever branch or arrow it
                // stands: only the one that binds `this` gets past BindThis, so they are installed once. Compiling one
                // clears MemberInits, after which `this` is read unchecked; InstanceFieldInits keeps the fields for the next.
                if (root.InstanceFieldInits?.Any() == true || root.PrivateInstanceElements?.Count > 0)
                {
                    var initList = new Sequence<BExpression>() { BindSuperResult() };
                    // Initializers that need the class's scope run in the function CreateClass made for them.
                    if (root.InstallsFieldsByCall)
                        initList.Add(JSFunctionBuilder.InvokeFunction(root.FieldInitializer, ArgumentsBuilder.NewEmpty(top.ThisExpression)));
                    else
                        InitMembers(initList, top, root);
                    initList.Add(top.ThisExpression);
                    root.MemberInits = null;
                    top.MemberInits = null;

                    return BExpression.Block(initList);
                }

                // A super() in direct eval code, or in an arrow in it, calls the function its constructor handed the eval
                // to install them (CreateClass), which is null where the class has none.
                if (root.FieldInitializer is { } fieldInitializer)
                {
                    return BExpression.Block(
                        BindSuperResult(),
                        BExpression.Condition(
                            BExpression.Equal(fieldInitializer, BExpression.Constant(null, typeof(JSValue))),
                            JSUndefinedBuilder.Value,
                            JSFunctionBuilder.InvokeFunction(fieldInitializer, ArgumentsBuilder.NewEmpty(top.ThisExpression)),
                            typeof(JSValue)),
                        top.ThisExpression);
                }

                return BindSuperResult();
            }

            // Calling a name resolved through a `with` object binds that object as
            // the call's `this` (the reference's WithBaseObject). Only applies to a
            // name that is not a binding declared inside the with body — those are
            // ordinary locals with an undefined `this`.
            if (callee.Type == FastNodeType.Identifier
                && (withBoundaries.Count != 0 || isEvalCodeInsideWith)
                && callee is AstIdentifier withCallee
                && !withCallee.Name.Equals("eval")
                && !(TryGetStaticIdentifierVariable(withCallee, out var withStatic) && withStatic != null)
                && !TryResolveEvalShadow(withCallee, out _))
            {
                var key = KeyOfName(withCallee.Name);
                using var beyondWiths = TryResolveBeyondWiths(withCallee, out var resolved) ? new WithReference(this, withCallee, resolved) : null;
                using var ownWithObjTemp = beyondWiths == null ? scope.Top.GetTempVariable(typeof(JSObject)) : null;
                var withObjTemp = beyondWiths?.WithObject ?? ownWithObjTemp;
                using var withTargetTemp = scope.Top.GetTempVariable(typeof(JSValue));

                var hasWithObject = BExpression.NotEqual(withObjTemp.Expression, BExpression.Constant(null, typeof(JSObject)));
                var withThis = BExpression.Condition(
                    hasWithObject,
                    BExpression.Convert(withObjTemp.Expression, typeof(JSValue)),
                    JSUndefinedBuilder.Value,
                    typeof(JSValue));

                var withArgs = VisitArguments(withThis, arguments);
                var variables = beyondWiths?.Variables ?? new Sequence<BParameterExpression> { withObjTemp.Variable };
                variables.Add(withTargetTemp.Variable);

                return BExpression.Block(
                    variables,
                    beyondWiths?.Resolve() ?? BExpression.Assign(withObjTemp.Expression, JSContextBuilder.ResolveWithObject(key)),
                    BExpression.Assign(
                        withTargetTemp.Expression,
                        BExpression.Condition(
                            hasWithObject,
                            // §9.1.1.2.6 GetBindingValue re-probes HasProperty (step 2) before
                            // the Get (step 4): HasBinding (ResolveWithObject) and GetBindingValue
                            // are distinct abstract operations, so a `with` object proxy observes
                            // a second `has` after the @@unscopables `get`.
                            JSContextBuilder.GetWithObjectBindingValue(withObjTemp.Expression, key, IsStrictMode),
                            // The with scopes were already walked by ResolveWithObject above
                            // (hasWithObject is false here), so resolve the remaining scopes
                            // without re-probing the binding object — a second `has` trap on
                            // the with object would violate HasBinding's single-probe contract.
                            beyondWiths?.ReadVariable() ?? JSContextBuilder.ResolveIdentifierWithoutWithScopes(key),
                            typeof(JSValue))),
                    JSFunctionBuilder.InvokeFunction(withTargetTemp.Expression, withArgs, coalesce));
            }

            var paramArray = VisitArguments(null, arguments);
            var target = VisitExpression(callee);
            return JSFunctionBuilder.InvokeFunction(target, paramArray, coalesce, inChain);
        }
    }

    /// <summary>
    /// A call whose callee is a parenthesised optional chain ending in a member access:
    /// <c>(o?.m)(…)</c>, <c>(o?.a.m)(…)</c>, <c>(o?.[k])(…)</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Where the chain runs to its end, the method is called on the object it was read from, as the
    /// member access is still the call's Reference: <c>(o?.m)()</c> runs on <c>o</c>.
    /// </para>
    /// <para>
    /// <b>Where the chain short-circuits, its value is <c>undefined</c>, and that is what is called.</b>
    /// The parens closed the chain, so nothing is left to skip the call: it throws a <c>TypeError</c>,
    /// after the arguments are evaluated, because EvaluateCall follows ArgumentListEvaluation. The key of
    /// a link the chain skipped is not evaluated. This used to go through InvokeMethod's own short-circuit,
    /// which skipped the call, arguments and all, and answered <c>undefined</c>: <c>(n?.m)(a())</c> with
    /// <c>n</c> null never ran <c>a()</c> and never threw, where Chromium runs it and throws.
    /// </para>
    /// <para>
    /// <b>A call that is optional itself</b>, <c>(o?.m)?.(…)</c>, short-circuits on a nullish callee
    /// before its arguments, and that short-circuit belongs to the chain the call opens, which may go on
    /// past it: <c>(n?.m)?.().c</c> is <c>undefined</c>. So it is left as the skip sentinel, for that
    /// chain's root to unwrap. The call used to unwrap every sentinel itself, and <c>.c</c> was then read
    /// off <c>undefined</c>.
    /// </para>
    /// <para>
    /// The receiver, the method and a private name's key are locals of this call's own, as they are for a
    /// call whose operands the generator rewrite may hoist (see <see cref="MayHoist(BExpression)"/>).
    /// </para>
    /// </remarks>
    private BExpression InvokeChainBoundaryCall(
        BExpression target,
        BExpression name,
        bool isPrivateKey,
        IFastEnumerable<BExpression> args,
        bool spread,
        bool memberCoalesce,
        bool callCoalesce)
    {
        var receiver = BExpression.Parameter(typeof(JSValue), "#recv");
        var method = BExpression.Parameter(typeof(JSValue), "#callee");
        var locals = new Sequence<BParameterExpression> { receiver, method };
        var body = new Sequence<BExpression> { BExpression.Assign(receiver, target) };

        // A private name's key is read by address, as in InvokeMethod: copied into a local first.
        var key = name;
        if (isPrivateKey)
        {
            var keyLocal = BExpression.Parameter(typeof(KeyString), "#key");
            locals.Add(keyLocal);
            body.Add(BExpression.Assign(keyLocal, name));
            key = keyLocal;
        }

        // An earlier link short-circuited, or this one is `?.` on a nullish object.
        BExpression shortCircuited = JSValueBuilder.IsOptionalChainSkip(receiver);
        if (memberCoalesce)
            shortCircuited = BExpression.OrElse(shortCircuited, JSValueBuilder.IsNullOrUndefined(receiver));

        body.Add(BExpression.IfThen(
            shortCircuited,
            BExpression.Block(
                BExpression.Assign(receiver, JSUndefinedBuilder.Value),
                BExpression.Assign(method, JSUndefinedBuilder.Value)),
            BExpression.Assign(method, JSValueBuilder.Index(receiver, key))));

        BExpression call = JSFunctionBuilder.InvokeFunction(method, ArgumentsBuilder.New(receiver, args, spread));
        if (callCoalesce)
        {
            call = BExpression.Condition(
                JSValueBuilder.IsNullOrUndefined(method), JSValueBuilder.OptionalChainSkip(), call, typeof(JSValue));
        }

        body.Add(call);
        return BExpression.Block(locals, body);
    }

    /// <summary>
    /// Whether a compiled operand of a method call — an argument, or a computed property key —
    /// might be hoisted out to statement level by the generator rewrite's FlattenBlocks pass,
    /// or otherwise run code that takes the call's pooled temps.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Anything evaluated after a method call's receiver and callee are read into temps runs in
    /// the window where a shared pooled temp can be reassigned under it. In ordinary code that
    /// window is harmless for an argument — the two values are already on the evaluation stack.
    /// In a generator or async body FlattenBlocks lifts a block-valued operand's statements out
    /// as siblings, so they run between this call's assignments and its invocation, and a nested
    /// member call compiles to exactly such a block.
    /// </para>
    /// <para>
    /// A computed key is in that window in ordinary code as well, with no hoist: it runs after
    /// the receiver's assignment and before the invocation reads the receiver back as the call's
    /// `this`. The same answer serves for it, because "does this emit code" is all it asks.
    /// </para>
    /// <para>
    /// The answer is deliberately conservative and deliberately structural. A bare parameter or
    /// a constant emits no statements, so nothing can be hoisted out of it and the pooled temps
    /// stay safe; everything else answers "might", which costs two locals and is always correct.
    /// Approximating in the other direction is what the predicate this replaced did — it looked
    /// in the source for an `await` or a `yield`, and so missed every ordinary nested call.
    /// </para>
    /// </remarks>
    private static bool MayHoist(BExpression operand) =>
        operand != null
        && operand.NodeType != BExpressionType.Parameter
        && operand.NodeType != BExpressionType.Constant;

    /// <inheritdoc cref="MayHoist(BExpression)"/>
    private static bool MayHoist(IFastEnumerable<BExpression> operands)
    {
        if (operands == null)
            return false;

        var e = operands.GetFastEnumerator();
        while (e.MoveNext(out var operand))
        {
            if (MayHoist(operand))
                return true;
        }

        return false;
    }

    // Rows DE3 and RS2 (commit 3b): the run-time half's members, in DirectEvalSupport.
    private static readonly System.Reflection.MethodInfo StoreInheritedArgumentsPlanMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.StoreInheritedArgumentsPlan))
        ?? throw new InvalidOperationException("DirectEvalSupport.StoreInheritedArgumentsPlan not found");

    private static readonly System.Reflection.MethodInfo PassOnInheritedArgumentsPlanMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.PassOnInheritedArgumentsPlan))
        ?? throw new InvalidOperationException("DirectEvalSupport.PassOnInheritedArgumentsPlan not found");

    /// <summary>
    /// The number of with objects the inherited-arguments plan of the direct eval whose callee is <paramref name="callee"/>
    /// consults, or 0 for no plan (milestone SJL-15.5, commit 3b; row RS2, M3 and M7; design-3b 3.4 item 3 as amended:
    /// A-10's gate on offsets, correction-1 2.1, correction-3 3 and correction-4 2.2).
    /// </summary>
    /// <remarks>
    /// One walk out over the compiler's scopes, as TryGetBlockScopedArguments walks, to the root of the call's function
    /// context: a binding of <c>arguments</c> on the way (an own binding that is no eval shadow, or a holder's own cell), or
    /// an arrow whose body declares <c>arguments</c>, stops the plan; an arrow-boundary eval shadow is skipped, since it is
    /// made only when an <c>arguments</c> reference is compiled. A root with no function at the walk's end (eval code's or a
    /// Script's top level, and the arrows there) is no owner: no plan. Otherwise the owner is the nearest non-arrow
    /// function, and the plan consults the callee answer's With entries that start inside it (3a's entry offsets, read by
    /// TryGetReferenceFacts), whose objects are the innermost ones on the run-time with chain at the call.
    /// </remarks>
    private int InheritedArgumentsPlanWithCount(AstIdentifier callee)
    {
        if (!TryGetReferenceFacts(callee, out var facts))
            return 0;

        var s = scope.Top;
        for (; s != null && !ReferenceEquals(s, s.RootScope); s = s.Parent)
        {
            if (s.TryGetOwnVariable("arguments", out var own) && own.Variable != null
                && (!own.IsEvalShadow || ReferenceEquals(own, s.CreatedArguments)))
                return 0;

            // Rows DE1 and DE2 (commit 3d): the arrow body's declarations are the model's (DeclarationsOf, for that arrow).
            if (s.IsFunctionScope
                && IsArrowOf(s.Function)
                && s.Function.Body is Broiler.JavaScript.Ast.AstBlock arrowBody
                && DeclarationsOf(arrowBody, s.Function) is { } hoisted)
            {
                var names = hoisted.GetFastEnumerator();
                while (names.MoveNext(out var hoistedName))
                {
                    if (hoistedName.Equals("arguments"))
                        return 0;
                }
            }
        }

        if (s?.Function is not { } owner)
            return 0;

        var ownerOffset = owner.Start.Span.Offset;
        var count = 0;
        foreach (var entry in facts.Entries)
        {
            if (entry.Kind == Broiler.ECMAScript.Semantics.ScopeKind.With && entry.FunctionOffset > ownerOffset)
                count++;
        }

        // M7 restored (design-3b 3.4 item 3): where there is a plan, the owner's facts are read from the per-function
        // map, whose miss throws, as it does for every function commit 3a compiles; one function must never build a
        // plan from another's facts. With no plan they are not asked.
        if (count > 0)
            FunctionFactsOf(owner);

        return count;
    }

    // Walks out through arrow-function scopes (which inherit new.target from
    // their enclosing environment) to determine whether the position is inside
    // ordinary function code, where new.target is permitted.
    private bool EnclosedByOrdinaryFunction(FastFunctionScope scope)
    {
        for (var s = scope; s != null; s = s.Parent)
        {
            if (s.Function == null)
                return false;
            if (!IsArrowOf(s.Function))
                return true;
        }

        return false;
    }

    private BExpression CaptureDirectEvalBindings()
    {
        var bindings = new Sequence<BExpression>();
        foreach (var (variable, _) in VariablesAroundDirectEval())
            bindings.Add(variable.CaptureExpression);

        foreach (var variable in VariablesHiddenByCatchParameters())
            bindings.Add(variable.CaptureExpression);

        return BExpression.NewArrayInit(typeof(JSVariable), bindings);
    }

    // The variables visible at a direct eval call, innermost first, but for a `var` of eval code that a catch parameter of its
    // caller hides: its cell is the parameter's, which the eval code's own scopes hold.
    private IEnumerable<(FastFunctionScope.VariableScope Variable, FastFunctionScope Owner)> VariablesAroundDirectEval()
    {
        foreach (var (variable, owner) in scope.Top.GetVisibleVariablesAndScopes())
        {
            if (!(isDirectEvalCompilation && owner.IsProgramScope && variable.IsDeletable && IsDirectEvalCatchShadowedName(variable.Name)))
                yield return (variable, owner);
        }
    }

    // The calling function's own variables that a catch parameter around the call hides. The eval code does not see them, but a
    // `var` or function it declares is one of them (B.3.4).
    private IEnumerable<FastFunctionScope.VariableScope> VariablesHiddenByCatchParameters()
    {
        if (IsStrictMode || scope.Top.Function == null)
            yield break;

        var catchParameters = new HashSet<string>(scope.Top.GetImmediateCatchParameterNames(), StringComparer.Ordinal);
        if (catchParameters.Count == 0)
            yield break;

        foreach (var variable in scope.Top.GetImmediateVarEnvVariables())
        {
            if (catchParameters.Contains(variable.Name) && variable.CaptureExpression?.Type == typeof(JSVariable))
                yield return variable;
        }
    }

    // Where each binding CaptureDirectEvalBindings gives lies among the scopes around the call that are searched by name
    // (JSContext.PushEvalCodeScopes): the number of `with` statements between the call and the binding's scope, and where the
    // outermost function between the two begins, whose direct evals may introduce a variable over the binding. A function's
    // parameters and `var`s are outside the variables its evals introduce, and its blocks are inside them. A binding that is
    // not searched there has -1: a script's, which the global environment holds, and a variable eval code adds to its caller's
    // environment, which holds it; and so has one a catch parameter hides. First comes whether a `with` may be around the
    // call. Null where nothing is searched: every variable is the global environment's.
    private BExpression CaptureDirectEvalBindingPositions()
    {
        var isInsideWith = withBoundaries.Count > 0 || IsEvalCode;
        var places = new Dictionary<FastFunctionScope, (int WithCount, int OutermostFunction)>();
        var boundaries = withBoundaries.ToArray();
        var withCount = 0;
        var outermostFunction = int.MaxValue;
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            while (withCount < boundaries.Length && ReferenceEquals(boundaries[withCount], current))
                withCount++;

            if (current.Function != null && current.IsFunctionScope)
                outermostFunction = current.Function.Code.Offset;

            places[current] = (withCount, outermostFunction);
        }

        var positions = new Sequence<BExpression> { BExpression.Constant(isInsideWith ? 1 : 0) };
        var anySearched = false;
        foreach (var (variable, owner) in VariablesAroundDirectEval())
        {
            var (count, function) = places[owner];
            var isSearched = !IsProgramVariableFoundElsewhere(variable, owner);
            anySearched |= isSearched;
            positions.Add(BExpression.Constant(isSearched ? count : -1));
            positions.Add(BExpression.Constant(owner.Function != null && !variable.IsLexical && !owner.IsFunctionNameScope ? owner.Function.Code.Offset : function));
        }

        if (!anySearched && !isInsideWith && evalShadowBoundary == null)
            return BExpression.Constant(null, typeof(int[]));

        foreach (var _ in VariablesHiddenByCatchParameters())
        {
            positions.Add(BExpression.Constant(-1));
            positions.Add(BExpression.Constant(int.MaxValue));
        }

        return BExpression.NewArrayInit(typeof(int), positions);
    }

    // Whether a variable of the program itself is found by name without the scopes of eval code: a script's is the global
    // environment's, and a `var` or function of sloppy eval code its caller's variable environment's. Eval code's other
    // variables, a module's, the names a host gives a program for arguments, and what blocks and classes declare are in no
    // such environment.
    private bool IsProgramVariableFoundElsewhere(FastFunctionScope.VariableScope variable, FastFunctionScope owner)
        => owner.IsProgramScope
            && !owner.IsFunctionNameScope
            && (isDirectEvalCompilation ? variable.IsDeletable : !isModuleCompilation && hostArgumentNames?.Contains(variable.Name) != true);

    private BExpression CaptureDirectEvalBindingLexicalNames()
    {
        var names = new Sequence<BExpression>();
        foreach (var variable in scope.Top.GetVisibleVariables())
        {
            if (variable.IsLexical)
                names.Add(BExpression.Constant(variable.Name));
        }

        return BExpression.NewArrayInit(typeof(string), names);
    }

    // The immediate calling function's var-environment binding names: a sloppy direct eval's
    // `var X` reuses such a binding (it already exists in that var environment) instead of creating
    // one of its own, so reads/writes inside the eval reach the function's own binding.
    private BExpression CaptureEvalVarEnvNames()
    {
        var names = new Sequence<BExpression>();
        foreach (var name in scope.Top.GetImmediateVarEnvNames())
            names.Add(BExpression.Constant(name));

        return BExpression.NewArrayInit(typeof(string), names);
    }

    // The simple CatchParameter names between this eval and its variable environment.
    // B.3.5 lets a direct eval declare `var x` over such a parameter, but the declaration
    // only creates the binding in the variable environment: every reference in the eval
    // body — including the `var`'s own initializer — resolves through the running
    // LexicalEnvironment and reaches the catch parameter instead. Names in this list are
    // therefore left unbound at compile time in the eval body (see VisitProgram).
    private BExpression CaptureDirectEvalCatchParameterNames()
    {
        var names = new Sequence<BExpression>();
        var immediateNames = new HashSet<string>(scope.Top.GetImmediateCatchParameterNames());

        // Sloppy eval code shares its caller's variable environment, so what lies between the caller and that environment also
        // lies between it and an eval in the eval code. A function in the eval code has an environment of its own.
        if (scope.Top.Function == null && IsEvalCode && !IsStrictMode && directEvalCatchParameterNames != null)
            immediateNames.UnionWith(directEvalCatchParameterNames);

        foreach (var name in immediateNames)
            names.Add(BExpression.Constant(name));

        return BExpression.NewArrayInit(typeof(string), names);
    }

    private BExpression CaptureDirectEvalLexicalBindings()
    {
        var bindings = new Sequence<BExpression>();
        // In non-strict mode a simple catch parameter does not conflict with a
        // `var` of the same name in the direct eval body (Annex B.3.4).
        foreach (var name in scope.Top.GetDirectEvalLexicalBindingNames(excludeSimpleCatchBindings: !IsStrictMode))
            bindings.Add(BExpression.Constant(name));

        return BExpression.NewArrayInit(typeof(string), bindings);
    }

    private BExpression CaptureDirectEvalParameterBindings()
    {
        var parameterBindings = scope.Top.CurrentDirectEvalParameterBindings;
        if (parameterBindings == null || parameterBindings.Length == 0)
            return BExpression.Constant(null, typeof(string[]));

        var bindings = new Sequence<BExpression>(parameterBindings.Length);
        foreach (var name in parameterBindings)
            bindings.Add(BExpression.Constant(name));

        return BExpression.NewArrayInit(typeof(string), bindings);
    }

    // The array of constants <paramref name="values"/> holds, as the compiled call passes it; null for null.
    private static BExpression ConstantStrings(string[] values)
    {
        if (values == null)
            return BExpression.Constant(null, typeof(string[]));

        var constants = new Sequence<BExpression>(values.Length);
        foreach (var value in values)
            constants.Add(BExpression.Constant(value));

        return BExpression.NewArrayInit(typeof(string), constants);
    }

    // No longer called from commit 1 (the caller's model gives the visible private names, row PN1); kept, not deleted, so
    // that commit 1 deletes nothing commit 3 owns.
    private BExpression CaptureDirectEvalPrivateNames()
    {
        var privateNames = scope.Top.DirectEvalPrivateNames;
        if (privateNames == null || privateNames.Length == 0)
            return BExpression.Constant(null, typeof(string[]));

        var bindings = new Sequence<BExpression>(privateNames.Length);
        foreach (var name in privateNames)
            bindings.Add(BExpression.Constant(name));

        return BExpression.NewArrayInit(typeof(string), bindings);
    }
}
