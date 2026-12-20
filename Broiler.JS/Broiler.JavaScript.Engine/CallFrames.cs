using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Engine;

/// <summary>
/// One entry of the call stack: the per-invocation bookkeeping a running function needs —
/// its stack-trace identity, the <c>new.target</c> handed to it, and any bindings a direct
/// eval introduced into it.
/// </summary>
/// <remarks>
/// A struct, held in the context's <see cref="CallFrameStack"/> array rather than as an object
/// per call. See <see cref="CallFrameStack"/> for why the stack is an array and not the linked
/// list of heap nodes it replaces.
/// </remarks>
public struct CallFrame
{
    public string FileName;
    public StringSpan Function;
    public int Line;
    public int Column;
    public JSValue NewTarget;
    internal Dictionary<uint, JSVariable> DirectEvalBindings;

    /// <summary>
    /// The source this frame was compiled from, and the half-open range it occupies in it — its
    /// lexical position, which is what decides whose direct-eval bindings it can see (see
    /// <see cref="CallFrameStack.IsLexicallyVisible"/>). Null for a frame with no source to
    /// point at, which is left visible to everything.
    /// </summary>
    internal string Code;
    internal int SpanStart;
    internal int SpanEnd;

    /// <summary>
    /// True for a script, a program or a direct eval's body. Such a frame covers its whole
    /// source, so the code running in it is recognised by <see cref="Code"/> — but it has no
    /// position of its OWN: it runs where its caller called it from, which is the frame beneath.
    /// </summary>
    internal bool IsProgramScope;

    /// <summary>
    /// Non-null when this slot is standing in for a body that can outlive it — a generator or
    /// async function. Such a body's mutable state lives in the heap frame, and the slot is
    /// only a marker of where it currently sits on the stack; see
    /// <see cref="CallFrameStack.EnterSuspendable"/>.
    /// </summary>
    internal CallStackItem Escaped;
}

/// <summary>
/// A handle to a pushed frame, held by the running call for as long as it is on the stack.
/// </summary>
/// <remarks>
/// This is what a compiled function body keeps in place of the old activation-record
/// reference, and being a struct it is an ordinary CLR local — so an ordinary call now puts
/// nothing at all on the heap for its frame. The <see cref="Escaped"/> reference is null for
/// every ordinary call; it is carried so that a generator or async body, whose slot index is
/// not stable across suspensions, can still be found by identity rather than by position.
/// </remarks>
public readonly struct FrameToken
{
    internal readonly int Slot;
    internal readonly CallStackItem Escaped;

    internal FrameToken(int slot, CallStackItem escaped)
    {
        Slot = slot;
        Escaped = escaped;
    }

    /// <summary>A token naming no frame — what a call site passes when it has no owner to hand on.</summary>
    public static readonly FrameToken None = new(-1, null);

    internal bool IsNone => Slot < 0 && Escaped == null;
}

/// <summary>
/// The call stack of one execution context, as a growable array of <see cref="CallFrame"/>
/// rather than a linked list of per-call objects.
/// </summary>
/// <remarks>
/// <para>
/// This replaces an activation record allocated on entry to every compiled function body
/// (docs/performance-roadmap.md §7). Recycling those objects had already taken the allocation
/// to zero; moving the data into an array removes the objects themselves, and with them the
/// two rules recycling needed. Both of those rules existed for the same reason: a linked list
/// whose nodes can be reissued has links that go stale, and a stale link is indistinguishable
/// from a live one. An array has no links. The chain is the array's own order, so it cannot go
/// stale, cannot form a cycle, and needs no stamping to validate.
/// </para>
/// <para>
/// What the array cannot express by itself is a frame whose lifetime is not a contiguous span
/// of the stack, and this engine has those: a generator or async body is entered once, when it
/// is primed, and then leaves the stack at every suspension without unwinding — its caller
/// returns, the depth drops below it, and it is resumed later under a different caller
/// entirely. Those bodies keep a <see cref="CallStackItem"/> on the heap and occupy a slot that
/// merely points at it, so the data survives while the position does not.
/// </para>
/// </remarks>
public sealed class CallFrameStack
{
    private const int InitialCapacity = 64;

