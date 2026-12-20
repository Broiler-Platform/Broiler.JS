using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.BuiltIns.Proxy;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.BuiltIns.Function;


[JSBaseClass("Object")]
[JSFunctionGenerator("Function", Register = false)]
public partial class JSFunction : JSObject, IPropertyAccessor, IJSFunction
{
    /// <summary>
    /// An ordinary function tracks its named properties by shape, so statics on a constructor
    /// reach an inline cache (roadmap item 2-8).
    /// </summary>
    /// <remarks>
    /// Earned by two things, both of which had to be fixed first. Every named property this
    /// class installs — <c>length</c>, <c>name</c>, <c>prototype</c> — now goes through
    /// <c>FastAddValue</c> rather than a bare <c>ownProperties.Put</c>, so the shape's key set is
    /// the object's complete set of own named properties; and the Annex B <c>caller</c> and
    /// <c>arguments</c> cells are recorded as keys with no slot value rather than abandoning the
    /// layout, so a non-strict function keeps its shape (see
    /// <c>JSObject.TrackShapeKeyWithoutSlotValue</c>). Without the second, this would help only
    /// strict functions and classes, and the idiom that motivates it — statics on a constructor,
    /// which is how DeltaBlue reads <c>Strength.REQUIRED</c> in its hot path — is sloppy.
    /// <para>
    /// Exact-type, like every other override of this: a subclass reaching the property store
    /// another way must make the claim for itself. <c>JSClass</c> does, having had the same two
    /// fixes; the async, generator and bound-function forms deliberately do not.
    /// </para>
    /// </remarks>
    internal override bool SupportsShapeTracking => GetType() == typeof(JSFunction);

    internal static JSFunctionDelegate empty = (in Arguments a) => a.This;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public JSObject prototype;

    /// <summary>
    /// True once this function has been observed to carry a constructor's
    /// <c>prototype</c> object. A function's [[Construct]] capability is fixed at
    /// creation, so assigning a non-object value to the observable
    /// <c>prototype</c> property (which nulls the <see cref="prototype"/> field)
    /// must not demote it from being a constructor. <see cref="JSConstructorOperations"/>
    /// consults this so <c>Reflect.construct(target, args, newTarget)</c> keeps
    /// accepting a <c>newTarget</c> whose <c>prototype</c> was set to a non-object.
    /// </summary>
    internal bool IsConstructable;

    /// <summary>
    /// Updates the cached <see cref="prototype"/> field for a write to the
    /// observable <c>prototype</c> property. If the function currently has a
    /// prototype object it is, by construction, a constructor; record that before
    /// the field is potentially cleared so constructorness survives the write.
    /// </summary>
    private void AssignPrototypeField(JSValue value)
    {
        if (prototype != null)
            IsConstructable = true;

        prototype = value as JSObject;
    }

    /// <summary>
    /// Re-caches the <see cref="prototype"/> field from what the observable <c>prototype</c>
    /// property CURRENTLY holds, rather than from the value a write attempted.
    /// </summary>
    /// <remarks>
    /// A write to <c>prototype</c> can be REJECTED — the property is non-writable on a class
    /// constructor, on a frozen function, and after
    /// <c>Object.defineProperty(f, 'prototype', { writable: false })</c> — and a rejected write
    /// leaves the property alone (silently in sloppy mode, with a TypeError in strict mode).
    /// Caching the attempted value regardless left <c>[[Construct]]</c> building instances on an
    /// object the property never held, so <c>f.prototype</c> and <c>new f()</c> disagreed, and
    /// <c>Reflect.construct(f, [])</c> — which reads the property — disagreed with <c>new f()</c>
    /// on the very same function.
    /// <para>
    /// Reading the property back is what makes the two agree for every outcome: a rejected write
    /// re-caches the unchanged object, an accepted one caches what was stored, and a
    /// <c>defineProperty</c> that legally replaces the property caches the replacement. It costs
    /// one own-property lookup per <c>prototype</c> write, which is already off the shape write
    /// fast paths (see below) and happens about once per class definition.
    /// </para>
    /// </remarks>
    private void SyncPrototypeFieldFromProperty()
    {
        var property = GetInternalProperty(KeyStrings.prototype, false);
        if (property.IsValue)
            AssignPrototypeField(property.value as JSValue ?? JSUndefined.Value);
        else if (property.IsEmpty)
            AssignPrototypeField(JSUndefined.Value);

        // An accessor `prototype` is left alone, exactly as the write paths left it before:
        // reading it here would invoke a script-supplied getter, which a property write must not do.
    }

    /// <summary>
    /// Keeps <c>prototype</c> off the shape write fast paths, because writing it has an effect
    /// beyond the property store: it re-caches the <see cref="prototype"/> field above, which is
    /// what <c>[[Construct]]</c> reads.
    /// </summary>
    /// <remarks>
    /// Every observable write path on this type — the indexer, <see cref="SetValue"/>,
    /// <see cref="DefineProperty"/> — calls <see cref="AssignPrototypeField"/>. A shape fast path
    /// is none of them: it writes <c>ownProperties</c> and <c>shapeSlots</c> and returns. So a
    /// cached store to <c>f.prototype</c> updated the observable property and left
    /// <c>[[Construct]]</c> reading the previous object, and `new f()` produced instances on a
    /// stale prototype.
    /// <para>
    /// That is not hypothetical and it is not obscure: it is DeltaBlue. Its `inheritsFrom` helper
    /// does `this.prototype = new Inheriter()` from one emitted site, called once per class, so
    /// the first call missed and was correct and every call after it hit and was not — leaving
    /// the second level of every inheritance chain unlinked and `this.addConstraint` undefined.
    /// Item 2-8 admitted functions to shape tracking and this is the hole that opened; the
    /// synthetic loop that measured 2-8's win could not see it, because it never wrote a
    /// prototype.
    /// </para>
    /// <para>
    /// Only this one key is withheld. <c>length</c>, <c>name</c> and every static a constructor
    /// carries keep their slots, which is where 2-8's win actually is.
    /// </para>
    /// </remarks>
    internal override bool AllowsDirectShapeWrite(uint key) => key != KeyStrings.prototype.Key;

    private StringSpan source;

    internal JSFunction constructor;
    internal JSValue BoundTargetFunction;

    /// <summary>
    /// For a bound function (created via <c>Function.prototype.bind</c>), the
    /// immediate target whose [[Construct]] is invoked when the bound function is
    /// used with <c>new</c>, together with the bind-time arguments used to build
    /// the bound-arguments prefix. Per the ECMAScript BoundFunction [[Construct]]
    /// semantics, the target is constructed directly (bound <c>this</c> ignored)
    /// rather than going through the bound function's [[Call]] delegate.
    /// </summary>
    internal JSValue BoundConstructTarget;
    internal Arguments BoundConstructArguments;

    public readonly StringSpan name;

    internal JSFunctionDelegate f;
    private FunctionTieringController tieringController;
    private FunctionTieringState tieringState;
    private (int First, int End) tieringReadSites;
    private string tieringLocation;
    private JSContext realm;
    public bool CoerceThisOnInvoke { get; set; }
    public bool IsStrictMode { get; set; }

    /// <summary>
    /// True for ordinary functions compiled from JavaScript source. When such a
    /// function is used as a constructor and explicitly returns a distinct
    /// object, that object is returned as-is with its own prototype preserved,
    /// per the ECMAScript [[Construct]] semantics. Native built-in constructors
    /// keep this <c>false</c> so the engine applies the newTarget-derived
    /// prototype to the instance they allocate (required for subclassing).
    /// </summary>
    public bool IsOrdinaryUserFunction { get; set; }

    /// <summary>
    /// Whether a tail call targeting this function may be dispatched by the InvokeFunction
    /// fast loop (re-entering the delegate directly). Ordinary functions can; subclasses
    /// whose InvokeFunction override enforces an invariant (e.g. a class constructor's
    /// "cannot be invoked without 'new'" guard) must return false so a tail-positioned
    /// call is routed through the virtual InvokeFunction and the guard still runs.
    /// </summary>
    protected virtual bool SupportsTailCallLoop => true;

    public JSObject[] CapturedWithObjects { get; set; }

    // Between those objects, the environments of the enclosing functions that hold a direct eval, whose variables hide the
    // properties of the objects outside them. Null where the compiler found no such function.
    private CapturedEvalEnvironment[] capturedEvalEnvironments;

