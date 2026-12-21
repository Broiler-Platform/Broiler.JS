using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using Broiler.JavaScript.Storage;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.Engine;

public delegate void ConsoleEvent(JSContext context, string type, in Arguments a);
public delegate void LogEventHandler(JSContext context, JSValue value);
public delegate void ErrorEventHandler(JSContext context, Exception error);

public class EvalEventArgs : EventArgs
{
    public JSContext Context { get; set; }
    public string Script { get; set; }
    public string Location { get; set; }
}

public class JSContext : JSObject, IJSExecutionContext, IJSFeatureResolver, IDisposable
{
    private static long contextId = 1;
    private static readonly KeyString UnscopablesKey = KeyStrings.GetOrCreate("unscopables");
    private static readonly KeyString ValuesKey = KeyStrings.GetOrCreate("values");

    public long ID { get; set; } = Interlocked.Increment(ref contextId);

    /// <summary>
    /// Gets or sets the debugger attached to this context.
    /// </summary>
    public IDebugger Debugger;

    /// <summary>
    /// Available only when Enable Clr Integration is true in JSModuleContext
    /// </summary>
    public ClrMemberNamingConvention ClrMemberNamingConvention { get; set; } = ClrMemberNamingConvention.CamelCase;

    private TaskCompletionSource<int> _waitTask;
    public Task WaitTask => _waitTask?.Task;

    private LegacyRegExpState _legacyRegExp;
    public LegacyRegExpState LegacyRegExp => _legacyRegExp ??= new LegacyRegExpState();

    /// <summary>
    /// This context's call stack. Frames live in its array rather than as one object per call;
    /// see <see cref="CallFrameStack"/>.
    /// </summary>
    public CallFrameStack Frames { get; } = new();

    /// <summary>Source position of the innermost running frame, or 0 when nothing is running.</summary>
    public int CurrentLine => Frames.CurrentLine;

    /// <summary>Source column of the innermost running frame, or 0 when nothing is running.</summary>
    public int CurrentColumn => Frames.CurrentColumn;

    public JSValue CurrentNewTarget { get; set; }

    public event EventHandler<EvalEventArgs> EvalEvent;

    public void DispatchEvalEvent(ref string script, ref string location)
    {
        var ee = EvalEvent;
        if (ee == null)
            return;

        var e = new EvalEventArgs { Context = this, Script = script, Location = location };
        EvalEvent.Invoke(this, e);
        script = e.Script;
        location = e.Location;
    }

    public void Dispose() => JSEngine.ClearAsyncLocal();

    public JSObject FunctionPrototype { get; private set; }
    public new JSObject ObjectPrototype { get; private set; }

    // The per-realm %AsyncFunction.prototype% intrinsic. All async functions
    // (declarations, expressions and arrows) share this single object as their
    // [[Prototype]], so it is created lazily once and cached here rather than
    // rebuilt per function. Populated by JSAsyncFunction via the interface.
    public JSObject AsyncFunctionPrototype { get; set; }

    // The per-realm %ThrowTypeError% intrinsic. Created lazily once and shared by
    // every unmapped arguments object's "callee" poison accessor so they compare
    // equal under SameValue. Populated by JSFunction via the interface.
    public JSObject ThrowTypeError { get; set; }
    public JSValue Object { get; private set; }
    public JSValue IntrinsicEval { get; private set; } = JSUndefined.Value;
    // %Array.prototype.values% captured at realm init — the mapped/unmapped arguments
    // object's @@iterator must be this exact intrinsic (=== [][Symbol.iterator]).
    public JSValue IntrinsicArrayValues { get; private set; } = JSUndefined.Value;
    // %Promise.prototype% captured at realm init. Internally-created promises (async
    // functions, dynamic import, .then results, Promise.resolve/reject) must use this
    // genuine prototype even after the global `Promise` binding is reassigned.
    public JSObject IntrinsicPromisePrototype { get; private set; }
    // %ArrayBuffer.prototype% captured at realm init. A buffer the engine or its host mints
    // (a typed array's own buffer, transfer, structured clone, a host API handing bytes in)
    // is created by AllocateArrayBuffer(%ArrayBuffer%, …), so it takes this genuine prototype
    // rather than whatever the global `ArrayBuffer` binding names at that moment.
    public JSObject IntrinsicArrayBufferPrototype { get; private set; }
    // %RegExp.prototype.exec% captured at realm init, before any user code can run.
    // RegExp.prototype[@@replace] compares the receiver's resolved "exec" against this to
    // decide whether a match result is observable at all: when it is the genuine builtin,
    // nothing can see the per-match result object, so a global replace can stream instead
    // of retaining one array per match. Identity against a pristine capture is the only
    // sound form of that test — a value read later could already have been replaced.
    public JSValue IntrinsicRegExpExec { get; private set; } = JSUndefined.Value;
    // The constructor and prototype of every built-in class this realm's global was given
    // (%Array% and %Array.prototype%, %TypeError.prototype%, %String.prototype%, …), keyed by the
    // class's global name and recorded when the class is created. An instance the engine makes
    // itself (an array literal, a thrown TypeError, a primitive's wrapper) takes its prototype
    // from here, and a SpeciesConstructor default is the constructor recorded here — the
    // specification's ArrayCreate, ThrowTypeError, ToObject and SpeciesConstructor(O, %C%) name
    // the intrinsic — never the current global binding, which guest code may have replaced or
    // deleted.
    private readonly Dictionary<uint, (JSObject Constructor, JSObject Prototype)> intrinsics = new();
    public event LogEventHandler Log;
    public event ErrorEventHandler Error;
    public event ConsoleEvent ConsoleEvent;
    public JavaScriptFeatureFlags ExperimentalFeatures { get; }
    public JSContextOptions Options { get; }
    public FunctionTieringController FunctionTiering { get; }
    private readonly IBuiltInRegistry builtInRegistry;

    public BuiltInManifest BootstrapManifest => builtInRegistry?.Manifest ?? BuiltInManifest.Empty;

    public JSCompilationOptions CompilationOptions => new(
        Options.ScriptHostMode,
        (int)ExperimentalFeatures,
        Options.CompilationBackend);

    SAUint32Map<JSVariable> globalVars = new();
    private int directEvalDepth;
    private int directEvalCompilationDepth;
    private int directEvalLocalVarEnvironmentDepth;
    private readonly List<string[]> directEvalPrivateNameScopes = [];
    private readonly List<string[]> directEvalBindingNameScopes = [];
    private readonly List<string[]> directEvalLexicalBindingNameScopes = [];
    private readonly List<DirectEvalScope> activeDirectEvalScopes = [];
    private readonly List<FrameToken> directEvalActivationOwners = [];
    private readonly List<JSValue> directEvalSuperValues = [];
    private WithScope withScope;

    // Whether a direct eval inside a `with` has run in this context, so that variables around such a call may be among the
    // scopes (PushEvalCodeScopes).
    private bool anyEvalCodeScopes;

    internal sealed class WithScope : IDisposable
    {
        private readonly JSContext context;

        // The heap frame of the generator or async body that pushed the scope, which a resumption moves to another depth.
        private readonly CallStackItem suspendable;

        public WithScope(JSContext context, JSObject @object, bool isCaptured = false)
            : this(context, isCaptured)
        {
            Object = @object;
        }

        public WithScope(JSContext context, in CapturedEvalEnvironment environment)
            : this(context, isCaptured: true)
        {
            EvalBindings = environment.Bindings;
            Code = environment.Code;
            FunctionStart = environment.FunctionStart;
        }

        private WithScope(JSContext context, bool isCaptured)
        {
            this.context = context;
            Previous = context.withScope;
            IsCaptured = isCaptured;
            FrameDepth = context.Frames.Depth;
            if (!isCaptured)
                context.Frames.InnermostFunction(out suspendable);

            context.withScope = this;
        }

        public JSObject Object { get; }

        // The next scope out. A resumption puts the outermost scope a suspended body pushed on the chain of its new caller.
        public WithScope Previous { get; set; }

        // Null for a `with` object. Otherwise this scope is the variable environment of a function that holds a direct
        // eval and encloses the running one, and this is the table of the variables its evals introduced
        // (CapturedEvalEnvironment): a name found there is inner to every `with` object further out.
        public Dictionary<uint, JSVariable> EvalBindings { get; }

        // The source that function is written in and where it begins there; the source is null for variables around a direct
        // eval call that no eval introduced.
        public string Code { get; }

        public int FunctionStart { get; }

        // The depth of the call stack when the scope was pushed: above the frame of the function whose body pushed it, and
        // at the frame of the function whose invocation re-established it, or which runs the eval code it was pushed for. A
        // resumption moves it with the body's frame.
        public int FrameDepth { get; set; }

        // Whether the scope is one of those eval code runs in (PushEvalCodeScopes). The variable environment of the function
        // that calls the eval is among them at its place, not before the first of them.
        public bool IsForEvalCode { get; init; }

        // Whether a direct eval introduced these variables; they are otherwise variables around a direct eval call.
        public bool HoldsIntroduced => EvalBindings != null && Code != null;

        // Whether a `with` statement in the body of the function running in that frame, or in eval code it runs, pushed
        // this scope, so that it is inner to the function's own variables.
        public bool IsPushedBy(int function, CallStackItem functionFrame)
            => !IsCaptured
                && ReferenceEquals(suspendable, functionFrame)
                && (functionFrame != null || FrameDepth > function);

        // Whether the invocation of the function running in that frame re-established this scope.
        public bool IsCapturedBy(int function) => IsCaptured && FrameDepth == function;

        // True for a `with`-object re-established at function invocation because the
        // function was *defined* inside a `with` (a closure-captured with). Such a scope
        // is lexically OUTER to the invoked function's own bindings, whereas a `with`
        // pushed by a `with` statement in the running body is INNER — a distinction the
        // flat with-scope chain otherwise loses (see ResolveIdentifier).
        public bool IsCaptured { get; }

        public void Dispose() => context.withScope = Previous;
    }

    private sealed class SuspendedWithScope : IDisposable
    {
        private readonly JSContext context;
        private readonly WithScope previous;

        public SuspendedWithScope(JSContext context)
        {
            this.context = context;
            previous = context.withScope;
            context.withScope = null;
        }

        public void Dispose() => context.withScope = previous;
    }

    private sealed class DirectEvalScope : IDisposable
    {
        private readonly JSContext context;
        private readonly JSVariable[] variables;
        private readonly HashSet<JSVariable> shadowed;
        private readonly List<Entry> entries = [];

        // True for the lexical-environment fallback overlay of a `with` statement
        // (PushWithFallbackScope). Every binding it captures is a declarative /
        // global outer binding (let/const/var/function/captured local) — none are
        // deletable, so `delete` of a name held here returns false.
        public readonly bool IsWithFallback;

        private sealed class Entry
        {
            public KeyString Name;
            public JSVariable OverlayVariable;
            public JSVariable PreviousVariable;
            public bool HadPreviousVariable;
            public bool HadOwnProperty;
            public JSValue PreviousValue;

            // True for a `with`-fallback overlay of a function-owned binding that
            // merely shadows a same-named outer binding. Such overlays must never
            // publish to, propagate back to, or otherwise mutate the shadowed
            // binding or its global-object property (writes stay on the inner
            // variable). A program-level global `var` is never shadowed: it is
            // kept in sync with its property by the normal dual-binding path.
            public bool Shadowed;
        }

        public DirectEvalScope(JSContext context, JSVariable[] variables, JSVariable[] shadowedVariables = null, bool isWithFallback = false)
        {
            this.context = context;
            this.variables = variables;
            IsWithFallback = isWithFallback;
            shadowed = shadowedVariables is { Length: > 0 }
                ? [.. shadowedVariables]
                : null;
            Enter();
        }

        // Puts the overlay in place: when it is made, and again each time the generator or async body that made it resumes,
        // as Dispose withdraws it at a suspension too.
        public void Enter()
        {
            entries.Clear();
            if (variables == null || variables.Length == 0)
            {
                context.directEvalDepth++;
                return;
            }

            // Enter eval depth BEFORE publishing captured bindings below. Register must
            // observe directEvalDepth > 0 so an overlaid outer-scope binding that has no
            // global property yet is published as a CONFIGURABLE one (a transient eval
            // overlay) — Dispose can then delete it. Otherwise a function-local `var`
            // captured for the eval would be published as a permanent, non-configurable
            // global property and leak after the surrounding function returns.
            context.directEvalDepth++;

            var seen = new HashSet<uint>();
            foreach (var variable in variables)
            {
                if (variable == null)
                    continue;

                var name = variable.Name;
                if (name.IsEmpty)
                    continue;

                var key = KeyStrings.GetOrCreate(name);
                if (!seen.Add(key.Key))
                    continue;

                var entry = new Entry
                {
                    Name = key,
                    OverlayVariable = variable,
                    HadPreviousVariable = context.globalVars.TryGetValue(key.Key, out var previousVariable),
                    PreviousVariable = previousVariable
                };

                var property = context.GetInternalProperty(key, false);
                entry.HadOwnProperty = !property.IsEmpty;
                if (entry.HadOwnProperty)
                    entry.PreviousValue = context.GetOwnPropertyValue(key);

                entry.Shadowed = shadowed != null && shadowed.Contains(variable);

                entries.Add(entry);
                // A captured binding can still be in its temporal dead zone when the
                // eval runs — e.g. a parameter whose own default initializer contains
                // the direct eval (`function f(_ = (eval('var x=1'), ...)) {}`).
                // Register publishes the binding's value as a global property, which
                // reads JSVariable.Value and would throw for such a binding. Skip that
                // value materialization; the binding stays in globalVars so it remains
                // resolvable and a genuine read still throws the proper ReferenceError.
                //
                // A shadowing overlay never publishes to the global object: the
                // shadowed binding's property must keep its own value while the
                // `with` body runs (e.g. `globalThis.v` stays the outer value even
                // though the unscopables-blocked `v` resolves to the inner var).
                // Do NOT republish when the name already has a live global-object
                // property: that property is the variable's true store and already holds
                // its current value. The captured binding's `Value` field can be a stale
                // snapshot (a global var written through its property does not update the
                // binding field), so Register would overwrite the live property with a
                // stale value. The eval resolves the name through the existing property
                // regardless. Transient function-local bindings (no prior property) are
                // still published so the eval can see them.
                //
                // Likewise do NOT publish a binding that already has a globalVars entry: a
                // program-level global lexical (`let`/`const`) is resolvable through that
                // entry (set just below), so it never needs — and per spec must never have —
                // a global-object property. Publishing one made `with (globalThis)` find the
                // name on globalThis and route the body's reads/writes through that leaked
                // property instead of the live binding, desyncing it from the binding the
                // surrounding code reads (and leaving the property behind on teardown).
                if (variable.IsInitialized && !entry.Shadowed && !entry.HadOwnProperty
                    && !entry.HadPreviousVariable)
                    context.Register(variable);
                context.globalVars.Put(key.Key) = variable;
            }

            context.activeDirectEvalScopes.Add(this);
            context.directEvalBindingNameScopes.Add(ExtractBindingNames(variables));
        }