    /// <summary>
    /// Hard ceiling on JavaScript call depth. The CLR stack is guarded independently by
    /// <see cref="JSContextExtensions.EnsureSufficientExecutionStack"/>, which trips first in
    /// practice; this only bounds how far the array will grow if it somehow does not.
    /// </summary>
    private const int MaxDepth = 1 << 20;

    private CallFrame[] frames = new CallFrame[InitialCapacity];
    private int depth;

    /// <summary>Number of frames currently on the stack.</summary>
    public int Depth => depth;

    /// <summary>
    /// True when at least one live frame carries a direct-eval binding. Resolution walks the
    /// stack on every context-level name lookup, and in the overwhelmingly common case that no
    /// eval has introduced anything the walk can be skipped outright.
    /// </summary>
    internal bool AnyDirectEvalBindings;

    /// <summary>
    /// Native stack, in bytes, that one JavaScript execution may consume before
    /// "Maximum call stack size exceeded" is raised. 0 (the default) disables the check and
    /// leaves <see cref="JSContextExtensions.EnsureSufficientExecutionStack"/>'s CLR probe as
    /// the only limit.
    /// </summary>
    /// <remarks>
    /// The CLR probe only fires once the stack is all but gone, and .NET runs a catch handler
    /// as a funclet on the still-live stack — so a JavaScript `catch` for the resulting
    /// RangeError has no room left and re-throws on its first call, which escapes the same
    /// `try` and kills the process. (This is .NET behaviour, not an engine defect: a plain C#
    /// program that recurses until <c>TryEnsureSufficientExecutionStack</c> fails can manage a
    /// recursion depth of 1 inside its own handler.) Every real JavaScript engine can run
    /// arbitrary code in that handler because its limit trips with a deliberate reserve still
    /// free; this budget is how a host asks for the same. Set it below the thread's real stack
    /// size and the difference IS the reserve.
    /// </remarks>
    public long StackUsageLimit { get; set; }

    /// <summary>
    /// Approximate stack address where JavaScript entered on THIS thread, against which the
    /// budget is measured.
    /// </summary>
    /// <remarks>
    /// Thread-static, and that is load-bearing rather than tidiness: a context's JavaScript does
    /// not stay on one stack. A `setTimeout` callback runs on a thread-pool thread, as do async
    /// continuations and resumed generators. An anchor shared between them would be compared
    /// against an unrelated thread's stack, and the difference between two unrelated stacks is a
    /// meaningless number that can exceed any budget — which showed up as timer callbacks
    /// silently failing with a RangeError that <c>ReportError</c> swallowed.
    /// </remarks>
    [ThreadStatic]
    private static nint stackBase;

    /// <summary>
    /// Stack address at which the budget was last exceeded, or 0 when no overflow is being
    /// handled on this thread.
    /// </summary>
    /// <remarks>
    /// This is what turns the budget into a usable reserve under .NET's exception model. A catch
    /// handler runs as a funclet on top of the frames it is handling — the stack is not
    /// reclaimed until the handler finishes — so a JavaScript `catch` for this RangeError is
    /// still, physically, as deep as the throw was. Measured against the original anchor it is
    /// over budget on its very first call, and the second throw escapes the `try` that was
    /// supposed to handle it. So once the budget trips, calls at or below that point spend the
    /// reserve instead: the stack beyond the budget is exactly what it was set aside for, and
    /// <see cref="JSContextExtensions.EnsureSufficientExecutionStack"/>'s CLR probe still stands
    /// behind it as the hard floor. Cleared as soon as execution climbs back above the mark,
    /// which is the point at which the handler has genuinely returned.
    /// </remarks>
    [ThreadStatic]
    private static nint stackOverflowMark;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ref CallFrame Reserve()
    {
        if (StackUsageLimit != 0)
            EnsureWithinStackBudget();

        if (depth == frames.Length)
            Grow();

        return ref frames[depth++];
    }