    // The direct-eval bindings captured when this function was created by directly-evalled code,
    // re-established on invocation. A direct eval's scope is lexical, so a closure it creates
    // keeps the eval site's bindings after that call has returned; resolving them against the
    // live stack alone works only while the eval site is still on it.
    public Dictionary<uint, JSVariable>[] CapturedDirectEvalBindings { get; set; }

    // The `with`-fallback lexical overlays captured when this function was created inside a `with`
    // block, re-established on invocation so a name the with-object lacks (or @@unscopables blocks)
    // still falls through to the enclosing lexical binding (test262 sm/.../unscopables-closures).
    public (JSVariable[] Variables, JSVariable[] Shadowed)[] CapturedWithFallbackScopes { get; set; }

    /// <summary>
    /// True for ordinary non-strict, non-arrow functions that expose the legacy
    /// <c>caller</c>/<c>arguments</c> own data properties. Such functions get
    /// their <c>caller</c> property updated to the currently executing caller
    /// while they are running (web reality behaviour).
    /// </summary>
    internal bool HasLegacyCallerArguments;

    private static readonly KeyString LegacyCallerKey = KeyStrings.GetOrCreate("caller");

    private void CaptureRealm()
    {
        realm ??= JSEngine.Current as JSContext;
    }

    internal JSEngine.CurrentContextScope EnterRealm()
    {
        CaptureRealm();
        return JSEngine.EnterContext(realm);
    }

    /// <summary>
    /// Captures the direct-eval bindings in scope onto a function being created by directly-
    /// evalled code, so they resolve when it is invoked later. The eval-side counterpart of
    /// <see cref="CaptureWithScopes(JSValue)"/>.
    /// </summary>
    public static JSValue CaptureDirectEvalBindings(JSValue functionValue)
    {
        if (functionValue is JSFunction function)
            function.CapturedDirectEvalBindings = (JSEngine.Current as JSContext)?.CaptureDirectEvalBindings();

        return functionValue;
    }

    public static JSValue CaptureWithScopes(JSValue functionValue)
    {
        if (functionValue is JSFunction function)
        {
            var context = JSEngine.Current as JSContext;
            function.CapturedWithObjects = context?.CaptureWithScopes();
            function.CapturedWithFallbackScopes = context?.CaptureWithFallbackScopes();
        }

        return functionValue;
    }

    /// <summary>
    /// <see cref="CaptureWithScopes(JSValue)"/> for a function inside one that holds a sloppy direct eval: what it closes over
    /// includes the variables such evals introduce. <paramref name="insideWith"/> is whether it is written inside a
    /// <c>with</c>; it may otherwise hold one itself.
    /// </summary>
    public static JSValue CaptureWithAndEvalScopes(JSValue functionValue, bool insideWith)
    {
        if (functionValue is JSFunction function && JSEngine.Current is JSContext context)
        {
            (function.CapturedWithObjects, function.capturedEvalEnvironments) = context.CaptureWithAndEvalScopes(insideWith);
            if (insideWith)
                function.CapturedWithFallbackScopes = context.CaptureWithFallbackScopes();
        }

        return functionValue;
    }

    /// <summary>
    /// <see cref="CaptureWithAndEvalScopes"/> for a function eval code creates outside any <c>with</c> of its own: it
    /// closes over the scopes around the direct eval call, in their order, where the eval code has them.
    /// </summary>
    public static JSValue CaptureEvalCodeScopes(JSValue functionValue)
    {
        if (functionValue is JSFunction function && JSEngine.Current is JSContext { HasScopes: true } context)
        {
            var (withObjects, evalEnvironments) = context.CaptureWithAndEvalScopes(insideWith: false);
            if (withObjects.Length > 0 || evalEnvironments != null)
                (function.CapturedWithObjects, function.capturedEvalEnvironments) = (withObjects, evalEnvironments);
        }

        return functionValue;
    }

    /// <summary>
    /// Adds the legacy, non-strict <c>caller</c> and <c>arguments</c> own data
    /// properties (value <c>null</c>, non-writable, non-enumerable,
    /// non-configurable) that web reality engines define on ordinary
    /// non-strict functions. They shadow the poison-pill accessors inherited
    /// from <c>Function.prototype</c>, so accessing them does not throw.
    /// </summary>
    public JSValue AddLegacyCallerAndArguments()
    {
        // Both are backed by deferred data properties rather than stored values. Their
        // observable shape is unchanged — still non-writable, non-enumerable,
        // non-configurable DATA properties whose value is null while the function is not
        // on the stack — but nothing is computed until script actually reads one.
        //
        // The eager alternative built a complete arguments object (a JSObject plus an
        // indexed property per argument plus `length`) and wrote it, and the caller, into
        // this function's own property table on EVERY non-strict invocation, then
        // overwrote both with null on the way out. Almost no program reads f.arguments,
        // yet it accounted for roughly 1.3 KB of the ~1.8 KB a sloppy call allocated. See
        // docs/performance-roadmap.md P0-3.
        FastAddDeferredValue(LegacyCallerKey, new LegacyCallerCell(this), JSPropertyAttributes.ReadonlyValue);
        FastAddDeferredValue(KeyStrings.arguments, new LegacyArgumentsCell(this), JSPropertyAttributes.ReadonlyValue);
        HasLegacyCallerArguments = true;
        return this;
    }

    // The invocation currently on the stack for this function object, pushed by [[Call]]
    // and [[Construct]] and restored on the way out. `legacyFrameActive` distinguishes
    // "executing with zero arguments" from "not executing", and saving/restoring rather
    // than clearing keeps an outer invocation's values visible again once a recursive
    // inner one returns.
    private JSValue legacyCallerValue;
    private Arguments legacyFrameArguments;
    private bool legacyFrameActive;

    internal readonly struct LegacyFrame(JSValue caller, Arguments arguments, bool active)
    {
        internal readonly JSValue Caller = caller;
        internal readonly Arguments Arguments = arguments;
        internal readonly bool Active = active;
    }

    /// <summary>
    /// Records the in-progress invocation so the legacy <c>caller</c>/<c>arguments</c>
    /// properties can report it, returning the frame to hand back to
    /// <see cref="PopLegacyFrame"/> when the invocation completes.
    /// </summary>
    /// <remarks>
    /// Per the Annex B.2 forbidden extension, the value observed through
    /// <c>[[Get]]</c>/<c>[[GetOwnProperty]]</c> must never be a strict function.
    /// A strict caller is therefore reported as <c>null</c> rather than via a
    /// throwing %ThrowTypeError% accessor: test262's
    /// <c>forbidden-ext/b2/*-indirect-access-prop-caller</c> tests read the
    /// property directly and require that the access does not throw. That filter is
    /// applied here, on entry, rather than at read time, because it depends on the
    /// calling function, which is only known now.
    /// </remarks>
    /// <param name="saved">
    /// The displaced frame, written straight into the caller's local. An <c>out</c> parameter
    /// rather than a return value because <c>LegacyFrame</c> is 72 bytes and this runs on 60.16%
    /// of the corpus's calls (docs/performance-roadmap.md item 4-5, `0110`): returning it by value
    /// and assigning the result is two copies of that struct where <c>out</c> is none. `0111`
    /// measured one 56-byte <c>Arguments</c> copy at 8.19 ns and concluded *"the cost is the
    /// copying, and relocating where the copying lands does not remove it"* — this removes copies
    /// instead of relocating them, which is the lever that finding pointed at.
    /// </param>
    private void PushLegacyFrame(JSValue callerFunction, in Arguments arguments, out LegacyFrame saved)
    {
        saved = new LegacyFrame(legacyCallerValue, legacyFrameArguments, legacyFrameActive);

        legacyCallerValue = callerFunction is JSFunction ordinary
            && ordinary.IsOrdinaryUserFunction
            && !ordinary.IsStrictMode
            ? callerFunction
            : NullValue;
        legacyFrameArguments = arguments;
        legacyFrameActive = true;
    }

    private void PopLegacyFrame(in LegacyFrame saved)
    {
        legacyCallerValue = saved.Caller;
        legacyFrameArguments = saved.Arguments;
        legacyFrameActive = saved.Active;
    }

    /// <summary>Backs <c>f.caller</c>: the current invocation's caller, or null.</summary>
    private sealed class LegacyCallerCell(JSFunction owner) : IDeferredPropertyValue
    {
        public JSValue Resolve() => owner.legacyCallerValue ?? NullValue;
    }

