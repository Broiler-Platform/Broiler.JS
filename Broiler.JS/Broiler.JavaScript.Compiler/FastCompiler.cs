using System;
using System.Threading;
using System.Collections.Generic;
using System.Reflection;
using System.Globalization;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions.GeneratorsV2;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.LinqExpressions.Utils;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.Compiler;

public partial class FastCompiler : AstMapVisitor<BExpression>
{
    private static readonly MethodInfo EnterStrictModeDisposableMethod = typeof(JSEngine)
        .InternalMethod("EnterStrictModeDisposable", typeof(bool))
        ?? throw new InvalidOperationException("JSEngine.EnterStrictModeDisposable(bool) not found");
    private static readonly MethodInfo DisposeMethod = typeof(IDisposable)
        .GetMethod(nameof(IDisposable.Dispose))
        ?? throw new InvalidOperationException("IDisposable.Dispose() not found");
    private readonly FastPool pool;

    readonly LinkedStack<FastFunctionScope> scope = new();
    readonly ScopedStack<BParameterExpression> completionScopes = new();
    private readonly Stack<FastFunctionScope> withBoundaries = new();

    // The scope of the nearest enclosing sloppy function whose parameter list
    // contains a direct eval. While set, identifier references that resolve OUTSIDE
    // this function are routed through an EvalShadowVariable created in this scope,
    // so an eval-introduced parameter `var` can shadow the outer binding for the
    // function body and the closures it creates (FunctionDeclarationInstantiation
    // step 20). Null when not inside such a function. Inherited by nested functions.
    private FastFunctionScope evalShadowBoundary;
    private readonly string location;
    // A process-unique id for this compilation. A tagged template's object identity is
    // per parse node (ES §13.2.8.4 GetTemplateObject), so two distinct compilations of the
    // same source text — e.g. the same string evaluated by `eval` in a loop — must produce
    // distinct template objects even though their source offset and raw contents match.
    // Folded into the template-object cache key alongside the offset so it stays stable
    // across re-executions of one compiled template yet differs between compilations.
    private static int _compilationCounter;
    private readonly int compilationId = System.Threading.Interlocked.Increment(ref _compilationCounter);
    private readonly bool isDirectEvalCompilation;

    // Whether this compiles the code of a direct eval itself. isDirectEvalCompilation holds also for a compile that code
    // starts as it runs, the Function constructor's, whose code is global.
    private bool IsEvalCode => isDirectEvalCompilation && directEvalDepth > 0;

    // Whether that code runs inside a `with` statement around the call.
    private readonly bool isEvalCodeInsideWith;

    // The direct-eval depth this program is compiled at (Broiler.VM's JSD-0080, decision D22): the d of
    // its for-loop temporaries, and one less than the depth every direct eval it emits compiles its code
    // at. 0 but for direct eval code, which DirectEvalSupport.Execute compiles at its caller's depth + 1.
    private readonly int directEvalDepth;
    // True when this program is compiled under the ES module goal (JSCompilationOptions.IsModule,
    // which the parser is given as its goal for the same reason). A module has its own module
    // environment, so its top-level let/const/class bindings are module-scoped locals, NOT entries
    // in the realm's shared global lexical environment the way a script's top-level lexicals are.
    // VisitProgram uses this to skip the global-lexical publishing for a module.
    private readonly bool isModuleCompilation;

    // JSCompilationOptions.FirstLinePrefixLength: what the engine wrote on the first line before the source it was given.
    private readonly int firstLinePrefixLength;
    private readonly bool usesDirectEvalLocalVarEnvironment;
    private readonly string[] directEvalBindingNames;
    private readonly string[] directEvalLexicalBindingNames;

    // The caller's simple CatchParameter names that lie between this direct eval and its
    // variable environment. B.3.5 allows a `var` of the same name; its binding is created in
    // the variable environment, but the catch parameter shadows it for the whole eval body,
    // so those names get no compile-time binding here and resolve dynamically instead.
    private readonly string[] directEvalCatchParameterNames;

    // Annex B 3.3: names handed from CreateFunction to the next VisitBlock (the
    // function body) to create function-scope var bindings for block-nested
    // function declarations. Consumed and cleared by the first VisitBlock so
    // inner blocks do not pick them up. From commit 3e (row AB1) the names are the model's.
    private IFastEnumerable<StringSpan> pendingAnnexBFunctionNames;

    // Rows FF4, DE2 and FF2 (milestone SJL-15.5, commit 3c; reading (t), answer 134a): the separate bindings handed from
    // CreateFunction to the next VisitBlock (the function body), as the Annex B names above are: each body var or top-level
    // function declaration named like a parameter, where the model says the function's variable environment is separate,
    // with the parameter's binding a var starts from. Consumed and cleared by that VisitBlock.
    private (string Name, bool IsFunction, FastFunctionScope.VariableScope Parameter)[] pendingSeparateVariables;

    // The genuine top-level lexical (let/const/class) binding names of the direct
    // eval body currently being compiled. Used to recognise when a B.3.4 `if`-clause
    // FunctionDeclaration's name collides with such a binding so its Annex B var
    // hoisting must be suppressed (and the outer lexical binding left untouched)
    // rather than overwriting it. Only meaningful at the eval program's own top
    // level (scope.Top.Function == null).
    private HashSet<string> directEvalProgramLexicalNames;

    // The direct-eval map (milestone SJL-15.5, commit 1; reading (i)): for each direct-eval candidate of this compile's
    // source, by the offset of its eval identifier, the caller's records, the inherited flags and the visible private
    // names its eval code's requests take, read once from the semantic model, which is dropped when the constructor
    // returns. Deferred bodies keep the compiler alive, so this map, the per-function facts map below and, from commit 3a,
    // the reference and binding maps of the model's Dynamic answers (referenceFacts, bindingFacts), all of values copied
    // from the model, are what lives with them.
    private readonly Dictionary<int, DirectEvalEntry> directEvalCalls;

    // The per-function facts map (milestone SJL-15.5, commit 2; row FF2): each function's parameter facts by the offset of
    // its node, copied once from its FunctionFacts in the same semantic model and kept with the direct-eval map, so that
    // the lowering reads a function's parameter list (whether it is simple, and its names) from the model, not from a walk
    // of its own. From commit 4a the library's expressions stay reachable through the join (sharedJoin); the model does not.
    // From commit 3a (rows RS2 and FF5) it also
    // holds each function's eval facts (EnvironmentFacts), whether it is a holder, and a block function `arguments`'s
    // Annex B alias facts. From commit 3g (rows RS1 and FC1; answers 131a and 132a) it also holds each function's free
    // names, the kind of each one's binding and whether its own name is used, which the two off-by-default instruments
    // read.
    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;

    // The class map (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a): each class's
    // named-evaluation answer, the name the model passes it and whether a computed key names it, by the end of the
    // class's node, copied once from the same semantic model; each function's answer is held in the per-function facts
    // map above.
    private readonly Dictionary<int, NamedEvaluationAnswer> classNamedEvaluations;

    // The declarations the lowering hoists (milestone SJL-15.5, commit 3d; rows DE1, DE2 and SC1): each function body's,
    // class static block's, block's and switch's declared names by the offset of its scope's node, and the program's, read
    // once from the same semantic model in place of the parser bridge's hoisting lists; values copied from the model, kept
    // with the maps above.
    private readonly ScopeDeclarations scopeDeclarations;

    private readonly IFastEnumerable<StringSpan> programDeclarations;

    // Commit 3d (design-3d 3.1.5 and 3.1.6): the for-loop pass's record of this compile's tree, its per-iteration blocks and
    // the nodes it rebuilt when it renamed a head's binding, by which the lowering reads their declarations.
    private readonly ForLoopPreparation.Record forLoopRecord = new();

    // The plan of each loop with fresh variables for each iteration, by the library's loop, where the join holds the program.
    private readonly System.Collections.Generic.Dictionary<Broiler.ECMAScript.Syntax.Statement, LoopPlan> loopPlans;

    // In the join's check mode alone: each function, by its offset, of a tree the for-loop pass prepared.
    private readonly System.Collections.Generic.Dictionary<int, AstFunctionExpression> preparedFunctions;

    // Row RS3 (milestone SJL-15.5, commit 3b; design-3b 3.0 and 3.1, correction-1 4.3): the constructor's argsList, the host's
    // argument names, kept in a field, since a deferred body's compile reuses this compiler after the constructor returns.
    private readonly IList<string> hostArgumentNames;

    // Row RS2 (commit 3b; design-3b 3.4 item 3, correction-1 1.2 item 4): eval code's local #evalArgumentsPlan, the
    // inherited-arguments plan its prologue takes; null for every compile not under the eval flag.
    private readonly BExpression evalArgumentsPlan;