    // NoInlining so the marker's offset from this frame is the same on every call, which is
    // what makes the difference between two samples a usable measure of stack consumed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private unsafe void EnsureWithinStackBudget()
    {
        byte marker = 0;
        var current = (nint)(&marker);
        var anchor = stackBase;

        // Stacks grow downwards on every platform this runs on, so the outermost JavaScript
        // frame sits at the highest address. Re-anchor when this thread has none yet (0), and
        // whenever we are ABOVE the one it has — which means the recorded anchor is stale: the
        // call that set it has returned and JavaScript has re-entered nearer the top of the
        // stack. Both together mean each thread measures only against its own stack, and a
        // thread that finishes one execution starts the next from scratch rather than inheriting
        // a deep anchor and tripping early.
        if (anchor == 0 || current > anchor)
        {
            stackBase = current;
            stackOverflowMark = 0;
            return;
        }

        var mark = stackOverflowMark;
        if (mark != 0)
        {
            // Below the mark we are inside the handler for an overflow already reported, running
            // on the reserve. Above it that handler has returned, so budgeting resumes.
            if (current <= mark)
                return;

            stackOverflowMark = 0;
        }

        if (anchor - current >= StackUsageLimit)
        {
            stackOverflowMark = current;
            throw JSEngine.NewRangeError("Maximum call stack size exceeded");
        }
    }

    private void Grow()
    {
        if (depth >= MaxDepth)
            throw new InvalidOperationException("JavaScript call stack depth limit exceeded.");

        Array.Resize(ref frames, frames.Length * 2);
    }

    /// <summary>Pushes a frame for an ordinary call and returns its handle.</summary>
    public FrameToken Enter(ScriptInfo scriptInfo, int nameOffset, int nameLength, int line, int column, JSValue newTarget, int spanStart = 0, int spanEnd = 0)
    {
        var slot = depth;
        ref var frame = ref Reserve();
        frame.Code = spanEnd > spanStart ? scriptInfo?.Code : null;
        frame.SpanStart = spanStart;
        frame.SpanEnd = spanEnd;
        frame.IsProgramScope = false;
        frame.FileName = scriptInfo?.FileName;
        frame.Function = IsValidFunctionSpan(scriptInfo?.Code, nameOffset, nameLength)
            ? new StringSpan(scriptInfo.Code, nameOffset, nameLength)
            : CallStackItem.InlineName;
        frame.Line = line;
        frame.Column = column;
        frame.NewTarget = newTarget;
        frame.DirectEvalBindings = null;
        frame.Escaped = null;
        return new FrameToken(slot, null);
    }

    /// <summary>Pushes a frame identified by an explicit name, used for a whole script/program.</summary>
    public FrameToken Enter(string fileName, in StringSpan function, int line, int column, string code = null, int codeLength = 0)
    {
        var slot = depth;
        ref var frame = ref Reserve();
        frame.Code = codeLength > 0 ? code : null;
        frame.SpanStart = 0;
        frame.SpanEnd = codeLength;
        frame.IsProgramScope = true;
        frame.FileName = fileName;
        frame.Function = function;
        frame.Line = line;
        frame.Column = column;
        frame.NewTarget = null;
        frame.DirectEvalBindings = null;
        frame.Escaped = null;
        return new FrameToken(slot, null);
    }

    /// <summary>
    /// Pushes a frame for a body that can outlive its slot — a generator or async function.
    /// Its state is held in a heap frame that the slot points at, so a suspension that drops
    /// the slot loses only the position.
    /// </summary>
    public FrameToken EnterSuspendable(CallStackItem heapFrame)
    {
        var slot = depth;
        ref var frame = ref Reserve();
        frame.Escaped = heapFrame;
        frame.FileName = null;
        frame.Function = default;
        frame.Line = 0;
        frame.Column = 0;
        frame.NewTarget = null;
        frame.DirectEvalBindings = null;
        frame.Code = null;
        frame.SpanStart = 0;
        frame.SpanEnd = 0;
        frame.IsProgramScope = false;
        return new FrameToken(slot, heapFrame);
    }

    /// <summary>
    /// Puts the frame of a resumed generator or async body back on the stack before the body runs, so that a name in the rest
    /// of the statement it was suspended in is looked up from the body and not from its caller.
    /// </summary>
    internal void Resume(in FrameToken token)
    {
        if (token.Escaped is { } escaped)
            Step(token, escaped.Line, escaped.Column);
    }

