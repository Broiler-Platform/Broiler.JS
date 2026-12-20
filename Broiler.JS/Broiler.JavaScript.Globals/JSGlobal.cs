using System;
using System.Threading;
using System.Collections.Generic;
using Broiler.JavaScript.BuiltIns.Error;
using Broiler.JavaScript.BuiltIns.RegExp;
using Broiler.JavaScript.BuiltIns.Array;
using Broiler.JavaScript.BuiltIns.Array.Typed;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.Extensions;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.BuiltIns;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Extensions;
using Broiler.JavaScript.BuiltIns.Function;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Compiler;
using Broiler.JavaScript.Engine.Core;
using Broiler.ECMAScript.Numbers;
using Broiler.ECMAScript;
using Broiler.ECMAScript.Text;

namespace Broiler.JavaScript.Globals;

[JSFunctionGenerator("Globals", Globals = true)]
public partial class JSGlobalStatic
{
    private static JSValue ToNumberPrimitive(JSValue value)
    {
        if (value is not JSObject @object)
            return value;

        var toPrimitive = @object[(IJSSymbol)JSSymbol.toPrimitive];
        if (!toPrimitive.IsUndefined && !toPrimitive.IsNull)
        {
            var primitive = toPrimitive.InvokeFunction(new Arguments(@object, JSConstants.Number));
            if (primitive.IsObject)
                throw JSEngine.NewTypeError("Cannot convert object to primitive value");

            return primitive;
        }

        if (@object[KeyStrings.valueOf] is IJSFunction valueOf)
        {
            var primitive = valueOf.InvokeFunction(new Arguments(@object));
            if (!primitive.IsObject)
                return primitive;
        }

        if (@object[KeyStrings.toString] is IJSFunction toString)
        {
            var primitive = toString.InvokeFunction(new Arguments(@object));
            if (!primitive.IsObject)
                return primitive;
        }

        throw JSEngine.NewTypeError("Cannot convert object to primitive value");
    }

    private static string CoerceLegacyUriString(JSValue value)
    {
        if (value is JSObject @object)
        {
            // Annex B escape/unescape first perform ToString, which must respect an
            // own Symbol.toPrimitive string hint before falling back to legacy object coercion.
            var toPrimitive = @object[(IJSSymbol)JSSymbol.toPrimitive];
            if (!toPrimitive.IsUndefined && !toPrimitive.IsNull)
            {
                var primitive = toPrimitive.InvokeFunction(new Arguments(@object, JSConstants.String));
                if (primitive.IsObject)
                    throw JSEngine.NewTypeError("Cannot convert object to primitive value");

                return primitive.StringValue;
            }
        }

        return value.StringValue;
    }

    [JSExport("Infinity")]
    public static readonly JSValue Infinity = JSValue.NumberPositiveInfinity;

    [JSExport("NaN")]
    public static readonly JSValue NaN = JSValue.NumberNaN;

    [JSExport("undefined")]
    public static readonly JSValue Undefined = JSUndefined.Value;

    [JSExport("Intl")]
    public static JSValue Intl
    {
        get
        {
            if (JSEngine.CurrentContext is JSContext context
                && (!context.Options.BootstrapProfile.Includes(BuiltInFeatureId.Intl)
                    || context.Options.BootstrapProfile.IsLazy(BuiltInFeatureId.Intl)))
                return JSUndefined.Value;

            return DefaultBuiltInRegistry.IntlFactory?.Invoke() ?? JSUndefined.Value;
        }
    }

    [JSExport("decodeURI", Length = 1)]
    public static JSValue DecodeURI(in Arguments a)
    {
        var f = a.Get1().StringValue;
        return UriAnswer(UriCodec.Decode(f, UriCodec.ReservedAndNumberSign, out var result, out _), result);
    }

    [JSExport("decodeURIComponent", Length = 1)]
    public static JSValue DecodeURIComponent(in Arguments a)
    {
        var f = a.Get1().StringValue;
        return UriAnswer(UriCodec.Decode(f, string.Empty, out var result, out _), result);
    }