    // Row RS2 (commit 3b; correction-1 1.2 item 6, the dated remake text of 2026-12-15 item 3): the eval program's own root
    // scope, the only root at which a direct eval passes the program's plan on; null for every compile not under the eval
    // flag.
    private readonly FastFunctionScope evalArgumentsPlanScope;

    // True while compiling a class field (member) initializer. A SuperCall is a
    // Syntax Error inside a field initializer even though super property access
    // is permitted, so a direct eval appearing here must reject `super()`.
    private bool inMemberInitializer;

    public LoopScope LoopScope => scope.Top.Loop.Top;

    private StringArray _keyStrings = new();
    private BParameterExpression scriptInfo;

    public BExpression<JSFunctionDelegate> Method { get; }

    // Numbers the anonymous programs above. Static and interlocked because compilation is not
    // confined to one thread, and a repeated name would defeat the point of numbering at all.
    private static int anonymousProgramSequence;

    /// <summary>
    /// Compiles <paramref name="code"/> as a script without top-level <c>await</c>.
    /// </summary>
    public FastCompiler(in StringSpan code, string location = null, IList<string> argsList = null, ICodeCache codeCache = null)
        : this(code, default(JSCompilationOptions), location, argsList, codeCache)
    {
    }

    /// <summary>
    /// Compiles <paramref name="code"/> under <paramref name="options"/>: the parser parses the Module
    /// goal when <see cref="JSCompilationOptions.IsModule"/> is set and the Script goal otherwise, with
    /// the options' permission to await at the top level, and the program is compiled as a module or a
    /// script to match.
    /// </summary>
    public FastCompiler(in StringSpan code, in JSCompilationOptions options, string location = null, IList<string> argsList = null, ICodeCache codeCache = null)
    {
        pool = new FastPool();
        isModuleCompilation = options.IsModule;
        firstLinePrefixLength = options.FirstLinePrefixLength;

        // Code with no script of its own — eval, and the Function constructor's body — was named
        // "vm.js" without distinction, so every such program shared one name. A stack trace
        // spanning several of them then could not be read: frames reading `vm.js:1,14` and
        // `vm.js:5060,25473` give no way to tell whether that is one program or two, which is
        // exactly what a trace through a module loader looks like. Number them, the way a
        // browser's devtools does with VM123, so each compiled program is identifiable and its
        // frames can be attributed to it.
        var wasAnonymous = location == null;
        location = location ?? "vm" + Interlocked.Increment(ref anonymousProgramSequence).ToString(CultureInfo.InvariantCulture) + ".js";

        // A frame naming vm16.js still does not say what vm16.js *is*, and a payload a loader
        // evaluated exists nowhere on disk to go and look at. Opt-in, via
        // BROILER_JS_DUMP_PROGRAMS - see AnonymousProgramDump for why it is not on by default.
        if (wasAnonymous && AnonymousProgramDump.Enabled)
            AnonymousProgramDump.Write(location, code.Value);
        this.location = location;
        // Commit 7c (answer 193a): a module that eval code's import() loads is compiled while that code runs, but is no part of
        // it: it takes the Module goal and nothing of the eval's context. Every other compile then still does (answer 114a).
        var context = isModuleCompilation ? null : JSEngine.Current as JSContext;
        isDirectEvalCompilation = context?.IsCompilingDirectEval ?? false;
        directEvalDepth = context?.DirectEvalCodeDepth ?? 0;
        isEvalCodeInsideWith = IsEvalCode && context.IsEvalCodeInsideWith;
        usesDirectEvalLocalVarEnvironment = context?.UsesDirectEvalLocalVarEnvironment ?? false;
        directEvalBindingNames = isDirectEvalCompilation ? context?.DirectEvalBindingNamesInScope : null;
        directEvalLexicalBindingNames = isDirectEvalCompilation ? context?.DirectEvalLexicalBindingNamesInScope : null;
        directEvalCatchParameterNames = isDirectEvalCompilation ? context?.DirectEvalCatchParameterNamesInScope : null;
        // Rows PN1 and DE3 (commit 2; the owner's answer 114a): where the running eval gives no visible private names, or
        // no caller's records, a compile under the eval flag takes the empty list of each, not none, as code no class
        // holds and as global code (V046). The flag spans the eval code's run, so this reaches every compile made while
        // eval code runs (the Function constructors, a host's evalScript, a tiering recompile): the library refuses there an
        // undeclared private name (EA0009), and the empty records default is so that a direct eval in such code receives a
        // described chain and the library refuses there a var that a caller's record binds (EA0007), as the deleted
        // SyntaxValidation call did.
        // Eval code's own compile has both lists already, but an indirect eval's private names; its text passed the
        // validating parse against the same empty list first (answer 113a).
        var directEvalPrivateNames = isDirectEvalCompilation ? context?.DirectEvalPrivateNamesInScope ?? Array.Empty<string>() : null;

        // add top level...

        // Row EE1 (commit 1): the compiler parses with the library itself, the model requested (PR-155-4); the model's
        // early errors refuse at the parse, and the compiler keeps of the model only the direct-eval map (reading (i)),
        // from commit 2 the per-function facts map (row FF2), and from commit 3a the reference and binding maps of its
        // Dynamic answers (rows RS2 and FF5), all of values copied from it.
        // Direct eval code is parsed as eval code with the context it inherits (decision D44): the caller's strictness as
        // the library's forced strictness, and the flags, private names and caller's records of the request built once
        // for both of its parses (F-4); a script or a module with its goal and its permission to await at the top level.
        // Until commit 1 the bridge parsed every compile, with the model off (milestone SJL-14.3, window W2).
        var evalContext = isDirectEvalCompilation && context != null
            ? EvalRequestFor(
                context.DirectEvalInheritedContext,
                inFunction: !context.DirectEvalRejectsNewTarget,
                inMethod: context.HasDirectEvalSuper,
                inDerivedConstructor: context.DirectEvalSuperCallInDerivedConstructor,
                inClassFieldInitializer: false,
                directEvalPrivateNames,
                context.DirectEvalCallerScopes ?? Array.Empty<string>())
            : null;
        // Rows RS2 and FF5 (commit 3a; answer 74a): the parse also walks the library's tree, on its own thread, and returns
        // the compact facts of the model's answers the lowering reads (ParseProgram's third element).
        var (jScript, model, resolutions) = evalContext != null
            ? ParseProgram(code, Broiler.ECMAScript.Syntax.ParseGoal.Eval, context.DirectEvalCodeIsStrict, topLevelAwait: false, evalContext, mapResolutions: true)
            : ParseProgram(code, options.IsModule ? Broiler.ECMAScript.Syntax.ParseGoal.Module : Broiler.ECMAScript.Syntax.ParseGoal.Script, forcedStrict: false, options.AllowTopLevelAwait, null, mapResolutions: true);
        directEvalCalls = MapDirectEvalCalls(model, evalContext);
        // Rows DE1, DE2 and SC1 (commit 3d): the declarations the lowering hoists, read from the same model in one pass over
        // its scopes, which also keeps the Function scopes the per-function facts map's separate bindings read (reading (t)).
        scopeDeclarations = MapScopeDeclarations(model, code, out programDeclarations, out var functionScopes);
        // Row FF2 (commit 2): the per-function facts map, read from the same model once and kept beside the direct-eval map;
        // from commit 3a with each function's eval facts, its holder fact and the alias facts; from commit 3c (rows FF1, FF4
        // and FF6) with its strictness, its separate variable environment and its kind flags, and the program's strictness.
        functionFactsByOffset = MapFunctionFacts(model, resolutions, functionScopes, out var programIsStrict);
        // Row NE1 (commit 3f; answers 131a, 132a and 148a): each class's named-evaluation answer, from the same model
        // in one pass over its scopes; each function's is copied by the pass above.
        classNamedEvaluations = MapClassNamedEvaluations(model);
        // Rows RS2 and FF5 (commit 3a): the model's Dynamic answers, by the identifier's offset.
        referenceFacts = resolutions.References;
        bindingFacts = resolutions.Bindings;
        // Row SC1 (commit 4a; answers 132a and 164a): the expressions are lowered from the library's nodes, which the join
        // keeps reachable with this compiler, since a deferred body is lowered after the constructor returns.
        sharedJoin = resolutions.SharedJoin;
        sourceText = code.Source;
        // Rows RS1 to RS3 (commit 3b; amendment of 2026-12-15, A-1 and A-13): every reference's answer and the Script's
        // Annex B alias names, from the same walk; and the host's argument names.
        nameReferences = resolutions.NameReferences;
        programAnnexBAliasNames = resolutions.ScriptAnnexBAliasNames.ToArray();
        // Row RS1 (commit 3g; answer 132a): the same names in a set, which only the alias test reads; the list keeps
        // their source order for the bindings the program makes.
        programAnnexBAliasNameSet = new HashSet<StringSpan>(resolutions.ScriptAnnexBAliasNames.Count);
        foreach (var aliasName in resolutions.ScriptAnnexBAliasNames)
            programAnnexBAliasNameSet.Add(aliasName);
        hostArgumentNames = argsList;
        // Row AB1 (commit 3e; answers 140a and 141a): each function's Annex B entry names and the if clauses' functions,
        // from the same walk.
        annexBEntryNames = MapAnnexBEntryNames(resolutions);
        annexBAliasKinds = resolutions.AnnexBAliasKinds;
        ifClauseFunctionOffsets = resolutions.IfClauseFunctions;
        // Rows MR1 and SC1 (commit 7a): what the module prologue makes and publishes, from the model's module record.
        moduleNames = isModuleCompilation ? ModuleNamesOf(model, jScript) : null;
        // The parser builds every loop as written; for the bridged lowering the for-loop pass rewrites the let/const/using
        // heads into the shapes the rest of the compiler lowers, before the lowering reads the tree. Its
        // temporaries are named by the direct-eval depth this compilation is at (decision D22). From commit 3d (rows DE1 and
        // DE2) the pass also records, beside the tree it returns as before, its per-iteration blocks and the nodes it rebuilds,
        // by which the lowering reads their declarations from the model.
        // Rows DE1, DE2 and SC1 (commits 9d and 9g; answer 180a): where the join holds the program, the loops are lowered from the
        // library's tree and a plan of each, and the pass does not run. It serves the bridged lowering alone, until commit 10. In
        // the check mode it runs over a tree of its own, with which the plans and the numeric tier's answers are compared.
        if (sharedJoin?.SharedOf(jScript) is Broiler.ECMAScript.Syntax.ProgramNode sharedProgram)
        {
            loopPlans = LoopPlanner.PlansOf(sharedProgram, directEvalDepth);
            if (SharedJoin.IsChecking)
            {
                var (prepared, _, _) = evalContext != null
                    ? ParseProgram(code, Broiler.ECMAScript.Syntax.ParseGoal.Eval, context.DirectEvalCodeIsStrict, topLevelAwait: false, evalContext)
                    : ParseProgram(code, options.IsModule ? Broiler.ECMAScript.Syntax.ParseGoal.Module : Broiler.ECMAScript.Syntax.ParseGoal.Script, forcedStrict: false, options.AllowTopLevelAwait, null);
                var record = new ForLoopPreparation.Record();
                preparedFunctions = PreparedFunctions.Of(ForLoopPreparation.PrepareRecording(prepared, directEvalDepth, record));
                CheckLoopPlans(loopPlans, record);
            }
        }
        else
        {
            jScript = ForLoopPreparation.PrepareRecording(jScript, directEvalDepth, forLoopRecord);
        }

        // Row RS2 (commit 3b; correction-2 2.3, correction-3 1 and correction-4 1): eval code that writes, updates, deletes or
        // binds `arguments` outside its non-arrow functions takes no inherited-arguments plan, so the whole program keeps
        // commit 3a's route; read once, before the prologue's local is made.
        var evalProgramTakesArgumentsPlan = isDirectEvalCompilation && !EvalCodeWritesArguments(jScript);
        // Rows EE1, LB1, PN1, MR1, DE3 (commit 2): the compiler's own early-error checks are gone; the library reports
        // them at the parse, with the model on, since commit 1.
        var forcedStrict = isDirectEvalCompilation && (context?.DirectEvalCodeIsStrict ?? false);
        // Module code is always strict code (ES2024 11.2.2), with or without a directive; so is a strict caller's eval code.
        // Row FF1 (commit 3c; ruling (lxxiii)(2)): the directive term is the model's FunctionFacts.IsStrict of the program; the
        // module and forced-strict terms stay, so the parse goal decides nothing here.
        var isStrictProgram = isModuleCompilation || forcedStrict || programIsStrict;

        // A module body is compiled as a resumable body (see the end of this constructor), so it
        // is suspendable exactly like a top-level-await program even when it has no `await`.
        var isSuspendableProgram = isModuleCompilation || HasTopLevelAwait(jScript);

        using var fx = scope.Push(new FastFunctionScope(pool, null, isAsync: isSuspendableProgram));

        // Direct eval inside a method/initializer that has a [[HomeObject]] super:
        // expose that super to the eval body so super.x resolves. Capture the
        // pushed super value into a local at eval entry (like `this`) so nested
        // arrows close over a stable value instead of re-reading the context.
        if (isDirectEvalCompilation && context?.HasDirectEvalSuper == true)
        {
            var evalSuper = fx.CreateVariable("#evalSuper", JSContextBuilder.DirectEvalSuper);
            evalSuper.SkipRegistration = true;
            fx.Super = evalSuper.Expression;
        }

        // A direct eval inside a derived constructor (before super()) shares that
        // constructor's superclass constructor and `this` binding: a `super(...)` in the
        // eval body must run the superclass [[Construct]] and bind the SAME `this` the
        // constructor sees afterwards. #evalThis holds the shared JSVariable directly
        // (CreateVariable assigns the JSVariable rather than wrapping a value), so `this`
        // reads resolve through it and the eval's super() binds it via its target.
        // A base class's constructor shares its own, initialised binding the same way, with no super-call grant
        // (window W2 of milestone SJL-14, row R24), so the innermost shared binding is the running constructor's.
        if (isDirectEvalCompilation && context?.HasDirectEvalSuperCall == true)
        {
            var evalSuperConstructor = fx.CreateVariable("#evalSuperConstructor", JSContextBuilder.DirectEvalSuperConstructor);
            evalSuperConstructor.SkipRegistration = true;
            fx.SuperConstructor = evalSuperConstructor.Expression;

            var evalThis = fx.CreateVariable("#evalThis", JSContextBuilder.DirectEvalThisBinding);
            evalThis.SkipRegistration = true;
            fx.ThisExpression = evalThis.Expression;

            // The function the eval's super() calls on the object it binds, to install the derived class's fields and
            // private methods there and then, before the code after it runs (null where the class has none).
            var evalFieldInitializer = fx.CreateVariable("#evalFieldInitializer", JSContextBuilder.DirectEvalFieldInitializer, type: typeof(JSValue));
            evalFieldInitializer.SkipRegistration = true;
            fx.FieldInitializer = evalFieldInitializer.Expression;
        }

        // A direct eval shares the calling context's [[NewTarget]] (PerformEval). Capture
        // it into a local at eval entry — like #evalSuper/#evalThis — and expose it as the
        // eval body's new.target. An arrow created in the eval body then closes over this
        // stable local rather than reading the context's DirectEvalNewTarget lazily, which
        // is only valid while the eval runs: `eval('()=>new.target')()` calls the arrow
        // AFTER eval returns, when the context value has been popped to undefined.
        // (A non-arrow function declared in the eval still gets its own new.target cell,
        // since CreateFunction only inherits NewTargetExpression for arrows.)
        if (isDirectEvalCompilation)
        {
            var evalNewTarget = fx.CreateVariable("#evalNewTarget", JSContextBuilder.DirectEvalNewTarget);
            evalNewTarget.SkipRegistration = true;
            fx.NewTargetExpression = evalNewTarget.Expression;

            // Row RS2 (commit 3b; correction-1 1.2 item 4, correction-2 2.3): the inherited-arguments plan the direct eval that
            // runs this program handed it, taken into a local at eval entry, like #evalNewTarget, so that an arrow made here
            // and called after the eval returns, or inside another eval's run, reads its own eval run's plan. Both branches
            // clear the slot; a program the scan finds writing or binding `arguments` takes none.
            var evalArgumentsPlanVariable = fx.CreateVariable(
                "#evalArgumentsPlan",
                BExpression.Call(null, evalProgramTakesArgumentsPlan ? TakeProgramArgumentsPlanMethod : ClearProgramArgumentsPlanMethod),
                type: typeof(DirectEvalSupport.InheritedArgumentsPlan));
            evalArgumentsPlanVariable.SkipRegistration = true;
            evalArgumentsPlan = evalArgumentsPlanVariable.Expression;
            evalArgumentsPlanScope = fx;
        }

        var lScope = fx.Context;

        // Rows DE1 and DE2 (commit 3d): the host's argument names are left out of the program's declarations, which the model
        // gave; the tree's hoisting list is no longer read or written here.
        if (argsList != null && programDeclarations != null)
        {
            var list = new Sequence<StringSpan>(programDeclarations.Count);
            var e = programDeclarations.GetFastEnumerator();

            while (e.MoveNext(out var a))
            {
                if (argsList.Contains(a.Value))
                    continue;

                list.Add(a);
            }

            programDeclarations = list;
        }

        scriptInfo = BExpression.Parameter(typeof(ScriptInfo));

        var args = fx.ArgumentsExpression;
        var te = ArgumentsBuilder.This(args);
        var stackItem = fx.StackItem;
        var vList = new Sequence<BParameterExpression>() { scriptInfo, lScope, stackItem };

        if (argsList != null)
        {
            int i = 0;
            foreach (var arg in argsList)
            {
                // global arguments are set here for FunctionConstructor
                fx.CreateVariable(arg, JSVariableBuilder.FromArgument(fx.ArgumentsExpression, i++, arg));
            }
        }

        var l = fx.ReturnLabel;
        var previousStrictMode = IsStrictMode;
        IsStrictMode = isStrictProgram;
        // Commit 3a (second amendment of 2026-12-14, 4.3; ruling (li)): eval code's own top-level Annex B `arguments` var
        // (the model's alias of an eval-level block function `arguments`) is made on the eval root before any of the code is
        // compiled, as the block would make it lazily, so that an arrow's `arguments` chain or a holder's own binding at the
        // eval's top level forwards to it whatever the order of compilation (case (iii)), as the model binds the name.
        if (isDirectEvalCompilation && !isStrictProgram && resolutions.EvalLevelArgumentsAlias)
            GetOrCreateDirectEvalRootVariable("arguments");
        var script = Visit(jScript);
        IsStrictMode = previousStrictMode;
        if (isStrictProgram)
            script = WrapInStrictMode(script);
        var sList = new Sequence<BExpression>()
        {
            BExpression.Assign(scriptInfo, ScriptInfoBuilder.New(location,code.Value)),
            BExpression.Assign(lScope, JSContextBuilder.Current)
        };

        // A top-level-await program is rewritten into a state machine below, so its frame
        // suspends just like a generator body's and must pin whatever it was pushed under.
        JSContextStackBuilder.Push(sList, lScope, stackItem, BExpression.Constant(location), StringSpanBuilder.Empty, 0, 0, suspendable: isSuspendableProgram,
            code: ScriptInfoBuilder.Code(scriptInfo), codeLength: code.Length);
        sList.Add(ScriptInfoBuilder.Build(scriptInfo, _keyStrings));

        // GlobalDeclarationInstantiation step 8: every top-level FunctionDeclaration of a
        // Script (or an eval whose VariableEnvironment is the global environment) must
        // satisfy CanDeclareGlobalFunction BEFORE any binding is instantiated. The
        // per-declaration DeclareGlobalFunction calls run as part of fx.InitList below, so a
        // later non-declarable name (e.g. `function NaN(){}`, NaN being a non-configurable
        // global) would otherwise throw only after an earlier function
        // (`function shouldNotBeDefined(){}`) had already been defined on the global object.
        // Emit all the checks first so the instantiation is rejected atomically and no
        // earlier function leaks. A Function-constructor body (argsList != null), a strict
        // eval, and a non-strict eval nested in a function bind their functions in their own
        // variable environment, not the global object, so they are excluded.
        if (argsList == null && !usesDirectEvalLocalVarEnvironment && !(isDirectEvalCompilation && isStrictProgram))
        {
            var seenGlobalFunctionNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var globalFunctionName in ProgramFunctionNames(jScript))
            {
                if (seenGlobalFunctionNames.Add(globalFunctionName.Value))
                    sList.Add(JSContextBuilder.EnsureCanDeclareGlobalFunction(KeyOfName(globalFunctionName)));
            }
        }