    /// <summary>
    /// Records the statement position now executing, and re-establishes the frame as the
    /// innermost one. A resumed generator body needs the second half: its slot is long gone,
    /// so it takes a fresh one — which is why a suspendable frame is located by identity.
    /// </summary>
    public void Step(in FrameToken token, int line, int column)
    {
        var escaped = token.Escaped;
        if (escaped == null)
        {
            if ((uint)token.Slot >= (uint)depth)
                return;

            depth = token.Slot + 1;
            ref var frame = ref frames[token.Slot];
            frame.Line = line;
            frame.Column = column;
            return;
        }

        escaped.Line = line;
        escaped.Column = column;
        if (depth == 0 || !ReferenceEquals(frames[depth - 1].Escaped, escaped))
        {
            ref var frame = ref Reserve();
            frame.Escaped = escaped;
            frame.DirectEvalBindings = null;
        }
    }

    /// <summary>Pops the frame and everything above it.</summary>
    public void Pop(in FrameToken token)
    {
        var target = token.Escaped == null ? token.Slot : FindEscaped(token.Escaped);
        if (target < 0 || target >= depth)
            return;

        // Clearing the references the abandoned slots held keeps a deep call that has since
        // returned from pinning its arguments and script text alive through the array.
        for (var i = target; i < depth; i++)
            frames[i] = default;

        depth = target;
    }

    private int FindEscaped(CallStackItem escaped)
    {
        for (var i = depth - 1; i >= 0; i--)
            if (ReferenceEquals(frames[i].Escaped, escaped))
                return i;

        return -1;
    }

    /// <summary>
    /// Unwinds to a previously observed depth. Only ever shrinks: growing back would resurrect
    /// slots whose contents have been abandoned, which is exactly the class of bug that made a
    /// reissued frame dangerous in the first place.
    /// </summary>
    public void RestoreDepth(int savedDepth)
    {
        if (savedDepth < 0 || savedDepth >= depth)
            return;

        for (var i = savedDepth; i < depth; i++)
            frames[i] = default;

        depth = savedDepth;
    }

    /// <summary>The <c>new.target</c> of the innermost frame, or null when the stack is empty.</summary>
    public JSValue CurrentNewTarget
    {
        get
        {
            if (depth == 0)
                return null;

            ref var frame = ref frames[depth - 1];
            return frame.Escaped?.NewTarget ?? frame.NewTarget;
        }
    }

    public int CurrentLine => depth == 0 ? 0 : (frames[depth - 1].Escaped?.Line ?? frames[depth - 1].Line);

    public int CurrentColumn => depth == 0 ? 0 : (frames[depth - 1].Escaped?.Column ?? frames[depth - 1].Column);

    /// <summary>
    /// Reads the identity of frame <paramref name="index"/>, resolving a suspendable frame to
    /// the heap frame standing behind it.
    /// </summary>
    public void Describe(int index, out StringSpan function, out string fileName, out int line, out int column)
    {
        ref var frame = ref frames[index];
        var escaped = frame.Escaped;
        if (escaped != null)
        {
            function = escaped.Function;
            fileName = escaped.FileName;
            line = escaped.Line;
            column = escaped.Column;
            return;
        }

        function = frame.Function;
        fileName = frame.FileName;
        line = frame.Line;
        column = frame.Column;
    }

    // ── direct-eval bindings ────────────────────────────────────────────────────────

    internal void RegisterDirectEvalBinding(in FrameToken token, JSVariable variable)
    {
        if (variable == null || variable.Name.IsEmpty)
            return;

        var escaped = token.Escaped;
        if (escaped != null)
        {
            escaped.RegisterDirectEvalBinding(variable);
            AnyDirectEvalBindings = true;
            return;
        }

        if ((uint)token.Slot >= (uint)depth)
            return;

        ref var frame = ref frames[token.Slot];
        frame.DirectEvalBindings ??= [];
        frame.DirectEvalBindings[KeyStrings.GetOrCreate(variable.Name).Key] = variable;
        AnyDirectEvalBindings = true;
    }

