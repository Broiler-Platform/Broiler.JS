using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Globalization;
using Broiler.JavaScript.BuiltIns.Array;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.BuiltIns.Boolean;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.BuiltIns.Function;
using Broiler.JavaScript.Engine.Core;
using Broiler.ECMAScript.Numbers;

namespace Broiler.JavaScript.BuiltIns.Proxy;

[JSBaseClass("Object")]
[JSFunctionGenerator("Proxy")]
public partial class JSProxy : JSObject
{
    private static readonly KeyString ConstructTrapKey = KeyStrings.GetOrCreate("construct");
    private static readonly KeyString HasTrapKey = KeyStrings.GetOrCreate("has");
    private static readonly KeyString IsExtensibleTrapKey = KeyStrings.GetOrCreate("isExtensible");
    private static readonly KeyString PreventExtensionsTrapKey = KeyStrings.GetOrCreate("preventExtensions");
    private static readonly KeyString GetOwnPropertyDescriptorTrapKey = KeyStrings.GetOrCreate("getOwnPropertyDescriptor");
    readonly JSObject target;
    private readonly JSObject handler;
    private readonly bool callable;
    private readonly bool constructable;
    private bool revoked;

    // Proxy forwarding can recurse entirely in CLR methods, without entering a
    // JavaScript call frame. Stop before the runtime's last-stack-space check so
    // JavaScript catch/finally handlers can still call functions and restore the
    // prototype that caused the recursion. This is a nesting limit, not a ban on
    // visiting the same proxy again: finite reentrant traps remain valid.
    private const int MaxOperationDepth = 256;
    [ThreadStatic]
    private static int operationDepth;

