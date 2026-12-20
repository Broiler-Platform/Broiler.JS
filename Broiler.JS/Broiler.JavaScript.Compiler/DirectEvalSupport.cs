using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.ExpressionCompiler.Runtime;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

using System;
using System.Collections.Generic;

namespace Broiler.JavaScript.Compiler;

public static class DirectEvalSupport
{
    private sealed class TransientCodeCache : ICodeCache
    {
        // Front end and emitter under one boundary, so an eval body deep enough to need the
        // stack takes a single handoff and one short enough not to takes none. See
        // CompilationStack: without this the two guard themselves separately.
        public JSFunctionDelegate GetOrCreate(in JSCode code)
        {
            var compiler = code.Compiler;
            return ExpressionCompiler.CompilationStack.Run(
                () => compiler().CompileWithNestedLambdas(),
                code.Code.Length);
        }
    }

    private sealed class DeclaredBindingSnapshot(JSContext context, string[] names, string[] excludedNames) : IDisposable
    {
        private readonly JSContext context = context;
        private readonly Entry[] entries = names == null ? [] : CreateEntries(context, names, excludedNames);

        private sealed class Entry
        {
            public required KeyString Name;
            public required bool HadOwnProperty;
            public required JSValue PreviousValue;
        }

        private static Entry[] CreateEntries(JSContext context, string[] names, string[] excludedNames)
        {
            var seen = new HashSet<uint>();
            if (excludedNames != null)
            {
                foreach (var excludedName in excludedNames)
                {
                    if (string.IsNullOrWhiteSpace(excludedName))
                        continue;

                    seen.Add(KeyStrings.GetOrCreate(excludedName).Key);
                }
            }
            var entries = new List<Entry>(names.Length);
            foreach (var name in names)
            {
                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var key = KeyStrings.GetOrCreate(name);
                if (!seen.Add(key.Key))
                    continue;

                var property = context.GetInternalProperty(key, false);
                entries.Add(new Entry
                {
                    Name = key,
                    HadOwnProperty = !property.IsEmpty,
                    PreviousValue = property.IsEmpty ? JSUndefined.Value : context.GetOwnPropertyValue(key)
                });
            }

            return [.. entries];
        }

        public void Dispose()
        {
            foreach (var entry in entries)
            {
                if (entry.HadOwnProperty)
                    context.SetOwnPropertyValue(entry.Name, entry.PreviousValue);
                else
                    context.Delete(entry.Name);
            }
        }
    }

    /// <summary>
    /// An inherited-arguments plan (milestone SJL-15.5, commit 3b; row RS2, M3 and M7; design-3b 3.4 item 3 as amended by
    /// its amendment of 2026-12-15, A-10 to A-12, and correction-1 1.2 and 2.2): the with objects that lie inside the function
    /// owning <c>arguments</c> at a direct eval call, innermost first, captured when the call stores the plan. Eval code's
    /// Inherited <c>arguments</c> consults them, then the lookup without with scopes (<see cref="ResolveInheritedArguments"/>).
    /// </summary>
    public sealed class InheritedArgumentsPlan
    {
        internal InheritedArgumentsPlan(JSObject[] withObjects) => WithObjects = withObjects;

        internal JSObject[] WithObjects { get; }
    }

    // The plan the last direct-eval call stored as its last argument, which Execute's first statement takes and clears on
    // every path (correction-1 1.2 items 1 and 2), so a call that stores none finds the slot cleared.
    [ThreadStatic]
    private static InheritedArgumentsPlan storedInheritedArgumentsPlan;

    // The plan of the eval program Execute is about to run, set just before the run and cleared after it; the program's
    // prologue takes it into its own local, #evalArgumentsPlan (correction-1 1.2 items 3 and 4), so a compile under the
    // eval flag that Execute did not start finds it empty.
    [ThreadStatic]
    private static InheritedArgumentsPlan programArgumentsPlan;

    /// <summary>
    /// Stores the plan of a direct-eval call (commit 3b; correction-1 1.2 item 1 and 2.2): the innermost
    /// <paramref name="withCount"/> with objects of the running with chain, which are those inside the function owning
    /// <c>arguments</c>. With fewer on the chain, no plan.
    /// </summary>
    public static void StoreInheritedArgumentsPlan(int withCount)
    {
        var scopes = (JSEngine.Current as JSContext)?.CaptureWithScopes();
        if (scopes == null || withCount <= 0 || withCount > scopes.Length)
        {
            storedInheritedArgumentsPlan = null;
            return;
        }

        var withObjects = new JSObject[withCount];
        for (var i = 0; i < withCount; i++)
            withObjects[i] = scopes[scopes.Length - 1 - i];

        storedInheritedArgumentsPlan = new InheritedArgumentsPlan(withObjects);
    }