    /// <summary>
    /// Reads the lexical position of frame <paramref name="index"/> — the source it was
    /// compiled from and where in it the frame's function begins — and reports whether the
    /// frame HAS one. Only a function frame does: a script, program or direct-eval body runs
    /// inside the frame beneath it, so the position of the code running in it is that frame's.
    /// </summary>
    internal bool TryGetLexicalPosition(int index, out string code, out int position)
    {
        ref var frame = ref frames[index];
        var escaped = frame.Escaped;
        code = escaped != null ? escaped.Code : frame.Code;
        position = escaped != null ? escaped.SpanStart : frame.SpanStart;
        // A program scope has no position of its own — it is written where it was called from —
        // and a frame that does not know where it was written cannot fix one either. Both leave
        // the walk to take its position from the frame below instead of guessing.
        return code != null && !(escaped != null ? escaped.IsProgramScope : frame.IsProgramScope);
    }

    /// <summary>
    /// Whether frame <paramref name="index"/> lexically encloses the code at
    /// <paramref name="position"/> of <paramref name="code"/>, and so is part of its scope
    /// chain rather than merely part of its call stack.
    /// </summary>
    /// <remarks>
    /// A direct eval's declarations belong to the VARIABLE ENVIRONMENT of the function that
    /// called it, so they are in scope for that function, for anything nested inside it, and
    /// for nothing else. The stack under a call is its CALLER, which is not its scope: matching
    /// on the stack alone let any function that happened to be running answer with a name some
    /// unrelated frame's eval had introduced — <c>function f(){ eval("var y = 5"); return [y,
    /// globalY()] }</c> read the eval's <c>y</c> for globalY's read of the global one (test262
    /// staging/sm/eval/exhaustive-fun-normalcaller-direct-normalcode). Source containment is
    /// the scope relation itself: <c>globalY</c> is not written inside <c>f</c>, while the
    /// arrow in <c>(p = eval("var arguments = 'param'"), q = () =&gt; arguments) =&gt; {…}</c>
    /// is, and only the second may read what the eval declared.
    /// A frame that does not know what source it came from is left visible, so an unrecognised
    /// one never removes an answer the walk used to give.
    /// </remarks>
    internal bool IsLexicallyVisible(int index, string code, int position)
    {
        ref var frame = ref frames[index];
        var escaped = frame.Escaped;
        var frameCode = escaped != null ? escaped.Code : frame.Code;
        if (frameCode == null)
            return true;

        var start = escaped != null ? escaped.SpanStart : frame.SpanStart;
        var end = escaped != null ? escaped.SpanEnd : frame.SpanEnd;
        return ReferenceEquals(frameCode, code) && start <= position && position < end;
    }

    /// <summary>
    /// The innermost frame that has a lexical position, the running function's, or -1 where a script runs outside any
    /// function. <paramref name="suspendable"/> is its heap frame where the function is a generator or async one.
    /// </summary>
    internal int InnermostFunction(out CallStackItem suspendable)
    {
        for (var i = depth - 1; i >= 0; i--)
        {
            if (!TryGetLexicalPosition(i, out _, out _))
                continue;

            suspendable = frames[i].Escaped;
            return i;
        }

        suspendable = null;
        return -1;
    }

    /// <summary>
    /// The table frame <paramref name="index"/> keeps the variables a direct eval introduces in, made if it has none yet,
    /// so that a function created before the eval runs can carry it.
    /// </summary>
    internal Dictionary<uint, JSVariable> DirectEvalBindingsOf(int index)
    {
        ref var frame = ref frames[index];
        return frame.Escaped != null ? frame.Escaped.DirectEvalBindings ??= [] : frame.DirectEvalBindings ??= [];
    }

    /// <summary>Where the function of frame <paramref name="index"/> begins in its source.</summary>
    internal int SpanStartOf(int index)
    {
        ref var frame = ref frames[index];
        return frame.Escaped != null ? frame.Escaped.SpanStart : frame.SpanStart;
    }

    /// <summary>
    /// The variable environment of the function of frame <paramref name="index"/>, as a function created in it or eval code it
    /// runs carries it, <paramref name="withObjects"/> <c>with</c> objects inside it.
    /// </summary>
    internal CapturedEvalEnvironment EvalEnvironmentOf(int index, int withObjects)
    {
        TryGetLexicalPosition(index, out var code, out var start);
        return new CapturedEvalEnvironment(withObjects, code, start, DirectEvalBindingsOf(index));
    }