        sList.AddRange(fx.InitList);

        // register globals.. A module registers nothing: its top-level declarations live in its
        // own module environment, never on the global object (ES2024 16.2.1.6.4).
        foreach (var v in isModuleCompilation ? System.Linq.Enumerable.Empty<FastFunctionScope.VariableScope>() : fx.Variables)
        {
            if (v.Variable != null && v.Variable.Type == typeof(JSVariable))
            {
                if (v.SkipRegistration || v.IsTemp)
                    continue;

                if (argsList?.Contains(v.Name) ?? false)
                    continue;

                if (v.Name == "this" || v.Name == FastFunctionScope.NewTargetBindingName)
                    continue;

                if (isDirectEvalCompilation && isStrictProgram)
                    continue;

                sList.Add(JSContextBuilder.Register(lScope, v.Variable));
            }
        }

        sList.Add(BExpression.Return(l, script.ToJSValue()));
        sList.Add(BExpression.Label(l, JSUndefinedBuilder.Value));

        // Snapshot the function scope's variable parameters into the body block AFTER the
        // whole body has been visited AND the trailing register/return statements above have
        // been built (script.ToJSValue() and JSContext.Register can still mint pooled #Temp
        // scratch locals via GetTempVariable). Capturing at the former position — right after
        // Visit(jScript) — left any temp minted afterwards in the function scope but in NO
        // block's variable list, so no local was declared for it up front: the
        // "#TempJSValue… was not present in the dictionary" compile crash (#1419) and, once
        // patches/0013+0014 declare it on demand mid-method instead, the desynchronised
        // `body-:0,0 — Index was outside the bounds of the array.` runtime crash (#1422/#1425).
        // VariableParameters here is a superset of the earlier snapshot, so a currently
        // succeeding compilation is unchanged; only a would-be-dropped temp is now declared
        // up front in the body block, in visit order.
        vList.AddRange(fx.VariableParameters);

