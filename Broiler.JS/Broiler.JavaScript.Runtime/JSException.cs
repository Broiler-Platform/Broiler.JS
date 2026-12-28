using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Text;
using System.Globalization;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Runtime;

public class JSException : Exception
{
    // Factory delegates for creating JSError instances, wired by BuiltInsAssemblyInitializer.
    internal static Func<JSException, string, JSValue> CreateJSError;
    internal static Func<JSException, JSObject, JSValue> CreateJSErrorWithPrototype;
    internal static Func<Exception, JSValue> JSErrorFrom;

    // ── Delegates for engine-level functionality (wired by Core's initializer) ──
    // These replace the direct JSEngine references that existed when JSException
    // lived inside the Core assembly.
    internal static JSExceptionFactory NewSyntaxErrorFactory;
    internal static JSExceptionFactory NewTypeErrorFactory;
    internal static JSExceptionFactory NewReferenceErrorFactory;
    internal static Action<StringBuilder, List<(StringSpan target, string file, int line, int column)>> AppendStackTraceHelper;

    // Error message constants (moved from JSError for Core accessibility)
    public const string Cannot_convert_undefined_or_null_to_object = "Cannot convert undefined or null to object";
    public const string Parameter_is_not_an_object = "Parameter is not an object";

    // Helper methods (moved from JSTypeError for Core accessibility)
    public static string NotIterable(object name) => $"{name} is not iterable";
    public static string NotEntry(object name) => $"Iterator value {name} is an entry object";

    /// <summary>
    /// The thrown value's message, rendered the way JavaScript would render it.
    /// </summary>
    /// <remarks>
    /// Rendering it runs JavaScript: for an Error it is a property read, and for any other
    /// thrown value — <c>throw new Test262Error(...)</c>, or anything else with a
    /// user-defined <c>toString</c> — it is a call into that method. Both need a live
    /// JavaScript context on the *calling* thread, and an exception outlives the frame that
    /// threw it: the script host captures one on the JavaScript thread and rethrows it on the
    /// main thread, where <c>JSEngine.Current</c> is a different (null) thread-static and the
    /// context has already been disposed. Letting that failure escape made
    /// <see cref="Exception.ToString"/> throw, and the runtime's unhandled-exception printer
    /// answers that with "Cannot print exception string because Exception.ToString() failed."
    /// — so the one thing the diagnostic exists to carry, the thrown value's text, was the
    /// one thing lost. <see cref="RawMessage"/> is that same text, rendered in the
    /// constructor on the throwing thread, so falling back to it keeps the message intact
    /// instead of merely keeping the process from printing nothing.
    /// </remarks>
    public override string Message
    {
        get
        {
            try
            {
                if (Error is IJSError)
                    return Error[KeyStrings.message].ToString();

                return Error.ToString();
            }
            catch (Exception)
            {
                return RawMessage ?? base.Message;
            }
        }
    }

    public JSValue Error { get; internal set; }

    /// <summary>
    /// Whether [[Construct]] throws this once a derived constructor's body has completed, for what the body returned or for a
    /// <c>this</c> it left unbound: the error is of the realm of the code that constructs, not of the constructor's.
    /// </summary>
    internal bool EndsConstruct { get; set; }

    /// <summary>Whether that is a ReferenceError, for the unbound <c>this</c>, and not a TypeError.</summary>
    internal bool LeftThisUnbound { get; set; }

    internal string RawMessage { get; }

    internal protected JSException With(JSValue error)
    {
        Error = error;
        return this;
    }

    private readonly List<(StringSpan target, string file, int line, int column)> trace = [];

    /// <summary>
    /// Whether the JavaScript frames have already been folded into <see cref="trace"/>, so that
    /// reading <see cref="JSStackTrace"/> again renders them instead of collecting them a second
    /// time.
    /// </summary>
    private bool javaScriptFramesCaptured;

    public JSException(JSValue message, [CallerMemberName] string function = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int line = 0) : base()
    {
        if (function != null)
            trace.Add((function, filePath ?? "Unknown", line, 1));

        RawMessage = message?.ToString();
        Error = message;
    }