    /// <summary>
    /// Backs <c>f.arguments</c>: the arguments object of the in-progress invocation
    /// (Annex B web-reality behaviour — a non-strict function's <c>f.arguments</c> is
    /// non-null while <c>f</c> is on the stack), otherwise null.
    /// </summary>
    private sealed class LegacyArgumentsCell(JSFunction owner) : IDeferredPropertyValue
    {
        public JSValue Resolve()
            => owner.legacyFrameActive
                ? CreateLegacyArgumentsObject(owner.legacyFrameArguments)
                : NullValue;
    }

    private static JSObject CreateLegacyArgumentsObject(in Arguments a)
    {
        // A plain (unmapped) arguments-like object: indexed data properties plus a
        // writable, non-enumerable, configurable `length`. Sufficient for the
        // legacy `f.arguments` accessor, which exposes positional arguments.
        var argumentsObject = new JSObject();
        var length = a.Length;
        for (uint i = 0; i < length; i++)
            argumentsObject.FastAddValue(i, a.GetAt((int)i), JSPropertyAttributes.EnumerableConfigurableValue);
        argumentsObject.FastAddValue(KeyStrings.length, CreateNumber(length), JSPropertyAttributes.ConfigurableValue);
        return argumentsObject;
    }

    /// <summary>
    /// Gets or sets the underlying <see cref="JSFunctionDelegate"/> that implements
    /// this function's invocation logic. Used by CLR interop to wire constructor
    /// delegates.
    /// </summary>
    public JSFunctionDelegate Delegate
    {
        get => Volatile.Read(ref f);
        set => Volatile.Write(ref f, value);
    }

    /// <summary>Enables the compiler-proven, opt-in tiering site for this function.</summary>
    /// <param name="firstReadSite">
    /// The half-open range of property-read inline-cache sites the tier-1 compile allocated for
    /// this body, replayed by the tier-2 recompile (item 4-2b).
    /// </param>
    /// <param name="endReadSite"><inheritdoc cref="firstReadSite" path="/node()" /></param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void EnableTiering(NumericLoopPlan numericPlan, string location, int firstReadSite, int endReadSite)
    {
        CaptureRealm();
        tieringController = realm?.FunctionTiering;
        if (tieringController?.Enabled != true || source.IsEmpty || tieringState != null)
            return;

        tieringLocation = string.IsNullOrWhiteSpace(location) ? "tiered-function.js" : location;
        tieringReadSites = (firstReadSite, endReadSite);
        tieringState = tieringController.CreateState(
            checked(Math.Max(256, source.Length * 6L)),
            () => RecompileForTiering(numericPlan));
    }

    private JSFunctionDelegate SelectInvocationDelegate()
    {
        var current = Volatile.Read(ref f);
        var replacement = tieringState?.ObserveInvocation();
        if (replacement == null)
            return current;

        Volatile.Write(ref f, replacement);
        return replacement;
    }

    private JSFunctionDelegate RecompileForTiering(NumericLoopPlan numericPlan)
    {
        var baseline = Volatile.Read(ref f);
        if (numericPlan != null)
            return numericPlan.Compile(baseline, tieringController.RecordDeoptimization);

        using var realmScope = EnterRealm();
        var oneShotCache = new DictionaryCodeCache(new DictionaryCodeCacheOptions
        {
            MaxEntries = 1,
            MaxRetainedSourceBytes = Math.Max(1_024, source.Length * 4L),
            MaxEstimatedCodeBytes = Math.Max(1_024, source.Length * 8L),
        });
        // RECOMPILE CONTRACT (docs/performance-roadmap.md item 4-2a), the half that is repaired
        // rather than refused. Strictness is INHERITED from the enclosing script or function, so
        // a function written inside a `'use strict'` script carries no directive of its own — and
        // re-parsing its text as a fresh top-level script makes the copy sloppy. The observable
        // difference is not subtle: `undeclaredGlobal = t` throws a ReferenceError before
        // promotion and silently creates a global after it. Re-stated here because it is the one
        // condition the recompile can reproduce; the identity conditions it cannot reproduce are
        // refused instead, in TieringRecompileContract.
        var wrappedSource = IsStrictMode ? $"'use strict';({source.Value})" : $"({source.Value})";

        // The specializing half (item 4-2b). Inside this scope every property read the recompile
        // emits takes the tier-1 site index it had before, in order — so the warm inline caches
        // carry over rather than the promoted function starting cold, and item 4-1's feedback for
        // each site becomes addressable. A site whose whole history is one shape and one own slot
        // is emitted as a shape guard plus a direct slot load, with the cached get as the
        // fallback arm; everything else is emitted exactly as tier-1 emitted it.
        //
        // The code cache is deliberately NOT shared across promotions: two functions with
        // identical source have different site ranges, so a cached tree would carry the first
        // one's specializations into the second. MaxEntries = 1 already gives one entry per
        // recompile, and the entry is scoped to this call.
        using var specializing = SpecializingTier.Recompiling(
            tieringReadSites.First,
            tieringReadSites.End,
            tieringController.SpecializeFromTypeFeedback);
        var factory = CoreScript.Compile(
            wrappedSource,
            tieringLocation + "#tier1",
            codeCache: oneShotCache,
            compilationOptions: realm.CompilationOptions);
        var value = JSTailCall.Resolve(factory(new Arguments(realm)));
        if (value is not JSFunction optimized)
            throw new InvalidOperationException("Tiering recompilation did not produce a function.");

        return Volatile.Read(ref optimized.f);
    }

    /// <inheritdoc />
    JSValue IJSFunction.Prototype => prototype;

    public override bool IsFunction => true;

    /// <inheritdoc />
    public bool IsAnonymousNamePending { get; set; }

    public override JSValue TypeOf() => JSConstants.Function;


    /// <summary>
    /// Used as specific type constructor.
    /// Accepts any <see cref="JSFunction"/> as the type wrapper
    /// (typically a <c>ClrType</c>) so that the Function subsystem
    /// does not depend on the concrete Clr type.
    /// </summary>
    /// <param name="clrDelegate">The delegate implementing the constructor logic.</param>
    /// <param name="type">
    /// A <see cref="JSFunction"/> whose <see cref="name"/> and
    /// <see cref="prototype"/> are used to configure this function.
    /// </param>
    public JSFunction(JSFunctionDelegate clrDelegate, JSFunction type) : this()
    {
        CaptureRealm();

        f = clrDelegate;
        name = "clr-native";
        source = source.IsEmpty ? $"function {type.name}() {{ [clr-native] }}" : source;
        prototype = type.prototype;

        prototype.FastAddValue(KeyStrings.constructor, type, JSPropertyAttributes.EnumerableConfigurableValue);
        FastAddValue(KeyStrings.prototype, prototype, JSPropertyAttributes.Value);

        FastAddValue(KeyStrings.name, name.IsEmpty ? CreateString("native") : CreateString(name.Value), JSPropertyAttributes.ConfigurableReadonlyValue);
        FastAddValue(KeyStrings.length, CreateNumber(0), JSPropertyAttributes.ConfigurableReadonlyValue);

        constructor = this;
    }

    internal void Seal()
    {
        ref var ownProperties = ref GetOwnProperties();
        ownProperties.Update((uint key, ref JSProperty p) =>
        {
            if (p.IsValue)
                p = new JSProperty(key, p.get, p.set, p.value, JSPropertyAttributes.ReadonlyValue);
        });
    }

    protected JSFunction(StringSpan name, StringSpan source, JSObject _prototype) : this()
    {
        CaptureRealm();
        f = empty;
        this.name = name.IsEmpty ? "native" : name;
        this.source = source.IsEmpty ? $"function {this.name}() {{ [native code] }}" : source;

        prototype = _prototype;
        prototype.GetOwnProperties(true).Put(KeyStrings.constructor, this);

            FastAddValue(KeyStrings.prototype, prototype, JSPropertyAttributes.Value);
        FastAddValue(KeyStrings.length, NumberZero, JSPropertyAttributes.ConfigurableReadonlyValue);
        FastAddValue(KeyStrings.name, name.IsEmpty ? CreateString("native") : CreateString(name.Value), JSPropertyAttributes.ConfigurableReadonlyValue);

        constructor = this;
    }

    public JSFunction(JSFunctionDelegate f) : this(f, StringSpan.Empty, StringSpan.Empty) { }

    public JSFunction(Func<JSFunctionDelegate> fx, in StringSpan name) :
        this(empty, in name, StringSpan.Empty) => f = (in Arguments a) => { f = fx(); return f(in a); };