    [JSExport("eval", Length = 1)]
    public static JSValue Eval(in Arguments a)
    {
        var f = a.Get1();

        if (!f.IsString)
            return f;

        var text = f.StringValue;
        string location = null;

        (JSEngine.Current as IJSExecutionContext)?.DispatchEvalEvent(ref text, ref location);

        // A body with no statements — empty source, or only comments and whitespace — has
        // the undefined completion and declares nothing, so it is finished once its early
        // errors have been checked. Compiling it would emit and JIT a method to do nothing.
        if (!DirectEvalSupport.ValidateIndirectEval(text))
            return JSUndefined.Value;

        if (JSEngine.Current is JSContext context)
        {
            // This function is only reachable via indirect eval (e.g.
            // `var _eval = eval; _eval(code)`).  Direct eval is handled
            // entirely inside DirectEvalSupport.Execute.
            //
            // Per §19.2.1.1, indirect eval evaluates its code in the
            // global environment.  Suspend any active direct-eval scope
            // overlays so the compiled code sees the true global bindings.
            using var suspension = context.SuspendDirectEvalOverlays();
            using var withSuspension = context.SuspendWithScopes();
            using var compilationScope = context.PushDirectEvalCompilation();
            using var evalScope = context.PushDirectEvalScope(Array.Empty<JSVariable>());
            // Row DE3, V046 (commit 1): indirect eval code is global code, whose caller's records are an empty list, not
            // none; the list is held around its compile alone, so a compile its code starts as it runs reads none.
            return context.EvaluateIndirectEvalCode(text, location, context);
        }

        return CoreScript.Evaluate(text, location);
    }

    [JSExport("encodeURI", Length = 1)]
    public static JSValue EncodeURI(in Arguments a)
    {
        var f = a.Get1().StringValue;
        return UriAnswer(UriCodec.Encode(f, UriCodec.ReservedAndNumberSign, out var result, out _), result);
    }

    [JSExport("encodeURIComponent", Length = 1)]
    public static JSValue EncodeURIComponent(in Arguments a)
    {
        var f = a.Get1().StringValue;
        return UriAnswer(UriCodec.Encode(f, string.Empty, out var result, out _), result);
    }

    // A URI function's answer: the shared codec's String (SJL-5.5), or the one URIError the
    // language has for a lone surrogate to encode and for every malformed escape, octet or sequence
    // to decode. The codec names which; the message does not.
    private static JSValue UriAnswer(ResultStatus status, string result) =>
        status == ResultStatus.Completed
            ? JSValue.CreateString(result)
            : throw JSEngine.NewURIError("URI malformed");

    [JSExport("escape", Length = 1)]
    public static JSValue Escape(in Arguments a)
    {
        var f = CoerceLegacyUriString(a.Get1());
        return JSValue.CreateString(UriCodec.Escape(f));
    }

    [JSExport("isFinite", Length = 1)]
    public static JSValue IsFinite(in Arguments a)
    {
        var value = ToNumberPrimitive(a.Get1()).DoubleValue;
        return !double.IsNaN(value) && !double.IsInfinity(value)
            ? JSValue.BooleanTrue
            : JSValue.BooleanFalse;
    }

    [JSExport("isNaN", Length = 1)]
    public static JSValue IsNaN(in Arguments a) => double.IsNaN(ToNumberPrimitive(a.Get1()).DoubleValue)
            ? JSValue.BooleanTrue
            : JSValue.BooleanFalse;

    // The one parseFloat/parseInt pair: Number.parseFloat and Number.parseInt are these same
    // function objects (BuiltInsAssemblyInitializer.PatchNumberConstructor). The values are the
    // shared library's (SJL-3.5).
    [JSExport("parseFloat", Length = 1)]
    public static JSValue ParseFloat(in Arguments a) => JSValue.CreateNumber(NumberParsing.ParseFloat(a.Get1().StringValue));