    public JSException(string message, [CallerMemberName] string function = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int line = 0) : base(message)
    {
        if (function != null)
            trace.Add((function, filePath ?? "Unknown", line, 1));

        RawMessage = message;
        Error = (CreateJSError ?? throw new InvalidOperationException("JSException.CreateJSError delegate is not initialized. Ensure the BuiltIns assembly module initializer has run."))
            (this, message);
    }

    public JSException(string message, JSObject prototype, [CallerMemberName] string function = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int line = 0) : base(message)
    {
        if (function != null)
            trace.Add((function, filePath ?? "Unknown", line, 1));

        RawMessage = message;
        Error = (CreateJSErrorWithPrototype ?? throw new InvalidOperationException("JSException.CreateJSErrorWithPrototype delegate is not initialized. Ensure the BuiltIns assembly module initializer has run."))
            (this, prototype);
    }

    /// <summary>
    /// The thrown value's message over the frames it was raised through: the throw site the
    /// constructor recorded, then the JavaScript frames that were live at the throw.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reading this is what <em>collects</em> the JavaScript frames — the walker appends them to
    /// <see cref="trace"/> as it renders them, which is what keeps them printable by
    /// <see cref="StackTrace"/> after the context that threw is gone. So the read has to be
    /// collected from once and rendered from thereafter, and it was not: every read walked the live
    /// frames again and appended them again, so an exception whose stack a host renders for several
    /// sinks reported the same frame once per sink. A page's first script failing on line 14 came
    /// back as five identical <c>at native in inline-0:line 14</c> lines above a JavaScript-side
    /// <c>stack</c> that correctly showed one — the shape of a recursion that never happened, and
    /// the reason the two halves of the same report disagreed.
    /// </para>
    /// <para>
    /// The captured frames are also the better answer for a later read: they are the stack as it
    /// stood at the throw, while the live stack has been unwinding since.
    /// </para>
    /// </remarks>
    public JSValue JSStackTrace
    {
        get
        {
            var sb = new StringBuilder();
            sb.AppendLine(Message);

            if (javaScriptFramesCaptured)
            {
                // Already collected: render what was captured at the throw.
                foreach (var (target, file, line, column) in trace)
                    sb.AppendLine(CultureInfo.InvariantCulture, $"    at {target}:{file}:{line},{column}");

                return JSValue.CreateString(sb.ToString());
            }

            if (trace.Count > 0)
            {
                var f = trace[0];
                sb.AppendLine(CultureInfo.InvariantCulture, $"    at {f.target}:{f.file}:{f.line},{f.column}");
            }

            var beforeWalk = trace.Count;
            AppendStackTraceHelper?.Invoke(sb, trace);
            // Only once frames were actually collected. An exception constructed with no JavaScript
            // context current on this thread collects none, and must stay free to collect them on a
            // read that does have one, exactly as before.
            javaScriptFramesCaptured = trace.Count > beforeWalk;

            return JSValue.CreateString(sb.ToString());
        }
    }

    /// <summary>
    /// In a Debug build, dump every JavaScript throw — and every property read on
    /// <c>null</c>/<c>undefined</c> — to standard error with a full CLR stack.
    /// Off unless <c>BROILER_LOG_THROWS=1</c>.
    /// </summary>
    /// <remarks>
    /// It has to be opt-in because these are not failures. A throw caught by a <c>try</c>,
    /// and a TypeError from <c>x.y</c> on undefined, are ordinary JavaScript control flow —
    /// feature detection does the latter constantly — so a Debug build was writing a stack
    /// trace per throw to a stream callers use for real diagnostics. That is misleading
    /// (output on stderr reads as failure, and it hid the actual result of anything piped
    /// through <c>head</c>), and expensive: <see cref="System.Diagnostics.StackTrace"/> with
    /// file info reads the PDBs on every single throw.
    /// </remarks>
    public static bool LogThrows =
        string.Equals(Environment.GetEnvironmentVariable("BROILER_LOG_THROWS"), "1", StringComparison.Ordinal);