    /// <summary>
    /// Stores, for a direct eval at eval code's own top level whose callee's answer has no With entry, the plan of the eval
    /// program that makes the call, or none (commit 3b; correction-1 1.2 item 6).
    /// </summary>
    public static void PassOnInheritedArgumentsPlan(InheritedArgumentsPlan plan) => storedInheritedArgumentsPlan = plan;

    /// <summary>The eval program's plan, taken by its prologue, the slot cleared (correction-1 1.2 item 4).</summary>
    public static InheritedArgumentsPlan TakeProgramArgumentsPlan()
    {
        var plan = programArgumentsPlan;
        programArgumentsPlan = null;
        return plan;
    }

    /// <summary>
    /// Clears the eval program's plan slot and gives no plan: the prologue of an eval program that writes, updates, deletes
    /// or binds <c>arguments</c> outside its non-arrow functions, which keeps commit 3a's route whole (correction-2 2.3,
    /// correction-3 1 and correction-4 1).
    /// </summary>
    public static InheritedArgumentsPlan ClearProgramArgumentsPlan()
    {
        programArgumentsPlan = null;
        return null;
    }

    private static InheritedArgumentsPlan TakeStoredInheritedArgumentsPlan()
    {
        var plan = storedInheritedArgumentsPlan;
        storedInheritedArgumentsPlan = null;
        return plan;
    }

    /// <summary>
    /// Eval code's Inherited <c>arguments</c> under <paramref name="plan"/> (commit 3b; design-3b 3.4 item 3, amendment A-11,
    /// correction-1 2.2): the plan's with objects, innermost first, each found by HasProperty and the @@unscopables test as a
    /// with statement's object environment's HasBinding finds it, read by <c>GetWithObjectBindingValue</c>; where none holds
    /// the name, the lookup without with scopes, which finds what eval code finds at commit 3a.
    /// </summary>
    public static JSValue ResolveInheritedArguments(InheritedArgumentsPlan plan, bool strictMode)
    {
        var context = (JSContext)JSEngine.Current;
        var key = KeyStrings.GetOrCreate("arguments");
        var propertyKey = key.ToJSValue();
        foreach (var withObject in plan.WithObjects)
        {
            if (!withObject.HasProperty(propertyKey).BooleanValue)
                continue;

            // %Symbol.unscopables% from the intrinsic %Symbol%, as the with lookup reads it.
            var symbol = (JSValue)JSContext.CurrentIntrinsicConstructor(KeyStrings.Symbol) ?? context[KeyStrings.Symbol];
            var unscopablesSymbol = symbol[KeyStrings.GetOrCreate("unscopables")];
            var unscopables = unscopablesSymbol.IsUndefined ? JSUndefined.Value : withObject[unscopablesSymbol];
            if (unscopables is JSObject unscopablesObject && unscopablesObject[propertyKey].BooleanValue)
                continue;

            return context.GetWithObjectBindingValue(withObject, key, strictMode);
        }

        return context.ResolveIdentifierWithoutWithScopes(key);
    }

    // directEvalDepth is the direct-eval depth the eval code is validated at, and compiled at where the current
    // engine is a JSContext, the d of the for-loop pass's temporaries (Broiler.VM's JSD-0080, decision D22): one
    // more than the depth the code that calls eval was compiled at, which the compiler passes as a constant in the
    // call it emits, so it holds however late that code runs. 1, the default, is eval called from code compiled
    // outside any direct eval. Two paths differ: where the current engine is not a JSContext the eval code is
    // compiled by CoreScript.Evaluate, at 0 (the end of this method); and eval code that is exactly one call of the
    // intrinsic eval with a constant string is not compiled at all, its constant being validated and run in its
    // place at this depth, not one deeper (TryGetNestedDirectEvalText). No script sees a temporary's name, so
    // neither is observable. (Corrected at milestone SJL-14.2, decision D55: the remark said "validated and compiled
    // at" without the two paths.) tailCall stays the last parameter: the IL generator re-emits a call in tail position
    // with one more argument, true, after all the others.
    // The signature every compile emitted before window W2 (milestone SJL-14), kept so that code compiled against it still
    // binds: it reads the derived-constructor flag as that code computed it, the super-call flag (row R24 uncorrected).
    public static JSValue Execute(Arguments arguments, JSValue callee, JSValue @this, FrameToken activationOwner, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, JSVariable[] capturedBindings, JSVariable[] shadowedBindings, string[] capturedLexicalBindingNames, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool useActivationBinding = false, JSValue directEvalSuper = null, bool inFieldInitializer = false, bool rejectNewTarget = false, JSValue directEvalSuperConstructor = null, JSVariable directEvalThisBinding = null, string[] evalVarEnvNames = null, JSValue directEvalNewTarget = null, string[] catchParameterNames = null, int directEvalDepth = 1, bool tailCall = false)
        => Execute(arguments, callee, @this, activationOwner, inheritStrictMode, disallowArgumentsDeclaration, lexicalBindings, capturedBindings, shadowedBindings, capturedLexicalBindingNames, parameterBindings, privateNamesInScope, allowSuperProperty, allowSuperCall, useActivationBinding, directEvalSuper, inFieldInitializer, rejectNewTarget, directEvalSuperConstructor, directEvalThisBinding, evalVarEnvNames, directEvalNewTarget, catchParameterNames, directEvalDepth, inDerivedConstructor: allowSuperCall, tailCall);