        // The overlay bindings this scope published, for a function created by the eval to carry.
        // Handed out as the live JSVariable objects, so the closure reads and writes the caller's
        // binding rather than a copy of its value.
        public void CollectOverlayBindings(Dictionary<uint, JSVariable> into)
        {
            foreach (var entry in entries)
            {
                if (entry.OverlayVariable != null)
                    into[entry.Name.Key] = entry.OverlayVariable;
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
        /// Temporarily removes overlay bindings from the global object so
        /// that indirect eval can see the true global environment.
        /// </summary>
        public void Suspend()
        {
            foreach (var entry in entries)
            {
                if (entry.HadPreviousVariable)
                {
                    context.globalVars.Put(entry.Name.Key) = entry.PreviousVariable;
                    if (entry.HadOwnProperty)
                        context.SetOwnPropertyValue(entry.Name, entry.PreviousValue);
                    else
                        context.Delete(entry.Name);
                }
                else
                {
                    context.globalVars.RemoveAt(entry.Name.Key);
                    if (entry.HadOwnProperty)
                        context.SetOwnPropertyValue(entry.Name, entry.PreviousValue);
                    else
                        context.Delete(entry.Name);
                }
            }
        }

        /// <summary>
        /// Re-applies overlay bindings after indirect eval completes.
        /// </summary>
        public void Resume()
        {
            foreach (var entry in entries)
            {
                // Re-read the current global value (indirect eval may have
                // modified the real global binding).
                var property = context.GetInternalProperty(entry.Name, false);
                entry.HadOwnProperty = !property.IsEmpty;
                if (entry.HadOwnProperty)
                    entry.PreviousValue = context.GetOwnPropertyValue(entry.Name);
                entry.HadPreviousVariable = context.globalVars.TryGetValue(entry.Name.Key, out var pv);
                entry.PreviousVariable = pv;

                // A shadowing overlay only re-establishes the globalVars binding;
                // it never republishes to the global-object property. A binding that
                // already has a globalVars entry (a program-level global lexical) is
                // likewise resolvable through it and must not be exposed as a property.
                if (entry.OverlayVariable.IsInitialized && !entry.Shadowed
                    && !entry.HadPreviousVariable)
                    context.Register(entry.OverlayVariable);
                context.globalVars.Put(entry.Name.Key) = entry.OverlayVariable;
            }
        }

        /// <summary>
        /// If this scope overlays <paramref name="name"/>, reports whether that
        /// overlay is a shadowing (lexical-fallback) one. The return value says
        /// whether the name is overlaid at all.
        /// </summary>
        public bool ContainsName(in KeyString name)
        {
            foreach (var entry in entries)
            {
                if (entry.Name.Key == name.Key)
                    return true;
            }

            return false;
        }

        // The overlaid bindings and the function-owned (shadowed) subset, so a closure created
        // inside a `with` can re-establish this lexical fallback when it is invoked later.
        public (JSVariable[] Variables, JSVariable[] Shadowed) SnapshotBindings()
        {
            var variables = new JSVariable[entries.Count];
            var shadowed = new List<JSVariable>();
            for (var i = 0; i < entries.Count; i++)
            {
                variables[i] = entries[i].OverlayVariable;
                if (entries[i].Shadowed)
                    shadowed.Add(entries[i].OverlayVariable);
            }

            return (variables, shadowed.Count == 0 ? Array.Empty<JSVariable>() : [.. shadowed]);
        }

        public bool TryGetOverlayShadowing(in KeyString name, out bool isShadowing)
        {
            foreach (var entry in entries)
            {
                if (entry.Name.Key == name.Key)
                {
                    isShadowing = entry.Shadowed;
                    return true;
                }
            }

            isShadowing = false;
            return false;
        }

        public void Dispose()
        {
            context.activeDirectEvalScopes.Remove(this);

            foreach (var entry in entries)
            {
                if (entry.HadPreviousVariable)
                {
                    // A shadowing overlay leaves the shadowed binding (and its
                    // property) exactly as it was: writes inside the `with` body
                    // went only to the inner variable and must not leak outward.
                    if (entry.Shadowed)
                    {
                        context.globalVars.Put(entry.Name.Key) = entry.PreviousVariable;
                        continue;
                    }

                    context.globalVars.Put(entry.Name.Key) = entry.PreviousVariable;

                    if (entry.HadOwnProperty)
                    {
                        // The name already had a live global-object property — its true
                        // store, which the eval read and wrote DIRECTLY. Leave it exactly
                        // as the eval left it. The captured binding's `Value` field can be
                        // a stale snapshot (a global var's binding field is not kept in
                        // sync when writes flow through its property), so writing it back
                        // here would corrupt the live value.
                        continue;
                    }

                    if (!ReferenceEquals(entry.PreviousVariable, entry.OverlayVariable))
                    {
                        // A transient overlay (an eval-introduced binding with no prior
                        // global property): propagate its value to the outer binding so
                        // later closures observe it, then drop the transient property.
                        if (entry.OverlayVariable.IsInitialized)
                            entry.PreviousVariable.Value = entry.OverlayVariable.Value;
                        context.Delete(entry.Name);
                    }

                    continue;
                }

                context.globalVars.RemoveAt(entry.Name.Key);

                // A shadowing overlay never created or mutated the global-object
                // property, so leave it untouched on teardown.
                if (entry.Shadowed)
                    continue;

                // When the name already had a live global-object property, that property
                // is its true store: the eval read, wrote, or deleted it directly, so leave
                // it exactly as the eval left it (mirroring the HadPreviousVariable branch
                // above). Restoring the pre-overlay value here would revert a legitimate
                // global mutation and resurrect a binding the eval explicitly deleted
                // (test262 staging/sm/eval/exhaustive-global-*). Only a property the overlay
                // itself transiently published (no prior property) is removed.
                if (!entry.HadOwnProperty)
                    context.Delete(entry.Name);
            }

            if (context.directEvalBindingNameScopes.Count > 0)
                context.directEvalBindingNameScopes.RemoveAt(context.directEvalBindingNameScopes.Count - 1);
            context.directEvalDepth--;
        }
    }

    /// <summary>
    /// The scopes the <c>with</c> statements of a generator or async body had open where it suspended. Its caller does not see
    /// them, and the body sees them again when it resumes, whoever resumes it.
    /// </summary>
    internal sealed class SuspendedBodyScopes
    {
        private readonly WithScope innermost;
        private readonly WithScope outermost;
        private readonly DirectEvalScope[] overlays;
        private readonly int otherEvalDepth;
        private readonly int frameDepth;

        private SuspendedBodyScopes(JSContext context, in BodyScopesBase below)
        {
            frameDepth = below.FrameDepth;
            if (!ReferenceEquals(context.withScope, below.With))
            {
                innermost = outermost = context.withScope;
                while (outermost.Previous != null && !ReferenceEquals(outermost.Previous, below.With))
                    outermost = outermost.Previous;

                context.withScope = below.With;
            }

            var active = context.activeDirectEvalScopes;
            overlays = active.Count > below.OverlayCount ? [.. active[below.OverlayCount..]] : [];
            for (var i = overlays.Length - 1; i >= 0; i--)
                overlays[i].Dispose();

            // An overlay without variables only counts towards the depth.
            otherEvalDepth = context.directEvalDepth - below.EvalDepth;
            context.directEvalDepth = below.EvalDepth;
        }

        /// <summary>Takes what the body pushed on top of <paramref name="below"/> off the context; null where it pushed nothing.</summary>
        internal static SuspendedBodyScopes Suspend(JSContext context, in BodyScopesBase below)
            => ReferenceEquals(context.withScope, below.With)
                && context.activeDirectEvalScopes.Count <= below.OverlayCount
                && context.directEvalDepth == below.EvalDepth
                    ? null
                    : new SuspendedBodyScopes(context, below);

        /// <summary>Puts the scopes back on top of what the context has now.</summary>
        internal void Resume(JSContext context)
        {
            context.directEvalDepth += otherEvalDepth;
            foreach (var overlay in overlays)
                overlay.Enter();

            if (innermost == null)
                return;

            var moved = context.Frames.Depth - frameDepth;
            for (var current = innermost; moved != 0 && current != null; current = ReferenceEquals(current, outermost) ? null : current.Previous)
                current.FrameDepth += moved;

            outermost.Previous = context.withScope;
            context.withScope = innermost;
        }
    }

    /// <summary>What a context has in place when a step of a generator or async body starts: what is not the body's own.</summary>
    internal readonly struct BodyScopesBase(JSContext context)
    {
        internal readonly WithScope With = context.withScope;
        internal readonly int OverlayCount = context.activeDirectEvalScopes.Count;
        internal readonly int EvalDepth = context.directEvalDepth;
        internal readonly int FrameDepth = context.Frames.Depth;
    }

    /// <summary>
    /// Overlays the enclosing scope's <paramref name="variables"/> so a direct
    /// eval body can resolve them. <paramref name="shadowedVariables"/> is the
    /// function-owned subset whose writes must stay local: a function-local
    /// binding that shadows a same-named program-level global must never leak its
    /// eval-body writes to that global or its global-object property. Program-level
    /// globals are resolvable through the normal dual-binding path and are not
    /// shadow-isolated.
    /// </summary>
    public IDisposable PushDirectEvalScope(JSVariable[] variables, JSVariable[] shadowedVariables = null)
        => new DirectEvalScope(this, variables, shadowedVariables);

    /// <summary>
    /// Pushes the lexical-environment fallback overlay for a `with` statement.
    /// <paramref name="variables"/> are all the in-scope bindings made resolvable
    /// inside the body; <paramref name="shadowedVariables"/> is the function-owned
    /// subset whose writes must stay local (never leaking to a same-named global
    /// or its property). Program-level globals are resolvable through the normal
    /// path and are not shadow-isolated.
    /// </summary>
    public IDisposable PushWithFallbackScope(JSVariable[] variables, JSVariable[] shadowedVariables)
        => new DirectEvalScope(this, variables, shadowedVariables, isWithFallback: true);

    /// <summary>
    /// Whether <paramref name="name"/> currently resolves through an active
    /// `with`-fallback overlay (the captured outer lexical environment). Such a
    /// binding is a declarative/global binding that `delete` must not remove.
    /// </summary>
    private bool IsWithFallbackOverlayBinding(in KeyString name)
    {
        for (var i = activeDirectEvalScopes.Count - 1; i >= 0; i--)
        {
            var scope = activeDirectEvalScopes[i];
            if (scope.ContainsName(name))
                return scope.IsWithFallback;
        }

        return false;
    }

    private sealed class DirectEvalActivationScope(JSContext context) : IDisposable
    {
        // Strictly nested with the eval it belongs to, so the innermost entry is always ours.
        public void Dispose() => context.directEvalActivationOwners.RemoveAt(context.directEvalActivationOwners.Count - 1);
    }

    internal IDisposable PushDirectEvalActivation(FrameToken owner)
    {
        if (owner.IsNone)
            return null;

        directEvalActivationOwners.Add(owner);
        return new DirectEvalActivationScope(this);
    }

    private bool TryGetCurrentDirectEvalActivationOwner(out FrameToken owner)
    {
        if (directEvalActivationOwners.Count > 0)
        {
            owner = directEvalActivationOwners[^1];
            return true;
        }

        owner = FrameToken.None;
        return false;
    }

    private sealed class DirectEvalSuperScope(JSContext context) : IDisposable
    {
        public void Dispose() => context.directEvalSuperValues.RemoveAt(context.directEvalSuperValues.Count - 1);
    }

    /// <summary>
    /// Makes the lexical [[HomeObject]] super reference of the enclosing
    /// method/initializer available to a direct eval body so that
    /// <c>super.x</c> inside the eval resolves correctly.
    /// </summary>
    public IDisposable PushDirectEvalSuper(JSValue superValue)
    {
        if (superValue == null)
            return null;

        directEvalSuperValues.Add(superValue);
        return new DirectEvalSuperScope(this);
    }

    /// <summary>The super reference visible to the direct eval currently being compiled/executed, or undefined.</summary>
    public JSValue DirectEvalSuper => directEvalSuperValues.Count == 0 ? JSUndefined.Value : directEvalSuperValues[^1];

    private readonly List<JSValue> directEvalNewTargetValues = [];
    private readonly List<bool> directEvalRejectsNewTargetValues = [];

    private sealed class DirectEvalNewTargetScope(JSContext context) : IDisposable
    {
        public void Dispose()
        {
            context.directEvalNewTargetValues.RemoveAt(context.directEvalNewTargetValues.Count - 1);
            context.directEvalRejectsNewTargetValues.RemoveAt(context.directEvalRejectsNewTargetValues.Count - 1);
        }
    }

    /// <summary>
    /// Threads the caller's <c>new.target</c> into a direct eval body so that
    /// <c>new.target</c> at the top level of the eval (PerformEval shares the
    /// caller's [[NewTarget]]) observes the enclosing function's new target
    /// rather than <c>undefined</c>. Pushed for every direct eval (even when the
    /// value is undefined) so a nested eval inherits the same new target.
    /// <paramref name="rejectsNewTarget"/> records whether <c>new.target</c> is an
    /// early SyntaxError at this eval's position (true in global code), so a nested
    /// direct eval inherits that legality instead of recomputing it from a scope
    /// chain that no longer reflects the enclosing ordinary function.
    /// </summary>
    public IDisposable PushDirectEvalNewTarget(JSValue newTarget, bool rejectsNewTarget)
    {
        directEvalNewTargetValues.Add(newTarget ?? JSUndefined.Value);
        directEvalRejectsNewTargetValues.Add(rejectsNewTarget);
        return new DirectEvalNewTargetScope(this);
    }

    /// <summary>The new.target visible to the direct eval currently being compiled/executed, or undefined.</summary>
    public JSValue DirectEvalNewTarget => directEvalNewTargetValues.Count == 0 ? JSUndefined.Value : directEvalNewTargetValues[^1];

    /// <summary>
    /// Whether <c>new.target</c> is an early SyntaxError at the position of the direct
    /// eval currently being compiled. Defaults to <c>true</c> (reject) when no eval is
    /// active so a stray nested eval errs on the conservative side.
    /// </summary>
    public bool DirectEvalRejectsNewTarget => directEvalRejectsNewTargetValues.Count == 0 || directEvalRejectsNewTargetValues[^1];

    /// <summary>Whether a super reference is available to the direct eval currently being compiled.</summary>
    public bool HasDirectEvalSuper => directEvalSuperValues.Count > 0;

    private readonly List<JSValue> directEvalSuperConstructorValues = [];
    private readonly List<JSVariable> directEvalThisBindingValues = [];
    // Beside each shared binding, whether the constructor that shares it is a derived class's (window W2 of milestone
    // SJL-14, row R24): a base class's constructor shares its own, initialised `this` too, so that its eval code reads that
    // binding and not an enclosing derived constructor's, and records that no super() is available there.
    private readonly List<bool> directEvalSuperCallInDerivedConstructorValues = [];
    // Beside each shared binding, the function that installs the derived class's fields and private methods on the object a
    // super() in the eval code binds (InitializeInstanceElements), or null where the class has none, or the constructor
    // holds no direct eval its compiler made the function for.
    private readonly List<JSValue> directEvalFieldInitializerValues = [];

    private sealed class DirectEvalSuperCallScope(JSContext context) : IDisposable
    {
        public void Dispose()
        {
            context.directEvalSuperConstructorValues.RemoveAt(context.directEvalSuperConstructorValues.Count - 1);
            context.directEvalThisBindingValues.RemoveAt(context.directEvalThisBindingValues.Count - 1);
            context.directEvalSuperCallInDerivedConstructorValues.RemoveAt(context.directEvalSuperCallInDerivedConstructorValues.Count - 1);
            context.directEvalFieldInitializerValues.RemoveAt(context.directEvalFieldInitializerValues.Count - 1);
        }
    }

    /// <summary>
    /// Shares the enclosing derived constructor's superclass constructor and its
    /// <c>this</c> binding with a direct eval body, so a <c>super(...)</c> inside the
    /// eval runs the superclass [[Construct]] and initializes the SAME <c>this</c>
    /// binding the constructor observes after the eval returns. Sharing the binding
    /// (not its value) also lets the eval read <c>this</c> lazily, so a derived
    /// constructor's pre-<c>super()</c> eval no longer throws when it merely contains
    /// the <c>super()</c> call rather than reading <c>this</c>.
    /// </summary>
    public IDisposable PushDirectEvalSuperCall(JSValue superConstructor, JSVariable thisBinding)
        => PushDirectEvalSuperCall(superConstructor, thisBinding, inDerivedConstructor: true);

    /// <summary>
    /// Shares a class constructor's <c>this</c> binding with a direct eval body, as the overload without
    /// <paramref name="inDerivedConstructor"/> does, and records whether that constructor is a derived class's (window W2
    /// of milestone SJL-14, row R24). A base class's constructor shares its binding so that the innermost shared binding is
    /// always the running constructor's: its eval code, and a nested eval in it, read its own <c>this</c>, not that of a
    /// derived constructor whose eval reached it through <c>super()</c>, and inherit no super-call grant.
    /// </summary>
    internal IDisposable PushDirectEvalSuperCall(JSValue superConstructor, JSVariable thisBinding, bool inDerivedConstructor)
        => PushDirectEvalSuperCall(superConstructor, thisBinding, inDerivedConstructor, fieldInitializer: null);

    /// <summary>
    /// Shares a class constructor's <c>this</c> binding with a direct eval body, as the overload without
    /// <paramref name="fieldInitializer"/> does, and the function a <c>super(...)</c> in the eval code calls on the object it
    /// binds to install the derived class's fields and private methods, right after the binding (ECMA-262 13.3.7.1, step 11).
    /// </summary>
    internal IDisposable PushDirectEvalSuperCall(JSValue superConstructor, JSVariable thisBinding, bool inDerivedConstructor, JSValue fieldInitializer)
    {
        if (thisBinding == null)
            return null;

        directEvalSuperConstructorValues.Add(superConstructor ?? JSUndefined.Value);
        directEvalThisBindingValues.Add(thisBinding);
        directEvalSuperCallInDerivedConstructorValues.Add(inDerivedConstructor);
        directEvalFieldInitializerValues.Add(fieldInitializer);
        return new DirectEvalSuperCallScope(this);
    }

    /// <summary>The superclass constructor a <c>super(...)</c> in the direct eval being compiled/executed targets.</summary>
    public JSValue DirectEvalSuperConstructor => directEvalSuperConstructorValues.Count == 0 ? JSUndefined.Value : directEvalSuperConstructorValues[^1];

    /// <summary>The derived constructor <c>this</c> binding shared with the direct eval being compiled/executed, or null.</summary>
    public JSVariable DirectEvalThisBinding => directEvalThisBindingValues.Count == 0 ? null : directEvalThisBindingValues[^1];

    /// <summary>
    /// The function a <c>super(...)</c> in the direct eval being executed calls on the object it binds, to install the
    /// derived class's fields and private methods; null when there is none.
    /// </summary>
    public JSValue DirectEvalFieldInitializer => directEvalFieldInitializerValues.Count == 0 ? null : directEvalFieldInitializerValues[^1];

    /// <summary>Whether a <c>super(...)</c> call is available to the direct eval currently being compiled.</summary>
    public bool HasDirectEvalSuperCall => directEvalThisBindingValues.Count > 0;

    /// <summary>
    /// Whether the innermost shared <c>this</c> binding is a derived class constructor's, so that a <c>super(...)</c> in
    /// the direct eval being compiled is allowed (window W2 of milestone SJL-14, row R24); false when none is shared.
    /// </summary>
    internal bool DirectEvalSuperCallInDerivedConstructor
        => directEvalSuperCallInDerivedConstructorValues.Count > 0 && directEvalSuperCallInDerivedConstructorValues[^1];

    // Where the compiler knows the variable the name stands for otherwise, outermostFunction is where the outermost function
    // between the two that holds a direct eval begins: what one further out introduced is hidden by that variable.
    internal bool TryResolveDirectEvalBinding(in KeyString name, out JSVariable variable, int outermostFunction = -1)
    {
        // Walked on every context-level name lookup, so the overwhelmingly common case — no
        // eval has introduced anything anywhere on the stack — is answered without a walk.
        if (!Frames.AnyDirectEvalBindings)
        {
            variable = null;
            return false;
        }

        // Where the code doing the lookup is written, taken from the innermost frame that has
        // a position of its own. Frames above it (a direct eval's body, and a nested eval's)
        // run at that same position; frames below it are consulted only if they lexically
        // enclose it, which is what makes this the scope chain rather than the call stack —
        // see CallFrameStack.IsLexicallyVisible.
        string code = null;
        var position = 0;
        var located = false;
        var capturedSearched = false;

        for (var i = Frames.Depth - 1; i >= 0; i--)
        {
            // Indirect eval code is global code (19.2.1.1): the frame it was called from, beneath its own, is no scope of
            // it. A closure it calls has a position, and so goes on to the frames around that.
            if (!located && indirectEvalDepths.Contains(i + 1))
                break;

            var visible = !located || Frames.IsLexicallyVisible(i, code, position);
            if (visible && outermostFunction > Frames.SpanStartOf(i))
                break;

            // An uninitialized EvalShadowVariable, whose name no eval has (yet) introduced, is looked through to the real
            // binding it forwards to.
            if (visible && Frames.TryGetDirectEvalBinding(i, name, out variable, located ? position : int.MaxValue))
                return true;

            // A frame in scope fixes where the walk continues from. One with no position of
            // its own — a script, or a direct eval's body — hands the question to the frame
            // beneath it: that is where its code was called from, and so where it is written.
            // A frame that is NOT in scope answers nothing and changes nothing; the walk keeps
            // looking for one that encloses the same code.
            if (visible)
                located = Frames.TryGetLexicalPosition(i, out code, out position);

            // Next outward from the running function's own frame are the environments it carries, which outlive the frames
            // of the functions that enclose it.
            if (located && !capturedSearched)
            {
                capturedSearched = true;
                // Outside a `with`, eval code's names are looked up by name alone, which cannot tell whether a variable of the
                // functions around the eval is inside such an environment or outside it; it keeps the variable.
                if ((i == Frames.Depth - 1 || !IsActiveEvalOverlayBinding(name))
                    && TryResolveCapturedEvalEnvironment(name, i, code, outermostFunction, out variable))
                {
                    return true;
                }
            }
        }

        variable = null;
        return false;
    }

    // A variable a direct eval introduced, in one of the environments the invocation of the function running in that frame
    // re-established (CapturedEvalEnvironment), innermost first. With an outermost function, only of the functions in its
    // source, `code`.
    private bool TryResolveCapturedEvalEnvironment(in KeyString name, int function, string code, int outermostFunction, out JSVariable variable)
    {
        for (var current = withScope; current != null; current = current.Previous)
        {
            if (current.HoldsIntroduced
                && current.IsCapturedBy(function)
                && (outermostFunction < 0 || (current.FunctionStart >= outermostFunction && ReferenceEquals(current.Code, code)))
                && BodyEvalBindings.TryGetIntroduced(current.EvalBindings, name, out variable))
            {
                return true;
            }
        }

        variable = null;
        return false;
    }

    // The variable an identifier names beyond the `with` objects that hide it (TryResolveWithObject): in eval code called inside
    // a `with`, and in the functions it creates, one around the call or one a direct eval introduced, whichever is the inner
    // one; else one a direct eval introduced.
    private bool TryResolveIdentifierVariable(in KeyString name, out JSVariable variable)
        => TryResolveEvalCodeVariable(name, out variable, out _) || TryResolveDirectEvalBinding(name, out variable);

    private bool TryResolveEvalCodeVariable(in KeyString name, out JSVariable variable, out bool isIntroduced)
    {
        variable = null;
        isIntroduced = false;
        if (!anyEvalCodeScopes || withScope == null)
            return false;

        var function = Frames.InnermostFunction(out var suspendable);
        var ownVariablesPassed = function < 0;
        for (var current = withScope; current != null; current = current.Previous)
        {
            if (!ownVariablesPassed && !current.IsPushedBy(function, suspendable))
            {
                ownVariablesPassed = true;
                if (!current.IsForEvalCode && Frames.TryGetDirectEvalBinding(function, name, out variable))
                {
                    isIntroduced = true;
                    return true;
                }
            }

            if (current.EvalBindings != null
                && current.IsCapturedBy(function)
                && BodyEvalBindings.TryGetIntroduced(current.EvalBindings, name, out variable))
            {
                isIntroduced = current.HoldsIntroduced;
                return true;
            }
        }

        variable = null;
        return false;
    }

    // The frame depth each running indirect eval started at: its code's frames are the ones from there up.
    private readonly List<int> indirectEvalDepths = [];

    private bool TryResolveCapturedDirectEvalBinding(in KeyString name, out JSVariable variable)
    {
        var captured = capturedDirectEvalScope;
        if (captured != null)
        {
            for (var i = captured.Length - 1; i >= 0; i--)
            {
                if (captured[i]?.TryGetValue(name.Key, out variable) == true
                    && variable is not EvalShadowVariable { IsInitialized: false })
                {
                    return true;
                }
            }
        }

        variable = null;
        return false;
    }

    // The captured direct-eval scope of the function currently executing, if it carries one.
    private Dictionary<uint, JSVariable>[] capturedDirectEvalScope;

    // The tables of the environments the running function closes over (CapturedEvalEnvironment), innermost first; null for none.
    private List<Dictionary<uint, JSVariable>> CarriedEvalEnvironments()
    {
        List<Dictionary<uint, JSVariable>> tables = null;
        var function = withScope == null ? -1 : Frames.InnermostFunction(out _);
        for (var current = withScope; function >= 0 && current != null; current = current.Previous)
        {
            if (!current.HoldsIntroduced || !current.IsCapturedBy(function))
                continue;

            for (var bindings = current.EvalBindings; bindings != null; bindings = BodyEvalBindings.OuterOf(bindings))
                (tables ??= []).Add(bindings);
        }

        return tables;
    }

    /// <summary>Snapshots the direct-eval bindings in scope, for a function to carry.</summary>
    public Dictionary<uint, JSVariable>[] CaptureDirectEvalBindings()
    {
        // The eval scope the RUNNING function carries is the lexical environment of every function
        // it creates, and it is the only trace of the eval left once the eval has returned. A
        // function the eval produced keeps working — it carries the snapshot — but a function
        // *that* function creates when it runs was, until this line, handed nothing:
        //
        //   f = eval("0,function(){ return function(){ return b; }; }");  f()()  // b is not defined
        //
        // The inner function is written inside the eval's scope exactly as the outer one is, so it
        // must carry the same bindings. Collected FIRST, so an inner scope's binding of the same
        // name overwrites it below. (google.com's bot-detection VM evaluates its opcode handlers
        // this way and builds a closure inside them on nearly every step, which is what made this
        // a "g is not defined" there.)
        var carried = capturedDirectEvalScope;

        // The caller's bindings reach a direct eval as an overlay on globalVars, installed for the
        // duration of the eval and withdrawn when it returns. That is why a closure the eval
        // creates loses them: nothing is wrong while the eval runs, and the names simply cease to
        // resolve afterwards. Capture the overlay's live JSVariables so the closure keeps them.
        if (activeDirectEvalScopes.Count == 0)
        {
            var fromFrames = Frames.CaptureDirectEvalBindings(CarriedEvalEnvironments());
            if (carried == null)
                return fromFrames;

            // Frame bindings are inner to the carried snapshot, so they come after it: the walk in
            // TryResolveCapturedDirectEvalBinding runs from the end and takes the first hit.
            return fromFrames == null ? carried : [.. carried, .. fromFrames];
        }

        var bindings = new Dictionary<uint, JSVariable>();
        if (carried != null)
        {
            foreach (var map in carried)
            {
                foreach (var pair in map)
                    bindings[pair.Key] = pair.Value;
            }
        }

        // Where the running function is a closure over eval environments, what they hold is further out than the overlay's
        // bindings: a name of both is the overlay's, as where eval code reads it itself (TryResolveDirectEvalBinding).
        if (CarriedEvalEnvironments() is { } environments)
        {
            for (var i = environments.Count - 1; i >= 0; i--)
            {
                foreach (var pair in environments[i])
                    bindings[pair.Key] = pair.Value;
            }
        }

        // Outermost first, so an inner scope's binding overwrites an outer one of the same name.
        for (var i = 0; i < activeDirectEvalScopes.Count; i++)
            activeDirectEvalScopes[i].CollectOverlayBindings(bindings);

        var framesToo = Frames.CaptureDirectEvalBindings();
        if (framesToo != null)
        {
            foreach (var map in framesToo)
            {
                foreach (var pair in map)
                    bindings[pair.Key] = pair.Value;
            }
        }

        return bindings.Count == 0 ? null : [bindings];
    }

    /// <summary>
    /// Re-establishes a captured direct-eval scope for the duration of a call, the way
    /// <see cref="PushWithScopes"/> re-establishes a captured `with` chain.
    /// </summary>
    public IDisposable PushDirectEvalBindings(Dictionary<uint, JSVariable>[] captured)
        => captured == null ? null : new CapturedDirectEvalScope(this, captured);

    private sealed class CapturedDirectEvalScope : IDisposable
    {
        private readonly JSContext context;
        private readonly Dictionary<uint, JSVariable>[] previous;

        public CapturedDirectEvalScope(JSContext context, Dictionary<uint, JSVariable>[] captured)
        {
            this.context = context;
            previous = context.capturedDirectEvalScope;
            context.capturedDirectEvalScope = captured;
        }

        public void Dispose() => context.capturedDirectEvalScope = previous;
    }

    /// <summary>
    /// Whether the binding currently overlaying <paramref name="name"/> in
    /// <see cref="globalVars"/> is a shadowing (lexical-fallback) overlay
    /// established by a `with` statement. Such overlays must be written through
    /// the overlay variable alone, never the shadowed global-object property.
    /// </summary>
    private bool IsShadowingOverlay(in KeyString name)
    {
        for (var i = activeDirectEvalScopes.Count - 1; i >= 0; i--)
        {
            if (activeDirectEvalScopes[i].TryGetOverlayShadowing(name, out var isShadowing))
                return isShadowing;
        }

        return false;
    }

    /// <summary>
    /// Temporarily suspends all active direct-eval scope overlays AND resets
    /// the direct-eval compilation/depth counters.  The returned IDisposable
    /// re-applies everything when disposed.  Used by indirect eval so that
    /// the evaluated code sees the true global environment (§19.2.1.1).
    /// </summary>
    public IDisposable SuspendDirectEvalOverlays()
    {
        if (activeDirectEvalScopes.Count == 0
            && directEvalCompilationDepth == 0
            && directEvalDepth == 0)
            return null;

        return new DirectEvalSuspension(this);
    }

    private sealed class DirectEvalSuspension : IDisposable
    {
        private readonly JSContext context;
        private readonly int savedCompilationDepth;
        private readonly int savedLocalVarDepth;
        private readonly int savedEvalDepth;
        private readonly string[][] savedPrivateNameScopes;
        private readonly string[][] savedBindingNameScopes;
        private readonly DirectEvalScope[] suspendedScopes;

        public DirectEvalSuspension(JSContext context)
        {
            this.context = context;

            // Save and reset compilation flags
            savedCompilationDepth = context.directEvalCompilationDepth;
            savedLocalVarDepth = context.directEvalLocalVarEnvironmentDepth;
            savedEvalDepth = context.directEvalDepth;
            savedPrivateNameScopes = context.directEvalPrivateNameScopes.ToArray();
            savedBindingNameScopes = context.directEvalBindingNameScopes.ToArray();
            context.directEvalCompilationDepth = 0;
            context.directEvalLocalVarEnvironmentDepth = 0;
            context.directEvalDepth = 0;
            context.directEvalPrivateNameScopes.Clear();
            context.directEvalBindingNameScopes.Clear();

            // Suspend all overlay scopes (innermost first)
            suspendedScopes = context.activeDirectEvalScopes.ToArray();
            for (int i = suspendedScopes.Length - 1; i >= 0; i--)
                suspendedScopes[i].Suspend();
        }

        public void Dispose()
        {
            // Resume overlay scopes (outermost first)
            for (int i = 0; i < suspendedScopes.Length; i++)
                suspendedScopes[i].Resume();

            // Restore compilation flags
            context.directEvalCompilationDepth = savedCompilationDepth;
            context.directEvalLocalVarEnvironmentDepth = savedLocalVarDepth;
            context.directEvalDepth = savedEvalDepth;
            context.directEvalPrivateNameScopes.Clear();
            context.directEvalPrivateNameScopes.AddRange(savedPrivateNameScopes);
            context.directEvalBindingNameScopes.Clear();
            context.directEvalBindingNameScopes.AddRange(savedBindingNameScopes);
        }
    }

    private sealed class DirectEvalCompilationScope(JSContext context, bool usesLocalVarEnvironment) : IDisposable
    {
        public void Dispose()
        {
            context.directEvalCompilationDepth--;
            if (context.directEvalPrivateNameScopes.Count > 0)
                context.directEvalPrivateNameScopes.RemoveAt(context.directEvalPrivateNameScopes.Count - 1);
            if (usesLocalVarEnvironment)
                context.directEvalLocalVarEnvironmentDepth--;
        }
    }

    public IDisposable PushDirectEvalCompilation(bool usesLocalVarEnvironment = false, string[] privateNamesInScope = null)
    {
        directEvalCompilationDepth++;
        directEvalPrivateNameScopes.Add(privateNamesInScope);
        if (usesLocalVarEnvironment)
            directEvalLocalVarEnvironmentDepth++;

        return new DirectEvalCompilationScope(this, usesLocalVarEnvironment);
    }

    public bool IsCompilingDirectEval => directEvalCompilationDepth > 0;

    // The direct-eval depth of the eval code DirectEvalSupport.Execute is compiling now; 0 at any other time.
    private int directEvalCodeDepth;

    /// <summary>
    /// The direct-eval nesting depth of the program being compiled now, the <c>d</c> by which the compiler's
    /// for-loop pass names its temporaries (Broiler.VM's JSD-0080, decision D22): while
    /// <c>DirectEvalSupport.Execute</c> compiles direct eval code, the depth it compiles that code at, which
    /// is one more than the depth the code that calls <c>eval</c> was compiled at; for every other
    /// compilation 0 - a script, a module, an indirect eval, a <c>Function</c> constructor's body, even one
    /// compiled while a direct eval runs. It is a compile-time depth, not a count of the evals running, so a
    /// function compiled in eval code names its own direct evals' temporaries one level deeper than its own,
    /// whenever it is called.
    /// </summary>
    internal int DirectEvalCodeDepth => directEvalCodeDepth;

    // Whether the eval code DirectEvalSupport.Execute is compiling now inherits its caller's strictness; false at any other time.
    private bool directEvalCodeIsStrict;

    /// <summary>
    /// Whether the direct eval code being compiled now is strict from its start because its caller is strict: the
    /// compiler passes it to the bridge as the library's forced strictness and compiles the code as strict code
    /// (window W2 of milestone SJL-14; decision D44, as Broiler.VM's JSD-0083 revised it). False for every other
    /// compilation. Until W2, <c>DirectEvalSupport.Execute</c> put a <c>"use strict";</c> directive before the code
    /// instead.
    /// </summary>
    internal bool DirectEvalCodeIsStrict => directEvalCodeIsStrict;

    // The caller's records and inherited flags of the eval code being compiled now, as the compiled call passed them;
    // null and 0 ("not described") at any other time (milestone SJL-15.5, commit 1).
    private string[] directEvalCallerScopes;
    private int directEvalInheritedContext;

    /// <summary>
    /// The caller's records of the eval code being compiled now (rows DE3, FF6; milestone SJL-15.5, commit 1), as the
    /// compiled direct eval passes them from its caller's semantic model, or the empty list of an indirect eval's code
    /// (<see cref="EvaluateIndirectEvalCode"/>); null for every other compilation, a compilation the eval code starts as
    /// it runs among them. The compiler gives them to the eval code's request; their encoding is the compiler's.
    /// </summary>
    internal string[] DirectEvalCallerScopes => directEvalCallerScopes;

    /// <summary>
    /// The inherited flags of the eval code being compiled now, as the compiled direct eval passes them from its caller's
    /// semantic model (bit 4 set, "described"), or an indirect eval's (described, every flag false); 0, "not described",
    /// for every other compilation, whose request then reads the flags the running direct eval pushed, as before.
    /// </summary>
    internal int DirectEvalInheritedContext => directEvalInheritedContext;

    // An indirect eval's code is global code: its context is described with every flag false (bit 4 alone, as the
    // compiler encodes it), and its caller's records are the empty list, not none (V046).
    private const int IndirectEvalInheritedContext = 16;

    /// <summary>
    /// Sets <see cref="DirectEvalCodeDepth"/> to <paramref name="depth"/>, <see cref="DirectEvalCodeIsStrict"/> to
    /// <paramref name="strict"/>, and the caller's records and inherited flags (<see cref="DirectEvalCallerScopes"/>,
    /// <see cref="DirectEvalInheritedContext"/>) to <paramref name="callerScopes"/> and <paramref name="inheritedContext"/>
    /// until the returned scope is disposed. <c>DirectEvalSupport.Execute</c> holds it around the compile of the eval code
    /// alone, not around its evaluation, so a compilation that code starts as it runs reads 0, false, null and 0.
    /// </summary>
    internal IDisposable CompileDirectEvalCodeAt(int depth, bool strict = false, string[] callerScopes = null, int inheritedContext = 0)
        => new DirectEvalCodeDepthScope(this, depth, strict, callerScopes, inheritedContext);

    private sealed class DirectEvalCodeDepthScope : IDisposable
    {
        private readonly JSContext context;
        private readonly int previous;
        private readonly bool previousStrict;
        private readonly string[] previousCallerScopes;
        private readonly int previousInheritedContext;

        public DirectEvalCodeDepthScope(JSContext context, int depth, bool strict, string[] callerScopes, int inheritedContext)
        {
            this.context = context;
            previous = context.directEvalCodeDepth;
            previousStrict = context.directEvalCodeIsStrict;
            previousCallerScopes = context.directEvalCallerScopes;
            previousInheritedContext = context.directEvalInheritedContext;
            context.directEvalCodeDepth = depth;
            context.directEvalCodeIsStrict = strict;
            context.directEvalCallerScopes = callerScopes;
            context.directEvalInheritedContext = inheritedContext;
        }

        public void Dispose()
        {
            context.directEvalCodeDepth = previous;
            context.directEvalCodeIsStrict = previousStrict;
            context.directEvalCallerScopes = previousCallerScopes;
            context.directEvalInheritedContext = previousInheritedContext;
        }
    }

    public bool UsesDirectEvalLocalVarEnvironment => directEvalLocalVarEnvironmentDepth > 0;
    public string[] DirectEvalPrivateNamesInScope => directEvalPrivateNameScopes.Count == 0 ? null : directEvalPrivateNameScopes[^1];
    public string[] DirectEvalBindingNamesInScope => directEvalBindingNameScopes.Count == 0 ? null : directEvalBindingNameScopes[^1];
    public string[] DirectEvalLexicalBindingNamesInScope => directEvalLexicalBindingNameScopes.Count == 0 ? null : directEvalLexicalBindingNameScopes[^1];

    private sealed class DirectEvalLexicalBindingScope(JSContext context, string[] names) : IDisposable
    {
        public void Dispose()
        {
            if (context.directEvalLexicalBindingNameScopes.Count > 0)
                context.directEvalLexicalBindingNameScopes.RemoveAt(context.directEvalLexicalBindingNameScopes.Count - 1);
        }
    }

    public IDisposable PushDirectEvalLexicalBindingNames(string[] names)
    {
        directEvalLexicalBindingNameScopes.Add(names);
        return new DirectEvalLexicalBindingScope(this, names);
    }

    // The simple CatchParameter names between the running direct eval and its variable
    // environment. B.3.5 lets the eval declare `var x` over such a parameter — the binding
    // is created in the variable environment, but every reference in the eval body still
    // resolves through the running LexicalEnvironment and reaches the catch parameter, so
    // the compiler must not bind those names statically. A scope is pushed for every direct
    // eval (empty when there are none) so the innermost scope is the running eval's.
    private readonly List<string[]> directEvalCatchParameterNameScopes = [];

    public string[] DirectEvalCatchParameterNamesInScope
        => directEvalCatchParameterNameScopes.Count == 0 ? null : directEvalCatchParameterNameScopes[^1];

    private sealed class DirectEvalCatchParameterScope(JSContext context) : IDisposable
    {
        public void Dispose()
        {
            if (context.directEvalCatchParameterNameScopes.Count > 0)
                context.directEvalCatchParameterNameScopes.RemoveAt(context.directEvalCatchParameterNameScopes.Count - 1);
        }
    }

    public IDisposable PushDirectEvalCatchParameterNames(string[] names)
    {
        directEvalCatchParameterNameScopes.Add(names ?? []);
        return new DirectEvalCatchParameterScope(this);
    }

    // The calling function's var-environment binding names for the running direct eval, so its var
    // declarations can reuse an existing function-local binding (EvalDeclarationInstantiation) rather
    // than create a shadowing overlay. A scope is pushed for every direct eval (empty when there are
    // none) so the innermost scope always corresponds to the currently executing eval.
    private readonly List<string[]> directEvalVarEnvNameScopes = [];

    private sealed class DirectEvalVarEnvNameScope(JSContext context) : IDisposable
    {
        public void Dispose()
        {
            if (context.directEvalVarEnvNameScopes.Count > 0)
                context.directEvalVarEnvNameScopes.RemoveAt(context.directEvalVarEnvNameScopes.Count - 1);
        }
    }

    public IDisposable PushDirectEvalVarEnvNames(string[] names) => PushDirectEvalVarEnvNames(names, sharesVarEnvironment: false);

    /// <param name="names">The names of the variable environment the call's own compilation holds.</param>
    /// <param name="sharesVarEnvironment">
    /// Whether the call stands in eval code outside any function: it then declares into the variable environment of the
    /// eval around it, whose names its compilation does not hold.
    /// </param>
    internal IDisposable PushDirectEvalVarEnvNames(string[] names, bool sharesVarEnvironment)
    {
        names ??= [];
        if (sharesVarEnvironment && directEvalVarEnvNameScopes.Count > 0 && directEvalVarEnvNameScopes[^1] is { Length: > 0 } outer)
            names = [.. names, .. outer];

        directEvalVarEnvNameScopes.Add(names);
        return new DirectEvalVarEnvNameScope(this);
    }

    /// <summary>
    /// Registers a top-level script <c>let</c>/<c>const</c>/class binding into the global lexical
    /// environment: it becomes resolvable by name (including from a later indirect eval, which
    /// evaluates in the global environment) but, unlike a <c>var</c>, never becomes a property of
    /// the global object. The binding may still be in its temporal dead zone, in which case reads
    /// through it throw until the declaration initializes it. Eval programs scope their own lexical
    /// bindings to the eval, so only the top-level script publishes here.
    /// </summary>
    public void DeclareGlobalLexical(JSVariable variable)
    {
        if (variable == null || variable.Name.IsEmpty)
            return;

        KeyString name = variable.Name;
        variable.IsGlobalLexical = true;
        globalVars.Put(name.Key) = variable;
    }

    /// <summary>
    /// EvalDeclarationInstantiation early error: a <c>var</c> or function declared by a direct
    /// eval whose variable environment is the global environment may not share a name with an
    /// existing global lexical (<c>let</c>/<c>const</c>/class) binding. <see cref="Register"/>
    /// enforces this on the ordinary global-var registration path, but a name the eval body also
    /// treats as a captured lexical skips that registration (it resolves to the lexical), so the
    /// compiler emits this equivalent check for those names and it lands here.
    /// </summary>
    public JSValue EnsureNoGlobalLexicalConflictForEvalVar(in KeyString name)
    {
        if (globalVars.TryGetValue(name.Key, out var existing) && existing.IsGlobalLexical)
            JSException.ThrowSyntaxError($"Identifier '{name}' has already been declared");

        return JSUndefined.Value;
    }

    public JSValue Register(JSVariable variable)
    {
        KeyString name = variable.Name;
        // EvalDeclarationInstantiation: a global `var` declared by an eval may not collide
        // with an existing global lexical (let/const/class) binding — that is a SyntaxError.
        // A script's own `var` hoists before its lexicals are declared, so this only fires
        // across compilations (e.g. `let x; (0,eval)('var x;')`).
        if (!variable.IsGlobalLexical
            && globalVars.TryGetValue(name.Key, out var existingLexical)
            && existingLexical.IsGlobalLexical
            && !ReferenceEquals(existingLexical, variable))
            JSException.ThrowSyntaxError($"Identifier '{name}' has already been declared");
        // Skip an uninitialized parameter-eval shadow: a captured-binding publish must
        // not initialize it. The eval's own var declaration reuses the shadow as its
        // local storage via GetOrCreateDirectEvalLocalBinding instead.
        if (TryResolveDirectEvalBinding(name, out var directEvalBinding))
        {
            directEvalBinding.Value = variable.Value;
            return JSUndefined.Value;
        }
        if (directEvalLocalVarEnvironmentDepth > 0
            && TryGetCurrentDirectEvalActivationOwner(out var activationOwner))
        {
            Frames.RegisterDirectEvalBinding(in activationOwner, variable);
            return JSUndefined.Value;
        }

        var v = variable.Value;

        var hasOwnProperty = !GetInternalProperty(name, false).IsEmpty;
        var hadExistingVariable = globalVars.TryGetValue(name.Key, out var existingVariable);

        if (!hasOwnProperty)
        {
            if (!IsExtensible())
                throw JSEngine.NewTypeError($"Cannot define global variable {name} on a non-extensible global object");

            FastAddValue(
                name,
                v,
                (directEvalDepth > 0 || directEvalCompilationDepth > 0) && !hadExistingVariable
                    ? JSPropertyAttributes.EnumerableConfigurableValue
                    : JSPropertyAttributes.Value | JSPropertyAttributes.Enumerable);

            if (hadExistingVariable && !ReferenceEquals(existingVariable, variable))
                existingVariable.Value = v;
        }
        // When the global object already has the property, CreateGlobalVarBinding is a
        // no-op: it must neither rewrite the value (which would clobber a data property or
        // fire an accessor) nor otherwise touch it. The var's name is still tracked via
        // globalVars below. (test262 staging/sm/global/bug-320887)

        if ((directEvalDepth <= 0 || hadExistingVariable)
            && (!hadExistingVariable || ReferenceEquals(existingVariable, variable)))
            globalVars.Put(name.Key) = variable;
        return v;
    }

    public JSValue DeclareGlobalFunction(in KeyString name, JSValue value)
    {
        // CreateGlobalFunctionBinding creates the property with [[Configurable]]: D,
        // where D (deletable) is false for a top-level FunctionDeclaration of a script
        // and true only when the declaration is introduced by direct eval. So a script
        // `function f(){}` is non-configurable (delete f === false), like `var`.
        var functionAttributes = (directEvalDepth > 0 || directEvalCompilationDepth > 0)
            ? JSPropertyAttributes.EnumerableConfigurableValue
            : JSPropertyAttributes.Value | JSPropertyAttributes.Enumerable;

        var property = GetInternalProperty(name, false);
        if (property.IsEmpty)
        {
            if (!IsExtensible())
                throw JSEngine.NewTypeError($"Cannot define global function {name}");

            FastAddValue(name, value, functionAttributes);
            SyncGlobalVariable(name, value);
            return value;
        }

        if (property.IsConfigurable)
        {
            FastAddValue(name, value, functionAttributes);
            SyncGlobalVariable(name, value);
            return value;
        }

        if (!property.IsProperty && !property.IsReadOnly && property.IsEnumerable)
        {
            this[name] = value;
            return value;
        }

        throw JSEngine.NewTypeError($"Cannot define global function {name}");
    }

    // Annex B block-level function hoisting at global scope (B.3.3.3) uses
    // CreateGlobalVarBinding followed by SetMutableBinding, NOT
    // CreateGlobalFunctionBinding. The difference matters when a property of this
    // name already exists on the global object: CreateGlobalVarBinding does not
    // redefine an existing property, so its descriptor (e.g. a non-enumerable
    // binding) must be preserved and only its value updated. A fresh enumerable,
    // configurable var binding is created only when no such property exists yet.
    public JSValue DeclareGlobalAnnexBFunction(in KeyString name, JSValue value)
    {
        // Eval code gets no Annex B binding of a name a script's `let`, `const` or class has (B.3.2.3).
        if (globalVars.TryGetValue(name.Key, out var existing) && existing.IsGlobalLexical)
            return value;

        var property = GetInternalProperty(name, false);
        if (property.IsEmpty)
        {
            if (!IsExtensible())
                throw JSEngine.NewTypeError($"Cannot define global function {name}");

            FastAddValue(name, value, JSPropertyAttributes.EnumerableConfigurableValue);
            SyncGlobalVariable(name, value);
            return value;
        }

        // Existing property: SetMutableBinding semantics (non-strict Set) updates
        // the value while leaving enumerable/configurable/writable untouched.
        this[name] = value;
        return value;
    }

    /// <summary>
    /// <c>varEnv.SetMutableBinding(name, value, false)</c> for a direct eval running in a function's
    /// local variable environment: updates the existing binding, and RE-CREATES one that a `delete`
    /// inside the same eval body removed — a Declarative Environment Record's SetMutableBinding with
    /// S = false performs CreateMutableBinding(N, true) + InitializeBinding(N, V) when the binding is
    /// gone. Assigning the compile-time cell instead wrote into a JSVariable that DeleteIdentifier
    /// had already torn down and unregistered, so the enclosing function's own read of the name threw
    /// (test262 staging/sm/lexical-environment/block-scoped-functions-annex-b-eval).
    /// </summary>
    public JSValue SetDirectEvalVarBinding(in KeyString name, JSValue value)
    {
        if (TryGetDirectEvalVarBinding(name, out var binding))
        {
            binding.Value = value;
            return value;
        }

        // The binding is gone — the eval's own `delete F` removed it from the frame's table and
        // tore the cell down. SetMutableBinding with S = false re-creates it (CreateMutableBinding
        // + InitializeBinding), so publish a live one under the name again; without it the
        // enclosing function's read of F threw "F is not defined" even though the block-level
        // declaration had just run (test262
        // staging/sm/lexical-environment/block-scoped-functions-annex-b-eval).
        if (directEvalLocalVarEnvironmentDepth > 0 && TryGetCurrentDirectEvalActivationOwner(out var owner))
            Frames.RegisterDirectEvalBinding(in owner, new JSVariable(value, name.Value));

        return value;
    }

    // The binding of a name in the variable environment the running direct eval declares into, and in no other: the calling
    // function's own parameter or var, else what an eval has made in its frame, the function's eval shadow included (an
    // uninitialised one is the place an eval's declaration of the name goes). A name bound only around that function, by
    // its declaration or by an eval of its own, is not found: EvalDeclarationInstantiation asks varEnv.HasBinding.
    private bool TryGetDirectEvalVarBinding(in KeyString name, out JSVariable binding)
    {
        if (IsImmediateEvalVarEnvName(name) && globalVars.TryGetValue(name.Key, out binding) && !binding.IsDeleted)
            return true;

        if (TryGetCurrentDirectEvalActivationOwner(out var owner) && Frames.TryGetDirectEvalBinding(in owner, name, out binding))
            return !binding.IsDeleted;

        binding = null;
        return false;
    }

    // Keep any registered global variable slot in sync with the global-object
    // property so identifier resolution (which consults globalVars first) does
    // not observe a stale binding when a global function declaration replaces an
    // earlier hoisted instance. Mirrors the indexer setter and
    // SetOwnPropertyValue behaviour.
    private void SyncGlobalVariable(in KeyString name, JSValue value)
    {
        if (globalVars.TryGetValue(name.Key, out var jsv))
            jsv.Value = value;
    }

    internal JSVariable RegisterDirectEvalVariable(JSVariable variable)
    {
        Register(variable);
        return variable;
    }

    /// <summary>
    /// EvalDeclarationInstantiation's binding of a name a direct eval declares, as a <c>var</c>, a function or an Annex B
    /// block function, in a function's variable environment: the one that environment has already, whose value stays, or a
    /// new one holding <paramref name="fallback"/>. Where the function has an eval shadow for the name, the shadow is the
    /// place of the new one, so that the function and its closures, compiled against the shadow, see it.
    /// </summary>
    public JSVariable GetOrCreateDirectEvalLocalBinding(in KeyString name, JSValue fallback)
    {
        if (TryGetDirectEvalVarBinding(name, out var existing))
        {
            // An uninitialised shadow forwards to the binding around the function; initialising it makes the function's own.
            if (existing is EvalShadowVariable { IsInitialized: false })
                existing.Value = fallback;

            return existing;
        }

        var variable = new JSVariable(fallback, name.Value);
        if (directEvalLocalVarEnvironmentDepth > 0 && TryGetCurrentDirectEvalActivationOwner(out var owner))
            Frames.RegisterDirectEvalBinding(in owner, variable);

        return variable;
    }

    /// <summary>
    /// Declares a direct eval's top-level <c>var</c> whose name one of the caller's simple
    /// CatchParameters shadows (B.3.5), and returns the storage the eval body must compile
    /// against — the catch parameter's own binding.
    /// </summary>
    /// <remarks>
    /// Both halves are needed and they are different bindings. EvalDeclarationInstantiation
    /// creates the var in the VariableEnvironment, which is what the name means once the catch
    /// block is left; but a reference inside the eval resolves through the running
    /// LexicalEnvironment, and the catch environment sits between the two. Resolution here is
    /// per-frame rather than a nested environment chain, so once the var is registered a lookup
    /// by name finds it and not the parameter — which is why the parameter is taken from the
    /// captured direct-eval scope instead. If nothing shadows the name after all, the declared
    /// binding is its own storage, exactly as for any other eval var.
    /// </remarks>
    public JSVariable DeclareDirectEvalCatchShadowedVar(in KeyString name, bool localVarEnvironment)
    {
        // Read before declaring: the caller's bindings reach the eval as an overlay on
        // globalVars, and the declaration below may replace the entry this needs.
        var hasShadowing = TryResolveDirectEvalOverlayBinding(name, out var shadowing);

        JSVariable declared;
        if (localVarEnvironment)
        {
            declared = GetOrCreateDirectEvalLocalBinding(name, JSUndefined.Value);
        }
        else
        {
            declared = new JSVariable(JSUndefined.Value, name.Value);
            Register(declared);
        }

        return hasShadowing ? shadowing : declared;
    }

    // The binding the running direct eval's captured-scope overlay currently holds for
    // <paramref name="name"/> — the caller's own storage for it, not a same-named global.
    private bool TryResolveDirectEvalOverlayBinding(in KeyString name, out JSVariable variable)
    {
        for (var i = activeDirectEvalScopes.Count - 1; i >= 0; i--)
        {
            if (activeDirectEvalScopes[i].ContainsName(name))
                return globalVars.TryGetValue(name.Key, out variable);
        }

        variable = null;
        return false;
    }

    // Only the innermost (current) direct eval's var-env names apply: a var the running eval declares
    // belongs to its own calling function's var environment, not an enclosing eval's. A scope is
    // pushed for every direct eval (possibly empty), so the top always corresponds to this eval. One that eval
    // code itself calls has the names of the eval around it too: they declare into the same environment.
    private bool IsImmediateEvalVarEnvName(in KeyString name)
        => directEvalVarEnvNameScopes.Count > 0
           && directEvalVarEnvNameScopes[^1] is { } names
           && Array.IndexOf(names, name.ToString()) >= 0;

    // The global object's own property, which a name a direct eval introduced in a running function does not hide: that name
    // is looked up by ResolveIdentifier and AssignIdentifier. A script's `var` keeps a copy of the value in globalVars; a
    // `let`, `const` or class there is a binding of its own, which a property of its name does not reach.
    public override JSValue this[KeyString name]
    {
        get => base[name];
        set
        {
            base[name] = value;
            if (globalVars.TryGetValue(name.Key, out var jsv) && !jsv.IsGlobalLexical)
                jsv.Value = value;
        }
    }

    internal JSValue GetOwnPropertyValue(in KeyString name) => base[name];

    internal void SetOwnPropertyValue(in KeyString name, JSValue value)
    {
        base[name] = value;
        if (globalVars.TryGetValue(name.Key, out var jsv))
            jsv.Value = value;
    }

    public IDisposable PushWithScope(JSValue value)
    {
        value.RequireObjectCoercible();
        var @object = value as JSObject
            ?? CreatePrimitiveObject(value) as JSObject
            ?? throw new InvalidOperationException("CreatePrimitiveObject returned a non-object value.");
        return new WithScope(this, @object);
    }

    public IDisposable SuspendWithScopes() => withScope == null ? null : new SuspendedWithScope(this);

    public JSObject[] CaptureWithScopes()
    {
        if (withScope == null)
            return [];

        var scopes = new List<JSObject>();
        for (var current = withScope; current != null; current = current.Previous)
        {
            if (current.Object != null)
                scopes.Add(current.Object);
        }

        scopes.Reverse();
        return [.. scopes];
    }

    public IDisposable PushWithScopes(JSObject[] values)
    {
        if (values == null || values.Length == 0)
            return null;

        return new CompositeWithScope(this, values, null);
    }

    /// <summary>
    /// Snapshots the scopes a function being created closes over where it stands inside a <c>with</c>, or holds one, and
    /// inside a function that holds a sloppy direct eval: the <c>with</c> objects, outermost first, and between them the
    /// environments such evals add variables to.
    /// </summary>
    /// <param name="insideWith">
    /// Whether the function is written inside a <c>with</c>, which then captures the whole running chain, as
    /// <see cref="CaptureWithScopes()"/> does; otherwise only what encloses the function creating it is captured, since a
    /// context that is not a script host's leaves a caller's <c>with</c> objects on the chain.
    /// </param>
    internal (JSObject[] WithObjects, CapturedEvalEnvironment[] EvalEnvironments) CaptureWithAndEvalScopes(bool insideWith)
    {
        var (withObjects, environments) = CollectWithAndEvalScopes(Frames.InnermostFunction(out var suspendable), suspendable, insideWith);
        withObjects.Reverse();
        environments.Reverse();
        for (var i = 0; i < environments.Count; i++)
            environments[i] = environments[i] with { OuterWithObjects = withObjects.Count - environments[i].OuterWithObjects };

        return ([.. withObjects], environments.Count == 0 ? null : [.. environments]);
    }

    // The scopes around code running in that function, innermost first, each environment at the number of `with` objects
    // inside it.
    private (List<JSObject> WithObjects, List<CapturedEvalEnvironment> Environments) CollectWithAndEvalScopes(int function, CallStackItem suspendable, bool insideWith)
    {
        var withObjects = new List<JSObject>();
        var environments = new List<CapturedEvalEnvironment>();
        var ownAdded = function < 0;
        for (var current = withScope; current != null; current = current.Previous)
        {
            var isOwn = function < 0 || current.IsPushedBy(function, suspendable);
            if (!isOwn && !ownAdded)
            {
                ownAdded = true;
                if (!current.IsForEvalCode)
                    environments.Add(Frames.EvalEnvironmentOf(function, withObjects.Count));
            }

            var isLexical = isOwn || current.IsCapturedBy(function);
            if (current.EvalBindings != null)
            {
                if (isLexical)
                    environments.Add(new CapturedEvalEnvironment(withObjects.Count, current.Code, current.FunctionStart, current.EvalBindings));
            }
            else if (insideWith || isLexical)
            {
                withObjects.Add(current.Object);
            }
        }

        if (!ownAdded)
            environments.Add(Frames.EvalEnvironmentOf(function, withObjects.Count));

        return (withObjects, environments);
    }

    /// <summary>
    /// Puts eval code a direct eval is about to run into the scopes around the call, in their order: the <c>with</c> objects,
    /// the variables of the functions and blocks around the call, and the environments direct evals add variables to. Its
    /// names, and those of the functions it creates, are looked up in them one by one. Null where the call is in neither a
    /// <c>with</c> nor other eval code, and the names are looked up by name alone.
    /// </summary>
    /// <param name="variables">The variables visible at the call, innermost first.</param>
    /// <param name="positions">
    /// Two numbers for each variable: how many <c>with</c> objects lie between the call and the variable, or -1 for a variable
    /// left out, which nothing on the chain is outside of; and where the outermost function between the two begins in its
    /// source, or <see cref="int.MaxValue"/> for none. Null where the call is written inside no <c>with</c> statement and not
    /// in eval code.
    /// </param>
    internal IDisposable PushEvalCodeScopes(JSVariable[] variables, int[] positions)
    {
        if (withScope == null && positions == null)
            return null;

        var function = Frames.InnermostFunction(out var suspendable);
        var (withObjects, environments) = CollectWithAndEvalScopes(function, suspendable, insideWith: positions != null);
        if (positions != null)
        {
            anyEvalCodeScopes = true;
            return new EvalCodeScopes(this, function, withObjects, AddVariables(environments, variables, positions, function));
        }

        // In a context that is not a script host's, a caller's `with` objects may be on the chain. They are not around a call
        // written outside every `with`, and its eval code does not see them.
        return withObjects.Count != 0 || IsEvalCodeInsideWith ? new EvalCodeScopes(this, function, withObjects, environments) : null;
    }

    // The environments with the variables at their places among them. Both lists go from the innermost out.
    private List<CapturedEvalEnvironment> AddVariables(List<CapturedEvalEnvironment> environments, JSVariable[] variables, int[] positions, int function)
    {
        string code = null;
        if (function >= 0)
            Frames.TryGetLexicalPosition(function, out code, out _);

        var merged = new List<CapturedEvalEnvironment>();
        Dictionary<uint, JSVariable> group = null;
        var groupWithObjects = 0;
        var next = 0;
        for (var i = 0; i < variables.Length; i++)
        {
            var withObjects = positions[2 * i];
            if (variables[i] == null || withObjects < 0)
                continue;

            // The variable goes after the environments of the functions between it and the call. Those are in its own source:
            // an environment of another one is around the whole of this source.
            var outermostFunction = positions[2 * i + 1];
            while (next < environments.Count
                && (environments[next].OuterWithObjects < withObjects
                    || (environments[next].OuterWithObjects == withObjects
                        && environments[next].FunctionStart >= outermostFunction
                        && ReferenceEquals(environments[next].Code, code))))
            {
                merged.Add(environments[next++]);
                group = null;
            }

            if (group == null || groupWithObjects != withObjects)
            {
                group = [];
                groupWithObjects = withObjects;
                merged.Add(new CapturedEvalEnvironment(withObjects, null, 0, group));
            }

            KeyString name = variables[i].Name;
            group.TryAdd(name.Key, variables[i]);
        }

        merged.AddRange(environments[next..]);
        return merged;
    }

    /// <summary>Whether a <c>with</c> object is on the chain: for eval code compiled now, one around the direct eval call.</summary>
    internal bool IsEvalCodeInsideWith
    {
        get
        {
            for (var current = withScope; current != null; current = current.Previous)
            {
                if (current.Object != null)
                    return true;
            }

            return false;
        }
    }

    // The scopes of eval code, in place of the chain its call finds.
    private sealed class EvalCodeScopes : IDisposable
    {
        private readonly JSContext context;
        private readonly WithScope previous;

        public EvalCodeScopes(JSContext context, int function, List<JSObject> withObjects, List<CapturedEvalEnvironment> environments)
        {
            this.context = context;
            previous = context.withScope;
            context.withScope = null;
            var next = environments.Count - 1;
            for (var i = withObjects.Count; i >= 0; i--)
            {
                for (; next >= 0 && environments[next].OuterWithObjects == i; next--)
                    _ = new WithScope(context, environments[next]) { FrameDepth = function, IsForEvalCode = true };

                if (i > 0)
                    _ = new WithScope(context, withObjects[i - 1], isCaptured: true) { FrameDepth = function, IsForEvalCode = true };
            }
        }

        public void Dispose() => context.withScope = previous;
    }

    /// <summary>Re-establishes what <see cref="CaptureWithAndEvalScopes"/> captured for the duration of a call.</summary>
    internal IDisposable PushWithScopes(JSObject[] values, CapturedEvalEnvironment[] evalEnvironments)
        => evalEnvironments == null ? PushWithScopes(values) : new CompositeWithScope(this, values ?? [], evalEnvironments);

    // Snapshots the active `with`-fallback lexical overlays (outermost first) so a closure created
    // inside a `with` can re-establish them when invoked. They let a name that the with-object
    // lacks — or that @@unscopables blocks — fall through to the enclosing lexical binding (e.g. a
    // parameter), which would otherwise be unreachable once the `with` body has exited.
    public (JSVariable[] Variables, JSVariable[] Shadowed)[] CaptureWithFallbackScopes()
    {
        List<(JSVariable[], JSVariable[])> captured = null;
        foreach (var scope in activeDirectEvalScopes)
        {
            if (!scope.IsWithFallback)
                continue;

            (captured ??= []).Add(scope.SnapshotBindings());
        }

        return captured?.ToArray();
    }

    public IDisposable PushWithFallbackScopes((JSVariable[] Variables, JSVariable[] Shadowed)[] captured)
    {
        if (captured == null || captured.Length == 0)
            return null;

        var scopes = new IDisposable[captured.Length];
        for (var i = 0; i < captured.Length; i++)
            scopes[i] = PushWithFallbackScope(captured[i].Variables, captured[i].Shadowed);

        return new CompositeDisposable(scopes);
    }

    private sealed class CompositeDisposable(IDisposable[] scopes) : IDisposable
    {
        public void Dispose()
        {
            for (var i = scopes.Length - 1; i >= 0; i--)
                scopes[i]?.Dispose();
        }
    }

    private sealed class CompositeWithScope : IDisposable
    {
        private readonly IDisposable[] scopes;

        public CompositeWithScope(JSContext context, JSObject[] values, CapturedEvalEnvironment[] evalEnvironments)
        {
            scopes = new IDisposable[values.Length + (evalEnvironments?.Length ?? 0)];
            var count = 0;
            var next = 0;
            for (var i = 0; i <= values.Length; i++)
            {
                for (; next < evalEnvironments?.Length && evalEnvironments[next].OuterWithObjects == i; next++)
                    scopes[count++] = new WithScope(context, evalEnvironments[next]);

                if (i < values.Length)
                    scopes[count++] = new WithScope(context, values[i], isCaptured: true);
            }
        }

        public void Dispose()
        {
            for (var i = scopes.Length - 1; i >= 0; i--)
                scopes[i]?.Dispose();
        }
    }

    private bool TryResolveWithObject(in KeyString name, out JSObject @object, int withCount = int.MaxValue)
    {
        @object = null;
        if (withScope == null)
            return false;

        // The running function's own variables lie between the `with` objects its body pushed and those it was created
        // inside, so a name a direct eval introduced there hides a property of the latter; and so does one introduced in an
        // enclosing function, for the `with` objects outside that function. Eval code and the functions it creates also look
        // up the variables around the eval by name, and find those among the scopes too (PushEvalCodeScopes).
        CallStackItem suspendable = null;
        var function = Frames.AnyDirectEvalBindings || anyEvalCodeScopes ? Frames.InnermostFunction(out suspendable) : -1;
        var ownVariablesPassed = function < 0;
        var propertyKey = name.ToJSValue();
        for (var current = withScope; current != null && withCount > 0; current = current.Previous)
        {
            if (!ownVariablesPassed && !current.IsPushedBy(function, suspendable))
            {
                ownVariablesPassed = true;
                if (!current.IsForEvalCode && Frames.TryGetDirectEvalBinding(function, name, out _))
                    return false;
            }

            if (current.EvalBindings != null)
            {
                if (current.IsCapturedBy(function) && BodyEvalBindings.TryGetIntroduced(current.EvalBindings, name, out _))
                    return false;

                continue;
            }

            // In a context that is not a script host's, a caller's `with` objects are asked too. A function eval code made
            // carries what the eval introduced, which hides those outside the function that ran it.
            if (function >= 0
                && capturedDirectEvalScope != null
                && !current.IsPushedBy(function, suspendable)
                && !current.IsCapturedBy(function)
                && TryResolveCapturedDirectEvalBinding(name, out var carried)
                && Frames.IsIntroducedFrom(current.FrameDepth, name, carried))
            {
                return false;
            }

            withCount--;
            if (!current.Object.HasProperty(propertyKey).BooleanValue)
                continue;

            // %Symbol.unscopables% is read from the intrinsic %Symbol%: the global `Symbol`
            // binding may have been replaced or deleted by guest code.
            var unscopablesSymbol = ((JSValue)GetIntrinsicConstructor(KeyStrings.Symbol) ?? this[KeyStrings.Symbol])[UnscopablesKey];
            var unscopables = unscopablesSymbol.IsUndefined
                ? UndefinedValue
                : current.Object[unscopablesSymbol];
            if (unscopables is JSObject unscopablesObject
                && unscopablesObject[propertyKey].BooleanValue)
            {
                continue;
            }

            // HasBinding stops here (spec: it does not re-probe the binding object after
            // the @@unscopables check). If user code run by the @@unscopables lookup deleted
            // the binding, the caller's own HasProperty re-check — mirroring GetBindingValue /
            // SetMutableBinding — observes that, so this resolver must not fire an extra `has`
            // trap (test262 with/has-binding-call-with-proxy-env and the idref-with-proxy-env
            // get/set sequences).
            @object = current.Object;
            return true;
        }

        return false;
    }

    // Whether <paramref name="name"/> names a function-OWNED binding overlaid by a
    // direct eval — a local of the function the eval is running in (the "shadowed"
    // subset, PushDirectEvalScope). Such a binding is lexically INNER to any
    // closure-captured `with` object that function carries, so it must win over one. A
    // merely-visible outer/global binding (Shadowed = false, e.g. a program-level
    // `var`) is OUTER to the captured `with` and must NOT win — distinguishing the two
    // is exactly what keeps `directWith` (inner `var a` beats the with-object) separate
    // from a no-local closure that reads the with-object's property.
    private bool IsActiveEvalOverlayBinding(in KeyString name)
    {
        for (var i = activeDirectEvalScopes.Count - 1; i >= 0; i--)
        {
            var scope = activeDirectEvalScopes[i];
            // A `with`-fallback overlay is the closure's OUTER lexical environment
            // (re-established at invocation), which is itself outer to a captured `with`
            // — so a name it carries must not steal the with-object's binding (e.g.
            // `function make_adder(x){ with({x:9000}) return y => x + y; }` must read the
            // with-object's x, not the param). Only the eval's OWN overlay names the
            // running function's locals.
            if (scope.IsWithFallback)
                continue;

            if (scope.TryGetOverlayShadowing(name, out var isShadowing))
                return isShadowing;
        }

        return false;
    }

    public JSObject ResolveWithObject(in KeyString name)
        => TryResolveWithObject(name, out var withObject) ? withObject : null;

    /// <summary>
    /// <see cref="ResolveWithObject(in KeyString)"/> for a name whose variable the compiler knows: only the
    /// <paramref name="withCount"/> innermost <c>with</c> objects lie between the reference and the variable, so the name
    /// hides a property of every other.
    /// </summary>
    public JSObject ResolveWithObject(in KeyString name, int withCount)
        => TryResolveWithObject(name, out var withObject, withCount) ? withObject : null;

    public JSValue ResolveIdentifier(in KeyString name) => ResolveIdentifier(name, strict: false);

    // Strict-reference variant. A `with` statement is sloppy-only, but a *strict* function
    // nested inside one (and invoked while the `with` scope is active) closes over the with-object
    // environment, so its reads resolve through it with strictness flag S = true.
    public JSValue ResolveIdentifierStrict(in KeyString name) => ResolveIdentifier(name, strict: true);

    private JSValue ResolveIdentifier(in KeyString name, bool strict)
    {
        if (TryResolveWithObject(name, out var withObject))
        {
            // §9.1.1.2.6 GetBindingValue for an object Environment Record: HasBinding
            // (TryResolveWithObject) already claimed this `with` object owns the name,
            // but its @@unscopables getter / `has` trap may have deleted the property in
            // the meantime. GetBindingValue re-probes: when the property is gone a strict
            // reference (S = true) throws a ReferenceError, a sloppy one yields undefined.
            // Either way the lookup does not fall through to an enclosing scope.
            if (!withObject.HasProperty(name.ToJSValue()).BooleanValue)
                return strict ? throw JSEngine.NewReferenceError($"{name} is not defined") : JSUndefined.Value;

            return withObject[name];
        }

        return ResolveIdentifierWithoutWithScopes(name);
    }

    /// <summary>
    /// Resolves an identifier from the direct-eval / global / internal scopes only,
    /// without consulting the <c>with</c> object scopes. Used by the call path after a
    /// preceding <see cref="ResolveWithObject"/> has already walked the with scopes (and
    /// found no binding): re-running <see cref="Broiler.JavaScript.Engine.JSContext.ResolveIdentifier(in Broiler.JavaScript.Storage.KeyString)"/> there would fire a
    /// second, spec-violating <c>has</c> trap on the binding object
    /// (test262 with/has-binding-call-with-proxy-env).
    /// </summary>
    public JSValue ResolveIdentifierWithoutWithScopes(in KeyString name)
    {
        if (TryResolveIdentifierVariable(name, out var directEvalBinding))
            return directEvalBinding.GetValue();

        if (globalVars.TryGetValue(name.Key, out var variable))
            return variable.Value;

        if (!GetInternalProperty(name).IsEmpty)
            return this[name];

        // The global Environment Record's GetBindingValue consults the global object's
        // [[HasProperty]] / [[Get]], which walk the prototype chain — firing a Proxy's
        // `has` / `get` traps with the global object as the receiver. GetInternalProperty
        // above is a structural lookup that cannot see a name a proxy prototype supplies,
        // so probe [[HasProperty]] before reporting the name as unresolved (test262
        // staging/sm/Proxy/global-receiver).
        if (HasProperty(name.ToJSValue()).BooleanValue)
            return this[name];

        // Last resort: the bindings this function captured when a direct eval created it.
        //
        // A direct eval's scope is LEXICAL. The caller's bindings reach the eval as an overlay
        // installed for the duration of the call and withdrawn when it returns, so
        // `eval("(function(){ return b; })")` resolves `b` while the eval runs and stops
        // resolving it the moment the eval returns — exactly when the closure it produced is
        // called. Google's module loader is built on that shape
        // (`function(e){return eval(e)}("0,function(){b(2,57,1,w)}")`, the result stored and
        // invoked later), which is what made it a "b is not defined" on google.com.
        //
        // Consulted HERE, after every ordinary scope has failed, rather than alongside the
        // eval-binding walk: a name that resolves today must keep resolving to what it resolves
        // to now. In particular an Annex B block-level function declared by the eval owns its
        // name through globalVars, and letting a captured snapshot shadow that broke it.
        if (TryResolveCapturedDirectEvalBinding(name, out var capturedBinding))
            return capturedBinding.GetValue();

        throw JSEngine.NewReferenceError($"{name} is not defined");
    }

    /// <summary>
    /// Read of an eval-introduced global <c>var</c>. Like <see cref="Broiler.JavaScript.Engine.JSContext.ResolveIdentifier(in Broiler.JavaScript.Storage.KeyString)"/> but,
    /// after any <c>with</c> object, it consults the live global-object
    /// property BEFORE the <see cref="globalVars"/> mirror: an eval var assignment writes the
    /// property, so the property is the authoritative value while the mirror may be a stale
    /// snapshot of an enclosing same-named binding. Throws a ReferenceError once the (configurable)
    /// binding has been deleted from both.
    /// </summary>
    public JSValue ResolveGlobalVarRead(in KeyString name)
    {
        if (TryResolveWithObject(name, out var withObject))
        {
            // See ResolveIdentifier: a `with` object that claimed the binding but then
            // deleted it (via its @@unscopables getter / `has` trap) yields undefined in
            // sloppy code — `with` cannot appear in strict mode — not a ReferenceError.
            if (!withObject.HasProperty(name.ToJSValue()).BooleanValue)
                return JSUndefined.Value;

            return withObject[name];
        }

        // A name a direct eval introduced in a running function is not looked for: where one may hide this var, the
        // reference is compiled against that function's EvalShadowVariable.
        if (!GetInternalProperty(name).IsEmpty)
            return this[name];

        if (globalVars.TryGetValue(name.Key, out var variable))
            return variable.Value;

        throw JSEngine.NewReferenceError($"{name} is not defined");
    }

    /// <summary>
    /// Resolves an identifier the way <see cref="Broiler.JavaScript.Engine.JSContext.ResolveIdentifier(in Broiler.JavaScript.Storage.KeyString)"/> does — with
    /// the same precedence (`with` object, direct-eval / `with`-fallback overlay,
    /// global var, global property) — but yields <c>undefined</c> instead of
    /// throwing when the name is unresolvable. Used by `typeof` so it consults a
    /// `with`-fallback overlay (e.g. a function-local that shadows a global via
    /// @@unscopables) rather than reading the bare global-object property.
    /// </summary>
    public JSValue ResolveIdentifierOrUndefined(in KeyString name)
    {
        if (TryResolveWithObject(name, out var withObject))
        {
            return withObject.HasProperty(name.ToJSValue()).BooleanValue
                ? withObject[name]
                : JSUndefined.Value;
        }

        if (TryResolveIdentifierVariable(name, out var directEvalBinding))
            return directEvalBinding.GetValue();

        // An overlay may still hold a variable that `delete` has removed.
        if (globalVars.TryGetValue(name.Key, out var variable) && !variable.IsDeleted)
            return variable.Value;

        if (!GetInternalProperty(name).IsEmpty)
            return this[name];

        // The same last resort ResolveIdentifierWithoutWithScopes takes, so `typeof` agrees with a
        // read: a closure a direct eval created resolves the eval site's bindings, and answering
        // "undefined" here said the binding did not exist while reading it produced its value.
        // A DELETED binding is the one case where the two must differ — `delete` unresolves the
        // reference, so a read throws and `typeof` is "undefined" — and an uninitialized one still
        // throws through GetValue, which is what `typeof` owes a binding in its temporal dead zone.
        if (TryResolveCapturedDirectEvalBinding(name, out var capturedBinding) && !capturedBinding.IsDeleted)
            return capturedBinding.GetValue();

        return JSUndefined.Value;
    }

    /// <summary>
    /// §9.1.1.2.6 GetBindingValue for the object Environment Record of a <c>with</c>
    /// statement, given the binding object already resolved by HasBinding
    /// (<see cref="ResolveWithObject"/>). The read re-probes HasProperty (step 2) — a
    /// @@unscopables getter or <c>has</c> trap run during HasBinding may have removed the
    /// property — before performing the Get (step 4). When the property is gone a strict
    /// reference throws a ReferenceError; a sloppy one yields <c>undefined</c>.
    /// </summary>
    public JSValue GetWithObjectBindingValue(JSObject withObject, in KeyString name, bool strictMode)
    {
        if (!withObject.HasProperty(name.ToJSValue()).BooleanValue)
            return strictMode ? throw JSEngine.NewReferenceError($"{name} is not defined") : JSUndefined.Value;

        return withObject[name];
    }

    public JSValue AssignIdentifier(in KeyString name, JSValue value) => AssignIdentifier(name, value, JSEngine.IsStrictMode);

    public JSValue AssignWithObjectIdentifier(JSObject withObject, in KeyString name, JSValue value, bool strictMode)
    {
        if (withObject == null)
            return AssignIdentifier(name, value, strictMode);

        if (!withObject.HasProperty(name.ToJSValue()).BooleanValue && strictMode)
            throw JSEngine.NewReferenceError($"{name} is not defined");

        withObject[name] = value;
        return value;
    }

    public JSValue AssignIdentifier(in KeyString name, JSValue value, bool strictMode)
    {
        if (TryResolveWithObject(name, out var withObject))
        {
            if (!withObject.HasProperty(name.ToJSValue()).BooleanValue && strictMode)
                throw JSEngine.NewReferenceError($"{name} is not defined");

            withObject[name] = value;
            return value;
        }

        return AssignIdentifierWithoutWith(name, value, strictMode);
    }

    /// <summary>
    /// Assigns to a name's lexical/global/direct-eval binding without consulting any
    /// active <c>with</c> object environment. Used when the assignment target's
    /// Reference was already resolved (and found NOT to be a <c>with</c>-object
    /// property) before the right-hand side ran: per PutValue, the write must reach
    /// that initially resolved binding even if evaluating the RHS adds a same-named
    /// property to a <c>with</c> object (S11.13.1_A6_T3:
    /// <c>with (scope) { x = (scope.x = 2, 1); }</c> stores 1 into the outer
    /// <c>x</c>, leaving <c>scope.x === 2</c>).
    /// </summary>
    public JSValue AssignIdentifierWithoutWith(in KeyString name, JSValue value, bool strictMode)
        => AssignResolvedIdentifier(name, ResolveDirectEvalVariable(name), value, strictMode);

    /// <summary>
    /// The variable a direct eval introduced under <paramref name="name"/>, or one around a direct eval inside a <c>with</c>
    /// where its eval code uses the name, or null where the name resolves to neither: the half of an assignment's Reference
    /// that <see cref="ResolveWithObject"/> leaves, found before the right-hand side runs.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSVariable ResolveDirectEvalVariable(in KeyString name)
        => TryResolveIdentifierVariable(name, out var variable) ? variable : null;

    /// <summary>
    /// <see cref="ResolveDirectEvalVariable(in KeyString)"/> for a name whose variable the compiler knows: only an eval in the
    /// function that begins at <paramref name="outermostFunction"/> of the running source, or in one inside it, hides it.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSVariable ResolveDirectEvalVariable(in KeyString name, int outermostFunction)
        => TryResolveDirectEvalBinding(name, out var variable, outermostFunction) ? variable : null;

    /// <summary>
    /// <see cref="AssignIdentifierWithoutWith"/> for a Reference whose eval-introduced variable, or lack of one, was resolved
    /// before the right-hand side ran: a direct eval in that side that introduces the name does not redirect the write.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSValue AssignResolvedIdentifier(in KeyString name, JSVariable directEvalBinding, JSValue value, bool strictMode)
    {
        if (directEvalBinding != null)
        {
            // Only a variable around the eval can be uninitialized, before its declaration has run, and not a shadow.
            if (directEvalBinding is EvalShadowVariable)
                directEvalBinding.SetValue(value);
            else
                directEvalBinding.Assign(value);

            return value;
        }

        var hasVariable = globalVars.TryGetValue(name.Key, out var variable);
        var hasProperty = !GetInternalProperty(name).IsEmpty;

        // A `with` shadowing overlay must capture the write itself; the shadowed
        // global-object property of the same name belongs to an outer binding and
        // must stay untouched (matching the read path, which resolves to the
        // overlay before consulting the property).
        if (hasVariable && IsShadowingOverlay(name))
        {
            variable.Value = value;
            return value;
        }

        if (!hasVariable && !hasProperty)
        {
            // The read path's last resort, mirrored: a closure a direct eval created writes
            // THROUGH to the eval site's binding, not to a fresh global that shares its name.
            // Placed here, where nothing else resolved, so no assignment that lands somewhere
            // today is redirected.
            if (TryResolveCapturedDirectEvalBinding(name, out var capturedTarget))
            {
                capturedTarget.SetValue(value);
                return value;
            }

            if (strictMode)
                throw JSEngine.NewReferenceError($"{name} is not defined");

            // A sloppy assignment to an unresolved name is Set(globalObject, name, value,
            // false): the global object's [[Set]] walks the prototype chain (firing a
            // Proxy's `set` trap with the global as the receiver) and otherwise creates an
            // own enumerable-configurable data property on the receiver — the same result
            // FastAddValue produced for an ordinary prototype, but routed through [[Set]]
            // so a proxy/setter in the chain intercepts it (test262 sm/Proxy/global-receiver).
            SetValue(name, value, this, throwError: false);
            return value;
        }

        if (hasVariable)
            variable.Value = value;

        if (hasProperty)
            this[name] = value;

        return value;
    }

    public void EnsureCanDeclareGlobalFunction(in KeyString name)
    {
        var property = GetInternalProperty(name, false);
        if (property.IsEmpty)
        {
            if (!IsExtensible())
                throw JSEngine.NewTypeError($"Cannot define global function {name}");

            return;
        }

        if (property.IsConfigurable)
            return;

        if (!property.IsProperty && !property.IsReadOnly && property.IsEnumerable)
            return;

        throw JSEngine.NewTypeError($"Cannot define global function {name}");
    }

    /// <summary>
    /// Whether the identifier <c>eval</c> is certain to resolve to <see cref="IntrinsicEval"/>
    /// here, decided WITHOUT resolving it.
    /// </summary>
    /// <remarks>
    /// Asking is not free of consequence — a <c>with</c> object is sent a <c>has</c> trap, an
    /// accessor on the global object runs — and a caller that then takes the ordinary path would
    /// make that happen twice. So this answers true only where nothing can stand between the
    /// name and the intrinsic: no <c>with</c> chain, no eval-introduced or captured binding of
    /// the name, and a plain data property on the global object still holding %eval%.
    /// Used by DirectEvalSupport to recognise <c>eval("…")</c> as a direct eval it can run as
    /// its own text rather than compile.
    /// </remarks>
    public bool IsIntrinsicEvalUnshadowed
    {
        get
        {
            if (IntrinsicEval.IsUndefined)
                return false;

            for (var current = withScope; current != null; current = current.Previous)
            {
                if (current.Object != null)
                    return false;
            }

            if (TryResolveIdentifierVariable(KeyStrings.eval, out _)
                || TryResolveCapturedDirectEvalBinding(KeyStrings.eval, out _))
            {
                return false;
            }

            if (globalVars.TryGetValue(KeyStrings.eval.Key, out var declared))
                return declared.Value.StrictEquals(IntrinsicEval);

            var property = GetInternalProperty(KeyStrings.eval, false);
            return property.IsValue
                && !property.IsProperty
                && GetOwnPropertyValue(KeyStrings.eval).StrictEquals(IntrinsicEval);
        }
    }

    public JSValue DeleteIdentifier(in KeyString name)
    {
        if (TryResolveWithObject(name, out var withObject))
            return withObject.Delete(name);

        if (TryResolveEvalCodeVariable(name, out var variable, out var isIntroduced))
            return isIntroduced && TryDeleteDirectEvalBinding(name, variable) ? BooleanTrue : BooleanFalse;

        // A name resolved through a `with`-fallback overlay (the captured outer
        // lexical environment made resolvable inside a `with` body, e.g. a top-level
        // `let`/`const` that the unscopables list blocked from the object) is a
        // declarative binding: `delete` of it returns false, never deleting. The
        // overlay transiently publishes such a binding as a configurable global
        // property so the body can read it, so without this guard the fall-through
        // below would delete that transient property and wrongly report success.
        if (IsWithFallbackOverlayBinding(name))
            return BooleanFalse;

        // A closure the eval created carries the declaring frame's bindings and is invoked with
        // them re-established (CaptureDirectEvalBindings / PushDirectEvalBindings), so its
        // `delete` has to reach the same binding its reads do. The frame walk above cannot once
        // the eval has returned: such a closure is compiled from the EVAL's text, and no frame
        // of the enclosing script encloses that. Deleting still happens only through the loop
        // below, which removes a binding a FRAME owns — that is what makes it an eval-introduced
        // var rather than one of the caller's own locals, which `delete` must leave alone
        // (test262 staging/sm/eval/exhaustive-fun-normalcaller-direct-normalcode: `eval('delete
        // y')` inside a function the enclosing eval defined).
        return TryDeleteDirectEvalBinding(name) ? BooleanTrue : DeleteGlobalIdentifier(name);
    }

    /// <summary>
    /// <c>delete name</c> where a direct eval may have introduced the name between the reference and the binding a
    /// <c>with</c> statement's fallback overlay holds: what the eval introduced is deleted first.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSValue DeleteIdentifierBesideDirectEval(in KeyString name)
    {
        if (TryResolveWithObject(name, out var withObject))
            return withObject.Delete(name);

        if (TryResolveEvalCodeVariable(name, out var variable, out var isIntroduced))
            return isIntroduced && TryDeleteDirectEvalBinding(name, variable) ? BooleanTrue : BooleanFalse;

        if (TryDeleteDirectEvalBinding(name))
            return BooleanTrue;

        return IsWithFallbackOverlayBinding(name) ? BooleanFalse : DeleteGlobalIdentifier(name);
    }

    /// <summary>
    /// <c>delete name</c> where <see cref="ResolveDirectEvalVariable(in KeyString, int)"/> found
    /// <paramref name="directEvalBinding"/>, or null, and the name is otherwise a function's variable, which is never deleted.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSValue DeleteDirectEvalVariable(in KeyString name, JSVariable directEvalBinding)
        => directEvalBinding != null && TryDeleteDirectEvalBinding(name, directEvalBinding) ? BooleanTrue : BooleanFalse;

    private bool TryDeleteDirectEvalBinding(in KeyString name)
        => (TryResolveDirectEvalBinding(name, out var directEvalBinding) || TryResolveCapturedDirectEvalBinding(name, out directEvalBinding))
            && TryDeleteDirectEvalBinding(name, directEvalBinding);

    private bool TryDeleteDirectEvalBinding(in KeyString name, JSVariable directEvalBinding)
    {
        for (var i = Frames.Depth - 1; i >= 0; i--)
        {
            if (!Frames.DeleteDirectEvalBinding(i, name, directEvalBinding))
                continue;

            // A closure created in the same direct eval may still hold this binding object;
            // tear it down so a later read through it throws a ReferenceError rather than
            // observing the now-removed local's stale value (test262 eval-code/direct/
            // var-env-{var,func}-init-local-new-delete).
            directEvalBinding.MarkDeleted();
            return true;
        }

        // The function whose eval introduced it has returned, and the running one carries its environment.
        for (var current = withScope; current != null; current = current.Previous)
        {
            if (BodyEvalBindings.TryDelete(current.EvalBindings, name, directEvalBinding))
            {
                directEvalBinding.MarkDeleted();
                return true;
            }
        }

        return false;
    }

    private JSValue DeleteGlobalIdentifier(in KeyString name)
    {
        var hasVariable = globalVars.TryGetValue(name.Key, out _);
        var property = GetInternalProperty(name, false);

        if (hasVariable)
        {
            if (property.IsEmpty)
                return BooleanFalse;

            if (!property.IsConfigurable)
                return BooleanFalse;

            var deleted = Delete(name);
            if (deleted.BooleanValue)
                globalVars.RemoveAt(name.Key);

            return deleted;
        }

        if (!property.IsEmpty)
            return property.IsConfigurable ? Delete(name) : BooleanFalse;

        return BooleanTrue;
    }

    internal void FillStackTrace(StringBuilder sb) { }

    public JSContext(
        SynchronizationContext synchronizationContext = null,
        JavaScriptFeatureFlags experimentalFeatures = JavaScriptFeatureFlags.None,
        JSContextOptions options = null)
    {
        this.synchronizationContext = synchronizationContext ?? SynchronizationContext.Current;
        ExperimentalFeatures = experimentalFeatures;
        Options = options ?? JSContextOptions.Default;
        Frames.StackUsageLimit = Options.MaxStackUsageBytes;
        FunctionTiering = new FunctionTieringController(Options.FunctionTiering);
        // Item 4-2b: the specializing tier consumes item 4-1's feedback, so opting into it opts
        // into the collection. Process-wide and one-way, for the reason FunctionTieringOptions
        // records — a site index is process-wide, so its feedback table is too.
        if (Options.FunctionTiering.Enabled && Options.FunctionTiering.SpecializeFromTypeFeedback)
            TypeFeedback.Enabled = true;
        if (Options.BuiltInRegistry == null && !JSEngine.HasExplicitBuiltInRegistry)
            JSEngine.EnsureBuiltInsAssemblyLoaded();
        builtInRegistry = Options.BuiltInRegistry ?? JSEngine.BuiltInRegistry;
        StartupOptimizationDiagnostics.RecordContext(Options.BootstrapProfile.IsConformant);
        CodeCache = Options.UseProcessSharedCodeCache
            ? DictionaryCodeCache.Current
            : new DictionaryCodeCache(Options.CodeCache);

        JSEngine.CurrentContext = this;

        ref var ownProperties = ref GetOwnProperties();

        var func = JSEngine.CreateFunctionClass(this, false);
        // Built-in global constructors are { writable, enumerable: false, configurable }.
        // The indexer would install them as enumerable (so they'd wrongly show up in a
        // global for-in / Object.keys), so add them with ConfigurableValue attributes.
        FastAddValue(KeyStrings.Function, func, JSPropertyAttributes.ConfigurableValue);
        FunctionPrototype = ((IJSFunction)func).Prototype as JSObject;
        if (FunctionPrototype.GetInternalProperty(KeyStrings.length, false).IsEmpty)
            FunctionPrototype.FastAddValue(KeyStrings.length, NumberZero, JSPropertyAttributes.ConfigurableReadonlyValue);
        Object = JSEngine.CreateObjectClass(this, false);
        FastAddValue(KeyStrings.Object, Object, JSPropertyAttributes.ConfigurableValue);
        ObjectPrototype = ((IJSFunction)Object).Prototype as JSObject;
        ObjectPrototype.BasePrototypeObject = null;
        // %Object.prototype% is an immutable prototype exotic object (§10.4.7):
        // attempts to change its [[Prototype]] to anything but null fail
        // (test262: Object/prototype/setPrototypeOf-with-non-circular-values).
        ObjectPrototype.MarkImmutablePrototype();

        func.BasePrototypeObject = Object;
        FunctionPrototype.BasePrototypeObject = ObjectPrototype;
        ReattachFunctionPrototypeMethods();

        if (builtInRegistry != null)
        {
            builtInRegistry.Register(this);
        }
        else
        {
            JSEngine.CoreClassRegistrations?.Invoke(this);
        }

        IntrinsicEval = this[KeyStrings.eval];
        // Capture %Array.prototype.values% (=== Array.prototype[@@iterator]) so the
        // arguments object can expose the genuine intrinsic as its @@iterator.
        if (this[KeyStrings.Array] is IJSFunction arrayCtor
            && arrayCtor.Prototype is JSObject arrayProto)
        {
            var values = arrayProto[ValuesKey];
            if (values.IsFunction)
                IntrinsicArrayValues = values;
        }
        // Capture %Promise.prototype% so engine-created promises keep the genuine
        // prototype even after user code reassigns the global `Promise` binding
        // (test262 dynamic-import/returns-promise). In the common case the intrinsic
        // equals the current global Promise.prototype, so this changes nothing.
        if (this[KeyStrings.Promise] is IJSFunction promiseCtor
            && promiseCtor.Prototype is JSObject promiseProto)
        {
            IntrinsicPromisePrototype = promiseProto;
        }
        // Capture %ArrayBuffer.prototype% for host- and engine-minted buffers (see the property).
        if (this[KeyStrings.ArrayBuffer] is IJSFunction arrayBufferCtor
            && arrayBufferCtor.Prototype is JSObject arrayBufferProto)
        {
            IntrinsicArrayBufferPrototype = arrayBufferProto;
        }
        // Capture %RegExp.prototype.exec% for the streaming guard described on the property.
        if (this[KeyStrings.RegExp] is IJSFunction regExpCtor
            && regExpCtor.Prototype is JSObject regExpProto)
        {
            var exec = regExpProto[KeyStrings.GetOrCreate("exec")];
            if (exec.IsFunction)
                IntrinsicRegExpExec = exec;
        }
        // globalThis is { writable, enumerable: false, configurable } per spec.
        FastAddValue(KeyStrings.globalThis, this, JSPropertyAttributes.ConfigurableValue);
        this[KeyStrings.debug] = CreateFunction(Debug);
        InstallDynamicImport();

        // The global object inherits from Object.prototype (as in Node's
        // `globalThis`), so that `Object.getPrototypeOf(globalThis)` is
        // Object.prototype and inherited methods such as hasOwnProperty /
        // propertyIsEnumerable are callable on the top-level `this`.
        BasePrototypeObject = ObjectPrototype;
    }

    /// <summary>
    /// Records <paramref name="constructor"/> and <paramref name="prototype"/> as this realm's
    /// intrinsics for the built-in class registered as <paramref name="name"/>: its global name
    /// (<c>Array</c>), or its qualified name for a class that lives on a namespace object
    /// (<c>Temporal.PlainDate</c>, <c>Intl.NumberFormat</c>). Called by each generated
    /// <c>CreateClass</c> that registers its class on a realm, and by the Temporal and Intl
    /// namespace installers.
    /// </summary>
    /// <remarks>
    /// The first registration of a name wins and the method answers whether this call made it:
    /// a realm's intrinsics are fixed once recorded, so neither a second <c>CreateClass</c> under
    /// the same name nor a host class generated under a built-in's name can replace
    /// %Array.prototype% or %Promise% for the objects the engine creates (the global binding such
    /// a class installs is ordinary, replaceable guest state). The registry is internal, like its
    /// readers below: only the engine's own assemblies (see AssemblyInfo's InternalsVisibleTo) —
    /// the built-ins, their generated classes and the globals — record or read intrinsics; no
    /// host outside the engine needs either, and a public mutator would let any host code
    /// rewrite a realm's intrinsics.
    /// </remarks>
    internal bool RegisterIntrinsic(in KeyString name, JSObject constructor, JSObject prototype)
        => intrinsics.TryAdd(name.Key, (constructor, prototype));

    /// <summary>
    /// This realm's intrinsic prototype for the built-in class registered as
    /// <paramref name="name"/>, or null when no such class was registered on this realm.
    /// </summary>
    internal JSObject GetIntrinsicPrototype(in KeyString name)
        => intrinsics.TryGetValue(name.Key, out var entry) ? entry.Prototype : null;

    /// <summary>
    /// This realm's intrinsic constructor for the built-in class registered as
    /// <paramref name="name"/>, or null when no such class was registered on this realm.
    /// </summary>
    internal JSObject GetIntrinsicConstructor(in KeyString name)
        => intrinsics.TryGetValue(name.Key, out var entry) ? entry.Constructor : null;

    /// <summary>
    /// The current realm's intrinsic prototype for the built-in class registered as
    /// <paramref name="name"/>, or null when there is no current realm or it has no such class.
    /// </summary>
    internal static JSObject CurrentIntrinsicPrototype(in KeyString name)
        => (JSEngine.Current as JSContext)?.GetIntrinsicPrototype(name);

    /// <summary>
    /// The current realm's intrinsic constructor for the built-in class registered as
    /// <paramref name="name"/>, or null when there is no current realm or it has no such class.
    /// </summary>
    internal static JSObject CurrentIntrinsicConstructor(in KeyString name)
        => (JSEngine.Current as JSContext)?.GetIntrinsicConstructor(name);

    public JSValue ResolveBuiltInFeature(BuiltInFeatureId feature)
    {
        if (!Options.BootstrapProfile.Includes(feature))
            throw new InvalidOperationException(
                $"Built-in feature '{feature}' is not enabled by profile '{Options.BootstrapProfile.Name}'.");
        if (builtInRegistry == null)
            throw new InvalidOperationException("No built-in registry was configured for this realm.");

        StartupOptimizationDiagnostics.RecordFeatureResolution();
        using var scope = JSEngine.EnterContext(this);
        return builtInRegistry.ResolveFeature(this, feature);
    }

    private void ReattachFunctionPrototypeMethods()
    {
        // Function.prototype's own methods (toString/call/apply/bind/valueOf) are
        // non-enumerable, so the enumerator must be told to include non-enumerable
        // properties — otherwise every method is skipped and keeps the null
        // [[Prototype]] it was constructed with before FunctionPrototype existed.
        var en = FunctionPrototype.GetOwnProperties(false).GetEnumerator(showEnumerableOnly: false);
        while (en.MoveNext(out var _, out var property))
        {
            if (property.IsValue && property.value is JSValue value && value.IsFunction)
                value.BasePrototypeObject = FunctionPrototype;
        }
    }

    public bool HasExperimentalFeature(JavaScriptFeatureFlags feature)
        => (ExperimentalFeatures & feature) == feature;

    internal void FireConsoleEvent(string type, in Arguments a) => ConsoleEvent?.Invoke(this, type, in a);

    private JSValue Debug(in Arguments a)
    {
        System.Diagnostics.Debug.WriteLine(a.Get1().ToString());
        return JSUndefined.Value;
    }

    internal readonly ConcurrentDictionary<long, Timer> timeouts = new();
    internal readonly ConcurrentDictionary<long, Timer> timers = new();

    internal void ClearTimeout(long n)
    {
        if (timeouts.TryRemove(n, out var timer))
        {
            try
            {
                timer.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Broiler.JavaScript] ClearTimeout dispose error: {ex.Message}");
            }
        }

        if (timers.IsEmpty && timeouts.IsEmpty)
            _waitTask.TrySetResult(1);
    }

