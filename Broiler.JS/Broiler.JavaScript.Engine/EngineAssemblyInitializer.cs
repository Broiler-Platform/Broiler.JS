using System.Runtime.CompilerServices;
using System.Globalization;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Engine.Internal;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Engine;

/// <summary>
/// Module initializer for the Engine assembly.
/// Wires factory delegates for JSEngine, JSObject, JSException, JSVariable,
/// JSValue, Arguments, and other delegate-based extension points.
/// Consolidates initialization previously split across Core and Engine assemblies.
/// </summary>
internal static class EngineAssemblyInitializer
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // ── Core class registrations & Object class factory ─────────
        JSEngine.CoreClassRegistrations = static ctx => ctx.RegisterGeneratedClasses();
        JSEngine.CreateObjectClass = ObjectClassFactory.CreateObjectClass;

        // ── JSObject factory delegates ──────────────────────────────
        // Each of these forwards the caller info its throw site captured, so the
        // JavaScript stack names the engine method that raised the error rather
        // than the line below that installed the factory.
        JSObject.NewTypeError = static (msg, function, filePath, line) =>
            JSEngine.NewTypeError(msg, function, filePath, line);
        JSObject.NewRangeError = static (msg, function, filePath, line) =>
            JSEngine.NewRangeError(msg, function, filePath, line);
        JSObject.CoerceToNumber = static str => NumberParser.CoerceToNumber(str);
        JSObject.CreatePrimitiveObject ??= static p => p is JSPrimitive primitive
            ? new JSPrimitiveObject(primitive)
            : throw JSEngine.NewTypeError($"Cannot convert {p} to object");
        JSObject.TryGetClrEnumeratorFunc = CoreInternalHelpers.TryGetClrEnumerator;
        JSObject.TryUnmarshalObject = CoreInternalHelpers.TryUnmarshal;

        // ── JSException delegates ───────────────────────────────────
        JSException.NewSyntaxErrorFactory = static (msg, function, filePath, line) =>
            JSEngine.NewSyntaxError(msg, function, filePath, line);
        JSException.NewTypeErrorFactory = static (msg, function, filePath, line) =>
            JSEngine.NewTypeError(msg, function, filePath, line);
        JSException.NewReferenceErrorFactory = static (msg, function, filePath, line) =>
            JSEngine.NewReferenceError(msg, function, filePath, line);
        JSException.AppendStackTraceHelper = static (sb, trace) => JSEngine.AppendStackTrace?.Invoke(sb, trace);

        // ── JSVariable delegate ─────────────────────────────────────
        JSVariable.GetCurrentContext = static () => JSEngine.Current;
        JSVariable.IsStrictMode = static () => JSEngine.IsStrictMode;
        JSVariable.ResolveRemovedVariable = static (name, throwIfMissing) =>
            throwIfMissing
                ? ((JSContext)JSEngine.Current).ResolveIdentifier(KeyStrings.GetOrCreate(name))
                : ((JSContext)JSEngine.Current).ResolveIdentifierOrUndefined(KeyStrings.GetOrCreate(name));
        JSVariable.AssignRemovedVariable = static (name, value) =>
            ((JSContext)JSEngine.Current).AssignIdentifier(KeyStrings.GetOrCreate(name), value);
        JSVariable.NewReferenceErrorFactory = static (msg, function, filePath, line) =>
            JSEngine.NewReferenceError(msg, function, filePath, line);

        // ── JSValue.MarshalObject delegate ──────────────────────────
        JSValue.IsStrictModeEnabled = static () => JSEngine.IsStrictMode;
        JSValue.MarshalObject = static obj => JSEngine.ClrInterop.Marshal(obj);
        JSValue.IsFeatureEnabledFactory = static (context, feature) =>
            context is JSContext jsContext
            && jsContext.HasExperimentalFeature((JavaScriptFeatureFlags)feature);

        // ── new.target access delegates ─────────────────────────────
        JSEngine.GetNewTargetFromTop = ctx =>
            (ctx as IJSExecutionContext)?.Frames.CurrentNewTarget;

        JSEngine.GetNewTargetPrototypeFromTop = ctx =>
            ((ctx as IJSExecutionContext)?.Frames.CurrentNewTarget
                ?? (ctx as IJSExecutionContext)?.CurrentNewTarget)?[KeyStrings.prototype] as JSObject;

        // ── JSObject factory delegate for ObjectPrototype access ────
        JSObject.GetCurrentObjectPrototype = static () =>
            (JSEngine.Current as IJSExecutionContext)?.ObjectPrototype;

        // ── Stack trace walking delegate ────────────────────────────
        JSEngine.AppendStackTrace = static (sb, trace) =>
        {
            var frames = (JSEngine.Current as IJSExecutionContext)?.Frames;
            for (var i = (frames?.Depth ?? 0) - 1; i >= 0; i--)
            {
                frames.Describe(i, out var fx, out var file, out var line, out var column);

                if (fx.IsNullOrWhiteSpace())
                    fx = "native";

                if (string.IsNullOrWhiteSpace(file))
                    file = "file";

                sb.AppendLine(CultureInfo.InvariantCulture, $"    at {fx}:{file}:{line},{column}");
                trace.Add((fx, file, line, column));
            }
        };

        // ── Delegates that depend on types living in Engine ─────────
        JSValue.CreateDynamicMetaObject = (param, value) => new JSDynamicMetaData(param, value);
        Arguments.ForApplyImpl = ArgumentsCoreExtensions.ForApplyCore;
        Arguments.RestFromImpl = ArgumentsCoreExtensions.RestFromCore;
        Arguments.GetStringImpl = ArgumentsCoreExtensions.GetStringCore;
    }
}