    // inDerivedConstructor (window W2, milestone SJL-14; decision D44 and row R24): whether the code that calls eval is a
    // derived class's constructor, from the class's heritage, as the compiler reads it where it emits the call (a
    // nested eval inherits it). allowSuperCall alone holds in a base class's constructor too, where super() is an early
    // error in the eval code, not a TypeError at run time; the library's inherited context receives this flag, and the
    // super-call early error below reads both.
    // The signature every compile emitted from window W2 until milestone SJL-15.5's commit 1, kept so that code compiled
    // against it still binds: its eval code's caller is "not described" (no caller's records, and the flags it passes).
    public static JSValue Execute(Arguments arguments, JSValue callee, JSValue @this, FrameToken activationOwner, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, JSVariable[] capturedBindings, JSVariable[] shadowedBindings, string[] capturedLexicalBindingNames, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool useActivationBinding, JSValue directEvalSuper, bool inFieldInitializer, bool rejectNewTarget, JSValue directEvalSuperConstructor, JSVariable directEvalThisBinding, string[] evalVarEnvNames, JSValue directEvalNewTarget, string[] catchParameterNames, int directEvalDepth, bool inDerivedConstructor, bool tailCall = false)
        => Execute(arguments, callee, @this, activationOwner, inheritStrictMode, disallowArgumentsDeclaration, lexicalBindings, capturedBindings, shadowedBindings, capturedLexicalBindingNames, parameterBindings, privateNamesInScope, allowSuperProperty, allowSuperCall, useActivationBinding, directEvalSuper, inFieldInitializer, rejectNewTarget, directEvalSuperConstructor, directEvalThisBinding, evalVarEnvNames, directEvalNewTarget, catchParameterNames, directEvalDepth, inDerivedConstructor, callerScopes: null, inheritedContext: 0, tailCall: tailCall);

    // Rows DE3 and FF6 (commit 1): the caller's records (CallerScopesOf, encoded) and the context the caller's model gives
    // the eval request. inheritedContext's bit 4 (16) says "described" and bits 0-3 are InFunction, InMethod,
    // InDerivedConstructor, InClassFieldInitializer, so a top-level call is 16, not 0; 0 (bit 4 clear) says "not
    // described": the request then takes the flags below, as code compiled against the older overloads passes them.
    // callerScopes null is "no caller's records"; an empty array is the empty list (an indirect eval's). Both reach the
    // validating parse here and the compile, which the engine holds them around (CompileDirectEvalCodeAt), alone. The
    // flags already passed (allowSuperProperty, allowSuperCall, inFieldInitializer, rejectNewTarget, inDerivedConstructor)
    // keep their run-time uses: the super value, the shared this binding, new.target. (The encoding is
    // EvalContextEncoding's.)
    public static JSValue Execute(Arguments arguments, JSValue callee, JSValue @this, FrameToken activationOwner, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, JSVariable[] capturedBindings, JSVariable[] shadowedBindings, string[] capturedLexicalBindingNames, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool useActivationBinding, JSValue directEvalSuper, bool inFieldInitializer, bool rejectNewTarget, JSValue directEvalSuperConstructor, JSVariable directEvalThisBinding, string[] evalVarEnvNames, JSValue directEvalNewTarget, string[] catchParameterNames, int directEvalDepth, bool inDerivedConstructor, string[] callerScopes, int inheritedContext, bool tailCall = false)
        => Execute(arguments, callee, @this, activationOwner, inheritStrictMode, disallowArgumentsDeclaration, lexicalBindings, capturedBindings, shadowedBindings, capturedLexicalBindingNames, parameterBindings, privateNamesInScope, allowSuperProperty, allowSuperCall, useActivationBinding, directEvalSuper, inFieldInitializer, rejectNewTarget, directEvalSuperConstructor, directEvalThisBinding, evalVarEnvNames, directEvalNewTarget, catchParameterNames, directEvalDepth, inDerivedConstructor, callerScopes, inheritedContext, capturedBindingPositions: InsideEveryWith(capturedBindings, shadowedBindings), tailCall: tailCall);

    // The positions for a call compiled before calls passed them: a variable of a function around it hides every with object.
    private static int[] InsideEveryWith(JSVariable[] capturedBindings, JSVariable[] shadowedBindings)
    {
        if (capturedBindings == null || shadowedBindings == null)
            return null;

        var positions = new int[2 * capturedBindings.Length];
        for (var i = 0; i < capturedBindings.Length; i++)
        {
            positions[2 * i] = Array.IndexOf(shadowedBindings, capturedBindings[i]) >= 0 ? 0 : -1;
            positions[2 * i + 1] = int.MaxValue;
        }

        return positions;
    }