        script = BExpression.Block(vList, BExpression.TryFinally(BExpression.Block(sList), JSContextStackBuilder.Pop(stackItem, lScope)));

        if (isModuleCompilation)
        {
            // A module body is instantiated and evaluated in two steps (ES2024 16.2.1.6.4
            // InitializeEnvironment, then ExecuteModule), and a linker drives both. It is compiled
            // as a generator whose first suspension follows the prologue — the hoisted bindings,
            // the function declarations and the published exports — so the linker instantiates
            // every module of a graph before any body runs, which is what lets a cycle call a
            // hoisted function of a module that has not been evaluated yet. Every later
            // suspension is an `await`, which the linker drives the way an async function's
            // driver does. Calling the compiled delegate only creates the generator.
            var moduleBody = GeneratorRewriter.Rewrite("module", script, fx.ReturnLabel, fx.Generator, replaceArgs: fx.Arguments, replaceStackItem: fx.StackItem,
                replaceContext: fx.Context, replaceScriptInfo: scriptInfo);
            ExpressionCompiler.LambdaRewriter.RewriteRootOnly(moduleBody);

            var moduleGenerator = JSFunctionBuilder.EnableStrictMode(
                JSGeneratorFunctionBuilderV2.New(moduleBody, StringSpanBuilder.New("module"), StringSpanBuilder.New(code.Value), coerceThis: false));
            var moduleArguments = BExpression.Parameter(ArgumentsBuilder.refType, "a");

            Method = BExpression.Lambda<JSFunctionDelegate>("module", JSFunctionBuilder.InvokeFunction(moduleGenerator, moduleArguments), [moduleArguments]);
            return;
        }

        if (isSuspendableProgram)
        {
            var g = GeneratorRewriter.Rewrite("vm", script, fx.ReturnLabel, fx.Generator, replaceArgs: fx.Arguments, replaceStackItem: fx.StackItem,
                replaceContext: fx.Context, replaceScriptInfo: scriptInfo);
            // Pre-rewrite the top-level-await body only; nested lambdas are threaded
            // by the later full rewrite. See LambdaRewriter.rewriteNestedLambdas.
            ExpressionCompiler.LambdaRewriter.RewriteRootOnly(g);

            var jsf = JSAsyncFunctionBuilder.Create(JSGeneratorFunctionBuilderV2.New(g, StringSpanBuilder.New("vm"), StringSpanBuilder.New(code.Value)));
            var np = BExpression.Parameter(ArgumentsBuilder.refType, "a");

            jsf = JSFunctionBuilder.InvokeFunction(jsf, np);

            Method = BExpression.Lambda<JSFunctionDelegate>("vm", jsf, [np]);
            return;
        }