    [JSExport("parseInt", Length = 2)]
    public static JSValue ParseInt(in Arguments a)
    {
        // §19.2.5 parseInt(string, radix): ToString(string) first, even for a Number argument -
        // parseInt(Infinity) parses "Infinity", parseInt(1e21) parses "1e+21", parseInt(null, 36)
        // parses "null" - and then ToInt32(radix), once, where undefined and NaN are 0.
        var text = a.Get1().StringValue;
        var radix = JSNumericOperators.ToInt32(a.GetAt(1).DoubleValue);
        return JSValue.CreateNumber(NumberParsing.ParseInt(text, radix));
    }

    [JSExport("unescape", Length = 1)]
    public static JSValue Unescape(in Arguments a)
    {
        var f = CoerceLegacyUriString(a.Get1());
        return JSValue.CreateString(UriCodec.Unescape(f));
    }

    [JSExport("setImmediate", Length = 1)]
    public static JSValue SetImmediate(in Arguments a)
    {
        var @this = a.This;
        var fx = a.Get1();

        if (fx is not JSFunction f)
            throw JSEngine.NewTypeError("Argument is not a function");

        var c = JSEngine.Current as JSContext;
        SynchronizationContext.Current.Post((_1) =>
        {
            try
            {
                // InvokeFunction, not the raw delegate: a callback ending in a call
                // (`setImmediate(() => done())`) compiles to a tail-call sentinel that
                // only the trampoline forces, and setTimeout/setInterval already dispatch
                // this way.
                f.InvokeFunction(new Arguments(_1 as JSValue));
            }
            catch (Exception ex)
            {
                c.ReportError(ex);
            }
        }, @this);

        return JSUndefined.Value;
    }

    [JSExport("setInterval", Length = 2)]
    public static JSValue SetInterval(in Arguments a)
    {
        var @this = a.This;
        var (fx, timeout) = a.Get2();

        if (fx is not JSFunction f)
            throw JSEngine.NewTypeError("Argument is not a function");

        var delay = timeout.IsUndefined ? 0 : timeout.IntValue;
        var key = (JSEngine.Current as JSContext).SetInterval(delay, f, a);

        return JSValue.CreateBigInt(key);
    }

    [JSExport("clearInterval", Length = 1)]
    public static JSValue ClearInterval(in Arguments a)
    {
        var n = a.Get1().BigIntValue;
        (JSEngine.Current as JSContext).ClearInterval(n);
        return JSUndefined.Value;
    }

    [JSExport("setTimeout", Length = 2)]
    public static JSValue SetTimeout(in Arguments a)
    {
        var context = JSEngine.Current as JSContext;
        var (fx, timeout) = a.Get2();
        var current = JSEngine.Current as JSContext;

        if (fx is not JSFunction f)
            throw JSEngine.NewTypeError("Argument is not a function");

        var delay = timeout.IsUndefined ? 0 : timeout.IntValue;
        var key = context.PostTimeout(delay, f, a);

        return JSValue.CreateBigInt(key);
    }

    [JSExport("clearTimeout", Length = 1)]
    public static JSValue ClearTimeout(in Arguments a)
    {
        var n = a.Get1().BigIntValue;
        var context = JSEngine.Current as JSContext;

        context.ClearTimeout(n);
        return JSUndefined.Value;
    }

    /// <summary>
    /// ES2026 §4.11 — structuredClone(value, options?)
    /// Deep-clones a value using the structured clone algorithm.
    /// Supports: primitives, plain objects, arrays, Date, RegExp, Map, Set,
    /// ArrayBuffer, typed arrays, Error. Handles circular references.
    /// </summary>
    [JSExport("structuredClone", Length = 1, Feature = (int)JavaScriptFeatureFlags.StructuredClone)]
    public static JSValue StructuredClone(in Arguments a)
    {
        var value = a.Get1();
        var seen = new Dictionary<JSValue, JSValue>(ReferenceEqualityComparer.Instance);
        var transferredBuffers = GetTransferredArrayBuffers(a.Length > 1 ? a[1] : JSUndefined.Value);
        foreach (var (source, clone) in transferredBuffers)
            seen[source] = clone;

        var result = StructuredCloneValue(value, seen);
        DetachTransferredArrayBuffers(transferredBuffers);

        return result;
    }