    // capturedBindingPositions: where each captured binding lies among the with objects and the functions around the call
    // (JSContext.PushEvalCodeScopes), so that the eval code's names, looked up by name, find the innermost of them; null where
    // the call is written inside no with statement and not in eval code.
    public static JSValue Execute(Arguments arguments, JSValue callee, JSValue @this, FrameToken activationOwner, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, JSVariable[] capturedBindings, JSVariable[] shadowedBindings, string[] capturedLexicalBindingNames, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool useActivationBinding, JSValue directEvalSuper, bool inFieldInitializer, bool rejectNewTarget, JSValue directEvalSuperConstructor, JSVariable directEvalThisBinding, string[] evalVarEnvNames, JSValue directEvalNewTarget, string[] catchParameterNames, int directEvalDepth, bool inDerivedConstructor, string[] callerScopes, int inheritedContext, int[] capturedBindingPositions, bool tailCall = false)
    {
        // Row RS2 (commit 3b; correction-1 1.2 item 2): the plan the call stored is taken, and the slot cleared, before any
        // early return, on every path the three overloads reach.
        var inheritedArgumentsPlan = TakeStoredInheritedArgumentsPlan();
        ArgumentOutOfRangeException.ThrowIfNegative(directEvalDepth);

        if (!IsDirectEval(callee))
        {
            // An `eval(...)` whose callee is not %eval% is an ordinary call. When it
            // sits in a proper-tail-call position (BROILER_SCRIPT_HOST), the IL
            // generator forces tailCall=true so we hand a JSTailCall sentinel back to
            // the enclosing trampoline instead of recursing through InvokeFunction —
            // otherwise deep `return eval(n-1)` self-recursion overflows the stack
            // (test262 tco-non-eval-global/with/function-dynamic, #648 problem 2).
            return tailCall
                ? new JSTailCall(callee, arguments)
                : callee.InvokeFunction(arguments);
        }

        var value = arguments.Get1();
        if (!value.IsString)
            return value;

        var text = value.StringValue;
        string location = null;
        AstProgram program;

        while (true)
        {
            (JSEngine.Current as IJSExecutionContext)?.DispatchEvalEvent(ref text, ref location);

            // The caller's strictness reaches the eval code as the library's forced strictness, in the validating parse
            // and in the compile's (window W2; decision D44, as JSD-0083 revised it, and decision D41). Until W2 the code
            // was prefixed with "use strict"; and two places skipped the prefixed directive; the prefix and both go here.
            // A constant nested eval("...") flattened below (TryGetNestedDirectEvalText) is parsed again here, the library's
            // early errors with it, with the same encoded records: the inner call's records are the outer eval program's
            // lexical names, none (its program is one expression statement), followed by the outer's records, so the list
            // behaves as the model's answer (an empty record for the outer eval program ahead of the outer's records; for
            // strict outer code an empty chain that does not inherit).
            program = ParseEvalCode(text, directEvalDepth, inheritStrictMode, privateNamesInScope, allowSuperProperty, allowSuperCall && inDerivedConstructor, rejectArguments: inFieldInitializer, rejectNewTarget: rejectNewTarget, callerScopes: callerScopes, inheritedContext: inheritedContext);

            // Nothing to run: PerformEval owes an empty StatementList the undefined completion,
            // and a body with no statements declares nothing, so none of the scope, activation
            // and binding-snapshot scaffolding below can be observed either.
            if (program.Statements.Count == 0)
                return JSUndefined.Value;

            // Nothing to compile either. A body whose every statement is a literal expression —
            // `eval("/" + character + "/")`, `eval("0")` — or `new.target` declares nothing, reads no
            // binding and calls nothing, so its completion value is that last value and the compile is
            // pure overhead. And it is nearly all of the cost: emitting and JITting one throwaway method
            // is ~2.6 ms in a Release build against ~13 µs to parse the same text. test262 runs exactly
            // that loop 65 536 times, once per BMP code unit (language/literals/regexp/S7.8.5_A*_T2,
            // annexB RegExp-{leading,trailing}-escape-BMP), and staging/sm/class/newTargetEval runs
            // `eval('new.target')` 4 400 times — where it decides between four CPU-minutes and two
            // seconds, and the runner caps a test at 30 CPU-seconds.
            if (TryEvaluateInertProgram(program, directEvalNewTarget, out var inertCompletion))
                return inertCompletion;

            // A body that is nothing but `eval("…")` over a constant is the same evaluation as
            // that constant, so run it as one instead of compiling the call. See
            // TryGetNestedDirectEvalText for why the level is not observable and what it costs.
            if (!TryGetNestedDirectEvalText(program, lexicalBindings, capturedBindings, capturedLexicalBindingNames, parameterBindings, catchParameterNames, evalVarEnvNames, out var nestedText))
                break;

            text = nestedText;
            location = null;
        }

        // The program ParseEvalCode already parsed, rather than a second parse of the same text.
        var declaredBindings = disallowArgumentsDeclaration ? CollectProgramDeclaredBindings(program) : null;

        if (JSEngine.Current is JSContext context)
        {
            var requiresActivation = disallowArgumentsDeclaration || useActivationBinding;
            using var _ = capturedBindings?.Length > 0
                ? context.PushDirectEvalScope(capturedBindings, shadowedBindings)
                : null;
            using var evalCodeScopes = context.PushEvalCodeScopes(capturedBindings, capturedBindingPositions);
            // Pushed for every direct eval (even with no names) so the innermost var-env-name scope
            // always corresponds to the currently running eval (see IsImmediateEvalVarEnvName).
            using var varEnvNameScope = context.PushDirectEvalVarEnvNames(evalVarEnvNames);
            // Pushed unconditionally for the same reason: the innermost scope must always be
            // the running eval's, so a nested eval does not inherit the outer one's catch
            // parameters.
            using var catchParameterScope = context.PushDirectEvalCatchParameterNames(catchParameterNames);
            using var lexicalBindingScope = capturedLexicalBindingNames?.Length > 0
                ? context.PushDirectEvalLexicalBindingNames(capturedLexicalBindingNames)
                : null;
            using var ____ = requiresActivation
                ? context.PushDirectEvalActivation(activationOwner)
                : null;
            using var ___ = disallowArgumentsDeclaration
                ? new DeclaredBindingSnapshot(context, declaredBindings, ExtractBindingNames(capturedBindings))
                : null;
            using var superScope = allowSuperProperty
                ? context.PushDirectEvalSuper(directEvalSuper)
                : null;
            // Share the derived constructor's superclass constructor and `this` binding
            // so a `super(...)` inside the eval initializes the constructor's own `this`.
            // A base class's constructor shares its own binding with inDerivedConstructor false (window W2,
            // row R24), so that its eval code reads its own `this` and inherits no super-call grant.
            using var superCallScope = directEvalThisBinding != null
                ? context.PushDirectEvalSuperCall(directEvalSuperConstructor, directEvalThisBinding, inDerivedConstructor)
                : null;
            // Thread the caller's new.target so `new.target` at the eval's top level
            // (and a nested eval) observes it. Pushed unconditionally so a nested
            // direct eval inherits the same value rather than reading undefined.
            using var newTargetScope = context.PushDirectEvalNewTarget(directEvalNewTarget, rejectNewTarget);
            using var __ = context.PushDirectEvalCompilation(requiresActivation, privateNamesInScope);
            // The completion value of the eval body is a real value, not a tail
            // call of the surrounding function: eval is a syntactic boundary. Under
            // BROILER_SCRIPT_HOST the trailing expression may be emitted as a
            // JSTailCall sentinel (proper tail call); force it here so the call
            // actually runs even when the eval result is discarded.
            // Compiled under the context's own options, which are a script's: eval code is never a
            // module (PerformEval parses it as a Script), and never awaits at its top level, even
            // when the code that called eval may.
            // The compile alone runs at directEvalDepth, the depth it names its for-loop temporaries by and
            // passes on, one deeper, to the direct evals it emits; a compile the eval code starts as it runs
            // (the Function constructor's, an indirect eval's) is at 0 again.
            JSFunctionDelegate compiled;
            // The caller's records and flags are held around the compile alone too (reading (n)'s extent).
            using (context.CompileDirectEvalCodeAt(directEvalDepth, inheritStrictMode, callerScopes, inheritedContext))
                compiled = CoreScript.Compile(text, location, null, new TransientCodeCache(), compilationOptions: context.CompilationOptions);
            // Row RS2 (commit 3b; correction-1 1.2 item 3): the plan is handed to the program about to start, whose prologue
            // takes it, and the slot is cleared after the run.
            // Where the eval code has its place among the with objects, the lookup by name finds `arguments` in order, with
            // the variables direct evals introduced, which the plan does not know of.
            JSValue result;
            programArgumentsPlan = evalCodeScopes == null ? inheritedArgumentsPlan : null;
            try
            {
                result = JSTailCall.Resolve(compiled(new Arguments(@this ?? context)));
            }
            finally
            {
                programArgumentsPlan = null;
            }

            if (declaredBindings?.Length > 0 && capturedBindings?.Length > 0)
            {
                foreach (var declaredBinding in declaredBindings)
                {
                    if (string.IsNullOrWhiteSpace(declaredBinding))
                        continue;

                    foreach (var capturedBinding in capturedBindings)
                    {
                        if (capturedBinding == null || !capturedBinding.Name.Equals(declaredBinding))
                            continue;

                        // The eval's declarations live in its VARIABLE environment. Reading them
                        // back through the `with`-aware ResolveIdentifier let an enclosing
                        // `with (o)` whose object happens to own the name answer with o[name],
                        // which then overwrote the caller's binding — B.3.3.3 sets the function on
                        // the nearest VariableEnvironment and must neither touch nor consult o.
                        capturedBinding.Value = context.ResolveDirectEvalDeclaration(KeyStrings.GetOrCreate(declaredBinding));
                        break;
                    }
                }
            }

            return result;
        }

        return CoreScript.Evaluate(text, location);
    }