    private static OperationScope EnterOperation()
    {
        if (operationDepth >= MaxOperationDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
            throw JSEngine.NewRangeError("Maximum call stack size exceeded");
        operationDepth++;
        return new OperationScope();
    }

    private readonly struct OperationScope : IDisposable
    {
        public void Dispose() => operationDepth--;
    }

    protected JSProxy((JSObject target, JSObject handler) p) : base((JSEngine.Current as IJSExecutionContext)?.ObjectPrototype)
    {
        var (target, handler) = p;
        if (target == null || handler == null)
            throw JSEngine.NewTypeError("Cannot create proxy with a non-object as target or handler");

        this.target = target;
        this.handler = handler;
        callable = IsCallableTarget(target);
        constructable = IsConstructableTarget(target);
    }

    public override bool BooleanValue => target.BooleanValue;
    public override bool IsArray => RequireTarget().IsArray;
    public override bool IsFunction => callable;

    // A Proxy has its own identity: `===` (SameValueNonNumeric) and `==` compare it by
    // reference, never by its target — `new Proxy(t, {}) === t` is false and a proxy equals
    // only itself. Inherit JSObject's Equals/StrictEquals (reference identity, plus trap-aware
    // primitive coercion for `==`); delegating to the target broke proxy identity comparison.

    internal JSObject RequireTarget()
    {
        // Also protect target-only callers such as IsArray and proxy unwrapping.
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
            throw JSEngine.NewRangeError("Maximum call stack size exceeded");

        if (revoked)
            throw JSEngine.NewTypeError("Cannot perform operation on a revoked Proxy");

        return target;
    }

    internal void Revoke() => revoked = true;

    private static bool IsCallableTarget(JSObject target) => target switch
    {
        JSFunction => true,
        JSProxy proxy => proxy.callable,
        _ => false
    };

    internal bool IsConstructable => constructable;

    private static bool IsConstructableTarget(JSObject target) => target switch
    {
        JSFunction function when function.BoundTargetFunction is JSObject boundTarget && !function.BoundTargetFunction.IsUndefined
            => IsConstructableTarget(boundTarget),
        JSFunction function => JSConstructorOperations.IsConstructor(function),
        JSProxy proxy => proxy.constructable,
        _ => false
    };

    private JSValue GetTrap(KeyString trapKey)
    {
        var trap = handler[trapKey];
        if (trap.IsNullOrUndefined)
            return JSUndefined.Value;

        if (!trap.IsFunction)
            throw JSEngine.NewTypeError($"Proxy trap '{trapKey}' is not callable (received {trap.TypeOf()})");

        return trap;
    }

    private static JSValue NormalizeTrapPropertyKey(JSValue key)
    {
        var propertyKey = key.ToKey(false);
        return propertyKey.Type switch
        {
            KeyType.UInt => CreateString(propertyKey.Index.ToString(CultureInfo.InvariantCulture)),
            KeyType.String => CreateString(propertyKey.KeyString.ToString()),
            KeyType.Symbol => (JSValue)(JSSymbol)propertyKey.Symbol,
            _ => key
        };
    }

    internal bool HasTrap(KeyString trapKey) => !GetTrap(trapKey).IsUndefined;

    internal JSObject Target => RequireTarget();

    private static JSProperty GetOwnTargetProperty(JSObject target, in PropertyKey key)
    {
        var property = key.IsSymbol
            ? target.GetInternalProperty(key.Symbol, false)
            : key.IsUInt
                ? target.GetInternalProperty(key.Index, false)
                : target.GetInternalProperty(in key.KeyString, false);

        if (!property.IsEmpty || key.IsSymbol)
            return property;

        // The invariant checks read target.[[GetOwnProperty]] per spec. An exotic
        // object can expose an own property that isn't backed by ordinary storage —
        // most notably an Array's `length` — which GetInternalProperty misses. Fall
        // back to [[GetOwnProperty]] so e.g. `Reflect.set(arr, "length", v, proxy)`
        // (from pop/shift via a Proxy) sees `length` as a real (non-configurable)
        // property rather than reporting it as absent.
        var name = key.IsUInt ? CreateNumber(key.Index) : key.KeyString.ToJSValue();
        if (target.GetOwnPropertyDescriptor(name) is JSObject descriptor && IsDataDescriptor(descriptor))
        {
            bool Flag(KeyString field) => HasDescriptorField(descriptor, field) && descriptor[field].BooleanValue;
            var attributes = JSPropertyAttributes.Value
                | (Flag(KeyStrings.configurable) ? JSPropertyAttributes.Configurable : JSPropertyAttributes.Empty)
                | (Flag(KeyStrings.enumerable) ? JSPropertyAttributes.Enumerable : JSPropertyAttributes.Empty)
                | (Flag(KeyStrings.writable) ? JSPropertyAttributes.Empty : JSPropertyAttributes.Readonly);
            var ks = key.IsUInt ? KeyString.Empty : key.KeyString;
            return new JSProperty(in ks, descriptor[KeyStrings.value], attributes);
        }

        return property;
    }

    private static string CreateKeyIdentity(in PropertyKey key)
    {
        if (key.IsSymbol)
            return $"y:{key.Symbol.Key}";

        if (key.IsUInt)
            return $"u:{key.Index}";

        return $"s:{key.KeyString.Key}";
    }

    private static string CreateSymbolKeyIdentity(uint key) => $"y:{key}";

    private static void ValidateGetInvariant(JSObject target, in PropertyKey key, JSValue trapResult)
    {
        var property = GetOwnTargetProperty(target, in key);
        if (property.IsEmpty || property.IsConfigurable)
            return;

        if (!property.IsProperty)
        {
            if (property.IsReadOnly)
            {
                var targetValue = target.GetValue(property);
                if (!trapResult.StrictEquals(targetValue))
                    throw JSEngine.NewTypeError("Proxy get trap violated an invariant for a non-configurable, non-writable property");
            }

            return;
        }

        if (property.get == null && !trapResult.IsUndefined)
            throw JSEngine.NewTypeError("Proxy get trap violated an invariant for a non-configurable accessor without a getter");
    }

    private static void ValidateSetInvariant(JSObject target, in PropertyKey key, JSValue value)
    {
        var property = GetOwnTargetProperty(target, in key);
        if (property.IsEmpty || property.IsConfigurable)
            return;

        if (!property.IsProperty)
        {
            if (property.IsReadOnly)
            {
                var targetValue = target.GetValue(property);
                if (!value.Is(targetValue).BooleanValue)
                    throw JSEngine.NewTypeError("Proxy set trap violated an invariant for a non-configurable, non-writable property");
            }

            return;
        }

        if (property.set == null)
            throw JSEngine.NewTypeError("Proxy set trap violated an invariant for a non-configurable accessor without a setter");
    }

    private static bool HasDescriptorField(JSObject descriptor, KeyString key)
        => !descriptor.GetInternalProperty(key, false).IsEmpty;

    private static bool IsAccessorDescriptor(JSObject descriptor)
        => HasDescriptorField(descriptor, KeyStrings.get) || HasDescriptorField(descriptor, KeyStrings.set);

    private static bool IsDataDescriptor(JSObject descriptor)
        => HasDescriptorField(descriptor, KeyStrings.value) || HasDescriptorField(descriptor, KeyStrings.writable);

    private static bool IsCompatibleDescriptor(JSObject descriptor, JSObject target, in JSProperty property)
    {
        if (!property.IsConfigurable)
        {
            if (HasDescriptorField(descriptor, KeyStrings.configurable) && descriptor[KeyStrings.configurable].BooleanValue)
                return false;

            if (HasDescriptorField(descriptor, KeyStrings.enumerable)
                && descriptor[KeyStrings.enumerable].BooleanValue != property.IsEnumerable)
            {
                return false;
            }
        }

        var descriptorIsAccessor = IsAccessorDescriptor(descriptor);
        var descriptorIsData = IsDataDescriptor(descriptor);

        if (property.IsProperty)
        {
            if (descriptorIsData)
                return false;

            if (!property.IsConfigurable)
            {
                if (HasDescriptorField(descriptor, KeyStrings.get)
                    && !descriptor[KeyStrings.get].Is(property.get as JSValue ?? JSUndefined.Value).BooleanValue)
                {
                    return false;
                }

                if (HasDescriptorField(descriptor, KeyStrings.set)
                    && !descriptor[KeyStrings.set].Is(property.set as JSValue ?? JSUndefined.Value).BooleanValue)
                {
                    return false;
                }
            }

            return true;
        }

        if (descriptorIsAccessor)
            return false;

        if (!property.IsConfigurable)
        {
            if (HasDescriptorField(descriptor, KeyStrings.writable))
            {
                var writable = descriptor[KeyStrings.writable].BooleanValue;
                if (property.IsReadOnly && writable)
                    return false;
            }

            if (property.IsReadOnly && HasDescriptorField(descriptor, KeyStrings.value))
            {
                var targetValue = target.GetValue(property);
                if (!descriptor[KeyStrings.value].Is(targetValue).BooleanValue)
                    return false;
            }
        }

        return true;
    }

    private static void ValidateDefinePropertyInvariant(JSObject target, in PropertyKey key, JSObject descriptor)
    {
        var property = GetOwnTargetProperty(target, in key);
        var extensibleTarget = target.IsExtensible();
        var settingConfigFalse = HasDescriptorField(descriptor, KeyStrings.configurable)
            && !descriptor[KeyStrings.configurable].BooleanValue;

        if (property.IsEmpty)
        {
            if (!extensibleTarget || settingConfigFalse)
                throw JSEngine.NewTypeError("Proxy defineProperty trap violated target invariants");

            return;
        }

        if (!IsCompatibleDescriptor(descriptor, target, in property))
            throw JSEngine.NewTypeError("Proxy defineProperty trap returned an incompatible descriptor");

        if (settingConfigFalse && property.IsConfigurable)
            throw JSEngine.NewTypeError("Proxy defineProperty trap cannot report a configurable target property as non-configurable");

        if (!property.IsConfigurable
            && !property.IsProperty
            && !property.IsReadOnly
            && HasDescriptorField(descriptor, KeyStrings.writable)
            && !descriptor[KeyStrings.writable].BooleanValue)
        {
            throw JSEngine.NewTypeError("Proxy defineProperty trap cannot make a non-configurable writable property non-writable");
        }
    }

    private static void ValidateDeleteInvariant(JSObject target, in PropertyKey key)
    {
        var property = GetOwnTargetProperty(target, in key);
        if (property.IsEmpty)
            return;

        if (!property.IsConfigurable || !target.IsExtensible())
            throw JSEngine.NewTypeError("Proxy deleteProperty trap violated target invariants");
    }

    private static void ValidateHasInvariant(JSObject target, in PropertyKey key)
    {
        var property = GetOwnTargetProperty(target, in key);
        if (property.IsEmpty)
            return;

        if (!property.IsConfigurable || !target.IsExtensible())
            throw JSEngine.NewTypeError("Proxy has trap violated target invariants");
    }

    private static void ValidateGetOwnPropertyDescriptorInvariant(JSObject target, in PropertyKey key, JSValue trapResult)
    {
        var property = GetOwnTargetProperty(target, in key);
        var extensibleTarget = target.IsExtensible();

        if (trapResult.IsUndefined)
        {
            if (!property.IsEmpty && (!property.IsConfigurable || !extensibleTarget))
                throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap cannot hide an existing property");

            return;
        }

        if (trapResult is not JSObject descriptor)
            throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap must return an object or undefined");

        var settingConfigFalse = HasDescriptorField(descriptor, KeyStrings.configurable)
            && !descriptor[KeyStrings.configurable].BooleanValue;

        if (property.IsEmpty)
        {
            if (!extensibleTarget || settingConfigFalse)
                throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap returned an incompatible descriptor");

            return;
        }

        if (!IsCompatibleDescriptor(descriptor, target, in property))
            throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap returned an incompatible descriptor");

        if (settingConfigFalse && property.IsConfigurable)
            throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap cannot report a configurable target property as non-configurable");

        if (settingConfigFalse
            && !property.IsProperty
            && HasDescriptorField(descriptor, KeyStrings.writable)
            && !descriptor[KeyStrings.writable].BooleanValue
            && !property.IsReadOnly)
        {
            throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap cannot report a writable target property as non-writable");
        }
    }

    private static void ValidateOwnKeysInvariant(JSObject target, HashSet<string> seenKeys)
    {
        void ValidateOwnKey(string identity, in JSProperty property)
        {
            if (!property.IsConfigurable)
            {
                if (!seenKeys.Remove(identity))
                    throw JSEngine.NewTypeError("Proxy ownKeys trap must include all non-configurable target keys");

                return;
            }

            if (target.IsExtensible())
                return;

            if (!seenKeys.Remove(identity))
                throw JSEngine.NewTypeError("Proxy ownKeys trap must include all keys of a non-extensible target");
        }

        if (target is not JSProxy && target.HasObservableOwnProperties)
        {
            // An exotic target (a module namespace) keeps its properties outside the storage:
            // take targetKeys from its [[OwnPropertyKeys]] and classify each key by its
            // [[GetOwnProperty]], as §10.5.11 steps 9-16 do.
            var exoticKeys = target.GetAllKeys(showEnumerableOnly: false, inherited: false);
            while (exoticKeys.MoveNext(out var hasKey, out var exoticKey, out _))
            {
                if (!hasKey)
                    continue;

                ValidateExoticOwnKey(exoticKey);
            }

            foreach (var (symbolKey, _) in target.GetSymbols().AllValues())
            {
                var symbol = GetSymbolByKeyFactory?.Invoke(symbolKey)
                    ?? throw new InvalidOperationException($"Unknown symbol key {symbolKey}");
                ValidateExoticOwnKey((JSValue)symbol);
            }

            if (!target.IsExtensible() && seenKeys.Count > 0)
                throw JSEngine.NewTypeError("Proxy ownKeys trap cannot report extra keys for a non-extensible target");

            return;
        }

        void ValidateExoticOwnKey(JSValue exoticKey)
        {
            if (target.GetOwnPropertyDescriptor(exoticKey) is not JSObject descriptor)
                return;

            var identity = CreateKeyIdentity(exoticKey.ToKey(false));
            if (!descriptor[KeyStrings.configurable].BooleanValue)
            {
                if (!seenKeys.Remove(identity))
                    throw JSEngine.NewTypeError("Proxy ownKeys trap must include all non-configurable target keys");

                return;
            }

            if (target.IsExtensible())
                return;

            if (!seenKeys.Remove(identity))
                throw JSEngine.NewTypeError("Proxy ownKeys trap must include all keys of a non-extensible target");
        }

        foreach (var (key, property) in target.GetElements().AllValues())
            ValidateOwnKey(CreateKeyIdentity(key), property);

        var properties = target.GetOwnProperties(false).GetEnumerator(false);
        while (properties.MoveNext(out KeyString key, out JSProperty property))
            ValidateOwnKey(CreateKeyIdentity(key), property);

        foreach (var (key, property) in target.GetSymbols().AllValues())
            ValidateOwnKey(CreateSymbolKeyIdentity(key), property);

        if (!target.IsExtensible() && seenKeys.Count > 0)
            throw JSEngine.NewTypeError("Proxy ownKeys trap cannot report extra keys for a non-extensible target");
    }

    public override JSValue InvokeFunction(in Arguments a)
    {
        using var operation = EnterOperation();
        // A Proxy has a [[Call]] internal method only when its target does (ProxyCreate,
        // §10.5.14), so Call on a proxy of a noncallable target throws TypeError at
        // IsCallable before any trap runs — an `apply` trap on such a proxy is never
        // reached, whether through `p()`, `Function.prototype.call.call(p)` or the host.
        if (!callable)
            throw JSEngine.NewTypeError("Proxy is not a function");

        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.apply);
        if (!fx.IsUndefined)
        {
            var args = new JSArray(a.ToArray());
            return fx.InvokeFunction(new Arguments(handler, target, a.This, args));
        }

        return target.InvokeFunction(a);
    }

