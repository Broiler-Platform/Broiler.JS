using System;
using System.Collections.Generic;
using System.Linq;
using Lib = Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.LinqExpressions.LambdaGen;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private BExpression Scoped(FastFunctionScope scope, IFastEnumerable<BExpression> body)
    {
        var list = new Sequence<BExpression>();
        list.AddRange(scope.InitList);
        list.AddRange(body);

        if (scope.VariableParameters.Any() && !list.Any())
            throw new InvalidOperationException();

        if (!list.Any())
            return BExpression.Empty;

        var r = BExpression.Block(scope.VariableParameters.AsSequence(), list);

        if (scope.HasDisposable)
        {
            list =
            [
                // create new disposable via factory delegate ...
                BExpression.Assign(scope.Disposable,
                    NewLambdaExpression.StaticCallExpression<IJSDisposableStack>(() => () => IJSDisposableStack.New()))
            ];

            var d = scope.Disposable;

            // DisposeResources runs with the block's completion: if the body throws, seed that
            // error as the pending completion before disposing, so a disposer error wraps it as a
            // SuppressedError (and a clean disposal re-throws it unchanged). The body error is
            // caught and recorded — the finally then disposes and throws the resulting (possibly
            // wrapping) error.
            var pe = scope.CreateException("#usingBodyError");
            var seed = d.CallExpression<IJSDisposableStack, Exception, JSValue>(
                () => (j, e) => j.SeedPendingError(e), pe.Expression);

            // `await using` is only valid where `await` is: an async function's body, or a module's
            // top level, whose body the module linker runs as an async body too. Row SC1 (commit 3d): the function's async
            // kind is the model's fact its scope holds.
            if (scope.HasAsyncDisposable && (scope.Function != null ? scope.IsAsyncFunction : isModuleCompilation))
            {
                // An `await using` scope: each Await of the disposal is an `await` of this
                // function —
                //   while (d.DisposeStep())
                //       try { await d.TakeAwaitValue(); } catch (e) { d.RecordDisposeError(e); }
                //   d.CompleteDisposal();
                // so it takes one job, as the spec's Await does, and in an async generator it is
                // an await rather than a yield the consumer would see. A sync-only `using` scope
                // disposes synchronously (no await), which is spec-correct.
                var de = scope.CreateException("#usingDisposeError");
                var disposed = BExpression.Label("usingDisposed");
                var step = d.CallExpression<IJSDisposableStack, bool>(() => (j) => j.DisposeStep());
                var awaited = d.CallExpression<IJSDisposableStack, JSValue>(() => (j) => j.TakeAwaitValue());
                var record = d.CallExpression<IJSDisposableStack, Exception, JSValue>(
                    () => (j, e) => j.RecordDisposeError(e), de.Expression);
                var complete = d.CallExpression<IJSDisposableStack, JSValue>(() => (j) => j.CompleteDisposal());
                var disposal = BExpression.Block(
                    BExpression.Loop(
                        BExpression.Block(
                            BExpression.IfThen(BExpression.Not(step), BExpression.Break(disposed)),
                            BExpression.TryCatch(BExpression.Await(awaited), BExpression.Catch(de.Variable, record))),
                        disposed),
                    complete);
                // The guarded body is void here: a try whose body has a value (the block's last
                // expression statement), with awaits in its finally, is lowered by the generator
                // rewrite into an invalid program.
                var voidGuardedBody = BExpression.TryCatch(
                    BExpression.Block(r, BExpression.Empty),
                    BExpression.Catch(pe.Variable, BExpression.Block(seed, BExpression.Empty)));
                list.Add(BExpression.TryFinally(voidGuardedBody, disposal));

                return BExpression.Block(new Sequence<BParameterExpression> { scope.Disposable, pe.Variable, de.Variable }, list);
            }

            var guardedBody = BExpression.TryCatch(r, BExpression.Catch(pe.Variable, seed));
            var dispose = d.CallExpression<IJSDisposableStack, JSValue>(() => (j) => j.Dispose());
            list.Add(BExpression.TryFinally(guardedBody, dispose));

            return BExpression.Block(new Sequence<BParameterExpression> { scope.Disposable, pe.Variable }, list);
        }

        return r;
    }


    protected override BExpression VisitProgram(AstProgram program)
    {
        var blockList = new Sequence<BExpression>(program.Statements.Count);
        // Rows DE1 and DE2 (commit 3d): the program's declarations are the model's, read once by the constructor.
        var hoistingScope = programDeclarations;
        var scope = this.scope.Push(new FastFunctionScope(this.scope.Top));
        var lexicalBindings = CollectTopLevelLexicalBindings(program.Statements);
        var functionDeclarations = CollectTopLevelFunctionDeclarations(program.Statements);
        // A top-level *script* publishes its let/const/class bindings into the global lexical
        // environment so later code that runs in the global environment (notably an indirect eval)
        // can resolve them; an eval program keeps its lexical bindings scoped to the eval.
        //
        // A *module* does neither: it has its own module environment, so its top-level lexical
        // bindings are module-scoped locals of this compiled body and never enter the realm's shared
        // global lexical environment. Publishing them there made every module's top-level let/const/
        // class share one realm-wide slot per name, so a module that declared a top-level `const x`
        // and, while still running, triggered a transitive import of another module that also declared
        // a top-level `const x` hit the first module's read-only binding and threw "Cannot assign to
        // read only variable". (Sibling imports at one level did not collide only because each module
        // body had returned before the next ran.) Keeping them local is both the fix and the
        // spec-correct scoping — an indirect eval in the global environment must not see a module's
        // top-level bindings.
        var globalLexicalScopes = !isDirectEvalCompilation && !isModuleCompilation && lexicalBindings.Count > 0
            ? new List<FastFunctionScope.VariableScope>(lexicalBindings.Count)
            : null;
        foreach (var lexicalBinding in lexicalBindings)
        {
            var lexicalVariable = scope.CreateVariable(new StringSpan(lexicalBinding), null, true, initialize: false);
            globalLexicalScopes?.Add(lexicalVariable);

            // `*default*` is the binding of `export default <expression>` and of an anonymous
            // default class. It carries no name of its own: the value is named "default" where
            // the grammar says so (see VisitExportStatement), and a JSVariable with a name would
            // otherwise name any anonymous function assigned to it after the binding.
            // A module body is a resumable (generator) body, whose rewrite keeps a binding alive
            // across the instantiation suspension only when the function scope declares it: a
            // binding declared solely in the program block is lost to a hoisted function
            // declaration's closure, which is created in the prologue. Sharing the binding with
            // the function scope (as a program `var` already is) declares it there too; the
            // construction is set again afterwards so that, shared, it builds one JSVariable.
            if (isModuleCompilation)
            {
                scope.Parent?.AddExternalVariable(new StringSpan(lexicalBinding), lexicalVariable);
                lexicalVariable.SetInit(null, initialize: false);
            }

            if (lexicalBinding == ModuleDefaultBindingName)
                lexicalVariable.SetInit(JSVariableBuilder.NewUninitialized(string.Empty));
        }

        // A module's import bindings exist before anything in its body runs: the linker creates
        // them, and the prologue fetches them from the module environment.
        if (isModuleCompilation)
            DeclareModuleImportBindings(program, scope);

        if (hoistingScope != null)
        {
            var en = hoistingScope.GetFastEnumerator();
            var top = this.scope.Top;
            var isDirectEvalProgramScope = isDirectEvalCompilation && top.Function == null;
        
            while (en.MoveNext(out var v))
            {
                if (lexicalBindings.Contains(v.Value))
                    continue;

                if (isDirectEvalProgramScope && (IsStrictMode || usesDirectEvalLocalVarEnvironment))
                {
                    // Strict eval, and non-strict eval inside a function var
                    // environment, keep vars local to the eval scope.
                    var localVariable = scope.CreateVariable(v, null, true);
                    localVariable.IsLexical = false;
                    localVariable.IsDeletable = !IsStrictMode && isDirectEvalProgramScope;
                    if (IsDirectEvalCatchShadowedName(v))
                    {
                        // B.3.5: the var is created in the variable environment as usual, but a
                        // simple catch parameter of the caller shadows it for the whole eval body,
                        // so this compilation binds the name to the PARAMETER's storage. Skipping
                        // registration keeps the parameter from being published under this name
                        // as an eval binding, which would then shadow the declared var for the
                        // caller once the catch block is left.
                        localVariable.SkipRegistration = true;
                        localVariable.SetInit(JSContextBuilder.DeclareDirectEvalCatchShadowedVar(KeyOfName(v), localVarEnvironment: true));
                        continue;
                    }

                    if (usesDirectEvalLocalVarEnvironment && !IsStrictMode)
                    {
                        // EvalDeclarationInstantiation initializes a NEWLY created var binding to
                        // `undefined` (CreateMutableBinding + InitializeBinding(undefined)). When the
                        // name instead reuses an existing var-env binding (a parameter or a pre-existing
                        // var, e.g. `(function(f){ eval("init=f;…") })`), GetOrCreate returns that binding
                        // and ignores this seed — so the seed must be `undefined`, never an eager read of
                        // the current value. Reading the current value here wrongly seeded a fresh local
                        // that shadows an enclosing/global `var X` with the outer value instead of
                        // undefined (test262 sm/misc/line-paragraph-separator: `eval('var hidden …')`
                        // must leave `hidden` undefined even though an outer `var hidden = 17` exists).
                        localVariable.SetInit(JSContextBuilder.GetOrCreateDirectEvalLocalBinding(KeyOfName(v), JSUndefinedBuilder.Value));
                    }
                    continue;
                }

                // B.3.5, the global-var-environment half of the branch above: the global var is
                // created and registered by the runtime helper, and this compilation binds the
                // name to the shadowing catch parameter. A simple catch parameter is in the
                // captured lexical set too, so this must be tested first — treating it as an
                // ordinary captured lexical would suppress the var the eval owes.
                if (isDirectEvalProgramScope && IsDirectEvalCatchShadowedName(v))
                {
                    var catchShadowed = scope.CreateVariable(v, null, true);
                    catchShadowed.IsLexical = false;
                    catchShadowed.IsDeletable = true;
                    catchShadowed.SkipRegistration = true;
                    catchShadowed.SetInit(JSContextBuilder.DeclareDirectEvalCatchShadowedVar(KeyOfName(v), localVarEnvironment: false));
                    scope.Parent?.AddExternalVariable(v, catchShadowed);
                    continue;
                }

                var isDirectEvalLexicalBinding = directEvalLexicalBindingNames?.Contains(v.Value) ?? false;
                var isFunctionDeclaration = functionDeclarations.Contains(v.Value);
                // A direct-eval global `var` seeds its binding with `undefined`, never an
                // eager read of the existing global property: CreateGlobalVarBinding is a
                // no-op when the property already exists (it must not be re-read or rewritten),
                // and reads of the var go through the lazy ResolveGlobalVarRead/Index paths
                // below. Eagerly reading here would observe an existing accessor's getter
                // (test262 staging/sm/global/bug-320887).
                // A module's top-level `var` and function bindings belong to its module
                // environment: they start as undefined and never read or reach the global object.
                var g = isDirectEvalProgramScope || isModuleCompilation
                    ? JSUndefinedBuilder.Value
                    : JSValueBuilder.Index(top.Context, KeyOfName(v));
                var vs = scope.CreateVariable(v, null, true);
                vs.IsLexical = false;
                vs.IsDeletable = isDirectEvalProgramScope;
                if (isModuleCompilation)
                    vs.SkipRegistration = true;
                if (isDirectEvalProgramScope && isDirectEvalLexicalBinding)
                    vs.SkipRegistration = true;
                scope.Parent?.AddExternalVariable(v, vs);

                if (isDirectEvalProgramScope)
                {
                    if (!isDirectEvalLexicalBinding)
                    {
                        // The binding of a `var` or a function is the global object's property, which other code reads and
                        // writes too.
                        vs.Expression = JSContextBuilder.Index(KeyOfName(v));

                        // An eval-introduced global `var` is configurable and deletable: once
                        // `delete` removes it, a later read (e.g. from a closure created in the
                        // eval) must throw a ReferenceError rather than observe the now-absent
                        // global-object property as `undefined`. Reads therefore go through the
                        // throwing global resolution, while writes keep the assignable property
                        // index above (test262 staging/sm/eval/exhaustive-global-*).
                        vs.ReadExpression = JSContextBuilder.ResolveGlobalVarRead(KeyOfName(v));
                    }
                }
                else if (isModuleCompilation)
                    vs.Expression = JSVariable.ValueExpression(vs.Variable);
                else
                    vs.Expression = JSVariableBuilder.Property(vs.Variable);

                // EvalDeclarationInstantiation early error: at the global variable environment a
                // declared var/function name that collides with a global lexical (let/const/class)
                // is a SyntaxError. JSContext.Register enforces this on the ordinary registration
                // path, but a name the eval also treats as a captured lexical skips registration
                // (SkipRegistration above) and so bypasses that check — a function/block-local
                // lexical of the same name is caught earlier by direct-eval validation, but a
                // GLOBAL lexical is not. Seed the binding's construction with the equivalent check
                // so it runs in the eval's hoisting prelude, before any body statement.
                var seed = isDirectEvalProgramScope && isDirectEvalLexicalBinding
                    ? BExpression.Block(JSContextBuilder.EnsureNoGlobalLexicalConflictForEvalVar(KeyOfName(v)), g)
                    : g;
                vs.SetInit(JSVariableBuilder.New(seed, v.Value));
            }
        }

        // Annex B 3.3.2 (sloppy mode): a block/if-clause-nested FunctionDeclaration
        // also creates a var-scoped binding in the global var environment,
        // initialized to `undefined` at GlobalDeclarationInstantiation time (so a
        // read before the declaration resolves to `undefined`). The declaration
        // site copies the function value out via AppendAnnexBOuterBindingAssignments.
        // Direct/strict eval program scopes handle their own var environment, so
        // skip them here.
        // Row AB1 (commit 3e; answer 141a): the names are the model's Script aliases (programAnnexBAliasNames, each
        // BlockFunctionAlias of the Script in source order), in place of the parser bridge's list on the program.
        if (!IsStrictMode && !isDirectEvalCompilation && programAnnexBAliasNames != null)
        {
            var top = this.scope.Top;
            foreach (var annexBName in programAnnexBAliasNames)
            {
                var v = new StringSpan(annexBName);
                if (lexicalBindings.Contains(v.Value) || scope.TryGetOwnVariable(v, out _))
                    continue;

                var g = JSValueBuilder.Index(top.Context, KeyOfName(v));
                var vs = scope.CreateVariable(v, null, true);
                vs.IsLexical = false;
                scope.Parent?.AddExternalVariable(v, vs);
                vs.Expression = JSVariableBuilder.Property(vs.Variable);
                vs.SetInit(JSVariableBuilder.New(g, v.Value));
            }
        }

        // Expose this eval body's genuine top-level lexical names so a B.3.4
        // `if`-clause FunctionDeclaration whose name collides with one of them has
        // its Annex B var hoisting suppressed instead of clobbering the lexical
        // binding (see VisitRuntimeFunctionDeclaration). Restored afterwards so a
        // nested function/program body does not inherit it.
        var previousDirectEvalProgramLexicalNames = directEvalProgramLexicalNames;
        if (isDirectEvalCompilation && this.scope.Top.Function == null)
            directEvalProgramLexicalNames = lexicalBindings;

        // The program (script/eval) result is the script's completion value, which
        // per spec ignores statements that complete with an empty value
        // (declarations, empty statements/blocks, …). Establish a completion var so
        // the existing TrackCompletion (value-bearing expression statements) and
        // PropagateCompletion (nested blocks/loops/labeled statements) plumbing
        // flows into it; statements that complete empty leave it untouched. This is
        // what makes `eval('function f(){}{x:42};')` evaluate to 42 rather than the
        // trailing empty statement's undefined.
        var completionVar = BExpression.Variable(typeof(JSValue), "#programCompletion");
        blockList.Add(BExpression.Assign(completionVar, JSUndefinedBuilder.Value));

        // A module publishes its exported bindings and then suspends: that suspension is the end
        // of InitializeEnvironment, and the linker resumes the body when the module is evaluated.
        if (isModuleCompilation)
            AddModulePrologue(program, scope, blockList);

        // Publish the script's top-level lexical bindings (created above, still in their TDZ) into
        // the global lexical environment before any statement runs, so an indirect eval invoked
        // anywhere in the script resolves them — yet they never become global-object properties.
        if (globalLexicalScopes != null)
        {
            foreach (var lexicalScope in globalLexicalScopes)
                blockList.Add(JSContextBuilder.DeclareGlobalLexical(lexicalScope.Variable));
        }

        // Row SC1 (commit 5b): the program's statements are read from the library's tree, each item's bridged node as the
        // for-loop pass left it (ItemsOf). The names the program declares stay read from its statements, which a module's
        // exports are among, until modules are lowered from the library's tree (commit 7).
        var items = sharedJoin?.SharedOf(program) is Lib.ProgramNode sharedProgram
            ? ItemsOf(sharedProgram.Body, program.Statements)
            : ItemsOf(program.Statements);
        using (completionScopes.Push(completionVar))
        {
            try
            {
                foreach (var item in items)
                {
                    var stmt = item.Node;
                    var exp = stmt == null ? LowerHeld(item.Held) : Visit(stmt);
                    if (exp == null)
                        continue;

                    // A VariableStatement and a LexicalDeclaration both complete with an
                    // empty value (ECMA-262 — VariableStatement/Declaration Evaluation
                    // return NormalCompletion(empty)), so they must NOT update the
                    // script/eval completion value: `eval('var x = 1')` is undefined and
                    // `eval('1; var x = 1')` is 1. Leaving the declaration unwrapped lets
                    // the completion var retain the previous value-bearing statement's
                    // result (UpdateEmpty). Declarations synthesized inside desugared
                    // for-in/for-of bodies are likewise untouched.

                    // A statement that compiled to nothing — an empty block, an EmptyStatement —
                    // is dropped entirely, itself and its CallFrames.Step. The Step would record a
                    // source position nothing can observe (no code runs between it and the next
                    // statement's Step, and an empty statement cannot throw), and emitted anyway it
                    // was the ENTIRE IL contribution of such a statement: a script of N of them
                    // produced one DynamicMethod with N call sites. At N = 2^21 that is tens of
                    // megabytes of IL in a single method body, which RyuJIT expands past 11 GB
                    // before the OOM killer ends the process with no output at all (test262
                    // staging/sm/regress/regress-610026.js).
                    //
                    // Dropping the Step alone was not enough. `{;}` is a block that CONTAINS an
                    // empty statement, so VisitBlock takes its non-empty path and Scoped hands back
                    // a BBlockExpression wrapping one Empty — not Empty itself, so the Step came
                    // back and with it the whole blow-up, one token away from the file above.
                    // Removing the statement instead lets a block of nothing but such statements
                    // collapse to Empty in turn, and the completion value is unaffected: Empty is
                    // typed void, so TrackCompletion never wrapped it, which is exactly
                    // UpdateEmpty leaving the running value alone.
                    if (exp.NodeType == BExpressionType.Empty)
                        continue;

                    blockList.Add(CallStackItemBuilder.Step(scope.Context, scope.StackItem, item.Line, ColumnInSource(item.Line, item.Column)));
                    blockList.Add(exp);
                }
            }
            finally
            {
                directEvalProgramLexicalNames = previousDirectEvalProgramLexicalNames;
            }
        }

        blockList.Add(completionVar);
        var r = BExpression.Block(
            new Sequence<BParameterExpression> { completionVar },
            Scoped(scope, blockList));

        scope.Dispose();
        return r;
    }

    private static HashSet<string> CollectTopLevelFunctionDeclarations(IFastEnumerable<AstStatement> statements)
    {
        var functionDeclarations = new HashSet<string>(StringComparer.Ordinal);
        var enumerator = statements.GetFastEnumerator();

        while (enumerator.MoveNext(out var statement))
        {
            if (statement is not AstExpressionStatement { Expression: AstFunctionExpression { IsStatement: true, Id: { } id } })
                continue;

            functionDeclarations.Add(id.Name.Value);
        }

        return functionDeclarations;
    }

    // Names of FunctionDeclarations declared directly in this block's StatementList,
    // including through one or more LabelledStatement wrappers (`l: function f(){}`).
    // These are lexically block-scoped and (in sloppy mode) Annex B var-hoisted; the
    // block-scoped binding holds the function value hoisted to the block top, so a
    // reference before the textual declaration resolves to the function.
    private static HashSet<string> CollectBlockFunctionDeclarationNames(IFastEnumerable<AstStatement> statements)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var enumerator = statements.GetFastEnumerator();

        while (enumerator.MoveNext(out var statement))
        {
            // Unwrap nested labels: `l0: l: function f(){}`.
            var current = statement;
            while (current is AstLabeledStatement labeled)
                current = labeled.Body;

            if (current is AstExpressionStatement { Expression: AstFunctionExpression { IsStatement: true, Id: { } id } })
                names.Add(id.Name.Value);
        }

        return names;
    }

    // Whether one of a block's own declarations, labelled or not, is a plain function named `name`: the only kind Annex B
    // gives a binding outside the block.
    private bool DeclaresPlainFunction(IFastEnumerable<AstStatement> statements, in StringSpan name)
    {
        var enumerator = statements.GetFastEnumerator();
        while (enumerator.MoveNext(out var current))
        {
            while (current is AstLabeledStatement labeled)
                current = labeled.Body;

            if (current is AstExpressionStatement { Expression: AstFunctionExpression { IsStatement: true, Id: { } id } function }
                && id.Name.Equals(name)
                && FunctionFactsOf(function) is { IsGenerator: false, IsAsync: false })
                return true;
        }

        return false;
    }

    private FastFunctionScope.VariableScope GetOrCreateDirectEvalRootVariable(in StringSpan name, bool functionBinding = false)
    {
        var top = scope.Top;
        while (top.Parent != null && top.Parent.Function == top.Function)
            top = top.Parent;

        if (usesDirectEvalLocalVarEnvironment && !IsStrictMode)
            return GetOrCreateDirectEvalLocalRootVariable(top, name);

        var isLexicalDirectEvalBinding = directEvalLexicalBindingNames?.Contains(name.Value) == true;
        var existing = isLexicalDirectEvalBinding
            ? top.TryGetOwnVariable(name, out var ownVariable) ? ownVariable : null
            : top.GetVariable(name);
        if (existing != null)
        {
            existing.IsDeletable = true;
            return existing;
        }

        var globalValue = JSContextBuilder.Index(KeyOfName(name));
        var variable = top.CreateVariable(name, null, true);
        variable.IsLexical = false;
        variable.IsDeletable = true;
        if (isLexicalDirectEvalBinding)
            variable.SkipRegistration = true;
        top.Parent?.AddExternalVariable(name, variable);
        variable.Expression = isLexicalDirectEvalBinding
            ? JSVariable.ValueExpression(variable.Variable)
            : functionBinding
                ? JSVariable.ValueExpression(variable.Variable)
                : directEvalBindingNames?.Contains(name.Value) == true
                ? JSContextBuilder.Index(KeyOfName(name))
                : JSValueBuilder.Index(top.RootScope.Context, KeyOfName(name));
        // Initialise the binding from the current global value rather than
        // `undefined`: per B.3.3.3 / CreateGlobalVarBinding an Annex B function
        // var binding that already exists on the global object is left in place,
        // so a read before the FunctionDeclaration executes must observe the
        // existing value (e.g. `var f='x'; eval('… if (true) function f(){} …')`).
        // When no such global exists the read yields `undefined`, matching the
        // previous behaviour.
        variable.SetInit(JSVariableBuilder.New(globalValue, name.Value));
        return variable;
    }

    // The same in a function's variable environment: an Annex B block function's binding, which EvalDeclarationInstantiation
    // makes at the eval's entry (B.3.2.3), as VisitProgram makes a `var`'s. The cell is the environment's own, so neither the
    // name's value around the function nor a registration of this compilation's variable comes into it.
    private FastFunctionScope.VariableScope GetOrCreateDirectEvalLocalRootVariable(FastFunctionScope root, in StringSpan name)
    {
        if (root.TryGetOwnVariable(name, out var variable))
            return variable;

        variable = root.CreateVariable(name, null, true);
        variable.IsLexical = false;
        variable.IsDeletable = true;
        variable.SkipRegistration = true;
        variable.SetInit(IsDirectEvalCatchShadowedName(name)
            ? JSContextBuilder.DeclareDirectEvalCatchShadowedVar(KeyOfName(name), localVarEnvironment: true)
            : JSContextBuilder.GetOrCreateDirectEvalLocalBinding(KeyOfName(name), JSUndefinedBuilder.Value));
        return variable;
    }

    private static HashSet<string> CollectTopLevelLexicalBindings(IFastEnumerable<AstStatement> statements)
    {
        var lexicalBindings = new HashSet<string>(StringComparer.Ordinal);
        var enumerator = statements.GetFastEnumerator();

        while (enumerator.MoveNext(out var statement))
        {
            switch (statement)
            {
                case AstVariableDeclaration { Kind: FastVariableKind.Let or FastVariableKind.Const } declaration:
                    var declarators = declaration.Declarators.GetFastEnumerator();
                    while (declarators.MoveNext(out var declarator))
                        CollectBindingNames(declarator.Identifier, lexicalBindings);
                    break;

                // Only a ClassDeclaration introduces a top-level lexical binding;
                // a (parenthesized) named ClassExpression statement does not.
                case AstExpressionStatement { Expression: AstClassExpression { Identifier: { } identifier, IsDeclaration: true } }:
                    lexicalBindings.Add(identifier.Name.Value);
                    break;

                // `export const x` / `export let x` / `export class C` bind the same module-scoped
                // lexical name the bare declaration would (ES2024 16.2.3.7 — an ExportDeclaration's
                // LexicallyScopedDeclarations are the wrapped declaration's). Collect it here so it
                // is created as a top-level lexical binding of this program scope like any other; a
                // module then keeps it local (see the globalLexicalScopes note above) instead of
                // letting it fall through to a global-lexical slot that leaks across modules.
                case AstExportStatement { Members: null, ExportAll: false, Declaration: { } exported } export:
                    CollectExportedLexicalBindingNames(exported, lexicalBindings);

                    // `export default <expression>` and `export default class {}` bind the
                    // lexical `*default*` (ES2024 16.2.3.2 BoundNames), in its TDZ until the
                    // statement runs. A default function declaration without a name is hoisted
                    // instead (see DeclareModuleDefaultFunction).
                    if (export.IsDefault && IsDefaultExportBindingDefault(exported)
                        && exported is not AstFunctionExpression { IsStatement: true })
                        lexicalBindings.Add(ModuleDefaultBindingName);
                    break;
            }
        }

        return lexicalBindings;
    }

    // The lexical names an `export <declaration>` introduces. Only a `let`/`const` declaration or a
    // named class declaration binds a lexical name; `export default <expr>`, `export function`, and
    // an anonymous `export default class` introduce none that a same-named nested declaration could
    // collide with (a `var`/function is var-scoped, and `*default*` is not a source name), so this
    // matches exactly the two declaration shapes the bare-statement cases above do.
    private static void CollectExportedLexicalBindingNames(AstNode exported, HashSet<string> lexicalBindings)
    {
        switch (exported)
        {
            case AstVariableDeclaration { Kind: FastVariableKind.Let or FastVariableKind.Const } declaration:
                var declarators = declaration.Declarators.GetFastEnumerator();
                while (declarators.MoveNext(out var declarator))
                    CollectBindingNames(declarator.Identifier, lexicalBindings);
                break;

            // Only a class DECLARATION binds its name here; `export default (class C {})` is an
            // expression whose name is visible only inside the class.
            case AstClassExpression { Identifier: { } identifier, IsDeclaration: true }:
                lexicalBindings.Add(identifier.Name.Value);
                break;
        }
    }

    private static void CollectBindingNames(AstExpression expression, HashSet<string> names)
    {
        switch (expression)
        {
            case AstIdentifier identifier:
                names.Add(identifier.Name.Value);
                break;

            case AstBinaryExpression assignment:
                CollectBindingNames(assignment.Left, names);
                break;

            case AstSpreadElement spread:
                CollectBindingNames(spread.Argument, names);
                break;

            case AstArrayPattern array:
                var elements = array.Elements.GetFastEnumerator();
                while (elements.MoveNext(out var element))
                {
                    if (element != null)
                        CollectBindingNames(element, names);
                }
                 break;

            case AstObjectPattern @object:
                var properties = @object.Properties.GetFastEnumerator();
                while (properties.MoveNext(out var property))
                    CollectBindingNames(property.Value, names);
                break;
        }
    }
}