    private static string[] CollectProgramDeclaredBindings(AstProgram program)
    {
        var bindings = new HashSet<string>(StringComparer.Ordinal);
        CollectDeclaredBindings(program.Statements, bindings);

        return [.. bindings];
    }

    private static void CollectDeclaredBindings(IFastEnumerable<AstStatement> statements, HashSet<string> bindings)
    {
        if (statements == null)
            return;

        var enumerator = statements.GetFastEnumerator();
        while (enumerator.MoveNext(out var statement))
            CollectDeclaredBindings(statement, bindings);
    }

    private static void CollectDeclaredBindings(AstStatement statement, HashSet<string> bindings)
    {
        switch (statement)
        {
            case AstBlock block:
                CollectDeclaredBindings(block.Statements, bindings);
                break;

            case AstExpressionStatement { Expression: AstFunctionExpression { IsStatement: true, Id: { } id } }:
                bindings.Add(id.Name.Value);
                break;

            case AstIfStatement ifStatement:
                CollectDeclaredBindings(ifStatement.True, bindings);
                if (ifStatement.False != null)
                    CollectDeclaredBindings(ifStatement.False, bindings);
                break;

            case AstTryStatement tryStatement:
                CollectDeclaredBindings(tryStatement.Block, bindings);
                if (tryStatement.Catch != null)
                    CollectDeclaredBindings(tryStatement.Catch, bindings);
                if (tryStatement.Finally != null)
                    CollectDeclaredBindings(tryStatement.Finally, bindings);
                break;

            case AstSwitchStatement switchStatement:
                var cases = switchStatement.Cases.GetFastEnumerator();
                while (cases.MoveNext(out var @case))
                    CollectDeclaredBindings(@case.Statements, bindings);
                break;

            case AstWhileStatement whileStatement:
                CollectDeclaredBindings(whileStatement.Body, bindings);
                break;

            case AstDoWhileStatement doWhileStatement:
                CollectDeclaredBindings(doWhileStatement.Body, bindings);
                break;

            case AstForStatement forStatement:
                CollectDeclaredBindings(forStatement.Body, bindings);
                break;

            case AstForInStatement forInStatement:
                CollectDeclaredBindings(forInStatement.Body, bindings);
                break;

            case AstForOfStatement forOfStatement:
                CollectDeclaredBindings(forOfStatement.Body, bindings);
                break;

            case AstLabeledStatement labeledStatement:
                CollectDeclaredBindings(labeledStatement.Body, bindings);
                break;
        }
    }