    public JSFunction(JSFunctionDelegate f, in StringSpan name, int length = 0) : this(f, name, StringSpan.Empty, length) { }

    public JSFunction(JSObject basePrototype, JSFunctionDelegate f, in StringSpan name, in StringSpan source, int length = 0, bool createPrototype = true) : base(basePrototype)
    {
        this.f = f;
        // A user-compiled function carries its source span; per ES2026 §10.2.9 SetFunctionName
        // an anonymous user function's `name` defaults to "" (and the contextual NamedEvaluation
        // rebinds it for `const x = function() {}` etc.). Native functions (no source — a
        // builtin or wrapped CLR delegate) keep the legacy "native" placeholder for the
        // diagnostic "function native() { [native code] }" rendering.
        var publicName = name.IsEmpty
            ? (source.IsEmpty ? "native" : "")
            : name.Value;
        this.name = name.IsEmpty && source.IsEmpty ? "native" : (name.IsEmpty ? StringSpan.Empty : name);
        this.source = source.IsEmpty ? $"function {(this.name.IsEmpty ? "anonymous" : this.name)}() {{ [native code] }}" : source;

        // A user-compiled anonymous function (has a source span, no name) reports
        // name "" yet remains eligible for NamedEvaluation; mark it so the binding /
        // property machinery may still infer its name (HasPlaceholderName).
        IsAnonymousNamePending = name.IsEmpty && !source.IsEmpty;

        // Own-key order per spec: a function's "length" and "name" are installed
        // before its "prototype" (SetFunctionName/SetFunctionLength then
        // MakeConstructor), so getOwnPropertyNames yields [length, name, prototype].
        FastAddValue(KeyStrings.length, CreateNumber(length), JSPropertyAttributes.ConfigurableReadonlyValue);
        FastAddValue(KeyStrings.name, CreateString(publicName), JSPropertyAttributes.ConfigurableReadonlyValue);

        if (createPrototype)
        {
            prototype = new JSObject();
            prototype.FastAddValue(KeyStrings.constructor, this, JSPropertyAttributes.ConfigurableValue);
            FastAddValue(KeyStrings.prototype, prototype, JSPropertyAttributes.Value);
        }

        constructor = this;
    }

    public JSFunction(JSFunctionDelegate f, in StringSpan name, in StringSpan source, int length = 0, bool createPrototype = true) : base((JSEngine.Current as IJSExecutionContext)?.FunctionPrototype)
    {
        CaptureRealm();
        this.f = f;
        // See the other constructor above: anonymous user functions report name "" per
        // SetFunctionName, while native functions keep the "native" placeholder so
        // Function.prototype.toString renders as "function native() { [native code] }".
        var publicName = name.IsEmpty
            ? (source.IsEmpty ? "native" : "")
            : name.Value;
        this.name = name.IsEmpty && source.IsEmpty ? "native" : (name.IsEmpty ? StringSpan.Empty : name);
        this.source = source.IsEmpty ? $"function {(this.name.IsEmpty ? "anonymous" : this.name)}() {{ [native code] }}" : source;

        // See the other constructor: a user-compiled anonymous function stays eligible
        // for NamedEvaluation even though it reports name "".
        IsAnonymousNamePending = name.IsEmpty && !source.IsEmpty;

        // Own-key order per spec: [length, name, prototype] (see above).
        FastAddValue(KeyStrings.length, CreateNumber(length), JSPropertyAttributes.ConfigurableReadonlyValue);
        FastAddValue(KeyStrings.name, CreateString(publicName), JSPropertyAttributes.ConfigurableReadonlyValue);

        if (createPrototype)
        {
            prototype = new JSObject();
            prototype.FastAddValue(KeyStrings.constructor, this, JSPropertyAttributes.ConfigurableValue);
            FastAddValue(KeyStrings.prototype, prototype, JSPropertyAttributes.Value);
        }

        constructor = this;
    }

    // Returns the per-realm %ThrowTypeError% intrinsic, creating and caching it on
    // first use. A single shared object is required so that the get and set of an
    // unmapped arguments object's "callee" accessor — and the accessors across every
    // such arguments object in the realm — are the same function under SameValue
    // (test262 ThrowTypeError/unique-per-realm-*).
    public static JSFunction GetOrCreateThrowTypeError()
    {
        if (JSEngine.Current is IJSExecutionContext context)
        {
            if (context.ThrowTypeError is JSFunction cached)
                return cached;

            var created = CreateFrozenThrowTypeErrorFunction("ThrowTypeError",
                "'caller', 'callee', and 'arguments' properties may not be accessed on strict mode functions or the arguments objects for calls to them");
            context.ThrowTypeError = created;
            return created;
        }

        return CreateFrozenThrowTypeErrorFunction("ThrowTypeError",
                "'caller', 'callee', and 'arguments' properties may not be accessed on strict mode functions or the arguments objects for calls to them");
    }

    public static JSFunction CreateFrozenThrowTypeErrorFunction(string name, string message)
    {
        var throwTypeError = new JSFunction(
            empty,
            name,
            $"function {name}() {{ [native code] }}",
            length: 0,
            createPrototype: false);

        throwTypeError.FastAddValue(KeyStrings.length, NumberZero, JSPropertyAttributes.ReadonlyValue);
        throwTypeError.FastAddValue(KeyStrings.name, CreateString(string.Empty), JSPropertyAttributes.ReadonlyValue);
        throwTypeError.f = (in Arguments a) => throw JSEngine.NewTypeError(message);
        throwTypeError.PreventExtensions();
        return throwTypeError;
    }

    internal void SetNameProperty(string name, JSPropertyAttributes attributes = JSPropertyAttributes.ConfigurableReadonlyValue)
        => FastAddValue(KeyStrings.name, CreateString(name), attributes);

    // Override the source text reported by Function.prototype.toString. Used by the
    // dynamic Function constructor, which builds the function from an *anonymous*
    // function expression (so no self-name binding is created in the body) but must
    // still toString as `function anonymous(...) { ... }` per CreateDynamicFunction.
    internal void OverrideSource(in StringSpan source) => this.source = source;

    // The raw source span backing Function.prototype.toString. Exposed so a wrapper
    // function (e.g. an async function built around a generator) can adopt the
    // underlying function's source text instead of reporting "[native code]".
    internal StringSpan SourceSpan => source;

    public override JSValue this[KeyString name]
    {
        get => base[name];
        set
        {
            if (name.Key == KeyStrings.prototype.Key)
            {
                // Cache AFTER the store, from the property itself: this path has no success
                // result to test, and the store is rejected outright when `prototype` is
                // non-writable (a class constructor, a frozen function). See
                // SyncPrototypeFieldFromProperty.
                base[name] = value;
                SyncPrototypeFieldFromProperty();
                return;
            }

            base[name] = value;
        }
    }