    internal void ClearInterval(long n)
    {
        if (timers.TryRemove(n, out var timer))
        {
            try
            {
                timer.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Broiler.JavaScript] ClearInterval dispose error: {ex.Message}");
            }
        }

        if (timers.IsEmpty && timeouts.IsEmpty)
            _waitTask.TrySetResult(1);
    }

    static readonly ConcurrentUInt32Map<JSValue> cache = ConcurrentUInt32Map<JSValue>.Create();
    internal readonly SynchronizationContext synchronizationContext;

    /// <summary>
    /// The job queue used when <see cref="synchronizationContext"/> is null. Promise reactions and
    /// <c>await</c> resumptions post here and run on the JavaScript thread when the outermost
    /// execution finishes, instead of on a thread-pool thread beside it.
    /// </summary>
    internal readonly JSMicrotaskQueue microtasks = new();

    /// <summary>
    /// Queues one JavaScript job — a promise reaction or an <c>await</c> resumption — so that it
    /// runs on the thread executing JavaScript rather than beside it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The order of the four cases is the whole rule, and each one is there because the case above
    /// it does not cover it.
    /// </para>
    /// <para>
    /// <b>1. The engine's own pump</b>, when <c>Execute</c>/<c>ExecuteAsync</c> are running one on
    /// this thread. It is single-threaded and someone is draining it, so a job posted there is
    /// correctly ordered and cannot be stranded. This case has to come first: routing it to the
    /// queue instead would strand continuations the awaiting task is waiting for.
    /// </para>
    /// <para>
    /// <b>2. This context's own queue</b>, while it is executing JavaScript. This replaces what
    /// used to be two separate wrong answers — <c>ThreadPool.QueueUserWorkItem</c> when no context
    /// was present, and <c>SynchronizationContext.Current.Post</c> when an arbitrary one was. Both
    /// ran user JavaScript on another thread while this one was still running JavaScript in the
    /// same context; the second is the one that reached xUnit, whose <c>AsyncTestSyncContext</c>
    /// dispatches through the pool and is not a JavaScript thread at all.
    /// </para>
    /// <para>
    /// <b>3. A host context</b>, when nothing is executing. There is no queue to drain the job and
    /// no JavaScript for it to race, and a host that supplied a context wants its thread used.
    /// </para>
    /// <para>
    /// <b>4. The thread pool</b>, when there is neither. Unchanged from before, and reachable only
    /// with nothing running — which is the case that was always safe.
    /// </para>
    /// </remarks>
    /// <summary>
    /// Takes this context for the calling thread, blocking while another thread is inside it, and
    /// releases it — running any jobs queued in the meantime — when the returned handle is
    /// disposed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>This is the embedding contract, and it exists because the engine cannot enforce it
    /// alone.</b> ECMAScript's agent is single-threaded and this engine is written throughout on
    /// that assumption. The engine serializes what it owns — <see cref="Eval"/>,
    /// <see cref="Execute"/>, <see cref="ExecuteAsync"/>, and every promise job wherever it is
    /// dispatched. What it cannot see is a host reaching into JavaScript by another route:
    /// invoking a <c>JSValue</c>, reading a property whose getter is a JavaScript function, or
    /// calling back in from a thread of its own. Those are ordinary calls on ordinary objects and
    /// guarding each one would put a lock on the engine's hottest path.
    /// </para>
    /// <para>
    /// So the rule is stated instead of guessed: <b>wrap host-initiated entry into JavaScript in
    /// this scope, unless it is already inside one.</b> A call made from within an engine-owned
    /// execution — a host function the engine invoked, a callback from a running script — is
    /// already covered and needs nothing.
    /// </para>
    /// <para>
    /// Re-entrant on one thread, so wrapping something that turns out to be nested is harmless.
    /// Jobs queued while the scope is held run when the outermost one is disposed, which is where
    /// the specification puts them.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using (context.EnterExecution())
    ///     callback.InvokeFunction(new Arguments(JSUndefined.Value, value));
    /// </code>
    /// </example>
    public IDisposable EnterExecution() => new HostExecutionScope(this);

