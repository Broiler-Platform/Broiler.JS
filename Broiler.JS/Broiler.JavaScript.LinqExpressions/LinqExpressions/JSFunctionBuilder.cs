using System;
using System.Reflection;
using Expression = Broiler.JavaScript.ExpressionCompiler.Expressions.BExpression;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.LinqExpressions.LambdaGen;

namespace Broiler.JavaScript.LinqExpressions.LinqExpressions;

public class JSFunctionBuilder
{
    static Type type;

    public static FieldInfo _prototype;

    private static FieldInfo _f;
    private static PropertyInfo _coerceThisOnInvoke;
    private static PropertyInfo _isStrictMode;
    private static MethodInfo _captureWithScopes;
    private static MethodInfo _captureWithAndEvalScopes;
    private static MethodInfo _captureEvalCodeScopes;
    private static MethodInfo _addLegacyCallerAndArguments;
    private static PropertyInfo _isOrdinaryUserFunction;
    private static MethodInfo _enableTiering;

    private static MethodInfo invokeFunction;

    private static MethodInfo _invokeSuperConstructor;

    private static MethodInfo _normalizeConstructorReturn;
    private static MethodInfo _derivedConstructorThis;

    private static MethodInfo _resolveTailCall;

    /// <summary>
    /// <c>TypeFeedback.RecordCallee(site, callee)</c>, which returns the callee so the recording
    /// can wrap the target expression in place (docs/performance-roadmap.md item 4-1).
    /// </summary>
    private static readonly MethodInfo RecordCalleeMethod = typeof(TypeFeedback).GetMethod(
        nameof(TypeFeedback.RecordCallee), [typeof(int), typeof(JSValue)])
        ?? throw new InvalidOperationException("TypeFeedback.RecordCallee(int, JSValue) not found");

    /// <summary>
    /// Wraps a call's target so the site records which callee it saw — but ONLY while feedback
    /// is enabled at COMPILE time. With it clear this returns the target untouched, so the
    /// emitted call is byte-for-byte the one emitted before item 4-1 existed: no extra hop, no
    /// extra branch, no extra argument on the engine's hottest path. The cost of that choice is
    /// that enabling the flag later does not retrofit already-compiled code; the harness sets it
    /// before compiling the corpus, and <see cref="TypeFeedback"/> says so.
    /// </summary>
    private static Expression WithCalleeFeedback(Expression target)
        => TypeFeedback.Enabled
            ? Expression.Call(null, RecordCalleeMethod,
                Expression.Constant(TypeFeedback.AllocateCallSite()), target)
            : target;

    private static readonly MethodInfo NumericLoopPlanFactory = typeof(NumericLoopPlan).GetMethod(
        nameof(NumericLoopPlan.Create),
        [typeof(int), typeof(double), typeof(double), typeof(double), typeof(int), typeof(double), typeof(double)])
        ?? throw new InvalidOperationException("NumericLoopPlan.Create factory not found");

    /// <summary>
    /// Initializes the builder with the concrete JSFunction type.
    /// Called from BuiltInsAssemblyInitializer.
    /// </summary>
    internal static void Initialize(Type functionType)
    {
        type = functionType;
        _prototype = type.PublicField("prototype")
            ?? throw new InvalidOperationException($"prototype field not found on {type.FullName}");
        _f = type.InternalField("f")
            ?? throw new InvalidOperationException($"f field not found on {type.FullName}");
        _coerceThisOnInvoke = type.GetProperty("CoerceThisOnInvoke")
            ?? throw new InvalidOperationException($"CoerceThisOnInvoke property not found on {type.FullName}");
        _isStrictMode = type.GetProperty("IsStrictMode")
            ?? throw new InvalidOperationException($"IsStrictMode property not found on {type.FullName}");
        _isOrdinaryUserFunction = type.GetProperty("IsOrdinaryUserFunction")
            ?? throw new InvalidOperationException($"IsOrdinaryUserFunction property not found on {type.FullName}");
        _enableTiering = type.PublicMethod("EnableTiering", typeof(NumericLoopPlan), typeof(string), typeof(int), typeof(int))
            ?? throw new InvalidOperationException($"EnableTiering(NumericLoopPlan, string, int, int) not found on {type.FullName}");
        _captureWithScopes = type.PublicMethod("CaptureWithScopes", typeof(JSValue))
            ?? throw new InvalidOperationException($"CaptureWithScopes(JSValue) not found on {type.FullName}");
        _captureWithAndEvalScopes = type.PublicMethod("CaptureWithAndEvalScopes", typeof(JSValue), typeof(bool))
            ?? throw new InvalidOperationException($"CaptureWithAndEvalScopes(JSValue, bool) not found on {type.FullName}");
        _captureEvalCodeScopes = type.PublicMethod("CaptureEvalCodeScopes", typeof(JSValue))
            ?? throw new InvalidOperationException($"CaptureEvalCodeScopes(JSValue) not found on {type.FullName}");
        _addLegacyCallerAndArguments = type.PublicMethod("AddLegacyCallerAndArguments")
            ?? throw new InvalidOperationException($"AddLegacyCallerAndArguments() not found on {type.FullName}");
        invokeFunction = typeof(JSValue).InternalMethod("InvokeFunction", ArgumentsBuilder.refType)
            ?? throw new InvalidOperationException("InvokeFunction method not found on JSValue");
        _invokeSuperConstructor = type.PublicMethod("InvokeSuperConstructor",
            typeof(JSValue), typeof(JSValue), typeof(Arguments).MakeByRefType())
            ?? throw new InvalidOperationException($"InvokeSuperConstructor method not found on {type.FullName}");
        _normalizeConstructorReturn = type.PublicMethod("ThrowDerivedConstructorReturnTypeError")
            ?? throw new InvalidOperationException($"ThrowDerivedConstructorReturnTypeError method not found on {type.FullName}");
        _derivedConstructorThis = type.PublicMethod("DerivedConstructorThis", typeof(JSVariable))
            ?? throw new InvalidOperationException($"DerivedConstructorThis(JSVariable) not found on {type.FullName}");
        _resolveTailCall = typeof(JSTailCall).GetMethod("Resolve", [typeof(JSValue)])
            ?? throw new InvalidOperationException("Resolve(JSValue) method not found on JSTailCall");
    }