    private static string[] ExtractBindingNames(JSVariable[] bindings)
    {
        if (bindings == null || bindings.Length == 0)
            return [];

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var binding in bindings)
        {
            if (binding == null || binding.Name.IsEmpty)
                continue;

            names.Add(binding.Name.Value);
        }

        return [.. names];
    }

    /// <summary>
    /// Reports whether every statement of <paramref name="program"/> is an expression statement over
    /// a literal or over <c>new.target</c>, and if so hands back the completion value: the last of
    /// those values. Such a body has no declarations, no references and no calls, so evaluating it is
    /// exactly building that one value — see the call site for why that is worth short-circuiting.
    /// </summary>
    /// <param name="directEvalNewTarget">
    /// The caller's [[NewTarget]], which PerformEval shares with the eval body. It is the whole
    /// meaning of a <c>new.target</c> at the eval's top level: the ordinary path threads the same
    /// value through <c>PushDirectEvalNewTarget</c> for compiled code to read. Where new.target is
    /// not legal here at all — indirect eval, or a direct eval outside function code — the library's parse
    /// (ParseEvalCode) has already rejected the body, so reaching this point means it is.
    /// </param>
    private static bool TryEvaluateInertProgram(AstProgram program, JSValue directEvalNewTarget, out JSValue value)
    {
        value = JSUndefined.Value;

        var statements = program.Statements.GetFastEnumerator();
        var any = false;
        while (statements.MoveNext(out var statement))
        {
            if (statement is not AstExpressionStatement expressionStatement)
            {
                value = JSUndefined.Value;
                return false;
            }

            if (expressionStatement.Expression is AstLiteral literal && TryCreateLiteralValue(literal, out var literalValue))
            {
                value = literalValue;
                any = true;
                continue;
            }

            if (IsNewTarget(expressionStatement.Expression))
            {
                value = directEvalNewTarget ?? JSUndefined.Value;
                any = true;
                continue;
            }

            value = JSUndefined.Value;
            return false;
        }

        // Execute returns undefined for a body with no statements before it gets here, so nothing found means no
        // statement was inert. (Until window W2 an injected "use strict"; directive could be the only statement, and was
        // skipped above.)
        return any;
    }

    /// <summary>
    /// Reports whether <paramref name="program"/> is exactly one call, <c>eval(«constant»)</c>,
    /// and hands back the text of that constant.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The nested eval is the same evaluation as its text. A direct eval runs with its caller's
    /// variable environment, this, new.target, super and strict mode, and PerformEval gives the
    /// call's completion value straight back — so a body that is only such a call adds a level
    /// nothing can observe when, as here, it declares nothing itself. A strict inner text keeps
    /// its own directive and its own environment either way.
    /// </para>
    /// <para>
    /// What the level costs is a compile of that one call. The direct-eval call site is a large
    /// piece of IL — the caller's bindings, lexical names, parameter names and private names all
    /// travel with it — and in a Release build, where the JIT optimizes what it emits, it is
    /// ~21 ms against ~15 µs to parse the text. staging/sm/class/newTargetEval is 2 200 of them
    /// (<c>eval('eval("new.target")')</c> and <c>eval("eval('eval(`new.target`)')")</c>, 550
    /// iterations each, twice): a CPU-minute where the runner allows 30 seconds. Flattened, they
    /// reach the inert-program path above and the file runs in about two seconds.
    /// </para>
    /// <para>
    /// The callee has to be %eval%, and finding that out must not itself be observable — a
    /// `with` object would be asked for the name, a global accessor would run — so
    /// <see cref="JSContext.IsIntrinsicEvalUnshadowed"/> answers only where nothing can stand
    /// between the name and the intrinsic, and any binding the caller has in scope under that
    /// name (which the compiler would bind the reference to) rules it out here first.
    /// </para>
    /// </remarks>
    private static bool TryGetNestedDirectEvalText(AstProgram program, string[] lexicalBindings, JSVariable[] capturedBindings, string[] capturedLexicalBindingNames, string[] parameterBindings, string[] catchParameterNames, string[] evalVarEnvNames, out string text)
    {
        text = null;

        if (!TryGetSingleStatement(program, out var statement)
            || statement is not AstExpressionStatement { Expression: AstCallExpression call }
            || call.InOptionalChain
            || call.Callee is not AstIdentifier callee
            || !callee.Name.Equals("eval")
            || call.Arguments.Count != 1
            || !TryGetConstantStringValue(call.Arguments.First(), out var argument))
        {
            return false;
        }

        if (BindsEvalName(lexicalBindings)
            || BindsEvalName(capturedLexicalBindingNames)
            || BindsEvalName(parameterBindings)
            || BindsEvalName(catchParameterNames)
            || BindsEvalName(evalVarEnvNames)
            || BindsEvalName(capturedBindings)
            || JSEngine.Current is not JSContext context
            || !context.IsIntrinsicEvalUnshadowed)
        {
            return false;
        }

        text = argument;
        return true;
    }

    /// <summary>
    /// The program's only statement. (Until window W2 it skipped the <c>"use strict";</c> <c>Execute</c> prefixed
    /// when the eval inherits strict mode, which W2 removes.)
    /// </summary>
    private static bool TryGetSingleStatement(AstProgram program, out AstStatement statement)
    {
        statement = null;
        if (program.Statements.Count != 1)
            return false;

        statement = program.Statements[0];
        return true;
    }

    /// <summary>
    /// The value of <paramref name="expression"/> when it is a string literal or a template
    /// whose substitutions, if it has any, are literals whose text is known, so that nothing
    /// is evaluated.
    /// </summary>
    private static bool TryGetConstantStringValue(AstExpression expression, out string value)
    {
        value = null;

        if (expression is AstLiteral { TokenType: TokenTypes.String } literal)
        {
            value = literal.StringValue;
            return value != null;
        }

        if (expression is not AstTemplateExpression template)
            return false;

        var builder = new System.Text.StringBuilder();
        var parts = template.Parts.GetFastEnumerator();
        while (parts.MoveNext(out var part))
        {
            // A substitution that has to be evaluated is not constant, and an invalid escape
            // sequence is an early SyntaxError the ordinary compile still owes the caller.
            if (part is not AstLiteral partLiteral || partLiteral.Start.CookedInvalid)
                return false;

            var partText = FastCompiler.TemplateTextOf(partLiteral);
            if (partText == null)
                return false;

            builder.Append(partText);
        }

        value = builder.ToString();
        return true;
    }

    private static bool BindsEvalName(string[] names)
        => names != null && Array.IndexOf(names, "eval") >= 0;

    private static bool BindsEvalName(JSVariable[] bindings)
    {
        if (bindings == null)
            return false;

        foreach (var binding in bindings)
        {
            if (binding != null && binding.Name.Equals("eval"))
                return true;
        }

        return false;
    }

    private static bool IsNewTarget(AstExpression expression)
        => expression is AstMeta meta
            && meta.Identifier.Name.Equals("new")
            && meta.Property.Name.Equals("target");

    /// <summary>
    /// Builds the value of a literal the way <c>FastCompiler.VisitLiteral</c> would, without
    /// generating code for it. BigInt and Decimal literals are deliberately not handled — they
    /// would need their own runtime factories and no measured workload evaluates them this way.
    /// </summary>
    private static bool TryCreateLiteralValue(AstLiteral literal, out JSValue value)
    {
        switch (literal.TokenType)
        {
            case TokenTypes.True:
                value = JSValue.BooleanTrue;
                return true;

            case TokenTypes.False:
                value = JSValue.BooleanFalse;
                return true;

            case TokenTypes.Null:
                value = JSValue.NullValue;
                return true;

            case TokenTypes.Number when JSNumberBuilder.Create is { } number:
                value = number(literal.NumericValue);
                return true;

            case TokenTypes.String when JSStringBuilder.Create is { } text:
                value = text(literal.StringValue);
                return true;

            case TokenTypes.RegExLiteral when JSRegExpBuilder.Create is { } regexp:
                var (pattern, flags) = literal.Regex;
                value = regexp(pattern, flags);
                return true;
        }

        value = JSUndefined.Value;
        return false;
    }

    private static bool IsDirectEval(JSValue callee)
    {
        if (JSEngine.CurrentContext is JSContext context)
            return !context.IntrinsicEval.IsUndefined && callee.StrictEquals(context.IntrinsicEval);

        var globalEval = (JSEngine.CurrentContext as JSObject)?[KeyStrings.eval];
        return !globalEval.IsUndefined && callee.StrictEquals(globalEval);
    }

    /// <summary>
    /// Runs the indirect-eval early errors over <paramref name="text"/> and reports whether
    /// its body has any statements at all, so an inert body can skip compilation the same
    /// way <c>Execute</c> does. Indirect eval code is global code (V046; commit 1): its request takes the empty list of
    /// caller's records, not none, and the top level's context; and, since no class holds it, the empty list of visible
    /// private names, not none (row PN1; commit 2, the owner's answer 113a), so that the library refuses an undeclared
    /// private name here (EA0009), the check the deleted SyntaxValidation made.
    /// </summary>
    public static bool ValidateIndirectEval(string text)
        => ParseEvalCode(text, 0, false, Array.Empty<string>(), false, false, rejectNewTarget: true, callerScopes: Array.Empty<string>(), inheritedContext: EvalContextEncoding.TopLevel)
            .Statements.Count > 0;

    // Rows DE3, FF6, PN1, EE1 (commit 2): eval code's parse with the context it inherits, the model on; the library's
    // early errors over it are the checks, which this engine no longer makes (Validate and its checks are deleted). The
    // program it returns, the for-loop pass taken, is the one Execute, ValidateIndirectEval, TryEvaluateInertProgram,
    // TryGetNestedDirectEvalText and CollectProgramDeclaredBindings read, as they read Validate's.
    private static AstProgram ParseEvalCode(string text, int directEvalDepth, bool inheritStrictMode, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool rejectArguments = false, bool rejectNewTarget = false, string[] callerScopes = null, int inheritedContext = 0)
    {
        try
        {
            // Rows EE1, DE3, FF6 and PN1 (commit 1): the compiler parses the eval code as eval code with the library itself,
            // the model requested (FastCompiler.ParseProgram), with the context it inherits from its caller (decision D44),
            // built once for both of its parses (F-4): the caller's strictness as its forced strictness; the function,
            // method, derived-constructor and field-initialiser flags, the caller's model's where the call passes them
            // described (inheritedContext), else the flags passed; the private names visible at the call, which the
            // caller's model gives; and the caller's records, from which the model refuses a var that one of them binds.
            var context = FastCompiler.EvalRequestFor(inheritedContext, inFunction: !rejectNewTarget, inMethod: allowSuperProperty, inDerivedConstructor: allowSuperCall, inClassFieldInitializer: rejectArguments, privateNamesInScope, callerScopes);
            var parsed = FastCompiler.ParseProgram(text, Broiler.ECMAScript.Syntax.ParseGoal.Eval, inheritStrictMode, topLevelAwait: false, context).Program;

            // The for-loop pass prepares the tree before anything reads it, as FastCompiler does.
            return ForLoopPreparation.Prepare(parsed, directEvalDepth);
        }
        catch (FastParseException ex)
        {
            throw JSEngine.NewSyntaxError(ex.Message);
        }
    }
}