    public override JSValue CreateInstance(in Arguments a)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        if (!constructable)
            throw JSEngine.NewTypeError("Proxy target is not a constructor");

        var ec = JSEngine.Current as IJSExecutionContext;
        var newTarget = ec?.CurrentNewTarget ?? this;
        var constructTrap = GetTrap(ConstructTrapKey);
        if (!constructTrap.IsUndefined)
        {
            var args = new JSArray(a.ToArray());
            var result = constructTrap.InvokeFunction(new Arguments(handler, target, args, newTarget));
            if (!result.IsObject)
                throw JSEngine.NewTypeError("Proxy construct trap must return an object");

            return result;
        }

        var previousNewTarget = ec?.CurrentNewTarget;

        if (ec != null && previousNewTarget == null)
            ec.CurrentNewTarget = this;

        try
        {
            return target.CreateInstance(a);
        }
        finally
        {
            if (ec != null)
                ec.CurrentNewTarget = previousNewTarget;
        }
    }

    public override JSValue DefineProperty(JSValue key, JSObject propertyDescription)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.defineProperty);
        if (!fx.IsUndefined)
        {
            // §10.5.6 step 9: the trap receives FromPropertyDescriptor(Desc), whose
            // fields appear in the canonical §6.2.5.4 order — not the order the
            // caller happened to write them in.
            var result = fx.InvokeFunction(new Arguments(handler, target, NormalizeTrapPropertyKey(key), CanonicalizeTrapDescriptor(propertyDescription)));
            if (!result.BooleanValue)
                return JSBoolean.False;

            ValidateDefinePropertyInvariant(target, key.ToKey(false), propertyDescription);
            return JSBoolean.True;
        }

        return target.DefineProperty(key, propertyDescription);
    }

    // FromPropertyDescriptor (§6.2.5.4): emit only the present fields, in the order
    // value, writable, get, set, enumerable, configurable. Desc's attributes are the booleans
    // ToPropertyDescriptor made of what the caller wrote.
    private static JSObject CanonicalizeTrapDescriptor(JSObject descriptor)
    {
        var result = new JSObject();
        CopyTrapField(descriptor, result, KeyStrings.value);
        CopyTrapField(descriptor, result, KeyStrings.writable, isAttribute: true);
        CopyTrapField(descriptor, result, KeyStrings.get);
        CopyTrapField(descriptor, result, KeyStrings.set);
        CopyTrapField(descriptor, result, KeyStrings.enumerable, isAttribute: true);
        CopyTrapField(descriptor, result, KeyStrings.configurable, isAttribute: true);
        return result;
    }

    private static void CopyTrapField(JSObject source, JSObject result, in KeyString field, bool isAttribute = false)
    {
        var property = source.GetInternalProperty(field, false);
        if (property.IsEmpty)
            return;

        var value = source[field];
        if (isAttribute)
            value = value.BooleanValue ? BooleanTrue : BooleanFalse;

        result.FastAddValue(field, value, JSPropertyAttributes.EnumerableConfigurableValue);
    }

    public override JSValue DefineProperty(in KeyString name, JSObject pd) => DefineProperty(name.ToJSValue(), pd);

    public override JSValue DefineProperty(uint key, JSObject pd) => DefineProperty(CreateString(key.ToString(CultureInfo.InvariantCulture)), pd);

    public override JSValue DefineProperty(IJSSymbol name, JSObject pd) => DefineProperty((JSValue)(JSSymbol)name, pd);

    // A public class field initializer is CreateDataPropertyOrThrow, an observable
    // [[DefineOwnProperty]] — so on a Proxy receiver (via a `return`-override base)
    // it must fire the defineProperty trap and throw if the define is rejected.
    public override void CreateDataProperty(KeyString key, JSValue value) => CreateDataPropertyOrThrow(key.ToJSValue(), value);

    public override void CreateDataProperty(uint index, JSValue value) => CreateDataPropertyOrThrow(CreateString(index.ToString(CultureInfo.InvariantCulture)), value);

    public override void CreateDataProperty(JSValue key, JSValue value) => CreateDataPropertyOrThrow(key, value);

    private void CreateDataPropertyOrThrow(JSValue key, JSValue value)
    {
        var descriptor = CreateDataDescriptor(value, JSPropertyAttributes.EnumerableConfigurableValue);
        var result = DefineProperty(key, descriptor);
        if (result.IsBoolean && !result.BooleanValue)
            throw JSEngine.NewTypeError($"Cannot define property {key} on proxy");
    }

    public override JSValue Delete(JSValue index)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.deleteProperty);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target, NormalizeTrapPropertyKey(index)));
            if (!result.BooleanValue)
                return JSBoolean.False;

            ValidateDeleteInvariant(target, index.ToKey(false));
            return JSBoolean.True;
        }

        return target.Delete(index);
    }

    public override JSValue Delete(in KeyString key) => Delete(key.ToJSValue());

    public override JSValue Delete(uint key) => Delete(CreateString(key.ToString(CultureInfo.InvariantCulture)));

    public override JSValue Delete(IJSSymbol symbol) => Delete((JSValue)(JSSymbol)symbol);

    public override JSValue GetOwnPropertyDescriptor(JSValue name)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(GetOwnPropertyDescriptorTrapKey);
        if (fx.IsUndefined)
            return target.GetOwnPropertyDescriptor(name);

        var result = fx.InvokeFunction(new Arguments(handler, target, NormalizeTrapPropertyKey(name)));
        var key = name.ToKey(false);

        if (result.IsUndefined)
        {
            ValidateGetOwnPropertyDescriptorInvariant(target, in key, JSUndefined.Value);
            return JSUndefined.Value;
        }

        if (result is not JSObject resultObject)
            throw JSEngine.NewTypeError("Proxy getOwnPropertyDescriptor trap must return an object or undefined");

        // §10.5.5 [[GetOwnProperty]] step 9: the trap result is converted with
        // ToPropertyDescriptor — reading enumerable/configurable/value/writable/get/set through
        // its own [[HasProperty]]/[[Get]] (observable, in that fixed order) — and callers get that
        // own record, never the raw trap object. An exotic descriptor (e.g. a Proxy) thus has its
        // field accessors invoked exactly once here (test262 sm/Iterator/.../proxy-accesses).
        var descriptor = DescriptorFromTrapResult(resultObject);
        ValidateGetOwnPropertyDescriptorInvariant(target, in key, descriptor);
        return descriptor;
    }

    // ToPropertyDescriptor over the getOwnPropertyDescriptor trap result: copy each present field
    // into a fresh own record, using [[HasProperty]] for presence and [[Get]] for the value, in the
    // spec's fixed field order (so a descriptor whose access is observable — a Proxy descriptor —
    // sees has/get for each field in that order).
    private static JSObject DescriptorFromTrapResult(JSObject trapResult)
    {
        var record = new JSObject();

        void CopyField(in KeyString field)
        {
            if (!trapResult.HasProperty(field.ToJSValue()).BooleanValue)
                return;

            record.FastAddValue(field, trapResult[field], JSPropertyAttributes.EnumerableConfigurableValue);
        }

        CopyField(KeyStrings.enumerable);
        CopyField(KeyStrings.configurable);
        CopyField(KeyStrings.value);
        CopyField(KeyStrings.writable);
        CopyField(KeyStrings.get);
        CopyField(KeyStrings.set);
        return record;
    }

    internal protected override JSValue GetValue(IJSSymbol key, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.get);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target, (JSValue)(JSSymbol)key, receiver));
            ValidateGetInvariant(target, PropertyKey.FromSymbol(key), result);
            return result;
        }

        return target.GetValue(key, receiver, throwError);
    }

    internal protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        // A private member is not a property lookup: it operates on this object's
        // own private elements and never consults the target or a Proxy trap. A
        // proxy that does not itself carry the private name (the common case) fails
        // the brand check with a TypeError; a proxy handed a private field via a
        // constructor return-override holds it as its own slot.
        if (IsPrivateName(in key))
            return base.GetValue(key, receiver, throwError);

        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.get);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target, key.ToJSValue(), receiver));
            ValidateGetInvariant(target, key, result);
            return result;
        }

        return target.GetValue(key, receiver, throwError);
    }

    public override JSValue GetValue(uint key, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.get);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target, CreateString(key.ToString(CultureInfo.InvariantCulture)), receiver));
            ValidateGetInvariant(target, key, result);
            return result;
        }

        return target.GetValue(key, receiver, throwError);
    }

    internal protected override bool SetValue(KeyString name, JSValue value, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        // Private member writes bypass the target and the set trap (see GetValue).
        if (IsPrivateName(in name))
            return base.SetValue(name, value, receiver, throwError);

        // `proxy.__proto__ = v` is an ordinary [[Set]]: it invokes the "set" trap with
        // the property key "__proto__" (the magic %Object.prototype% accessor is only
        // reached when [[Set]] forwards to an ordinary target). It must NOT short-circuit
        // to [[SetPrototypeOf]] here — that path belongs to Object.setPrototypeOf / the
        // "setPrototypeOf" trap (test262 Proxy/set/call-parameters-prototype-dunder-proto).
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.set);
        if (!fx.IsUndefined)
        {
            var setResult = fx.InvokeFunction(new Arguments(handler, target, name.ToJSValue(), value, receiver));
            if (!setResult.BooleanValue)
                return false;

            ValidateSetInvariant(target, name, value);
            return true;
        }

        // No set trap: [[Set]] is a plain forward to the target with the original receiver
        // (the target's ordinary [[Set]] runs an accessor's setter with that receiver, or
        // rejects a read-only data property). The earlier receiver-own-property pre-check
        // re-read the descriptor, double-counting the forwarded getOwnPropertyDescriptor
        // (test262 Proxy/set/trap-is-missing-receiver-multiple-calls).
        return target.SetValue(name, value, receiver, throwError);
    }

    public override bool SetValue(uint name, JSValue value, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.set);
        if (!fx.IsUndefined)
        {
            var setResult = fx.InvokeFunction(new Arguments(handler, target, CreateString(name.ToString(CultureInfo.InvariantCulture)), value, receiver));
            if (!setResult.BooleanValue)
                return false;

            ValidateSetInvariant(target, name, value);
            return true;
        }

        return target.SetValue(name, value, receiver, throwError);
    }

    internal protected override bool SetValue(IJSSymbol name, JSValue value, JSValue receiver, bool throwError = true)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.set);
        if (!fx.IsUndefined)
        {
            var setResult = fx.InvokeFunction(new Arguments(handler, target, (JSValue)(JSSymbol)name, value, receiver));
            if (!setResult.BooleanValue)
                return false;

            ValidateSetInvariant(target, PropertyKey.FromSymbol(name), value);
            return true;
        }

        return target.SetValue(name, value, receiver, throwError);
    }

    public override JSValue GetPrototypeOf()
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.getPrototypeOf);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target));
            if (!result.IsObject && !result.IsNull)
                throw JSEngine.NewTypeError("Proxy getPrototypeOf trap must return an object or null");

            if (!target.IsExtensible() && !ReferenceEquals(target.GetPrototypeOf(), result))
                throw JSEngine.NewTypeError("Proxy getPrototypeOf trap returned an inconsistent prototype");

            return result;
        }

        return target.GetPrototypeOf();
    }

    // Object spread / Object.assign must observe the proxy's ownKeys,
    // getOwnPropertyDescriptor and get traps in spec order rather than copying
    // internal slots directly.
    protected override bool UseObservableSpreadCopy => true;

    public override JSValue HasProperty(JSValue propertyKey)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(HasTrapKey);
        if (!fx.IsUndefined)
        {
            // The trap receives the property key as a String or Symbol (a canonical
            // property key), never a raw number — `"1" in proxy` and `1 in proxy`
            // must both invoke the trap with the string "1", as the other traps do
            // (test262: built-ins/Proxy/has/call-in-prototype-index).
            var result = fx.InvokeFunction(new Arguments(handler, target, NormalizeTrapPropertyKey(propertyKey)));
            if (result.BooleanValue)
                return JSBoolean.True;

            ValidateHasInvariant(target, propertyKey.ToKey(false));
            return JSBoolean.False;
        }

        return target.HasProperty(propertyKey);
    }

    public override bool IsExtensible()
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(IsExtensibleTrapKey);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target));
            var isExtensible = result.BooleanValue;
            if (isExtensible != target.IsExtensible())
                throw JSEngine.NewTypeError("Proxy isExtensible trap returned an inconsistent result");

            return isExtensible;
        }

        return target.IsExtensible();
    }

    public override bool PreventExtensions()
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(PreventExtensionsTrapKey);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target));
            if (!result.BooleanValue)
                return false;

            if (target.IsExtensible())
                throw JSEngine.NewTypeError("Proxy preventExtensions trap returned true but target is still extensible");

            status |= ObjectStatus.NonExtensible;
            return true;
        }

        if (!target.PreventExtensions())
            return false;

        status |= ObjectStatus.NonExtensible;
        return true;
    }

    public override void SetPrototypeOf(JSValue proto)
    {
        if (!TrySetPrototypeOf(proto, out var error))
            throw JSEngine.NewTypeError(error ?? "Proxy setPrototypeOf trap returned false");
    }

    public override bool TrySetPrototypeOf(JSValue proto, out string error)
    {
        using var operation = EnterOperation();
        error = null;
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.setPrototypeOf);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target, proto));
            // §10.5.2 [[SetPrototypeOf]]: a falsy trap result makes the internal
            // method return false (it does not throw); only Object.setPrototypeOf
            // / __proto__ turn that into a TypeError.
            if (!result.BooleanValue)
                return false;

            if (!target.IsExtensible() && !ReferenceEquals(target.GetPrototypeOf(), proto))
                throw JSEngine.NewTypeError("Proxy setPrototypeOf trap returned true for an invalid prototype change");

            return true;
        }

        return target.TrySetPrototypeOf(proto, out error);
    }

    // ToLength(Get(arrayLike, "length")): ToNumber, then the shared library's ToLength (SJL-4.5).
    private static long ArrayLikeLengthOf(JSValue value) => IntegerConversions.ToLength(value.DoubleValue);

    public override IElementEnumerator GetAllKeys(bool showEnumerableOnly = true, bool inherited = true)
    {
        using var operation = EnterOperation();
        var target = RequireTarget();
        var fx = GetTrap(KeyStrings.ownKeys);
        if (!fx.IsUndefined)
        {
            var result = fx.InvokeFunction(new Arguments(handler, target));
            var array = new JSArray();
            var seenKeys = new HashSet<string>();

            // §10.5.11 step 7 uses CreateListFromArrayLike on the trap result, which
            // reads the array-like's "length" via [[Get]] (observing a length accessor)
            // and then each index 0..length-1 via [[Get]] — a fast element walk would
            // skip the observable "length" read.
            if (result is not JSObject resultObject)
                throw JSEngine.NewTypeError("Proxy ownKeys trap must return an array-like object");

            var length = ArrayLikeLengthOf(resultObject[KeyStrings.length]);
            for (long i = 0; i < length; i++)
            {
                var value = resultObject[(uint)i];

                if (!value.IsString && !value.IsSymbol)
                    throw JSEngine.NewTypeError("Proxy ownKeys trap must return only string and symbol keys");

                var key = value.ToKey(false);
                var identity = CreateKeyIdentity(key);
                if (!seenKeys.Add(identity))
                    throw JSEngine.NewTypeError("Proxy ownKeys trap cannot report duplicate keys");

                array.Add(value);
            }

            ValidateOwnKeysInvariant(target, seenKeys);

            // The ownKeys trap itself never skips non-enumerable keys (the
            // invariant above is validated over the full key set). Callers that
            // want EnumerableOwnPropertyNames (Object.keys/values/entries) pass
            // showEnumerableOnly: they must additionally filter each key by its
            // [[GetOwnProperty]] descriptor's [[Enumerable]] attribute.
            if (!showEnumerableOnly)
                return array.GetElementEnumerator();

            var enumerableKeys = new JSArray();
            var keyEnumerator = array.GetElementEnumerator();
            while (keyEnumerator.MoveNext(out var keyHasValue, out var key, out var _))
            {
                if (!keyHasValue)
                    continue;

                // EnumerableOwnPropertyNames / for-in enumerate STRING keys only;
                // GetAllKeys never surfaces symbols in its enumerable form (the
                // ordinary KeyEnumerator does the same). Symbol keys for a proxy are
                // obtained via Reflect.ownKeys / getOwnPropertySymbols (showEnumerableOnly: false).
                if (key.IsSymbol)
                    continue;

                var descriptor = GetOwnPropertyDescriptor(key);
                if (descriptor.IsUndefined || !descriptor[KeyStrings.enumerable].BooleanValue)
                    continue;

                enumerableKeys.Add(key);
            }

            return enumerableKeys.GetElementEnumerator();
        }

        var keys = new JSArray();
        var fallbackKeys = target.GetAllKeys(showEnumerableOnly, inherited);
        while (fallbackKeys.MoveNext(out var hasValue, out var value, out var _))
        {
            if (hasValue)
                keys.Add(value);
        }

        // Symbol keys are part of [[OwnPropertyKeys]] (Reflect.ownKeys /
        // getOwnPropertySymbols, showEnumerableOnly: false) but never of the
        // string-key enumeration used by Object.keys / for-in.
        if (!showEnumerableOnly)
        {
            foreach (var (key, property) in target.GetSymbols().AllValues())
            {
                if (property.IsEmpty)
                    continue;

                var symbol = GetSymbolByKeyFactory?.Invoke(key)
                    ?? throw new InvalidOperationException($"Unknown symbol key {key}");
                keys.Add((JSValue)symbol);
            }
        }

        return keys.GetElementEnumerator();
    }

    public override JSValue TypeOf() => callable ? JSConstants.Function : JSConstants.Object;

    internal override PropertyKey ToKey(bool create = false) => RequireTarget().ToKey();

    [JSExport(IsConstructor = true)]
    public new static JSValue Constructor(in Arguments a)
    {
        if (JSEngine.NewTarget == null && (JSEngine.Current as IJSExecutionContext)?.CurrentNewTarget == null)
            throw JSEngine.NewTypeError("Proxy constructor requires 'new'");

        var (f, s) = a.Get2();
        return new JSProxy((f as JSObject, s as JSObject));
    }

    [JSExport("revocable", Length = 2)]
    public static JSValue Revocable(in Arguments a)
    {
        var (target, handler) = a.Get2();
        var proxy = new JSProxy((target as JSObject, handler as JSObject));
        var result = new JSObject();
        var revoke = CreateFunction((in Arguments _) =>
        {
            proxy.Revoke();
            return JSUndefined.Value;
        }, "revoke", length: 0, createPrototype: false);
        ((JSFunction)revoke).SetNameProperty(string.Empty);

        result.FastAddValue("proxy", proxy, JSPropertyAttributes.ConfigurableValue);
        result.FastAddValue("revoke", revoke, JSPropertyAttributes.ConfigurableValue);

        return result;
    }
}