        var lambda = BExpression.Lambda<JSFunctionDelegate>("body", script, fx.Arguments);
        Method = lambda;
    }

    // The column a frame reports for a position of the text compiled: the one it has in the source the engine was given.
    private int ColumnInSource(int line, int column)
        => line == 1 && column > firstLinePrefixLength ? column - firstLinePrefixLength : column;

    private static BExpression WrapInStrictMode(BExpression body)
    {
        var strictScope = BExpression.Parameter(typeof(IDisposable), "#strictScope");
        return BExpression.Block(
            new Sequence<BParameterExpression> { strictScope },
            BExpression.Assign(strictScope, BExpression.Call(null, EnterStrictModeDisposableMethod, BExpression.Constant(true))),
            BExpression.TryFinally(body, BExpression.Call(strictScope, DisposeMethod)));
    }

    // Records a value-bearing statement's value in every completion variable up to the nearest
    // null boundary (a function body, a finally block). Only a statement that produces a value
    // itself calls it — an expression statement (VisitExpressionStatement). A compound statement
    // (if, a loop, switch, try, with) owns a `#cv` that its body's statements write through this,
    // and propagates it outwards; it must never track its body's COMPILED value as well. A block
    // compiles to its last expression's value, and a trailing declaration compiles to a value too,
    // so `do { 1; var x = 2; } while (false)` would complete with 2 where the spec gives the last
    // value-bearing statement's 1. VisitProgram and VisitBlock rely on the same contract.
    private BExpression TrackCompletion(BExpression result)
    {
        if (result == null || !typeof(JSValue).IsAssignableFrom(result.Type))
            return result;

        var completionVars = GetCompletionVariables();
        if (completionVars == null || completionVars.Length == 0)
            return result;

        if (completionVars.Length == 1)
            return BExpression.Block(BExpression.Assign(completionVars[0], result), completionVars[0]);

        using var temp = scope.Top.GetTempVariable(typeof(JSValue));
        var statements = new Sequence<BExpression> { BExpression.Assign(temp.Variable, result) };
        foreach (var completionVar in completionVars)
            statements.Add(BExpression.Assign(completionVar, temp.Variable));
        statements.Add(temp.Variable);
        return BExpression.Block(new Sequence<BParameterExpression> { temp.Variable }, statements);
    }

    private BParameterExpression[] GetCompletionVariables()
    {
        var items = new List<BParameterExpression>();
        var current = completionScopes.Top;
        while (current != null)
        {
            if (current.Item == null)
                break;

            items.Add(current.Item);
            current = current.Parent;
        }
        return [.. items];
    }

    // A statement the for-loop pass added to a loop it rewrites (AstStatement.IsLoopBookkeeping) takes no
    // part in the completion value. Where one is tracked it is compiled above a null boundary, so that
    // TrackCompletion and PropagateCompletion reach no completion variable from inside it, and typed void,
    // so that it yields no value either (no statement tracks its body's compiled value; see TrackCompletion).
    // The try that runs the copy back on a `continue` holds the body itself: it is built without a completion
    // variable of its own, which would turn a body that completed empty into undefined, and the body's
    // statements set the value as they would without it. In a function's body nothing is tracked, and the
    // statement compiles as any other.
    private BExpression VisitLoopBookkeeping(AstStatement statement)
    {
        if (completionScopes.Top?.Item == null)
            return Visit(statement);

        BExpression visited;
        if (statement is AstTryStatement tryStatement)
        {
            visited = BuildTryCore(TryUseOf(tryStatement), null);
        }
        else
        {
            using (completionScopes.Push(null))
                visited = Visit(statement);
        }

        return visited == null || visited.Type == typeof(void) ? visited : BExpression.Block(visited, BExpression.Empty);
    }

    private static BExpression PropagateCompletion(BParameterExpression completionVar, BParameterExpression[] outerCompletionVars)
    {
        if (outerCompletionVars == null || outerCompletionVars.Length == 0)
            return BExpression.Empty;

        var statements = new Sequence<BExpression>(outerCompletionVars.Length);
        foreach (var outerCompletionVar in outerCompletionVars)
            statements.Add(BExpression.Assign(outerCompletionVar, completionVar));
        return BExpression.Block(statements);
    }

    private BExpression VisitExpression(AstExpression exp) => Visit(exp);

    private BExpression VisitStatement(AstStatement exp) => Visit(exp);

    protected override BExpression VisitClassStatement(AstClassExpression classStatement) => CreateClass(classStatement);

    protected override BExpression VisitContinueStatement(AstContinueStatement continueStatement)
    {
        if (TryLowerShared(continueStatement, out var lowered))
            return lowered;

        return Continue(continueStatement.Label?.Name.Value);
    }

    // Row SC1 (commit 5a): the body of both paths, given the label's name, or null.
    private BExpression Continue(string name)
    {
        if (name != null)
        {
            var target = LoopScope.GetContinue(name);
            // `continue <label>` jumps to the labelled loop's CONTINUE target (next
            // iteration), not its Break target — otherwise it exits the loop entirely.
            // Answer 174a: the library refuses an undefined label at the parse, so a label the loop scopes miss is the
            // compiler's error, not the program's.
            return target == null ? throw NoLabelFound(name) : BExpression.Continue(target);
        }

        // An unlabeled `continue` targets the innermost loop, skipping any enclosing
        // switch or labelled block (`while (…) L: { continue; }`).
        return BExpression.Continue(LoopScope.GetUnlabeledContinue().Continue);
    }

    protected override BExpression VisitDebuggerStatement(AstDebuggerStatement debuggerStatement)
        => TryLowerShared(debuggerStatement, out var lowered) ? lowered : JSDebuggerBuilder.RaiseBreak();

    // Answer 174a: a `break` or `continue` whose label no enclosing loop scope holds. The library reports an undefined
    // label as an early error, so the program has none, and this is a label the compiler's loop scopes missed.
    private static InvalidOperationException NoLabelFound(string name)
        => new("No label found for " + name + ", which the library resolved at the parse: the compiler's loop scopes miss it.");

    protected override BExpression VisitEmptyExpression(AstEmptyExpression emptyExpression) => BExpression.Empty;

    // True when <paramref name="top"/> is the program scope of a sloppy function-local
    // direct eval (its own variable environment) sitting directly below the eval root —
    // i.e. the scope a top-level FunctionDeclaration of the eval body is compiled in.
    // Such a declaration is fully instantiated at eval entry (program hoisting seed +
    // PostInit), so its textual statement is a runtime no-op: no binding re-read in
    // CreateFunction and no Annex B var copy-out in VisitExpressionStatement.
    private bool IsTopLevelLocalVarEnvEvalScope(FastFunctionScope top)
        => isDirectEvalCompilation
           && usesDirectEvalLocalVarEnvironment
           && !IsStrictMode
           && top.Function == null
           && top.Parent == top.RootScope;

    protected override BExpression VisitExpressionStatement(AstExpressionStatement expressionStatement)
    {
        if (TryLowerShared(expressionStatement, out var lowered))
            return lowered;

        // A FunctionDeclaration and a ClassDeclaration complete with an empty value
        // (per spec), so they must NOT update the script/eval completion value —
        // e.g. `eval('1; function f(){}')` is 1, not the function. Visit them
        // without TrackCompletion. (Empty statements already compile to a void
        // expression that TrackCompletion ignores.)
        var producesEmptyCompletion = expressionStatement.Expression
            is AstFunctionExpression { IsStatement: true }
            or AstClassExpression { IsDeclaration: true };

        // A block-scoped FunctionDeclaration in direct eval is handled by the normal
        // path below: VisitBlock gives it a block-scoped binding (CollectBlockFunction-
        // DeclarationNames) whose value is hoisted to the block top via PostInit, and the
        // Annex B var copy-out to the eval's var environment is emitted here at the
        // declaration site (AppendAnnexBOuterBindingAssignments, gated to skip generator/
        // async so they stay purely block-scoped and do not leak — `eval("{ function* g(){} }");
        // typeof g` is "undefined"). The block binding is mutable and distinct from the var
        // binding, so a self-reassignment (`function f(){ f = 1; }`) stays block-local. This
        // also hoists the value so a call BEFORE the textual declaration resolves (#912).
        // `n = 5;` as a statement throws its value away, so a numeric local's store stays an
        // unboxed double (see NumericStoreResult). The hint is set only when the statement's
        // expression IS the assignment — never for one nested inside a call or operand, where
        // the value really is consumed — and VisitAssignmentExpression clears it on entry.
        var assignmentInStatementPosition = expressionStatement.Expression is AstBinaryExpression assignment
            && assignment.Operator > TokenTypes.BeginAssignTokens
            && assignment.Operator < TokenTypes.EndAssignTokens;
        var visited = StatementExpression(expressionStatement.Expression, assignmentInStatementPosition);
        var result = producesEmptyCompletion ? visited : TrackCompletion(visited);

        return expressionStatement.Expression is AstFunctionExpression { IsStatement: true, Id: { } id } function
            ? FunctionDeclarationStatement(function, id.Name, result)
            : result;
    }

    // Row SC1 (commit 6a): the body of both paths, given the declared function, its name and its lowered declaration: the
    // statement's Annex B copy-out, where it makes one.
    private BExpression FunctionDeclarationStatement(AstFunctionExpression function, in StringSpan name, BExpression result)
    {
        if (IsStrictMode
            || scope.Top == scope.Top.RootScope
            || IsTopLevelLocalVarEnvEvalScope(scope.Top)
            // The eval code's name is the caller's catch parameter, whose value is not the function's (see CreateFunction).
            || (scope.Top.IsProgramScope && IsDirectEvalCatchShadowedName(name)))
        {
            return result;
        }

        var currentBinding = scope.Top.GetVariable(name);
        if (isDirectEvalCompilation && !IsStrictMode && !usesDirectEvalLocalVarEnvironment)
            currentBinding ??= GetOrCreateDirectEvalRootVariable(name);
        if (currentBinding == null)
            return result;

        // Only the eval's VAR-environment binding is configurable: EvalDeclarationInstantiation
        // creates it with CreateMutableBinding(N, true), so `delete f` removes it. A BLOCK-nested
        // declaration's own binding is the block's lexical one (BlockDeclarationInstantiation →
        // CreateMutableBinding(N, false)); `delete` of that returns false and removes nothing.
        // Marking it deletable made `eval("{ function q(){} delete q; }")` answer true and actually
        // tear the binding down (test262
        // staging/sm/lexical-environment/block-scoped-functions-annex-b-eval). The eval program's
        // own scope is the one directly under the compiler root — anything deeper is a block or
        // switch scope.
        if (isDirectEvalCompilation && !IsStrictMode && scope.Top.Parent == scope.Top.RootScope)
            currentBinding.IsDeletable = true;

        using var temp = scope.Top.GetTempVariable(typeof(JSValue));
        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(temp.Variable, result)
        };

        // Annex B 3.3 Web Legacy Compatibility (the function-scope var copy-out)
        // applies only to plain FunctionDeclarations; generator and async
        // declarations nested in a block stay purely block-scoped.
        // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
        if (FunctionFactsOf(function) is { IsGenerator: false, IsAsync: false })
            AppendAnnexBOuterBindingAssignments(statements, currentBinding, function, name, temp.Variable);
        statements.Add(temp.Variable);

        return BExpression.Block(new Sequence<BParameterExpression> { temp.Variable }, statements);
    }

    // Row SC1 (commit 5a): the expression of an expression statement, in both paths, given as a bridged node.
    private BExpression StatementExpression(AstExpression expression, bool assignmentInStatementPosition)
    {
        discardAssignmentResult = assignmentInStatementPosition;
        var visited = Visit(expression);
        discardAssignmentResult = false;
        return visited;
    }

    private BExpression VisitRuntimeFunctionDeclaration(AstFunctionExpression functionDeclaration, bool implicitBlockScoped = false)
    {
        var functionName = DeclaredNameOf(functionDeclaration);

        // Annex B.3.4: an `if`-clause FunctionDeclaration is wrapped in an implicit
        // block. Outside of direct eval (which manages its own var environment via
        // the direct-eval root/program bindings), materialise that block so the
        // function's own binding is block-scoped and distinct from the Annex B
        // var-scoped binding it copies its value out to. Without this, a body that
        // reassigns its own name (`function f(){ f = 1; }`) would clobber the outer
        // var/global binding instead of mutating only the block-scoped one.
        if (implicitBlockScoped && !isDirectEvalCompilation)
            return VisitImplicitBlockFunctionDeclaration(functionDeclaration, functionName);

        // Direct eval, B.3.4 `if`-clause FunctionDeclaration whose name is also a
        // genuine top-level lexical (let/const/class) binding of the eval body:
        // Annex B var hoisting is suppressed (B.3.3.3 step ii), so the function is
        // purely block-scoped within its implicit block and must NOT be copied to
        // (and clobber) the lexical binding. Materialise the implicit block; its
        // copy-out is in turn suppressed by IsAnnexBHoistingBlocked. A name that is
        // not a genuine lexical (e.g. a sibling block-scoped function's Annex B var
        // binding) still flows through the normal path below so it updates the var
        // binding as required.
        // A name that is the caller's simple catch parameter is block-scoped here for the same reason.
        if (implicitBlockScoped
            && isDirectEvalCompilation
            && scope.Top.Function == null
            && (directEvalProgramLexicalNames?.Contains(functionName.Value) == true
                || (usesDirectEvalLocalVarEnvironment && IsDirectEvalCatchShadowedName(functionName))))
        {
            return VisitImplicitBlockFunctionDeclaration(functionDeclaration, functionName);
        }

        var rootFunction = scope.Top.RootScope.Function;
        FastFunctionScope.VariableScope currentBinding;
        if (IsArrowOf(rootFunction)
            && !HasSimpleParameterList(rootFunction)
            && (functionName.Equals("arguments") || functionName.Equals("eval"))
            && !scope.Top.TryGetOwnVariable(functionName, out currentBinding))
        {
            currentBinding = scope.Top.CreateVariable(functionName, null, true);
        }
        else
        {
            currentBinding = scope.Top.GetVariable(functionName);
        }

        if (currentBinding == null && isDirectEvalCompilation && !IsStrictMode)
            currentBinding = GetOrCreateDirectEvalRootVariable(functionName, true);
        else if (currentBinding != null && isDirectEvalCompilation && !IsStrictMode)
            currentBinding.IsDeletable = true;
        currentBinding ??= scope.Top.CreateVariable(functionName, null, true, initialize: false);
        var result = CreateFunction(functionDeclaration, hoistStatementDeclaration: false);

        using var temp = scope.Top.GetTempVariable(typeof(JSValue));
        var variables = new Sequence<BParameterExpression> { temp.Variable };
        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(temp.Variable, result),
        };

        if (isDirectEvalCompilation && scope.Top.Function == null && !usesDirectEvalLocalVarEnvironment)
            statements.Add(JSContextBuilder.EnsureCanDeclareGlobalFunction(KeyOfName(functionName)));

        statements.AddRange(
        [
            BExpression.Assign(currentBinding.Expression, temp.Variable)
        ]);

        // Annex B 3.3 Web Legacy Compatibility (the function-scope var copy-out)
        // applies only to plain FunctionDeclarations; generator and async
        // declarations stay purely block-scoped.
        // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
        if (FunctionFactsOf(functionDeclaration) is { IsGenerator: false, IsAsync: false })
            AppendAnnexBOuterBindingAssignments(statements, currentBinding, functionDeclaration, functionName, temp.Variable);

        statements.Add(temp.Variable);
        return BExpression.Block(variables, statements);
    }

    // Materialise the implicit B.3.4 block of an `if`-clause FunctionDeclaration:
    // a fresh block-scoped binding (distinct from any outer var/global binding) is
    // created, the function body resolves its own name to it, and the function
    // value is then copied out to the Annex B var-scoped binding (unless blocked).
    private BExpression VisitImplicitBlockFunctionDeclaration(AstFunctionExpression functionDeclaration, in StringSpan functionName)
    {
        var blockScope = scope.Push(new FastFunctionScope(scope.Top));

        // newScope:true forces a binding local to this implicit block even when an
        // outer binding of the same name exists. IsLexical is cleared so the
        // function's own binding is not treated as a lexical blocker of its own
        // Annex B var-hoisting (see IsAnnexBHoistingBlocked).
        var blockBinding = blockScope.CreateVariable(functionName, null, newScope: true, initialize: true);
        blockBinding.IsLexical = false;

        var result = CreateFunction(functionDeclaration, hoistStatementDeclaration: false);

        using var temp = blockScope.GetTempVariable(typeof(JSValue));
        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(temp.Variable, result),
            BExpression.Assign(blockBinding.Expression, temp.Variable),
        };

        // Annex B 3.3 var copy-out is for plain FunctionDeclarations only.
        // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
        if (FunctionFactsOf(functionDeclaration) is { IsGenerator: false, IsAsync: false })
            AppendAnnexBOuterBindingAssignments(statements, blockBinding, functionDeclaration, functionName, temp.Variable);
        statements.Add(temp.Variable);

        var inner = BExpression.Block(new Sequence<BParameterExpression> { temp.Variable }, statements);
        var scoped = Scoped(blockScope, new Sequence<BExpression> { inner });
        blockScope.Dispose();
        return scoped;
    }

    private void AppendAnnexBOuterBindingAssignments(Sequence<BExpression> statements, FastFunctionScope.VariableScope currentBinding, AstFunctionExpression declaration, in StringSpan name, BExpression value)
    {
        if (IsStrictMode)
            return;

        var currentFunction = scope.Top.Function;

        // Commit 3a (AB1's `arguments` alias by answer 53b; K14 / RS2 BlockFunction; design-3a 3.5 items 3 and 4, amendment
        // A-14): where a function is being compiled, a block function named `arguments` reads the model's alias answer, kept
        // per declaration. A BlockFunctionAlias whose variable scope is a function's or an arrow's (a holder) sets that
        // holder's own binding and nothing else (B.3.2.1: fenv.SetMutableBinding creates it); a plain declaration the
        // model admits no alias for (a parameter binds the name, a lexical conflict)
        // makes no copy-out, in place of the parameter-name test. Every other answer keeps the base's whole path: the
        // arguments binding and an existing var or function declaration the copy-out below, and a generator's or an async
        // function's (which reaches here only from a switch case) the parameter-name test with it.
        if (name.Equals("arguments") && currentFunction != null)
        {
            var declarationFacts = FunctionFactsOf(declaration);
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.BlockFunctionAlias && declarationFacts.ArgumentsAliasHolder >= 0)
            {
                statements.Add(BExpression.Assign(JSVariable.ValueExpression(CreatedArgumentsOf(declarationFacts.ArgumentsAliasHolder).Variable), value));
                return;
            }

            // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.None && !declarationFacts.IsGenerator && !declarationFacts.IsAsync)
                return;

            // Row AB1 (commit 3e; answer 141a): in a function whose variable environment is separate from its parameters'
            // (FunctionFacts.HasSeparateVariableEnvironment), an alias the model gives as an existing var of the body
            // (VarOrFunction) is the body's own binding of the name, which the body's hoisting made from the parameters'
            // object; the declaration sets it, not that object. A function with one environment keeps the path below.
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.VarOrFunction
                && FunctionFactsOf(currentFunction) is { IsArrow: false, HasSeparateVariableEnvironment: true })
            {
                var bodyBinding = GetAnnexBOuterBinding(name, currentBinding);
                if (bodyBinding != null && bodyBinding != currentBinding)
                    statements.Add(BExpression.Assign(bodyBinding.Expression, value));

                return;
            }
        }

        // Rows AB1 and FF4 (commit 3e; answer 140a): a block function named `arguments` or `eval` in an arrow with
        // parameter expressions takes the path below as in any function: an `eval` alias is the arrow's own
        // BlockFunctionAlias binding, and `arguments` is decided above or by the arrow's entry list.

        // `arguments` is NOT one of the function's parameter names. 10.2.11 appends it to
        // paramBindings — the list the var-initialisation steps consult — while the Annex B
        // condition tests paramNames, so a block-level `function arguments(){}` reaches the
        // copy-out and overwrites the arguments object in the variable environment. (What the
        // gap in the wording does suppress is the *binding creation* one step in: "and funcName
        // is not 'arguments'". The binding already exists, holding the arguments object, so
        // there is nothing to create — see RegisterAnnexBFunctionHoisting, which is where that
        // half lives.) A parameter really spelled `arguments` is in paramNames and does block
        // the whole thing.
        //
        // test262 annexB/language/function-code/block-decl-func-skip-arguments quotes the
        // pre-2021 wording ("Append "arguments" to parameterNames") and now contradicts the
        // spec it cites; SpiderMonkey and V8 both answer the way this does, and the two
        // staging/sm tests that assert it are the ones that agree with current 10.2.11.
        if (name.Equals("arguments") && currentFunction != null && !IsArrowOf(currentFunction))
        {
            if (ParameterNamesContain(currentFunction, name))
                return;

            // The copy-out can be the only mention of the name in the whole function, in which
            // case the outer-binding search below would mint an uninitialised var in the
            // function root rather than find the arguments object's binding.
            MaterializeArgumentsBinding();
        }

        // Per B.3.3.3 step ii: skip Annex B hoisting when replacing the
        // FunctionDeclaration with a VariableStatement would produce an
        // early error (e.g. name conflicts with a destructured CatchParameter
        // per B.3.5, or with an enclosing lexical binding).
        // Row AB1 (commit 6c): the model's answer for this declaration, none where its name has no alias. In eval code too (commit 8a):
        // the model has the caller's records. A function that is no block function asks the scopes, since the model gives no
        // answer for it.
        var isBlockFunction = annexBAliasKinds.TryGetValue(declaration.Start.Span.Offset, out var aliasKind);
        if (isBlockFunction && aliasKind == ArgumentsAliasKind.None)
            return;

        if (!isBlockFunction && IsAnnexBHoistingBlocked(name))
            return;

        // A simple catch parameter of the caller hides the variable environment's binding from the whole eval body, so every
        // cell of the name here is the parameter's, which the declaration must not touch (B.3.4).
        if (scope.Top.Function == null && usesDirectEvalLocalVarEnvironment && IsDirectEvalCatchShadowedName(name))
        {
            statements.Add(JSContextBuilder.SetDirectEvalVarBinding(KeyOfName(name), value));
            return;
        }

        if (scope.Top != scope.Top.RootScope)
        {
            var outerBinding = GetAnnexBOuterBinding(name, currentBinding);
            if (outerBinding != null && outerBinding != currentBinding)
                statements.Add(BExpression.Assign(CellOf(outerBinding), value));
        }

        if (scope.Top.Function == null)
        {
            if (usesDirectEvalLocalVarEnvironment)
            {
                var evalProgramBinding = GetOrCreateDirectEvalProgramBinding(name);
                if (evalProgramBinding != null && evalProgramBinding != currentBinding)
                    statements.Add(BExpression.Assign(CellOf(evalProgramBinding), value));

                // The compile-time cell above is what reads inside this eval were compiled
                // against; the store the spec asks for is varEnv.SetMutableBinding(F, funcObj,
                // false), which a declarative record answers by RE-CREATING a binding that
                // `delete` removed. Assigning only the cell left the name unresolvable, so the
                // enclosing function's `return q` threw after `eval("(delete q); { function q(){} }")`
                // (test262 staging/sm/lexical-environment/block-scoped-functions-annex-b-eval).
                statements.Add(JSContextBuilder.SetDirectEvalVarBinding(KeyOfName(name), value));
            }
            else
            {
                statements.Add(JSContextBuilder.DeclareGlobalAnnexBFunction(KeyOfName(name), value));
            }
        }
    }

    // A direct eval's top-level `var` whose name is shadowed by one of the caller's simple
    // catch parameters (B.3.5). The binding still has to be created in the variable
    // environment — it is what the name means once the catch block is left — but nothing
    // inside the eval can see it, so the compiler must leave the name unbound and let
    // ResolveIdentifier / AssignIdentifier walk the running environment to the parameter.
    private bool IsDirectEvalCatchShadowedName(in StringSpan name)
        => isDirectEvalCompilation
            && !IsStrictMode
            && directEvalCatchParameterNames != null
            && Array.IndexOf(directEvalCatchParameterNames, name.Value) >= 0;

    private bool IsAnnexBHoistingBlocked(in StringSpan name)
    {
        // Per B.3.3.3 step ii and B.3.5: Annex B var-hoisting is blocked when a
        // lexical binding with the same name exists in the current or an enclosing
        // scope (e.g. a destructured CatchParameter or a let/const/class binding).
        // The current scope is included so that, for an `if`-clause function whose
        // implicit block sits inside a switch/block CaseBlock, a sibling `let`/
        // `const` of the same name in that CaseBlock blocks the hoist. A function's
        // own (non-lexical) binding never blocks itself.
        var current = scope.Top;
        while (current != null && current.Function == scope.Top.Function)
        {
            if (current.TryGetOwnVariable(name, out var variable)
                && (variable.IsLexical || (variable.IsSwitchFunction && current != scope.Top))
                && !variable.IsSimpleCatchBinding)
                return true;
            current = current.Parent;
        }
        return false;
    }

    private FastFunctionScope.VariableScope GetAnnexBOuterBinding(in StringSpan name, FastFunctionScope.VariableScope currentBinding)
    {
        var parent = scope.Top.Parent;
        while (parent != null && parent.Function == scope.Top.Function)
        {
            // Skip a simple CatchParameter binding: per B.3.5 it does not block
            // Annex B hoisting, and the var-scoped binding targets the enclosing
            // function/program var environment, not the catch parameter. Returning
            // it here would assign the (discarded) catch binding and short-circuit
            // creation of the real outer binding, leaving the name undefined.
            if (parent.TryGetOwnVariable(name, out var variable) && variable != currentBinding && !variable.IsSimpleCatchBinding)
                return variable;

            parent = parent.Parent;
        }

        if (scope.Top.RootScope.TryGetOwnVariable(name, out var rootVariable))
            return rootVariable;

        // Eval code in a function declares into that function's variable environment, not into the global object.
        if (scope.Top.Function == null && isDirectEvalCompilation && usesDirectEvalLocalVarEnvironment)
            return GetOrCreateDirectEvalRootVariable(name);

        if (scope.Top.Function == null)
        {
            var globalVariable = scope.Top.RootScope.CreateVariable(name, null, true);
            globalVariable.Expression = JSVariableBuilder.Property(globalVariable.Variable);
            globalVariable.SetInit(JSVariableBuilder.New(JSValueBuilder.Index(scope.Top.RootScope.Context, KeyOfName(name)), name.Value));
            return globalVariable;
        }

        return scope.Top.RootScope.CreateVariable(name, null, true);
    }

    private FastFunctionScope.VariableScope GetOrCreateDirectEvalProgramBinding(in StringSpan name)
    {
        var current = scope.Top;
        while (current.Parent != null && current.Parent != current.RootScope)
            current = current.Parent;

        return current.TryGetOwnVariable(name, out var variable) ? variable : GetOrCreateDirectEvalRootVariable(name);
    }

    // Row RS2 (commit 3b): the prologue's two members of the plan's run-time half, in DirectEvalSupport.
    private static readonly MethodInfo TakeProgramArgumentsPlanMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.TakeProgramArgumentsPlan))
        ?? throw new InvalidOperationException("DirectEvalSupport.TakeProgramArgumentsPlan not found");

    private static readonly MethodInfo ClearProgramArgumentsPlanMethod = typeof(DirectEvalSupport)
        .GetMethod(nameof(DirectEvalSupport.ClearProgramArgumentsPlan))
        ?? throw new InvalidOperationException("DirectEvalSupport.ClearProgramArgumentsPlan not found");

    /// <summary>
    /// Whether eval code writes, updates, deletes or binds <c>arguments</c> outside its non-arrow functions (milestone
    /// SJL-15.5, commit 3b; row RS2; correction-2 2.3 with correction-3 1 and 2 and correction-4 1), read over the eval
    /// program's prepared tree: such a program takes no inherited-arguments plan.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Rule (i): the program's own var scope holds <c>arguments</c>, or a function declaration statement named
    /// <c>arguments</c> stands outside a non-arrow function. Rule (ii): outside a non-arrow function (the top level, its
    /// blocks, arrows at any depth and their parameters), an assignment whose target names <c>arguments</c>, an increment,
    /// a decrement or a <c>delete</c> of it, a for-in or for-of head that names it, or a binding of it: a declarator, a catch
    /// parameter or a class named <c>arguments</c>.
    /// </para>
    /// <para>
    /// The scan descends what <see cref="AstReduce"/> leaves undescended (a variable declarator, a switch case, an object
    /// pattern's property, a try statement's catch parameter); an arrow's parameters reach the declarator hook through the
    /// base's visit; a non-arrow function is not entered, since it binds its own <c>arguments</c>. Every override returns
    /// its input, never null. Targets are read by <see cref="NamesArguments"/>, recursively; a for-in or for-of head is its
    /// <c>Init</c>, never its <c>Target</c>.
    /// </para>
    /// </remarks>
    private sealed class EvalArgumentsWriteScan : AstReduce
    {
        private bool found;

        internal static bool Finds(AstProgram program, IFastEnumerable<StringSpan> programDeclarations)
        {
            // Rule (i)'s var scope is the program's declarations, the model's from commit 3d (rows DE1 and DE2).
            if (programDeclarations is { } hoisted)
            {
                var names = hoisted.GetFastEnumerator();
                while (names.MoveNext(out var name))
                {
                    if (name.Equals("arguments"))
                        return true;
                }
            }

            var scan = new EvalArgumentsWriteScan();
            scan.Visit(program);
            return scan.found;
        }

        // The target-name test: an identifier named `arguments`, or a pattern whose target, at any depth, is one. An object
        // pattern's non-computed identifier key named `arguments` counts too (conservative); a null key, or a key that is no
        // identifier (a rest's), is no key. A member target writes a property, not the binding.
        private static bool NamesArguments(AstNode target)
        {
            switch (target)
            {
                case AstIdentifier identifier:
                    return identifier.Name.Equals("arguments");

                case Broiler.JavaScript.Ast.Patterns.AstArrayPattern arrayPattern:
                {
                    var elements = arrayPattern.Elements.GetFastEnumerator();
                    while (elements.MoveNext(out var element))
                    {
                        if (element != null && NamesArguments(element))
                            return true;
                    }

                    return false;
                }

                case Broiler.JavaScript.Ast.Patterns.AstObjectPattern objectPattern:
                {
                    var properties = objectPattern.Properties.GetFastEnumerator();
                    while (properties.MoveNext(out var property))
                    {
                        if (property.Value != null && NamesArguments(property.Value))
                            return true;

                        if (!property.Computed && property.Key is AstIdentifier key && key.Name.Equals("arguments"))
                            return true;
                    }

                    return false;
                }

                case AstSpreadElement spread:
                    return spread.Argument != null && NamesArguments(spread.Argument);

                case AstBinaryExpression { Operator: TokenTypes.Assign } assignment:
                    return NamesArguments(assignment.Left);

                default:
                    return false;
            }
        }

        protected override AstNode VisitFunctionExpression(AstFunctionExpression functionExpression)
        {
            if (functionExpression.IsStatement && functionExpression.Id is { } id && id.Name.Equals("arguments"))
                found = true;

            return functionExpression.IsArrowFunction ? base.VisitFunctionExpression(functionExpression) : functionExpression;
        }

        protected override VariableDeclarator VisitVariableDeclarator(VariableDeclarator declarator)
        {
            if (declarator.Identifier != null)
            {
                if (NamesArguments(declarator.Identifier))
                    found = true;

                Visit(declarator.Identifier);
            }

            if (declarator.Init != null)
                Visit(declarator.Init);

            return declarator;
        }

        protected override Case VisitCase(Case @case)
        {
            if (@case.Test != null)
                Visit(@case.Test);

            var statements = @case.Statements.GetFastEnumerator();
            while (statements.MoveNext(out var statement))
            {
                if (statement != null)
                    Visit(statement);
            }

            return @case;
        }

        protected override ObjectProperty VisitObjectProperty(ObjectProperty property)
        {
            if (property.Key != null)
                Visit(property.Key);
            if (property.Value != null)
                Visit(property.Value);
            if (property.Init != null)
                Visit(property.Init);
            return property;
        }

        protected override AstNode VisitTryStatement(AstTryStatement tryStatement)
        {
            if (tryStatement.CatchParam != null)
            {
                if (NamesArguments(tryStatement.CatchParam))
                    found = true;

                Visit(tryStatement.CatchParam);
            }

            return base.VisitTryStatement(tryStatement);
        }

        protected override AstNode VisitClassStatement(AstClassExpression classStatement)
        {
            if (classStatement.Identifier is { } id && id.Name.Equals("arguments"))
                found = true;

            return base.VisitClassStatement(classStatement);
        }

        protected override AstNode VisitBinaryExpression(AstBinaryExpression binaryExpression)
        {
            if (binaryExpression.Operator.IsAssignmentOperator() && NamesArguments(binaryExpression.Left))
                found = true;

            return base.VisitBinaryExpression(binaryExpression);
        }

        protected override AstNode VisitUnaryExpression(AstUnaryExpression unaryExpression)
        {
            if (unaryExpression.Operator is UnaryOperator.Increment or UnaryOperator.Decrement or UnaryOperator.@delete
                && unaryExpression.Argument != null
                && NamesArguments(unaryExpression.Argument))
                found = true;

            return base.VisitUnaryExpression(unaryExpression);
        }

        protected override AstNode VisitForInStatement(AstForInStatement forInStatement, string label = null)
        {
            if (forInStatement.Init != null && NamesArguments(forInStatement.Init))
                found = true;

            return base.VisitForInStatement(forInStatement, label);
        }

        protected override AstNode VisitForOfStatement(AstForOfStatement forOfStatement, string label = null)
        {
            if (forOfStatement.Init != null && NamesArguments(forOfStatement.Init))
                found = true;

            return base.VisitForOfStatement(forOfStatement, label);
        }
    }

    protected override BExpression VisitFunctionExpression(AstFunctionExpression functionExpression)
        // Arrow functions have no super binding of their own; they inherit the
        // lexical [[HomeObject]] super of the enclosing method/initializer.
        => CreateFunction(functionExpression, IsArrowOf(functionExpression) ? scope.Top.Super : null);

    protected override BExpression VisitSuper(AstSuper super)
    {
        if (TryLowerShared(super, out var lowered))
            return lowered;

        return scope.Top.ThisExpression;
    }

    protected override BExpression VisitSpreadElement(AstSpreadElement spreadElement) => throw new NotImplementedException();

    protected override BExpression VisitThrowStatement(AstThrowStatement throwStatement)
        => TryLowerShared(throwStatement, out var lowered) ? lowered : Throw(throwStatement.Argument);

    // Row SC1 (commit 5a): the body of both paths, given the argument as a bridged node.
    private BExpression Throw(AstExpression argument) => JSExceptionBuilder.Throw(VisitExpression(argument));

    protected override BExpression VisitYieldExpression(AstYieldExpression yieldExpression)
    {
        if (TryLowerShared(yieldExpression, out var lowered))
            return lowered;

        var target = yieldExpression.Argument == null ? JSUndefinedBuilder.Value : VisitExpression(yieldExpression.Argument);
        return BExpression.Yield(target, yieldExpression.Delegate);
    }
}