    internal static void Throw(JSValue value, [CallerMemberName] string function = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int line = 0)
    {
#if DEBUG
        if (LogThrows)
        {
            var st = new System.Diagnostics.StackTrace(true);
            Console.Error.WriteLine($"[JSException.Throw] {value}");
            Console.Error.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Function: {function}, File: {filePath}, Line: {line}"));
            Console.Error.WriteLine(st.ToString());
        }
#endif
        if (value is IJSError error && TryGetJSException(error.Exception, out var jsException))
            throw jsException.With(value);

        throw new JSException(value);
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static JSValue ThrowSyntaxError(string value) =>
        throw (NewSyntaxErrorFactory ?? throw new InvalidOperationException("JSException.NewSyntaxErrorFactory delegate is not initialized. Ensure the Core assembly module initializer has run."))
            (value);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T ThrowTypeError<T>(string value) =>
        throw (NewTypeErrorFactory ?? throw new InvalidOperationException("JSException.NewTypeErrorFactory delegate is not initialized. Ensure the Core assembly module initializer has run."))
            (value);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static JSValue ThrowReferenceErrorValue(string value) =>
        throw (NewReferenceErrorFactory ?? throw new InvalidOperationException("JSException.NewReferenceErrorFactory delegate is not initialized. Ensure the Core assembly module initializer has run."))
            (value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static JSValue ThrowNotFunction(JSValue value) =>
        throw (NewTypeErrorFactory ?? throw new InvalidOperationException("JSException.NewTypeErrorFactory delegate is not initialized. Ensure the Core assembly module initializer has run."))
            ($"{value} is not a function");

    public static JSException FromValue(JSValue value)
    {
        if (value is IJSError error && TryGetJSException(error.Exception, out var jsException))
            return jsException.With(value);

        var ex = new JSException(value);
        return ex;
    }

    public static JSException From(Exception exception)
    {
        if (TryGetJSException(exception, out var jsException))
            return jsException;

        var error = new JSException(exception.InnerException?.ToString() ?? exception.ToString());
        return error;
    }

    public static JSValue ErrorFrom(Exception exception)
    {
        if (TryGetJSException(exception, out var jsException))
            return jsException.Error;

        var error = new JSException(exception.InnerException?.Message ?? exception.Message);
        return error.Error;
    }

    private static bool TryGetJSException(Exception exception, out JSException jsException)
    {
        jsException = null;

        switch (exception)
        {
            case JSException direct:
                jsException = direct;
                return true;
            case FastParseException parseException:
                jsException = (NewSyntaxErrorFactory ?? throw new InvalidOperationException("JSException.NewSyntaxErrorFactory delegate is not initialized."))
                    (parseException.Message);
                return true;
            case TargetInvocationException { InnerException: not null } targetInvocationException:
                return TryGetJSException(targetInvocationException.InnerException, out jsException);
            case AggregateException aggregateException:
                foreach (var innerException in aggregateException.Flatten().InnerExceptions)
                {
                    if (TryGetJSException(innerException, out jsException))
                        return true;
                }
 
                break;
        }

        var inner = exception?.InnerException;
        if (inner != null && !ReferenceEquals(inner, exception) && TryGetJSException(inner, out jsException))
            return true;

        return false;
    }

    public override string StackTrace
    {
        get
        {
            var sb = new StringBuilder();
            foreach (var (target, file, line, _) in trace)
            {
                sb.Append("at ");
                sb.Append(target);
                sb.Append(" in ");
                sb.Append(file);
                sb.Append(":line ");
                sb.Append(line);
                sb.AppendLine();
            }

            // add internal stack..
            // Guarded for the same reason as Message: Exception.ToString() reads this too,
            // and reaching the error's `stack` can run JavaScript, which is not available
            // once the exception has left the context that threw it. The frames collected
            // above are still worth printing on their own.
            try
            {
                if (Error is IJSError error)
                    sb.AppendLine(error.Stack);
            }
            catch (Exception)
            {
                // no JavaScript-side stack available here
            }

            return sb.ToString();
        }
    }
}