    private static Dictionary<JSValue, JSValue> GetTransferredArrayBuffers(JSValue options)
    {
        var transferredBuffers = new Dictionary<JSValue, JSValue>(ReferenceEqualityComparer.Instance);
        if (options is not JSObject optionsObject)
            return transferredBuffers;

        var transferValue = optionsObject[(KeyString)"transfer"];
        if (transferValue == null || transferValue.IsNullOrUndefined)
            return transferredBuffers;

        if (transferValue is not JSArray transferArray)
            throw JSEngine.NewTypeError("structuredClone: transfer must be an array");

        foreach (var (_, item) in transferArray.GetArrayElements(withHoles: false))
        {
            if (item is not JSArrayBuffer arrayBuffer)
                throw JSEngine.NewTypeError("structuredClone: transfer list entries must be ArrayBuffers");

            if (arrayBuffer.Detached)
                throw JSEngine.NewTypeError("structuredClone: cannot transfer a detached ArrayBuffer");

            if (transferredBuffers.ContainsKey(arrayBuffer))
                throw JSEngine.NewTypeError("structuredClone: duplicate ArrayBuffer in transfer list");

            var sourceBuffer = arrayBuffer.Buffer;
            var clonedBuffer = new byte[sourceBuffer.Length];
            Array.Copy(sourceBuffer, clonedBuffer, sourceBuffer.Length);
            transferredBuffers[arrayBuffer] = new JSArrayBuffer(clonedBuffer);
        }

        return transferredBuffers;
    }

    private static void DetachTransferredArrayBuffers(Dictionary<JSValue, JSValue> transferredBuffers)
    {
        foreach (var source in transferredBuffers.Keys)
        {
            if (source is not JSArrayBuffer arrayBuffer)
                continue;

            arrayBuffer.InvokeMethod((KeyString)"transfer", new Arguments(arrayBuffer));
        }
    }

    private static JSValue StructuredCloneValue(JSValue value, Dictionary<JSValue, JSValue> seen)
    {
        // Primitives are returned as-is.
        if (value == null || value.IsNullOrUndefined)
            return value;

        if (value.IsNumber || value.IsString || value.IsBoolean)
            return value;

        if (value.TypeOf() == JSConstants.BigInt)
            return value;

        // Functions cannot be cloned.
        if (value is JSFunction)
            throw JSEngine.NewTypeError("structuredClone: function values cannot be cloned");

        // Check for circular references.
        if (seen.TryGetValue(value, out var existing))
            return existing;

        // RegExp
        if (value is JSRegExp regex)
        {
            var clone = new JSRegExp(regex.pattern, regex.flags);
            seen[value] = clone;
            return clone;
        }

        // Map, Set, ArrayBuffer, and other satellite assembly types
        var extResult = DefaultBuiltInRegistry.StructuredCloneExtension?.Invoke(value, seen, StructuredCloneValue);
        if (extResult != null) return extResult;

        // Error
        if (value is JSError error)
        {
            var clone = new JSError(new Arguments(JSUndefined.Value, JSValue.CreateString(error.Message)));
            seen[value] = clone;
            return clone;
        }

        // Array
        if (value.IsArray)
        {
            var clone = JSValue.CreateArray();
            seen[value] = clone;
            var en = value.GetElementEnumerator();
            
            while (en.MoveNext(out var hasValue, out var item, out var _))
            {
                if (!hasValue)
                    continue;

                clone.AddArrayItem(StructuredCloneValue(item, seen));
            }

            return clone;
        }

        // Plain object
        if (value is JSObject obj)
        {
            var clone = new JSObject();
            seen[value] = clone;
            var pen = obj.GetOwnProperties().GetEnumerator();

            while (pen.MoveNext(out var key, out var prop))
            {
                if (prop.IsEmpty || !prop.IsEnumerable)
                    continue;

                if (!prop.IsValue)
                    continue;

                clone[key.Value] = StructuredCloneValue(obj.GetValue(prop), seen);
            }

            return clone;
        }

        // Fallback: return value as-is for unknown types.
        return value;
    }
}