    private sealed class HostExecutionScope : IDisposable
    {
        private readonly JSEngine.CurrentContextScope realmScope;
        private JSMicrotaskQueue.ExecutionScope executionScope;
        private bool disposed;

        public HostExecutionScope(JSContext context)
        {
            realmScope = JSEngine.EnterContext(context);
            executionScope = context.microtasks.EnterExecution();
        }

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            executionScope.Dispose();
            realmScope.Dispose();
        }
    }

    /// <summary>
    /// How many JavaScript executions this process has had in flight at once, and how many times a
    /// second one began while another was still running.
    /// </summary>
    /// <remarks>
    /// <b>The invariant is one.</b> ECMAScript's agent is single-threaded and this engine is
    /// written throughout on that assumption, so a peak above one is not a slow program, it is a
    /// heap modified from two threads. It is public because it is the only way to test the property
    /// directly: asserting a value catches an overlap only when the overlap happens to change that
    /// value, which is how the defect this counter was added for stayed invisible at a 0.6% hit
    /// rate across a whole phase of full-suite runs.
    /// </remarks>
    public static (long Peak, long Overlaps) ExecutionConcurrency => JSMicrotaskQueue.Concurrency;

    /// <summary>
    /// Waits for <paramref name="task"/> from inside JavaScript without holding the context while
    /// it blocks — the supported way for a host function called from a script to wait on
    /// asynchronous work.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Use this instead of <c>task.Wait()</c> or <c>task.Result</c>.</b> Those deadlock, in two
    /// independent ways, and both were measured rather than argued. A host function called from a
    /// script is inside an execution, so a promise reaction it is waiting for is <em>queued</em> and
    /// cannot run until that execution ends — which it never does. And the execution lock it holds
    /// keeps out any host work that would have to enter the context to complete the task. This
    /// drains the queue and then releases the context, which answers one shape each.
    /// </para>
    /// <para>
    /// <b>The hazard it trades for is real, and is why the API is explicit rather than automatic:</b>
    /// while the context is released, other JavaScript can run on it — queued jobs, another host
    /// thread — so state this frame read before the wait may differ after it. That is inherent in
    /// blocking a single-threaded agent. The alternative is not "safe", it is "hangs".
    /// </para>
    /// <para>
    /// Outside an execution this is an ordinary wait: there is no context held to release.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// context["readFile"] = JSValue.CreateFunction((in Arguments a) =>
    ///     (JSValue)context.WaitFor(File.ReadAllTextAsync(a.Get1().ToString())));
    /// </code>
    /// </example>
    public void WaitFor(Task task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (!task.IsCompleted)
            WaitWhileSuspended(task);

        // Observed outside the suspension, so an exception surfaces with the context held again and
        // the host function that called this can turn it into a JavaScript throw — and as the
        // exception the task actually faulted with, rather than the AggregateException `Wait` wraps
        // it in.
        task.GetAwaiter().GetResult();
    }

    /// <summary>The value-producing twin of <see cref="WaitFor(Task)"/>.</summary>
    public T WaitFor<T>(Task<T> task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (!task.IsCompleted)
            WaitWhileSuspended(task);

        return task.GetAwaiter().GetResult();
    }

    /// <summary>
    /// Blocks until <paramref name="task"/> settles with the context released, swallowing the
    /// outcome — the caller observes it afterwards, with the context held again.
    /// </summary>
    private void WaitWhileSuspended(Task task)
    {
        using (microtasks.SuspendExecution())
        {
            try
            {
                task.Wait();
            }
            catch (AggregateException)
            {
                // Deliberately dropped here. Faulting is a normal outcome of waiting and the caller
                // re-observes it through the awaiter, which unwraps to the exception the task
                // actually carried.
            }
        }
    }

    /// <summary>Resets <see cref="ExecutionConcurrency"/>. Process-wide, like the counter.</summary>
    public static void ResetExecutionConcurrency() => JSMicrotaskQueue.ResetConcurrency();

    internal static void PostJob(Action job, SynchronizationContext captured = null)
    {
        var context = JSEngine.Current as JSContext;

        // 1. We are ON the engine's pump, so posting to it is both correctly ordered and drained.
        if (SynchronizationContext.Current is IJSJobPump current)
        {
            ((SynchronizationContext)current).Post(_ => RunJob(job, context), null);
            return;
        }

        // 2. The pump this work belongs to, captured when the promise or the await was created.
        // **This case is load-bearing and dropping it deadlocks `Execute`.** A promise created on
        // the pump thread can be settled from a thread-pool thread — a host Task completing — where
        // `SynchronizationContext.Current` is null and case 1 cannot see the pump. Without this the
        // job would take the queue or the host context, the task `AsyncPump.Run` is blocking on
        // would never complete, and the pump would spin forever waiting for work that went
        // somewhere else. Only a pump is trusted: an arbitrary captured context is no more the
        // JavaScript thread than an arbitrary current one.
        if (captured is IJSJobPump capturedPump)
        {
            ((SynchronizationContext)capturedPump).Post(_ => RunJob(job, context), null);
            return;
        }

        // 3. This context's own queue, while it is executing JavaScript. Replaces what used to be
        // two separate wrong answers — the thread pool when no context was present, and
        // `SynchronizationContext.Current.Post` when an arbitrary one was. Both ran user JavaScript
        // on another thread while this one was still running JavaScript in the same context; the
        // second is the one that reached xUnit, whose AsyncTestSyncContext dispatches through the
        // pool and is not a JavaScript thread at all.
        if (context?.microtasks.TryPost(job) == true)
            return;

        // 4. A host context, with nothing executing: no queue will drain the job and no JavaScript
        // is running for it to race, and a host that supplied a context wants its thread used.
        if (context?.synchronizationContext is { } hostContext)
        {
            hostContext.Post(_ => RunJob(job, context), null);
            return;
        }

        // 5. Neither. Reachable only with nothing running, which is the case that was always safe.
        ThreadPool.QueueUserWorkItem(_ => RunJob(job, context));
    }

    /// <summary>
    /// Runs a job that was dispatched somewhere other than a context's own queue — a pump, a host
    /// context, or the thread pool — holding that context's execution lock while it does.
    /// </summary>
    /// <remarks>
    /// <b>This is the half the queue could not reach.</b> A job only takes the queue while an
    /// execution is already in progress, so one posted with nothing running is dispatched here
    /// instead — and running it unguarded is how JavaScript ended up executing beside a later
    /// <c>Eval</c>. Taking the same lock an evaluation takes makes the two mutually exclusive
    /// wherever the job happens to run, at the cost of a bounded wait.
    /// </remarks>
    private static void RunJob(Action job, JSContext context)
    {
        if (context == null)
        {
            job();
            return;
        }

        // The struct scopes rather than the public EnterExecution handle: this runs once per job,
        // and that handle is a class, so using it here would put an allocation on every microtask.
        using var realmScope = JSEngine.EnterContext(context);
        using var executionScope = context.microtasks.EnterExecution();
        Interlocked.Increment(ref context.jobsRun);
        job();
    }

    private long jobsRun;

    /// <summary>
    /// How many dispatched jobs this context has run. A host that wants to let the jobs a piece of
    /// work queued run to completion — the module loader, before it reports a module run as done —
    /// yields to its pump until a turn passes in which this does not move.
    /// </summary>
    internal long JobsRun => Interlocked.Read(ref jobsRun);

    private static long nextTimeout = 1;
    private static long nextInterval = 1;

    internal void ReportError(Exception ex)
    {
        Error?.Invoke(this, ex);
    }

    public void ReportLog(JSValue f) => Log?.Invoke(this, f);

    internal long PostTimeout(int delay, JSValue f, in Arguments a)
    {
        var ctx = synchronizationContext ?? throw JSEngine.NewTypeError($"Synchronization context must be present to set timeout");
        var key = Interlocked.Increment(ref nextTimeout);
        JSValue[] args = Array.Empty<JSValue>();

        if (a.Length > 2)
        {
            args = new JSValue[a.Length - 2];
            for (int i = 2; i < a.Length; i++)
                args[i - 2] = a.GetAt(i);
        }

        var timer = new Timer((_) =>
        {
            ctx.Post((x) =>
            {
                var f = x as JSValue;
                try
                {
                    f.InvokeFunction(new Arguments(JSUndefined.Value, args));
                }
                catch (Exception ex)
                {
                    ReportError(ex);
                }
                ClearTimeout(key);
            }, f);
        }, f, delay, Timeout.Infinite);

        timeouts.AddOrUpdate(key, timer, (a1, a2) => a2);
        lock (this)
        {
            _waitTask = _waitTask ?? new TaskCompletionSource<int>();
        }

        return key;
    }

    internal long SetInterval(int delay, JSValue f, in Arguments a)
    {
        var ctx = synchronizationContext ?? throw JSEngine.NewTypeError($"Synchronization context must be present to set timeout");
        var key = Interlocked.Increment(ref nextInterval);
        JSValue[] args = Array.Empty<JSValue>();

        if (a.Length > 2)
        {
            args = new JSValue[a.Length - 2];
            for (int i = 2; i < a.Length; i++)
                args[i - 2] = a.GetAt(i);
        }

        var timer = new Timer((_) =>
        {
            ctx.Post((x) =>
            {
                var f = x as JSValue;
                try
                {
                    f.InvokeFunction(new Arguments(JSUndefined.Value, args));
                }
                catch (Exception ex)
                {
                    ReportError(ex);
                }
                ClearInterval(key);
            }, f);
        }, f, delay, Timeout.Infinite);

        timers.AddOrUpdate(key, timer, (a1, a2) => a2);
        lock (this)
        {
            _waitTask = _waitTask ?? new TaskCompletionSource<int>();
        }
        return key;
    }

    public ICodeCache CodeCache { get; set; }

    internal ConcurrentDictionary<long, JSValue> PendingPromises = new();

    /// <summary>
    /// Quickly evaluates the code, does not wait for promises and timeouts/intervals.
    /// </summary>
    /// <summary>
    /// Host hook invoked by a dynamic <c>import(specifier)</c> in a plain script. Given the
    /// ToString-coerced module specifier, it returns a task for the module namespace object. When
    /// left unset the engine ships no module loader for plain scripts, so dynamic import rejects
    /// with a TypeError. (Inside an ES module the compiler uses the module's own injected loader and
    /// never reaches this hook.)
    /// </summary>
    public Func<string, Task<JSValue>> HostImportModule { get; set; }

    // Installs the global `import` loader that the compiler's ImportCall falls back to in a plain
    // script. `import` is a reserved word, so this property is reachable only through that fallback
    // (and is non-enumerable to stay out of global property enumeration).
    private void InstallDynamicImport()
        => FastAddValue(
            KeyStrings.GetOrCreate("import"),
            CreateFunction((in Arguments a) => DynamicImport(a.GetAt(0), a.GetAt(1))),
            JSPropertyAttributes.ConfigurableValue);

    // HostImportModuleDynamically: always returns a promise. The specifier is ToString-coerced (an
    // abrupt completion rejecting the promise rather than throwing synchronously), then forwarded to
    // HostImportModule, or rejected with a TypeError when no loader is configured.
    private JSValue DynamicImport(JSValue specifier, JSValue options)
    {
        string moduleSpecifier;
        try
        {
            moduleSpecifier = specifier.StringValue; // ToString — may run user code and throw
        }
        catch (JSException ex)
        {
            return RejectedPromise(ex.Error);
        }

        // EvaluateImportCall steps for the second `options` argument: read and
        // enumerate the import attributes (`with`) before loading. The host loader
        // resolves modules by specifier alone, but the attribute enumeration is still
        // observable per spec — Get(options, "with"), then EnumerableOwnPropertyNames
        // followed by Get on each entry (each value must be a String) — so it must run
        // synchronously here, with any abrupt completion rejecting the promise.
        if (!ProcessImportAttributes(options, out var attributesError))
            return RejectedPromise(attributesError);

        var loader = HostImportModule;
        if (loader == null)
            return RejectedPromise(JSEngine.NewTypeError(
                $"Cannot import module \"{moduleSpecifier}\": dynamic import is not supported in this host").Error);

        try
        {
            return JSEngine.ClrInterop.Marshal(loader(moduleSpecifier));
        }
        catch (JSException ex)
        {
            return RejectedPromise(ex.Error);
        }
    }

    // EvaluateImportCall, options handling: validate `options`, read its `with`
    // attributes object and enumerate its enumerable own String-keyed entries
    // (EnumerableOwnPropertyNames + Get), requiring every value to be a String. The
    // descriptor lookup and value Get interleave per key so a Proxy observes its
    // ownKeys / getOwnPropertyDescriptor / get traps exactly as the spec prescribes.
    // Returns false (with the rejection reason in <paramref name="error"/>) on any
    // abrupt completion so the caller rejects the import promise instead of throwing.
    private static bool ProcessImportAttributes(JSValue options, out JSValue error)
    {
        error = JSUndefined.Value;
        if (options.IsUndefined)
            return true;

        if (options is not JSObject optionsObject)
        {
            error = JSEngine.NewTypeError("import() options argument must be an object").Error;
            return false;
        }

        try
        {
            var attributesValue = optionsObject[KeyStrings.GetOrCreate("with")]; // Get(options, "with")
            if (attributesValue.IsUndefined)
                return true;

            if (attributesValue is not JSObject attributesObject)
            {
                error = JSEngine.NewTypeError("import() \"with\" attributes must be an object").Error;
                return false;
            }

            // Snapshot [[OwnPropertyKeys]] (String keys only) before reading any value,
            // then interleave [[GetOwnProperty]] (enumerable filter) and [[Get]] per key.
            var keys = new System.Collections.Generic.List<JSValue>();
            var keyEnumerator = attributesObject.GetAllKeys(showEnumerableOnly: false, inherited: false);
            while (keyEnumerator.MoveNext(out var hasValue, out var key, out _))
            {
                if (hasValue && key is not IJSSymbol)
                    keys.Add(key);
            }

            foreach (var key in keys)
            {
                if (attributesObject.GetOwnPropertyDescriptor(key) is not JSObject descriptor
                    || !descriptor[KeyStrings.enumerable].BooleanValue)
                    continue;

                var value = attributesObject[key]; // Get(attributesObject, key)
                if (!value.IsString)
                {
                    error = JSEngine.NewTypeError("import() attribute values must be strings").Error;
                    return false;
                }
            }
        }
        catch (JSException ex)
        {
            error = ex.Error;
            return false;
        }

        return true;
    }

    private static JSValue RejectedPromise(JSValue reason)
        => (JSValue)JSEngine.CreatePromiseFromDelegate((resolve, reject) => reject(reason));

    public JSValue Eval(string code, string codeFilePath = null, JSValue @this = null)
        => Evaluate(code, codeFilePath, @this, indirectEvalCode: false);

    /// <summary>
    /// Evaluates an indirect eval's code (milestone SJL-15.5, commit 1; V046, readings (h) and (n)): as <c>Eval</c> does,
    /// through one private core, but with the caller's records of global code, the empty list, and the top level's
    /// inherited flags held around its compile alone, so that a direct eval inside it receives the records of the code
    /// that holds it, and a compilation its code starts as it runs reads none.
    /// </summary>
    internal JSValue EvaluateIndirectEvalCode(string code, string codeFilePath, JSValue @this)
    {
        indirectEvalDepths.Add(Frames.Depth);
        try
        {
            return Evaluate(code, codeFilePath, @this, indirectEvalCode: true);
        }
        finally
        {
            indirectEvalDepths.RemoveAt(indirectEvalDepths.Count - 1);
        }
    }

    // Eval's body, shared with EvaluateIndirectEvalCode: the realm entry, the microtask execution scope, the compile with
    // the context's code cache and the debugger branch are one code; an indirect eval's code differs in its compile alone.
    private JSValue Evaluate(string code, string codeFilePath, JSValue @this, bool indirectEvalCode)
    {
        using var realmScope = JSEngine.EnterContext(this);
        // Marks this as a JavaScript execution, so jobs queued by anything it runs are drained on
        // the way out of the OUTERMOST one rather than part-way through it. A nested Eval — a host
        // callback that evaluates more source while JavaScript is on the stack — must not drain.
        using var executionScope = microtasks.EnterExecution();
        @this ??= this;
        // A script without top-level await, under this context's options.
        if (Debugger == null)
        {
            var fx = CompileForEvaluate(code, codeFilePath, indirectEvalCode);
            return JSTailCall.Resolve(fx(new Arguments(@this)));
        }

        try
        {
            var f = CompileForEvaluate(code, codeFilePath, indirectEvalCode);
            Debugger.ScriptParsed(ID, code, codeFilePath);
            return JSTailCall.Resolve(f(new Arguments(@this)));
        }
        catch (Exception ex)
        {
            ReportError(ex);
            throw;
        }
    }

    // The compile of Evaluate: an indirect eval's code holds the empty list of caller's records and the top level's flags
    // around its compile alone (reading (n)), at direct-eval depth 0 and not strict, as every compile outside a direct
    // eval's reads them.
    private JSFunctionDelegate CompileForEvaluate(string code, string codeFilePath, bool indirectEvalCode)
    {
        if (!indirectEvalCode)
            return CoreScript.Compile(code, codeFilePath, codeCache: CodeCache, compilationOptions: CompilationOptions);

        using (CompileDirectEvalCodeAt(0, strict: false, Array.Empty<string>(), IndirectEvalInheritedContext))
            return CoreScript.Compile(code, codeFilePath, codeCache: CodeCache, compilationOptions: CompilationOptions);
    }

    /// <summary>
    /// Evaluates JavaScript code with top-level <c>await</c> enabled, then waits
    /// for the returned promise and any pending host tasks before returning.
    /// </summary>
    /// <remarks>
    /// The permission is the program's own: it is compiled with
    /// <see cref="JSCompilationOptions.AllowTopLevelAwait"/> set, which the code cache keys it on, so a
    /// compile of the same text by <see cref="Eval"/> is never answered from this one's entry, nor this
    /// one from <see cref="Eval"/>'s.
    /// Code the program compiles while it runs, by direct or indirect <c>eval</c>, the <c>Function</c>
    /// constructor or <c>ShadowRealm.prototype.evaluate</c>, is compiled without the permission, as
    /// under <see cref="Eval"/>: the permission is not ambient.
    /// </remarks>
    public async Task<JSValue> EvalWithTopLevelAwaitAsync(string code, string codeFilePath = null, JSValue @this = null)
    {
        using var realmScope = JSEngine.EnterContext(this);
        @this ??= this;
        JSValue result;

        // Same execution marker as Eval, for the same reason: while the synchronous part runs, a
        // job it queues must not be handed to a pool thread beside it. The drain at the end of the
        // block returns the depth to zero, so anything settling later — a host Task-backed promise
        // this method then awaits — takes the pool exactly as it did before.
        using (microtasks.EnterExecution())
        {
            var fx = CoreScript.Compile(code, codeFilePath, codeCache: CodeCache,
                compilationOptions: CompilationOptions with { AllowTopLevelAwait = true });
            result = JSTailCall.Resolve(fx(new Arguments(@this)));
        }

        result = await AwaitThenableResultAsync(result);

        var wt = WaitTask;
        if (wt != null)
            await wt;

        return result;
    }

    /// <summary>
    /// Evaluates the given code, waits for the promise and returns task that
    /// completes till all timeouts/intervals are completed, and until every promise job the
    /// script queued on the pump has run, including the jobs of chains it does not return.
    /// </summary>
    /// <remarks>
    /// The JavaScript job loop (promise reactions and async-function continuations)
    /// is posted to a <see cref="SynchronizationContext"/>. If that work were posted
    /// to the <em>caller's</em> ambient context, completion would require the caller to
    /// keep pumping it while it awaits — which single-threaded or otherwise un-pumped
    /// hosts (e.g. some test runners) do not do, deadlocking the returned task. To stay
    /// robust regardless of how the caller awaits us, run the script under our own pumped
    /// loop (<see cref="AsyncPump"/>) on a worker thread, exactly like <see cref="Execute"/>.
    /// The async-local current context flows across the <see cref="Task.Run(System.Action)"/>
    /// boundary, so engine state resolves correctly on the worker thread.
    /// </remarks>
    public Task<JSValue> ExecuteAsync(string code, string codeFilePath = null)
        => Task.Run(() => AsyncPump.Run(() => ExecuteScriptAsync(code, codeFilePath)));

    private async Task<JSValue> ExecuteScriptAsync(string code, string codeFilePath = null)
    {
        JSValue r;

        // The same execution marker Eval takes, around the synchronous part only: the awaits below
        // are not JavaScript and holding a lock across them would be both wrong and impossible.
        using (microtasks.EnterExecution())
            r = CoreScript.Evaluate(code, codeFilePath, codeCache: CodeCache);

        var wt = WaitTask;
        if (wt != null)
            await wt;

        return await AwaitThenableResultAsync(JSTailCall.Resolve(r));
    }

    private static async Task<JSValue> AwaitThenableResultAsync(JSValue r)
    {
        if (r is IJSPromise promise)
            return await promise.Task;

        if (r is not JSObject @object)
            return r;

        var then = @object[KeyStrings.then];
        if (!then.IsFunction)
            return r;

        var promiseObj = JSEngine.CreatePromiseFromDelegate((resolve, reject) =>
        {
            var resolveF = CreateFunction((in Arguments a) =>
            {
                var a1 = a.Get1();
                resolve(a1);
                return a1;
            });

            var rejectF = CreateFunction((in Arguments a) =>
            {
                var a1 = a.Get1();
                reject(a1);
                return a1;
            });

            var a = new Arguments(@object, resolveF, rejectF);
            then.InvokeFunction(a);
        });

        return await promiseObj.Task;
    }

    /// <summary>
    /// Evaluates the given code, waits for the promise and also
    /// waits synchronously (by running and AsyncPump) for timeouts/intervals to finish, and until
    /// every promise job the script queued on the pump has run, including the jobs of chains it
    /// does not return.
    /// </summary>
    /// <remarks>
    /// A chain of jobs that keeps queueing another (an endless promise or <c>setImmediate</c> loop)
    /// keeps <see cref="Execute"/> from returning, as it keeps a browser's or Node's event loop
    /// running. A promise a host task settles after the jobs have run out, when the script did not
    /// return it, is not waited for: see <see cref="AsyncPump.Run(System.Func{Task})"/>.
    /// </remarks>
    public JSValue Execute(string code, string codeFilePath = null) => AsyncPump.Run(() => ExecuteScriptAsync(code, codeFilePath));
}
