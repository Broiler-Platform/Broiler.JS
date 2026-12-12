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
    {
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
            // A constant nested eval("...") flattened below (TryGetNestedDirectEvalText) is validated again here with the
            // same encoded records: the inner call's records are the outer eval program's lexical names, none (its program
            // is one expression statement), followed by the outer's records, so the same list is the model's answer.
            program = Validate(text, directEvalDepth, inheritStrictMode, disallowArgumentsDeclaration, lexicalBindings, parameterBindings, privateNamesInScope, allowSuperProperty, allowSuperCall && inDerivedConstructor, rejectArguments: inFieldInitializer, rejectNewTarget: rejectNewTarget, callerScopes: callerScopes, inheritedContext: inheritedContext);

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

        // The program Validate already parsed, rather than a second parse of the same text.
        var declaredBindings = disallowArgumentsDeclaration ? CollectProgramDeclaredBindings(program) : null;

        if (JSEngine.Current is JSContext context)
        {
            var requiresActivation = disallowArgumentsDeclaration || useActivationBinding;
            using var _ = capturedBindings?.Length > 0
                ? context.PushDirectEvalScope(capturedBindings, shadowedBindings)
                : null;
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
            var result = JSTailCall.Resolve(compiled(new Arguments(@this ?? context)));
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
                        capturedBinding.Value = context.ResolveIdentifierWithoutWithScopes(KeyStrings.GetOrCreate(declaredBinding));
                        break;
                    }
                }
            }

            return result;
        }

        return CoreScript.Evaluate(text, location);
    }


    private static void ValidateDirectEvalEarlyErrors(AstProgram program, bool allowSuperProperty, bool allowSuperCall, bool rejectArguments, bool rejectNewTarget)
        => new DirectEvalEarlyErrorValidator(allowSuperProperty, allowSuperCall, rejectArguments, rejectNewTarget).Visit(program);

    /// <summary>
    /// Enforces the PerformEval early-error rules that depend on the syntactic
    /// position of the eval call. Recursion stops at non-arrow function
    /// boundaries (only arrow bodies are descended into) so that, like the spec
    /// productions Contains SuperCall / ContainsArguments / new.target, the
    /// checks apply to the eval's own statement list and any nested arrows but
    /// not to nested ordinary functions, which establish their own bindings.
    /// </summary>
    /// <remarks>
    /// <paramref name="rejectArguments"/> implements "Syntax Error if
    /// ContainsArguments" for a direct eval inside a class field initializer.
    /// <paramref name="rejectNewTarget"/> rejects <c>new.target</c> appearing at
    /// the top level of an indirect eval (global code), where it is not allowed.
    /// </remarks>
    private sealed class DirectEvalEarlyErrorValidator(bool allowSuperProperty, bool allowSuperCall, bool rejectArguments, bool rejectNewTarget) : AstReduce
    {
        protected override AstNode VisitCallExpression(AstCallExpression callExpression)
        {
            if (callExpression.Callee is AstSuper)
            {
                if (!allowSuperCall)
                    throw new FastParseException(callExpression.Start, "Unexpected super call in eval code");

                VisitArguments(callExpression.Arguments);
                return callExpression;
            }

            return base.VisitCallExpression(callExpression);
        }

        protected override AstNode VisitMemberExpression(AstMemberExpression memberExpression)
        {
            if (memberExpression.Object is AstSuper)
            {
                if (!allowSuperProperty)
                    throw new FastParseException(memberExpression.Start, "Unexpected super property in eval code");

                if (memberExpression.Computed)
                    Visit(memberExpression.Property);

                return memberExpression;
            }

            // Only a computed property is an expression position; a static
            // property name such as `obj.arguments` is not an IdentifierReference
            // and must not be treated as one by the ContainsArguments check.
            Visit(memberExpression.Object);
            if (memberExpression.Computed)
                Visit(memberExpression.Property);

            return memberExpression;
        }

        protected override AstNode VisitIdentifier(AstIdentifier identifier)
        {
            if (rejectArguments && identifier.Name.Equals("arguments"))
                throw new FastParseException(identifier.Start, "Unexpected arguments in eval code inside a class field initializer");

            return identifier;
        }

        protected override AstNode VisitMeta(AstMeta astMeta)
        {
            if (rejectNewTarget
                && astMeta.Identifier.Name.Equals("new")
                && astMeta.Property.Name.Equals("target"))
            {
                throw new FastParseException(astMeta.Start, "Unexpected new.target in eval code");
            }

            return astMeta;
        }

        protected override AstNode VisitFunctionExpression(AstFunctionExpression functionExpression)
        {
            Visit(functionExpression.Id);
            var parameters = functionExpression.Params.GetFastEnumerator();
            while (parameters.MoveNext(out var parameter))
                VisitVariableDeclarator(parameter);

            if (functionExpression.IsArrowFunction)
                Visit(functionExpression.Body);

            return functionExpression;
        }

        private void VisitArguments(IFastEnumerable<AstExpression> arguments)
        {
            var enumerator = arguments.GetFastEnumerator();
            while (enumerator.MoveNext(out var argument))
                Visit(argument);
        }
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
    /// not legal here at all — indirect eval, or a direct eval outside function code — Validate has
    /// already rejected the body, so reaching this point means it is.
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
    /// with no substitutions, both of which are known without evaluating anything.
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
            // A substitution is not constant, and an invalid escape sequence is an early
            // SyntaxError the ordinary compile still owes the caller.
            if (part is not AstLiteral partLiteral || partLiteral.Start.CookedInvalid)
                return false;

            var partText = partLiteral.TokenType == TokenTypes.TemplatePart
                ? partLiteral.Start.CookedText
                : partLiteral.StringValue;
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
    /// The options eval code is parsed under, by the early-error parse and its scans here: the Script
    /// goal, which is how PerformEval parses it, without top-level <c>await</c>, whatever the code
    /// that called eval may do.
    /// </summary>
    private static FastParserOptions EvalOptions => FastParserOptions.Script;

    /// <summary>
    /// Runs the indirect-eval early errors over <paramref name="text"/> and reports whether
    /// its body has any statements at all, so an inert body can skip compilation the same
    /// way <c>Execute</c> does. Indirect eval code is global code (V046; commit 1): its request takes the empty list of
    /// caller's records, not none, and the top level's context.
    /// </summary>
    public static bool ValidateIndirectEval(string text)
        => Validate(text, 0, false, false, null, null, null, false, false, rejectNewTarget: true, callerScopes: Array.Empty<string>(), inheritedContext: EvalContextEncoding.TopLevel)
            .Statements.Count > 0;

    /// <summary>
    /// Enforces the eval early errors and returns the program they were checked against, so
    /// the caller can reuse that parse rather than paying for another one.
    /// </summary>
    private static AstProgram Validate(string text, int directEvalDepth, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool rejectArguments = false, bool rejectNewTarget = false, string[] callerScopes = null, int inheritedContext = 0)
    {
        // The token re-scan for a strict reserved word used as a binding went at window W2 (decision D41, as JSD-0083
        // revised it): the library checks those rows at the parse, since the request carries the caller's strictness.
        var options = EvalOptions;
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

            // new.target's early error in eval code (PerformEval step 11.e) is the request's: where the caller's model
            // described the call, the check below reads the request's InFunction, as the library's parse did, so that the
            // two read one flag. The other flags keep the values the compiled call passes.
            if (EvalContextEncoding.IsDescribed(inheritedContext))
                rejectNewTarget = !context.InFunction;

            // The for-loop pass prepares the tree before any check reads it, as FastCompiler does.
            var program = ForLoopPreparation.Prepare(parsed, directEvalDepth);
            ValidateDirectEvalEarlyErrors(program, allowSuperProperty, allowSuperCall, rejectArguments, rejectNewTarget);
            SyntaxValidation.ValidateProgram(program, options, inheritStrictMode, lexicalBindings, privateNamesInScope);
            if (parameterBindings?.Length > 0
                && SyntaxValidation.ContainsDirectEvalVarConflict(program.Statements, parameterBindings))
            {
                throw new FastParseException(program.Start, "Invalid declaration in direct eval code");
            }

            // `var arguments` (and likewise a function/class/catch binding named
            // "arguments") is an early error only when the direct eval is in a
            // PARAMETER INITIALIZER — signalled here by a non-empty parameterBindings,
            // which is populated solely while a parameter initializer is compiled. In
            // the function body it is allowed in non-strict mode (test262 12.2.1-11);
            // strict mode is still rejected via the inheritStrictMode path.
            var inParameterInitializer = parameterBindings?.Length > 0;
            var statements = program.Statements.GetFastEnumerator();
            while (statements.MoveNext(out var statement))
            {
                if (IsRestrictedDeclaration(statement, inheritStrictMode, disallowArgumentsDeclaration && inParameterInitializer))
                    throw new FastParseException(statement.Start, "Invalid declaration in direct eval code");
            }

            return program;
        }
        catch (FastParseException ex)
        {
            throw JSEngine.NewSyntaxError(ex.Message);
        }
    }

    private static bool IsRestrictedDeclaration(AstStatement statement, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        return statement switch
        {
            AstVariableDeclaration declaration => ContainsRestrictedDeclarator(declaration.Declarators, inheritStrictMode, disallowArgumentsDeclaration),
            AstExpressionStatement { Expression: AstFunctionExpression function } => IsRestrictedName(function.Id?.Name, inheritStrictMode, disallowArgumentsDeclaration),
            AstExpressionStatement { Expression: AstClassExpression @class } => IsRestrictedName(@class.Identifier?.Name, inheritStrictMode, disallowArgumentsDeclaration),
            AstTryStatement @try => @try.CatchParam is AstIdentifier catchId
                ? IsRestrictedName(catchId.Name, inheritStrictMode, disallowArgumentsDeclaration)
                : @try.CatchParam != null && ContainsRestrictedBinding(@try.CatchParam, inheritStrictMode, disallowArgumentsDeclaration),
            AstExportStatement { Declaration: AstVariableDeclaration declaration } => ContainsRestrictedDeclarator(declaration.Declarators, inheritStrictMode, disallowArgumentsDeclaration),
            AstExportStatement { Declaration: AstFunctionExpression function } => IsRestrictedName(function.Id?.Name, inheritStrictMode, disallowArgumentsDeclaration),
            AstExportStatement { Declaration: AstClassExpression @class } => IsRestrictedName(@class.Identifier?.Name, inheritStrictMode, disallowArgumentsDeclaration),
            _ => false,
        };
    }

    private static bool ContainsRestrictedDeclarator(IFastEnumerable<VariableDeclarator> declarators, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        var enumerator = declarators.GetFastEnumerator();
        while (enumerator.MoveNext(out var declarator))
        {
            if (ContainsRestrictedBinding(declarator.Identifier, inheritStrictMode, disallowArgumentsDeclaration))
                return true;
        }

        return false;
    }

    private static bool ContainsRestrictedBinding(AstExpression expression, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        return expression switch
        {
            AstIdentifier identifier => IsRestrictedName(identifier.Name, inheritStrictMode, disallowArgumentsDeclaration),
            AstBinaryExpression assignment => ContainsRestrictedBinding(assignment.Left, inheritStrictMode, disallowArgumentsDeclaration),
            AstSpreadElement spread => ContainsRestrictedBinding(spread.Argument, inheritStrictMode, disallowArgumentsDeclaration),
            AstArrayPattern array => ContainsRestrictedBinding(array.Elements, inheritStrictMode, disallowArgumentsDeclaration),
            AstObjectPattern @object => ContainsRestrictedBinding(@object.Properties, inheritStrictMode, disallowArgumentsDeclaration),
            _ => false,
        };
    }

    private static bool ContainsRestrictedBinding(IFastEnumerable<AstExpression> expressions, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        var enumerator = expressions.GetFastEnumerator();
        while (enumerator.MoveNext(out var expression))
        {
            if (ContainsRestrictedBinding(expression, inheritStrictMode, disallowArgumentsDeclaration))
                return true;
        }

        return false;
    }

    private static bool ContainsRestrictedBinding(IFastEnumerable<ObjectProperty> properties, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        var enumerator = properties.GetFastEnumerator();
        while (enumerator.MoveNext(out var property))
        {
            if (ContainsRestrictedBinding(property.Value, inheritStrictMode, disallowArgumentsDeclaration))
                return true;
        }

        return false;
    }

    private static bool IsRestrictedName(StringSpan? name, bool inheritStrictMode, bool disallowArgumentsDeclaration)
    {
        if (name == null)
            return false;

        if (inheritStrictMode && (name.Value.Equals("arguments") || name.Value.Equals("eval")))
            return true;

        // `var arguments` is rejected only when the direct eval is in a parameter
        // initializer (disallowArgumentsDeclaration); in the function body it is
        // allowed (test262 12.2.1-11), where it just refers to the arguments object.
        return disallowArgumentsDeclaration && name.Value.Equals("arguments");
    }
}