    /// <summary>
    /// Gets the concrete <c>JSFunction</c> <see cref="Type"/> registered via
    /// <see cref="Initialize"/>.  Used by the Compiler to avoid a direct
    /// assembly reference to BuiltIns.
    /// </summary>
    public static Type FunctionType => type;

    public static Expression Prototype(Expression target) => Expression.Field(target, _prototype);

    public static Expression InvokeSuperConstructor(Expression super, Expression newTarget, Expression returnValue, Expression args)
    {
        return Expression.Assign(returnValue,
            Expression.Call(null, _invokeSuperConstructor, newTarget, super, args));
    }

    /// <summary>
    /// Runs the superclass [[Construct]] and returns the resulting instance
    /// without binding it to the derived constructor's <c>this</c>. Callers that
    /// must enforce BindThisValue (single <c>super</c> call) bind the result
    /// separately via <see cref="JSVariableBuilder.BindThis"/>.
    /// </summary>
    public static Expression ConstructSuper(Expression super, Expression newTarget, Expression args)
        => Expression.Call(null, _invokeSuperConstructor, newTarget, super, args);

    /// <summary>
    /// Wraps a class constructor body value with the [[Construct]] return-value
    /// semantics. An object return passes through. Otherwise a base constructor
    /// yields <paramref name="thisValue"/>; a derived constructor yields
    /// <paramref name="thisValue"/> for an <c>undefined</c> return (whose guarded
    /// read raises a ReferenceError when <c>super</c> was never called) and
    /// throws a TypeError for any other value. <paramref name="thisValue"/> is
    /// only evaluated on the branches that need it so an object return never
    /// triggers the uninitialized-<c>this</c> guard.
    /// </summary>
    public static Expression NormalizeConstructorReturn(Expression returnValue, Expression thisValue, bool isDerived)
    {
        var temp = Expression.Parameter(typeof(JSValue), "#ctorret");
        if (isDerived && thisValue is BPropertyExpression { PropertyInfo.Name: nameof(JSVariable.Value) } read && read.Target?.Type == typeof(JSVariable))
            thisValue = Expression.Call(null, _derivedConstructorThis, read.Target);

        var nonObject = isDerived
            ? Expression.Condition(
                JSValueBuilder.IsUndefined(temp),
                thisValue,
                Expression.Call(null, _normalizeConstructorReturn))
            : thisValue;

        // A constructor's completion value can never be a proper tail call — the
        // [[Construct]] return-value semantics below must inspect the actual value
        // (object passthrough vs `this` vs TypeError). When the body ends in
        // `return <call>` the call is emitted as a JSTailCall sentinel, which is a
        // JSObject and would wrongly satisfy IsObject and pass through unchecked.
        // Resolve it first so e.g. `return Symbol()` in a derived ctor still throws.
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, Expression.Call(null, _resolveTailCall, returnValue)),
            Expression.Condition(JSValueBuilder.IsObject(temp), temp, nonObject));
    }

    public static Expression InvokeFunction(Expression target, Expression args, bool coalesce = false, bool inChain = false)
    {
        // Item 4-1: records the callee identity this site sees. A no-op unless feedback was
        // enabled before this function was compiled.
        target = WithCalleeFeedback(target);

        // Inside an optional chain a short-circuit yields the skip sentinel (the chain
        // root unwraps it), and an already-short-circuited callee (skip) propagates
        // without being called. `fn?.(x)` short-circuits on a nullish callee; a trailing
        // `()` after a short-circuited chain (e.g. `a?.b()()`) propagates the sentinel.
        if (inChain)
        {
            var pes = Expression.Parameters(typeof(JSValue));
            var pe = pes[0];

            Expression guard = JSValueBuilder.IsOptionalChainSkip(pe);
            if (coalesce)
                guard = Expression.OrElse(guard, JSValueBuilder.IsNullOrUndefined(pe));

            return Expression.Block(pes.AsSequence(), Expression.Assign(pe, target),
                Expression.Condition(guard, JSValueBuilder.OptionalChainSkip(), Expression.Call(pe, invokeFunction, args)));
        }

        if (coalesce)
        {
            var pes = Expression.Parameters(typeof(JSValue));
            var pe = pes[0];

            return Expression.Block(pes.AsSequence(), Expression.Assign(pe, target), Expression.Condition(JSValueBuilder.IsNullOrUndefined(pe),
                JSUndefinedBuilder.Value, Expression.Call(pe, invokeFunction, args)));
        }

        return Expression.Call(target, invokeFunction, args);
    }

    public static Expression New(Expression del, Expression name, Expression code, int length, bool createPrototype = true)
    {
        var created = NewLambdaExpression.NewExpression(type, del, name, code, Expression.Constant(length), Expression.Constant(createPrototype));
        var temp = Expression.Parameter(type, "#function");
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, created),
            Expression.Assign(Expression.Property(temp, _isOrdinaryUserFunction), Expression.Constant(true)),
            temp);
    }

    public static Expression EnableNonStrictThis(Expression target)
    {
        var temp = Expression.Parameter(type, "#function");
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, target),
            Expression.Assign(Expression.Property(temp, _coerceThisOnInvoke), Expression.Constant(true)),
            temp);
    }

    public static Expression EnableStrictMode(Expression target)
    {
        var temp = Expression.Parameter(type, "#function");
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, target),
            Expression.Assign(Expression.Property(temp, _isStrictMode), Expression.Constant(true)),
            temp);
    }

    public static Expression EnableLegacyCallerAndArguments(Expression target)
    {
        var temp = Expression.Parameter(type, "#function");
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, target),
            Expression.Call(temp, _addLegacyCallerAndArguments),
            temp);
    }

    /// <param name="firstReadSite">
    /// The half-open range of property-read inline-cache sites this function's body compile
    /// allocated. A tier-2 recompile re-emits exactly these indices instead of fresh ones, which
    /// is what carries the warm caches across promotion and makes item 4-1's per-site feedback
    /// addressable from the recompile (item 4-2b).
    /// </param>
    /// <param name="endReadSite"><inheritdoc cref="firstReadSite" path="/node()" /></param>
    public static Expression EnableTiering(
        Expression target, NumericLoopPlan numericPlan, string location, int firstReadSite, int endReadSite)
    {
        var temp = Expression.Parameter(type, "#tieredFunction");
        var planExpression = numericPlan == null
            ? Expression.Constant(null, typeof(NumericLoopPlan))
            : Expression.Call(
                null,
                NumericLoopPlanFactory,
                Expression.Constant(numericPlan.LimitArgumentIndex),
                Expression.Constant(numericPlan.AccumulatorInitialValue),
                Expression.Constant(numericPlan.InductionInitialValue),
                Expression.Constant(numericPlan.InductionStep),
                Expression.Constant((int)numericPlan.Comparison),
                Expression.Constant(numericPlan.TermScale),
                Expression.Constant(numericPlan.TermOffset));
        return Expression.Block(
            temp.AsSequence(),
            Expression.Assign(temp, target),
            Expression.Call(
                temp,
                _enableTiering,
                planExpression,
                Expression.Constant(location),
                Expression.Constant(firstReadSite),
                Expression.Constant(endReadSite)),
            temp);
    }

    public static Expression CaptureWithScopes(Expression target)
        => Expression.Convert(Expression.Call(null, _captureWithScopes, Expression.Convert(target, typeof(JSValue))), type);

    public static Expression CaptureWithAndEvalScopes(Expression target, bool insideWith)
        => Expression.Convert(Expression.Call(null, _captureWithAndEvalScopes, Expression.Convert(target, typeof(JSValue)), Expression.Constant(insideWith)), type);

    public static Expression CaptureEvalCodeScopes(Expression target)
        => Expression.Convert(Expression.Call(null, _captureEvalCodeScopes, Expression.Convert(target, typeof(JSValue))), type);
}