    /// <summary>Whether a direct eval introduced <paramref name="variable"/> in the function of one of the frames from <paramref name="index"/> up.</summary>
    internal bool IsIntroducedFrom(int index, in KeyString name, JSVariable variable)
    {
        for (var i = index; i < depth; i++)
        {
            if (TryGetDirectEvalBinding(i, name, out var introduced) && ReferenceEquals(introduced, variable))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The variable a direct eval introduced under <paramref name="name"/> in frame <paramref name="index"/>, as code at
    /// <paramref name="position"/> of the frame's source sees it; by default, as the code running in the frame does.
    /// </summary>
    internal bool TryGetDirectEvalBinding(int index, in KeyString name, out JSVariable variable, int position = int.MaxValue)
        => BodyEvalBindings.TryGetIntroduced(BindingsAt(index), name, out variable, position);

    private Dictionary<uint, JSVariable> BindingsAt(int index)
    {
        ref var frame = ref frames[index];
        return frame.Escaped != null ? frame.Escaped.DirectEvalBindings : frame.DirectEvalBindings;
    }

    /// <summary>
    /// Reads the entry of the variable environment an eval in the one frame <paramref name="token"/> names declares into, an
    /// uninitialised eval shadow included, and of no environment around it.
    /// </summary>
    internal bool TryGetDirectEvalBinding(in FrameToken token, in KeyString name, out JSVariable variable)
    {
        variable = null;
        if (token.Escaped is { } escaped)
            return escaped.DirectEvalBindings?.TryGetValue(name.Key, out variable) == true;

        return (uint)token.Slot < (uint)depth && BindingsAt(token.Slot)?.TryGetValue(name.Key, out variable) == true;
    }

    /// <summary>
    /// Gives the body of the function in the frame <paramref name="token"/> names the variable environment it has apart from
    /// its parameters' (<see cref="BodyEvalBindings"/>), as the body begins.
    /// </summary>
    internal void EnterBodyEnvironment(in FrameToken token, int bodyStart)
    {
        if (token.Escaped is { } escaped)
            escaped.DirectEvalBindings = new BodyEvalBindings(escaped.DirectEvalBindings, bodyStart);
        else if ((uint)token.Slot < (uint)depth)
            frames[token.Slot].DirectEvalBindings = new BodyEvalBindings(frames[token.Slot].DirectEvalBindings, bodyStart);
    }

    /// <summary>
    /// Snapshots the direct-eval binding maps of the frames on the stack that enclose the running code
    /// (<see cref="IsLexicallyVisible"/>), outermost first, for a function being created by directly-evalled code to carry.
    /// </summary>
    /// <remarks>
    /// The maps are handed out by reference, not copied: a binding introduced by the eval after
    /// the function was created is still in scope for it, exactly as it would be for a closure
    /// created anywhere else in that scope. An escaped frame keeps its map alive after the frame
    /// itself is gone, which is what lets the captured reference outlive the call.
    /// </remarks>
    /// <param name="carried">
    /// The maps the running function closes over, innermost first, which are next outward from its own frame's.
    /// </param>
    internal Dictionary<uint, JSVariable>[] CaptureDirectEvalBindings(List<Dictionary<uint, JSVariable>> carried = null)
    {
        if (!AnyDirectEvalBindings)
            return null;

        List<Dictionary<uint, JSVariable>> captured = null;
        string code = null;
        var position = int.MaxValue;
        var located = false;
        for (var i = depth - 1; i >= 0; i--)
        {
            if (located && !IsLexicallyVisible(i, code, position))
                continue;

            for (var bindings = BindingsAt(i); bindings != null; bindings = BodyEvalBindings.OuterOf(bindings))
            {
                if (bindings.Count != 0 && (!located || BodyEvalBindings.IsVisibleFrom(bindings, position)))
                    (captured ??= []).Add(bindings);
            }

            located = TryGetLexicalPosition(i, out code, out position);
            if (located && carried != null)
            {
                (captured ??= []).AddRange(carried);
                carried = null;
            }
        }

        captured?.Reverse();
        return captured?.ToArray();
    }

    internal bool DeleteDirectEvalBinding(int index, in KeyString name, JSVariable variable)
        => BodyEvalBindings.TryDelete(BindingsAt(index), name, variable);

    private static bool IsValidFunctionSpan(string code, int offset, int length)
        => code != null
            && offset >= 0
            && length > 0
            && offset <= code.Length
            && length <= code.Length - offset;
}