    internal protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true)
    {
        if (prototypeChain == null
            && (JSEngine.Current as IJSExecutionContext)?.FunctionPrototype is JSObject functionPrototype)
        {
            // Check own properties first so they aren't shadowed by
            // Function.prototype's own properties (e.g. length = 0).
            var ownProp = GetInternalProperty(key, false);
            if (!ownProp.IsEmpty)
                return (receiver ?? this).GetValue(ownProp);

            var property = functionPrototype.GetInternalProperty(key, false);
            if (!property.IsEmpty)
                return (receiver ?? this).GetValue(property);
        }

        return base.GetValue(key, receiver, throwError);
    }

    internal protected override bool SetValue(KeyString name, JSValue value, JSValue receiver, bool throwError = true)
    {
        if (prototypeChain == null
            && GetInternalProperty(name, false).IsEmpty
            && !ReferenceEquals(receiver as JSObject ?? this, (JSEngine.Current as IJSExecutionContext)?.FunctionPrototype)
            && (JSEngine.Current as IJSExecutionContext)?.FunctionPrototype is JSObject functionPrototype)
        {
            var property = functionPrototype.GetInternalProperty(name, false);
            if (!property.IsEmpty)
            {
                var inheritedResult = functionPrototype.SetValue(name, value, receiver ?? this, throwError);
                if (inheritedResult && name.Key == KeyStrings.prototype.Key && ReferenceEquals(receiver as JSObject ?? this, this))
                    AssignPrototypeField(value);

                return inheritedResult;
            }
        }

        var result = base.SetValue(name, value, receiver, throwError);
        if (result && name.Key == KeyStrings.prototype.Key && ReferenceEquals(receiver as JSObject ?? this, this))
            AssignPrototypeField(value);

        return result;
    }

    public override JSValue DefineProperty(in KeyString name, JSObject pd)
    {
        var result = base.DefineProperty(name, pd);
        // [[DefineOwnProperty]] reports success as undefined (the abstract-operation value) and
        // failure as the boolean false — the same convention the legacy caller/arguments branch
        // below spells out. Testing `result.BooleanValue` therefore treated every SUCCESSFUL
        // redefine as a failure, so `Object.defineProperty(f, 'prototype', { value: q })` updated
        // the observable property while `[[Construct]]` went on using the old object.
        if (!(result.IsBoolean && !result.BooleanValue)
            && name.Key == KeyStrings.prototype.Key
            && pd.HasProperty(KeyStrings.value.ToJSValue()).BooleanValue)
        {
            SyncPrototypeFieldFromProperty();
        }
        else if (HasLegacyCallerArguments
            && (name.Key == LegacyCallerKey.Key || name.Key == KeyStrings.arguments.Key)
            // [[DefineOwnProperty]] reports success as undefined (the abstract-operation
            // value) and failure as the boolean false, so a successful redefine is "not
            // the false boolean" rather than a truthy result.
            && !(result.IsBoolean && !result.BooleanValue))
        {
            // Once script explicitly redefines the legacy "caller"/"arguments" own
            // property, stop the engine's live per-invocation updates of it. The
            // [[GetOwnProperty]] invariant requires a non-writable, non-configurable
            // data property's value to stay constant, so a frozen "caller"/"arguments"
            // must not change to the running caller/arguments object while the function
            // is on the stack (test262 Object/internals/DefineOwnProperty/
            // consistent-value-function-caller and -arguments). Functions whose property
            // is left untouched keep the web-reality dynamic behaviour.
            HasLegacyCallerArguments = false;
        }

        return result;
    }

    internal override JSFunctionDelegate GetMethod(in KeyString key)
    {
        var method = base.GetMethod(in key);
        if (method != null || prototypeChain != null)
            return method;

        if ((JSEngine.Current as IJSExecutionContext)?.FunctionPrototype is JSObject functionPrototype)
            return functionPrototype.GetMethod(in key);

        return null;
    }

    public override string ToDetailString() => source.Value;
    public override JSValue CreateInstance(in Arguments a)
    {
        var ambientNewTarget = (JSEngine.Current as IJSExecutionContext)?.CurrentNewTarget;
        using var realmScope = EnterRealm();
        var ec = JSEngine.Current as IJSExecutionContext;
        var restoreNewTarget = ec?.CurrentNewTarget;
        var previousNewTarget = ambientNewTarget ?? restoreNewTarget;

        // BoundFunction [[Construct]]: construct the (immediate) target directly
        // with boundArgs ++ args, ignoring the bound `this`.
        if (BoundConstructTarget != null)
        {
            if (!JSConstructorOperations.IsConstructor(this))
                throw JSEngine.NewTypeError($"{name} is not a constructor");

            // Spec step: "If SameValue(F, newTarget), set newTarget to target." So
            // `new BF()` (whose default newTarget is the bound function itself) and
            // Reflect.construct(BF, args, BF) build the target with newTarget = the
            // bound target — while an explicit, different newTarget is preserved.
            // Done here (not only at the `new` site) so Reflect.construct gets it too.
            if (ec != null && (previousNewTarget == null || ReferenceEquals(previousNewTarget, this)))
                ec.CurrentNewTarget = BoundConstructTarget;
            try
            {
                return BoundConstructTarget.CreateInstance(BoundConstructArguments.CopyForBind(a));
            }
            finally
            {
                if (ec != null)
                    ec.CurrentNewTarget = restoreNewTarget;
            }
        }

        static void ValidateProxyNewTarget(JSProxy proxy) => _ = proxy.RequireTarget();

        JSObject ResolveInstancePrototype(JSValue newTargetValue)
        {
            var newTargetPrototype = newTargetValue[KeyStrings.prototype];
            if (newTargetPrototype is JSObject newTargetPrototypeObject)
                return newTargetPrototypeObject;

            if (newTargetValue is JSProxy proxy)
                ValidateProxyNewTarget(proxy);

            return prototype;
        }

        if (!JSConstructorOperations.IsConstructor(this))
            throw JSEngine.NewTypeError($"{name} is not a constructor");

        var deferInstancePrototypeResolution = name.Value is "Promise"
            or "Function"
            or "AsyncFunction"
            or "GeneratorFunction"
            or "AsyncGeneratorFunction"
            // These validate their arguments (byteLength vs maxByteLength / byteOffset vs buffer
            // length) and throw a RangeError BEFORE the object is created, so NewTarget.prototype —
            // whose getter is observable — must not be read until after a successful construction.
            or "ArrayBuffer"
            or "SharedArrayBuffer"
            or "DataView"
            // The TypedArray constructors likewise coerce a non-object first argument with
            // ToIndex (§23.2.5.1 step 6.c.ii) before AllocateTypedArray reads NewTarget.prototype,
            // so e.g. `Reflect.construct(Int8Array, [Symbol()], nt)` must throw the ToIndex
            // TypeError without ever evaluating nt's prototype getter.
            or "Int8Array"
            or "Uint8Array"
            or "Uint8ClampedArray"
            or "Int16Array"
            or "Uint16Array"
            or "Int32Array"
            or "Uint32Array"
            or "Float16Array"
            or "Float32Array"
            or "Float64Array"
            or "BigInt64Array"
            or "BigUint64Array"
            // RegExp captures pattern.[[OriginalSource]] / [[OriginalFlags]] (§22.2.4
            // step 5) BEFORE RegExpAlloc reads NewTarget.prototype (step 8). Resolving
            // the prototype here fires the user prototype getter first, letting an
            // ill-behaving subclass observe — or, via re.compile, mutate — the source
            // before it is captured (test262 sm/RegExp/constructor-ordering). Deferring
            // makes the JSRegExp ctor responsible for reading NewTarget.prototype after
            // its source capture, which is the spec-compliant order.
            or "RegExp";
        var instancePrototype = !deferInstancePrototypeResolution && previousNewTarget != null
            ? ResolveInstancePrototype(previousNewTarget)
            : prototype;

        // OrdinaryCreateFromConstructor: when the resolved prototype is not an
        // object (the function's `prototype` property was overwritten with a
        // primitive), the new instance falls back to %Object.prototype% — which a
        // default `new JSObject()` already adopts.
        //
        // Installed by the constructor rather than by an initializer that overwrites what
        // the constructor just set. The end state is identical, but the second write looked
        // like a [[SetPrototypeOf]] on a live object — prototypeChain was no longer null —
        // so it published a global prototype-mutation notice and retired every
        // prototype-keyed inline-cache entry in the process. Once per `new`. That is the
        // defect P1-2's guard was written to prevent (see JSObject.BasePrototypeObject),
        // reached by a path that stepped around it: measured at 200 001 invalidations for
        // 200 000 allocations, against 0 for the same objects built as literals, halving the
        // hit rate at an inherited-method site in any loop that also allocates.
        JSValue obj = instancePrototype != null
            ? new JSObject(instancePrototype)
            : new JSObject();
        var a1 = a.OverrideThis(obj);
        if (ec != null)
            ec.CurrentNewTarget = previousNewTarget ?? this;

        JSValue r;
        var context = JSEngine.Current as JSContext;
        var scriptHostMode = context?.Options.ScriptHostMode == true;
        using var suspendedWithScope = scriptHostMode ? context?.SuspendWithScopes() : null;
        using var withFallback = context?.PushWithFallbackScopes(CapturedWithFallbackScopes);
        using var withScope = context?.PushWithScopes(CapturedWithObjects, capturedEvalEnvironments);
        using var capturedEvalScope = context?.PushDirectEvalBindings(CapturedDirectEvalBindings);

        // Track the executing function across [[Construct]] just as [[Call]] does,
        // so a function invoked from within this constructor's body observes this
        // function as its (legacy) caller. Without this, the strict-mode poison of
        // `.caller` cannot be reached for a callee invoked from a constructor body.
        var previousExecutingFunction = JSEngine.ExecutingFunction;
        JSEngine.ExecutingFunction = this;
        var trackLegacyCaller = HasLegacyCallerArguments;
        var savedLegacyFrame = default(LegacyFrame);
        if (trackLegacyCaller)
            PushLegacyFrame(previousExecutingFunction, in a1, out savedLegacyFrame);
        try
        {
            // [[Construct]] must run the body under its own strict-mode setting,
            // mirroring [[Call]] in InvokeFunction: a strict function constructed via
            // `new` performs strict property [[Set]] semantics (the runtime strict
            // flag is read by JSValue's set accessors through IsStrictModeEnabled).
            using (JSEngine.EnterStrictMode(IsStrictMode))
                // A constructor body ending in `return g()` produces a JSTailCall sentinel under
                // BROILER_SCRIPT_HOST (the proper-tail-call trampoline that [[Call]] unwraps in its
                // loop). [[Construct]] invokes the delegate directly, so it must resolve the sentinel
                // to g()'s real value before the "explicit object return vs new instance" decision —
                // otherwise the raw JSTailCall object leaks out (e.g. `new (function(){return {a:1}})().a`
                // was undefined). Mirrors InvokeCallback.
                r = JSTailCall.Resolve(SelectInvocationDelegate()(a1) ?? JSUndefined.Value);
        }
        finally
        {
            if (trackLegacyCaller)
                PopLegacyFrame(in savedLegacyFrame);
            JSEngine.ExecutingFunction = previousExecutingFunction;
            if (ec != null)
                ec.CurrentNewTarget = restoreNewTarget;
        }

        if (r.IsObject)
        {
            // An ordinary (user-defined) function that explicitly returns a
            // distinct object yields that object as-is, preserving its own
            // prototype. Native built-in constructors instead allocate their
            // exotic instance here and need the newTarget-derived prototype
            // applied to support subclassing.
            //
            // The one exception is a native ctor that, when invoked directly
            // (not subclassed), returns a *boxed primitive* — e.g. Object(value)
            // performing ToObject(value) into a Number/String/Boolean/Symbol
            // wrapper. That wrapper already carries the correct, type-specific
            // prototype (%Number.prototype% etc.); overwriting it with this
            // function's own .prototype (%Object.prototype%) would make
            // `new Object(1).constructor` resolve to Object instead of Number.
            var subclassing = previousNewTarget != null && !ReferenceEquals(previousNewTarget, this);
            // When not subclassing, a native constructor that returns an object which already carries its
            // own correct prototype must keep it rather than have this function's .prototype
            // (%Object.prototype%) forced onto it. This covers a boxed primitive (Number/String/Boolean
            // wrapper or a Symbol object) and `Object(value)` performing ToObject, which returns the
            // *existing* argument object unchanged — clobbering its prototype would corrupt it (e.g.
            // resetting a passed-in Date's prototype, or making `new Object(1).constructor` → Object).
            // A freshly-allocated exotic instance (typed arrays, etc.) is returned distinct from the
            // argument list and still receives the newTarget-derived prototype below.
            var keepsOwnPrototype = !subclassing
                && (r is JSPrimitiveObject || r is Broiler.JavaScript.BuiltIns.Symbol.JSSymbolObject
                    || ReturnedAnInputArgument(r, a));
            if ((!IsOrdinaryUserFunction && !keepsOwnPrototype) || ReferenceEquals(r, obj))
            {
                if (deferInstancePrototypeResolution && previousNewTarget != null)
                    instancePrototype = ResolveInstancePrototype(previousNewTarget);

                r.BasePrototypeObject = instancePrototype;
            }

            return r;
        }

        return obj;
    }

    // True when the constructor returned one of its own (positional) arguments — i.e. an object it did
    // not allocate, such as `Object(existingObject)` returning that object via ToObject. Such a
    // passthrough already has its own prototype and must not have the constructor's .prototype forced
    // onto it.
    private static bool ReturnedAnInputArgument(JSValue result, in Arguments a)
    {
        for (var i = 0; i < a.Length; i++)
            if (ReferenceEquals(a.GetAt(i), result))
                return true;

        return false;
    }

    public JSValue InvokeSuper(in Arguments a)
    {
        using var realmScope = EnterRealm();
        var context = JSEngine.Current as JSContext;
        var scriptHostMode = context?.Options.ScriptHostMode == true;
        using var suspendedWithScope = scriptHostMode ? context?.SuspendWithScopes() : null;
        using var withFallback = context?.PushWithFallbackScopes(CapturedWithFallbackScopes);
        using var withScope = context?.PushWithScopes(CapturedWithObjects, capturedEvalEnvironments);
        using var capturedEvalScope = context?.PushDirectEvalBindings(CapturedDirectEvalBindings);
        JSValue r;
        try
        {
            r = SelectInvocationDelegate()(in a) ?? JSUndefined.Value;
        }
        catch (NullReferenceException ex)
        {
            throw JSEngine.NewReferenceError(ex.Message);
        }
        if (r.IsObject)
            return r;

        return a.This;
    }

    public override JSValue InvokeFunction(in Arguments a)
    {
        var previousExecutingFunction = JSEngine.ExecutingFunction;
        // Item 4-4's denominator. Counted here rather than taken from item 4-1's call feedback,
        // which is compile-time gated and so counts instrumented calls rather than calls; and the
        // caller is already in hand, which is what makes "calls made FROM a promoted function" —
        // the only surface inlining can address — answerable at all.
        if (CallPathDiagnostics.Enabled)
        {
            CallPathDiagnostics.RecordCall(
                IsOrdinaryUserFunction,
                previousExecutingFunction is JSFunction caller && caller.tieringState?.IsPromoted == true);
        }

        var current = this;
        var currentArguments = a;
        try
        {
            while (true)
            {
                JSValue result;
                JSEngine.ExecutingFunction = current;

                var trackLegacyCaller = current.HasLegacyCallerArguments;
                if (CallPathDiagnostics.Enabled)
                    CallPathDiagnostics.RecordEntryShape(trackLegacyCaller, current.CoerceThisOnInvoke);
                var savedLegacyFrame = default(LegacyFrame);
                if (trackLegacyCaller)
                    current.PushLegacyFrame(previousExecutingFunction, in currentArguments, out savedLegacyFrame);

                using (current.EnterRealm())
                using (JSEngine.EnterStrictMode(current.IsStrictMode))
                {
                    var context = JSEngine.Current as JSContext;
                    var scriptHostMode = context?.Options.ScriptHostMode == true;
                    using var suspendedWithScope = scriptHostMode ? context?.SuspendWithScopes() : null;
                    using var withFallback = context?.PushWithFallbackScopes(current.CapturedWithFallbackScopes);
                    using var withScope = context?.PushWithScopes(current.CapturedWithObjects, current.capturedEvalEnvironments);
                    using var capturedEvalScope = context?.PushDirectEvalBindings(current.CapturedDirectEvalBindings);
                    try
                    {
                        var invocationDelegate = current.SelectInvocationDelegate();
                        result = invocationDelegate(current.CoerceThisOnInvoke ? currentArguments.OverrideThis(CoerceNonStrictThis(currentArguments.This)) : currentArguments) ?? JSUndefined.Value;
                    }
                    catch (NullReferenceException ex)
                    {
                        throw JSEngine.NewReferenceError(ex.Message);
                    }
                    finally
                    {
                        if (trackLegacyCaller)
                            current.PopLegacyFrame(in savedLegacyFrame);
                    }
                }

                if (result is not JSTailCall tailCall)
                    return result;

                // The fast loop dispatches a tail call by re-entering the target's
                // delegate (current.f) directly, bypassing its InvokeFunction override.
                // Subclasses that override InvokeFunction to enforce an invariant — a
                // class constructor's "cannot be invoked without 'new'" guard — must not
                // be shortcut this way, or a tail-positioned call (`() => SomeClass()`)
                // would skip the guard. Route those through the virtual InvokeFunction.
                if (tailCall.Target is not JSFunction jsFunction || !jsFunction.SupportsTailCallLoop)
                    return tailCall.Target.InvokeFunction(tailCall.Arguments);

                // The function that produced this tail call becomes the caller
                // of the tail-called function, mirroring the stack-frame based
                // legacy caller semantics of reference engines.
                previousExecutingFunction = current;
                current = jsFunction;
                currentArguments = tailCall.Arguments;
            }
        }
        finally
        {
            JSEngine.ExecutingFunction = previousExecutingFunction;
        }
    }

    /// <summary>
    /// Invokes this function's compiled body for a native callback site (e.g.
    /// Array.prototype.map/filter/forEach) and resolves any proper-tail-call
    /// sentinel it returns. A raw <c>f(a)</c> call does not trampoline tail
    /// calls, so under BROILER_SCRIPT_HOST a callback ending in <c>return g()</c>
    /// would otherwise leak a <see cref="JSTailCall"/> object to the native
    /// caller instead of g()'s actual result.
    /// </summary>
    internal JSValue InvokeCallback(in Arguments a)
    {
        // Counted apart from InvokeFunction (item 4-4). The two are not the same operation — this
        // one takes one `using` scope where that takes five, and skips the executing-function and
        // legacy-caller bookkeeping entirely — so a total that merged them would price a call at
        // an average of two paths that differ by most of their cost.
        if (CallPathDiagnostics.Enabled)
            CallPathDiagnostics.RecordCallbackCall();

        using var realmScope = EnterRealm();
        // A native callback site is still a [[Call]], and the scopes a function CLOSED OVER are
        // part of what it is. Skipping them here made a closure resolve its free names when
        // called directly and fail the moment it was handed to Array.prototype.map,
        // Set/Map.prototype.forEach, a JSON reviver or replacer — `eval("0,function(x){ return
        // b + x; }")` threw "b is not defined" from inside map and returned b + x from a plain
        // call, and a function created inside `with (o)` lost o the same way.
        using var capturedScopes = EnterCapturedScopes();
        var invocationDelegate = SelectInvocationDelegate();
        return JSTailCall.Resolve((CoerceThisOnInvoke ? invocationDelegate(a.OverrideThis(CoerceNonStrictThis(a.This))) : invocationDelegate(in a)) ?? JSUndefined.Value);
    }

    /// <summary>
    /// Takes over the scopes <paramref name="function"/> closed over, with its delegate: a class is a function object of its
    /// own, which runs its constructor's delegate.
    /// </summary>
    private protected void TakeCapturedScopes(JSFunction function)
    {
        CapturedWithObjects = function.CapturedWithObjects;
        capturedEvalEnvironments = function.capturedEvalEnvironments;
        CapturedWithFallbackScopes = function.CapturedWithFallbackScopes;
        CapturedDirectEvalBindings = function.CapturedDirectEvalBindings;
    }

    /// <summary>
    /// Re-establishes, for the duration of one invocation, the scopes this function closed over
    /// but which are not part of its compiled body: a captured <c>with</c> chain, the <c>with</c>
    /// lexical fallbacks, and the bindings of the direct eval that created it. The same four
    /// scopes <see cref="InvokeFunction"/> pushes, in the same order.
    /// </summary>
    /// <remarks>
    /// A function carrying none of them — which is almost every function — only has the bindings a
    /// function that eval code created is running with taken off, where there are any, so the
    /// callback path keeps costing what it did.
    /// </remarks>
    internal CapturedScopeGuard EnterCapturedScopes()
    {
        if (JSEngine.Current is not JSContext context)
            return default;

        if (CapturedDirectEvalBindings == null && CapturedWithObjects == null && CapturedWithFallbackScopes == null)
            return new CapturedScopeGuard(null, null, null, context.PushDirectEvalBindings(null));

        return new CapturedScopeGuard(
            context.Options.ScriptHostMode ? context.SuspendWithScopes() : null,
            context.PushWithFallbackScopes(CapturedWithFallbackScopes),
            context.PushWithScopes(CapturedWithObjects, capturedEvalEnvironments),
            context.PushDirectEvalBindings(CapturedDirectEvalBindings));
    }

    // Disposes the four scopes in the reverse order they were established, which is what the
    // stacked `using var` declarations in InvokeFunction do.
    internal readonly struct CapturedScopeGuard(
        IDisposable suspendedWithScope,
        IDisposable withFallbackScope,
        IDisposable withScope,
        IDisposable directEvalScope) : IDisposable
    {
        public void Dispose()
        {
            directEvalScope?.Dispose();
            withScope?.Dispose();
            withFallbackScope?.Dispose();
            suspendedWithScope?.Dispose();
        }
    }

    // Function.prototype has no own `valueOf`: per the spec it simply inherits
    // %Object.prototype.valueOf%, so `Function.prototype.hasOwnProperty("valueOf")`
    // must be false (test262: built-ins/Function/prototype/S15.3.4_A4).

    [JSPrototypeMethod]
    [JSExport("call", Length = 1)]
    public static JSValue Call(in Arguments a)
    {
        var a1 = a.CopyForCall();
        return a.This.InvokeFunction(a1);
    }

    [JSPrototypeMethod]
    [JSExport("apply", Length = 2)]
    public static JSValue Apply(in Arguments a)
    {
        var ar = a.CopyForApply();
        return a.This.InvokeFunction(ar);
    }

    [JSPrototypeMethod]
    [JSExport("bind", Length = 1)]
    public static JSValue Bind(in Arguments a)
    {
        if (!a.This.IsFunction)
            throw JSEngine.NewTypeError("Bind target is not a function");

        var target = a.This;
        var originalFunction = target as JSFunction;
        var boundTargetFunction = originalFunction?.BoundTargetFunction != null && !originalFunction.BoundTargetFunction.IsUndefined
            ? originalFunction.BoundTargetFunction
            : target;
        var targetName = target[KeyStrings.name];
        var boundName = $"bound {(targetName.IsString ? targetName.StringValue : string.Empty)}";
        // SetFunctionLength: the bound length is derived from the target's "length" only when it is an
        // OWN property (HasOwnProperty) whose value is a Number; a missing-own or non-Number (Symbol,
        // string, …) length is ignored and the bound length defaults to 0. Reading it must not attempt a
        // ToNumber coercion that would throw (e.g. on a Symbol), and an inherited "length" must not leak.
        var boundArgsLength = Math.Max(a.Length - 1, 0);
        double boundLength = 0;
        if (target is JSObject targetObject
            && !targetObject.GetOwnPropertyDescriptor(KeyStrings.length.ToJSValue()).IsUndefined)
        {
            var targetLengthValue = target[KeyStrings.length];
            // Step 6.b: max(ToIntegerOrInfinity(targetLen) - argCount, 0), the shared library's
            // ToIntegerOrInfinity (SJL-4.5); +∞ stays +∞, and -∞ and NaN give 0.
            if (targetLengthValue.IsNumber)
                boundLength = Math.Max(IntegerConversions.ToIntegerOrInfinity(targetLengthValue.DoubleValue) - boundArgsLength, 0);
        }
        var copy = a;
        var fx = new JSFunction((in Arguments a2) => { return target.InvokeFunction(copy.CopyForBind(a2)); }, StringSpan.Empty, StringSpan.Empty, 0, createPrototype: false)
        {
            prototype = originalFunction?.prototype,
            constructor = originalFunction?.constructor,
            BoundTargetFunction = boundTargetFunction,
            BoundConstructTarget = target,
            BoundConstructArguments = copy
        };
        if (originalFunction != null)
            fx.prototypeChain = originalFunction.prototypeChain;
        fx.FastAddValue(KeyStrings.name, CreateString(boundName), JSPropertyAttributes.ConfigurableReadonlyValue);
        fx.FastAddValue(KeyStrings.length, CreateNumber(boundLength), JSPropertyAttributes.ConfigurableReadonlyValue);

        // Function.prototype.toString of a bound function is the implementation-defined
        // NativeFunction form with NO name: the bound "name" property ("bound …") is not a
        // valid identifier to splice into the source, so the rendering must omit it rather
        // than fall back to the "native" placeholder
        // (test262 staging/sm/Function/function-toString-builtin-name).
        fx.OverrideSource("function () { [native code] }");

        return fx;
    }

    [JSPrototypeMethod]
    [JSExport("toString", Length = 0)]
    public new static JSValue ToString(in Arguments a)
    {
        if (a.This is not JSFunction fx)
        {
            // Per spec (Function.prototype.toString), any callable object (e.g. a Proxy whose
            // target is callable) returns an implementation-defined NativeFunction representation.
            if (a.This is JSObject { IsFunction: true })
                return CreateString("function () { [native code] }");

            throw JSEngine.NewTypeError($"Function.prototype.toString cannot be called with non function");
        }
        
        var source = fx.source;
        if (source.IsEmpty)
            return CreateString(string.Empty);

        if (source.Source.Length != source.Length || source.Offset != 0)
            source = source.Value;

        // Function.prototype.toString must NOT normalise line terminator sequences:
        // a function whose source was written with CR or CRLF line endings toStrings
        // with those exact characters preserved (test262
        // Function/prototype/toString/line-terminator-normalisation-*). Return the
        // verbatim source text.
        return CreateString(source.Source);
    }

    /// <summary>
    /// Throws the TypeError a derived class constructor produces when its body
    /// returns a value that is neither an object nor <c>undefined</c>
    /// (OrdinaryCallEvaluateBody / [[Construct]] step 13c). Declared to return
    /// <see cref="JSValue"/> so it can sit in a value-producing conditional arm.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static JSValue ThrowDerivedConstructorReturnTypeError()
        => throw JSEngine.NewTypeError("Derived constructors may only return object or undefined");

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static JSValue InvokeSuperConstructor(JSValue newTarget, JSValue super, in Arguments a)
    {
        var @this = a.This;

        // The active new target (the most-derived constructor of the `new`
        // expression) was moved onto the running call-stack item when this
        // derived constructor's body began executing, which cleared
        // JSContext.CurrentNewTarget (see CallStackItem). Restore it for the
        // superclass [[Construct]] so the instance super() allocates carries the
        // most-derived prototype and `new.target` observed inside the superclass
        // is the original new target — not the immediate superclass.
        //
        // When the caller threads in the lexically-captured new.target (non-null), use
        // it: a super() invoked from inside an arrow function runs on the arrow's own
        // call-stack item, which carries no new target, so JSEngine.NewTarget would be
        // undefined there and the superclass [[Construct]] would allocate with the
        // immediate superclass's prototype (so the instance is not `instanceof` the
        // derived class). The lexical new.target is inherited correctly across arrows.
        var ec = JSEngine.Current as IJSExecutionContext;
        var activeNewTarget = newTarget is { } nt && !nt.IsNullOrUndefined ? newTarget : JSEngine.NewTarget;
        var previousNewTarget = ec?.CurrentNewTarget;
        if (ec != null && activeNewTarget != null)
            ec.CurrentNewTarget = activeNewTarget;

        try
        {
            var r = super.CreateInstance(a.OverrideThis(a.This));
            return r?.IsObject == true ? r : @this ?? new JSObject();
        }
        finally
        {
            if (ec != null)
                ec.CurrentNewTarget = previousNewTarget;
        }
    }

    [JSExport(IsConstructor = true, Length = 1)]
    internal new static JSValue Constructor(in Arguments args)
        => CreateDynamicFunction(in args, "function");

    internal static JSValue CreateDynamicFunction(in Arguments args, string functionKind)
    {
        var len = args.Length;

        JSValue body = null;
        var al = args.Length;
        var last = al - 1;
        var sargs = new List<string>();
        
        for (var ai = 0; ai < al; ai++)
        {
            var item = args.GetAt(ai);

            if (ai == last)
            {
                body = item;
            }
            else
            {
                sargs.Add(item.ToString());
            }
        }

        // An absent body is the empty String.
        var bodyText = body == null ? string.Empty : body.IsString ? body.StringValue : body.ToString();

        // HostEnsureCanCompileStrings: the host is asked once every argument has been converted and
        // before anything is parsed, at EVERY arity. The argument-less shortcut below used to return
        // before this dispatch, so new Function() - and the same call to the async, generator and
        // async-generator constructors, which share this path - compiled under a host that refuses
        // dynamic code.
        string location = null;
        var context = JSEngine.Current as IJSExecutionContext;
        context?.DispatchEvalEvent(ref bodyText, ref location);

        // A handler that rewrote the empty body, or set a location, gets the general path below, as it
        // does at the other dispatch sites.
        if (len == 0 && string.IsNullOrEmpty(bodyText) && location == null)
        {
            // Build from an anonymous function expression so the body gets no
            // `anonymous` self-binding (CreateDynamicFunction uses OrdinaryFunctionCreate,
            // not a named function expression), then stamp the spec name/source.
            var emptyFn = CoreScript.Evaluate($"({functionKind} () {{\n\n}})", "internal");
            return FinalizeDynamicFunction(emptyFn, $"{functionKind} anonymous(\n) {{\n\n}}");
        }

        var parameterText = string.Join(",", sargs);

        // The function is written in the global scope (its [[Environment]] is the realm's global environment), also where eval
        // code calls the constructor.
        using var ownCompilation = (context as JSContext)?.SuspendDirectEvalCompilation();

        // The function is built from an *anonymous* function expression: the spec's
        // CreateDynamicFunction uses OrdinaryFunctionCreate (no self-name binding),
        // so the body must not see an `anonymous` binding (`new Function("return
        // typeof anonymous")()` === "undefined"). The name "anonymous" and the
        // toString source are stamped on afterward.
        var source = $"({functionKind} ({parameterText}\n) {{\n{bodyText}\n}})";
        var specSource = $"{functionKind} anonymous({parameterText}\n) {{\n{bodyText}\n}}";

        // §20.2.1.1.1 CreateDynamicFunction parses the parameter text and the body
        // text separately (as FormalParameters and FunctionBody) before assembling
        // the whole function. Validating only the concatenated source lets a comment,
        // template or stray `)` in the parameters escape into the body (or vice
        // versa) and close the parameter list early — e.g. `new Function("/*", "*/){")`
        // would otherwise parse as a valid empty function. Compile each part on its
        // own (against the same assembled shape, with the other part empty) so such an
        // injection surfaces as a SyntaxError.
        //
        // Each part is a script without top-level await under the current context's options, as
        // CoreScript.Evaluate compiles the whole below: the function's text is never a module, and
        // never awaits at its own top level, even when the code that called the constructor may.
        var loc = location ?? "internal";
        var compilationOptions = (JSEngine.Current as JSContext)?.CompilationOptions ?? default;
        // The shared syntax library parses the parameters and the body each alone, under the FormalParameters and
        // FunctionBody goals with the function's kind (decision D44), as CreateDynamicFunction's steps 18 to 20 do; a
        // refusal is a SyntaxError. Until window W2 this was so only behind SJL-14.2's test-only switch (decision D43),
        // and each part was otherwise compiled alone in the assembled shape.
        try
        {
            Broiler.JavaScript.Parser.Bridge.SharedSyntaxBridge.CheckDynamicFunction(parameterText, bodyText, functionKind switch
            {
                "function*" => Broiler.JavaScript.Parser.Bridge.BridgeFunctionKind.Generator,
                "async function" => Broiler.JavaScript.Parser.Bridge.BridgeFunctionKind.Async,
                "async function*" => Broiler.JavaScript.Parser.Bridge.BridgeFunctionKind.AsyncGenerator,
                _ => Broiler.JavaScript.Parser.Bridge.BridgeFunctionKind.Normal,
            });
        }
        catch (FastParseException ex)
        {
            throw JSEngine.NewSyntaxError(ex.Message);
        }

        _ = CoreScript.Compile(source, loc, codeCache: null, compilationOptions: compilationOptions);
        return FinalizeDynamicFunction(CoreScript.Evaluate(source, loc, context?.CodeCache), specSource);
    }

    // Stamp the spec name ("anonymous") and toString source onto a freshly built
    // dynamic function (see CreateDynamicFunction). The function itself is anonymous,
    // so SetFunctionName is observable as the "anonymous" name property.
    private static JSValue FinalizeDynamicFunction(JSValue function, string specSource)
    {
        if (function is JSFunction jsFunction)
        {
            jsFunction.SetNameProperty("anonymous");
            jsFunction.OverrideSource(specSource);
        }

        return function;
    }

    internal static JSValue CoerceNonStrictThis(JSValue value)
    {
        if (value == null || value.IsNullOrUndefined)
            return JSEngine.CurrentContext as JSValue ?? JSUndefined.Value;

        if (value.IsObject)
            return value;

        return CreatePrimitiveObject(value);
    }

    public override bool ConvertTo(Type type, out object value)
    {
        if (typeof(Delegate).IsAssignableFrom(type))
        {
            // create delegate....
            value = CreateClrDelegate(type, this);
            return true;
        }

        if (type.IsAssignableFrom(typeof(JSFunction)))
        {
            value = this;
            return true;
        }

        if (type == typeof(object))
        {
            value = this;
            return true;
        }

        return base.ConvertTo(type, out value);
    }

    internal static Func<Type, IJSFunction, object> CreateClrDelegateFactory;

    static object CreateClrDelegate(Type type, JSFunction function)
    {
        if (CreateClrDelegateFactory == null)
            throw new InvalidOperationException("CreateClrDelegateFactory not initialized. The Broiler.JavaScript.LinqExpressions assembly must be loaded before calling CreateClrDelegate.");
        return CreateClrDelegateFactory(type, function);
    }
}
