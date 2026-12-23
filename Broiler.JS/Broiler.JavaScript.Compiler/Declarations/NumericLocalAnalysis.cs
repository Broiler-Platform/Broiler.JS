using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// Finds the <c>var</c> locals of a function that provably only ever hold a JavaScript
/// number, so the compiler can keep them in a CLR <c>double</c> instead of a heap-allocated
/// <see cref="Broiler.JavaScript.Runtime.JSValue"/>
/// (docs/performance-roadmap.md P2-2 item 3).
/// </summary>
/// <remarks>
/// <para>
/// JavaScript locals are dynamically typed, so this has to <em>prove</em> the type rather
/// than assume it. The analysis is an optimistic fixed point: every candidate name starts
/// out assumed numeric, and a name is dropped as soon as anything is found that could give
/// it another type. Dropping one can invalidate another (<c>a = b + 1</c> is only numeric
/// while <c>b</c> is), so the sweep repeats until nothing changes. Starting optimistic is
/// what lets a self-referential loop counter — <c>i = i + 1</c>, which depends on itself —
/// come out numeric at all.
/// </para>
/// <para>
/// The awkward part is not the type, it is <c>var</c> hoisting: a <c>var</c> is observably
/// <c>undefined</c> from function entry until its initializer runs, and <c>undefined</c> is
/// not a double. Rather than a definite-assignment dataflow, this requires the declaration
/// to be a direct statement of the function body (or the init of a top-level <c>for</c>) and
/// requires no reference to the name to appear textually before it. Together those mean the
/// initializer has always run before any read: a preceding top-level statement either
/// completes — and none of them mentions the name — or leaves the function, in which case
/// nothing after it runs.
/// </para>
/// <para>
/// A <c>var</c> declared inside a nested block gets the <em>same</em> argument, scoped to that
/// block instead of to the function body (docs/performance-roadmap.md item 3-3): the
/// declaration must be a direct statement of the block, and every reference to the name must
/// be inside that block and textually after it. Then any read is preceded by the initializer
/// for exactly the reason above — one level down. The containment half is what the function
/// body gets for free and a nested block does not: control can reach code *after* the block
/// without having entered it, so a reference outside the block could observe the binding
/// still <c>undefined</c>. This is a structural sufficient condition, not a full
/// definite-assignment dataflow; it admits the common case (a temporary declared and consumed
/// inside a loop body) and refuses everything it cannot see, including
/// <c>if (c) var x = 1;</c> with no block of its own, whose enclosing block does not dominate
/// it.
/// </para>
/// </remarks>
internal sealed partial class NumericLocalAnalysis
{
    private readonly HashSet<string> candidates = new(System.StringComparer.Ordinal);
    private readonly HashSet<string> rejected = new(System.StringComparer.Ordinal);
    private readonly List<(string Name, NumericUse Value)> assignments = [];

    /// <summary>
    /// Names this function declares with <c>const</c> at body top level. A write to one is a
    /// TypeError raised by the binding's <c>JSVariable</c> cell, and a raw double has no cell
    /// to raise it, so any such name that is written anywhere is rejected rather than
    /// specialized into a store that would silently succeed.
    /// </summary>
    private readonly HashSet<string> constants = new(System.StringComparer.Ordinal);

    /// <summary>
    /// For a <c>var</c> declared inside a nested block, the block whose entry proves its
    /// initializer has run. Every reference to such a name must be inside that block; one
    /// outside it could observe the binding still <c>undefined</c>, which a raw double hoisted
    /// to 0 cannot represent. Names declared at function-body top level are absent here — the
    /// function body dominates everything, so they carry no containment condition.
    /// </summary>
    private readonly Dictionary<string, object> confinedTo = new(System.StringComparer.Ordinal);

    /// <summary>
    /// Names whose definite assignment rests on a declaration the function body dominates, and
    /// the initializer expressions of those declarations.
    /// </summary>
    /// <remarks>
    /// Such a name becomes readable at ITS declaration, not at any other declaration of the
    /// same name. Without that distinction a non-dominating declaration textually earlier —
    /// <c>if (c) { var t = 1; } s = t; { var t = 2; }</c> — marks the name as declared and
    /// masks the read between the two, which can observe <c>undefined</c>. The initializer
    /// node is the identity because a declarator is a compact struct with no reference of its
    /// own; every offered declarator has a non-null one.
    /// </remarks>
    private readonly HashSet<string> dominatingNames = new(System.StringComparer.Ordinal);
    private readonly HashSet<object> dominatingInits =
        new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    private bool HasDominatingDeclaration(string name) => dominatingNames.Contains(name);

    private bool IsDominatingInit(in NumericUse init) => init.Node != null && dominatingInits.Contains(init.Node);

    /// <summary>
    /// The names of the function's <c>var</c> locals that can be held as a CLR
    /// <c>double</c>, or an empty set when none qualify.
    /// </summary>
    public static IReadOnlySet<string> Analyze(in NumericSource function)
        => Analyze(function, out _);

    /// <param name="misses">
    /// Why each name the analysis did not admit was refused (docs/performance-roadmap.md item 3-1,
    /// `0106`). Handed back rather than only counted, so a boxing site can name the refusal that
    /// costs it and the refusals can be ranked by execution weight instead of by declaration count.
    /// </param>
    public static IReadOnlySet<string> Analyze(
        in NumericSource function,
        out IReadOnlyDictionary<string, NumericLocalMiss> misses)
    {
        var analysis = new NumericLocalAnalysis();
        analysis.Collect(function);
        var survivors = analysis.Resolve();
        misses = analysis.Misses(survivors);
        return survivors;
    }

    /// <summary>
    /// The names item 3-8a would speculate on: the ones this function's own fixed point keeps
    /// <em>only</em> when a name from outside the function is assumed to hold a number.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Computed by difference against the real fixed point rather than by a new rule, so the set
    /// cannot drift from what the analysis actually does: run the same resolution a second time
    /// with <see cref="IsNumeric"/> treating an identifier this function neither declares nor
    /// takes as a parameter — a global, or a binding from an enclosing scope — as numeric, and
    /// subtract the real survivors. A name dropped for a parameter, a property read, an element
    /// read or a call's return survives neither pass and is therefore absent; those want a guard
    /// at the value's own source and are a different item.
    /// </para>
    /// <para>
    /// <b>The transitive case is included for free</b>, because the second pass is a fixed point
    /// like the first: <c>var r = rowSize; var c = 2 * r;</c> keeps both, and the cascade the
    /// drop-cause counter reports as <c>DroppedCandidate</c> resolves rather than being counted
    /// separately.
    /// </para>
    /// </remarks>
    /// <summary>
    /// The names item 3-9 would type STATICALLY: the ones this function's own fixed point keeps
    /// only when an identifier resolving to a numeric local of an ENCLOSING function is treated as
    /// the double it already is.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The difference from <see cref="AnalyzeSpeculative"/> is the whole item, and it is the
    /// difference between assuming and knowing. 3-8a assumes any name from outside the function
    /// holds a number and pays for a run-time test; this one accepts only a name the enclosing
    /// scope has <em>already proved</em> is a raw <c>double</c>, so there is no test, no flag, no
    /// fallback representation — the local it types is an ordinary numeric local, and every fast
    /// path that reads <c>NumericStorage</c> works on it unchanged. **That is why 3-8a's failure
    /// mode cannot happen here**: 3-8a lost because its reads had to box the raw half back up, and
    /// a 3-9 name has no raw half to box.
    /// </para>
    /// <para>
    /// <b>Therefore 3-9's population is a strict subset of 3-8a's</b>, which is a bound the count
    /// can be checked against rather than a claim about it: everything the enclosing scope has
    /// proved numeric is also something an optimistic pass would have assumed numeric. A global is
    /// in 3-8a's set and not in this one — it has no enclosing binding to have proved anything —
    /// and so is an outer name the enclosing analysis dropped.
    /// </para>
    /// <para>
    /// <paramref name="outerNumeric"/> answers for the ENCLOSING scope chain, and it is asked about
    /// the binding rather than the spelling: a name this function declares or takes as a parameter
    /// shadows the outer one and is excluded before the probe is consulted, exactly as 3-8a's pass
    /// excludes them.
    /// </para>
    /// </remarks>
    public static IReadOnlySet<string> AnalyzeImportedOuter(
        in NumericSource function, System.Func<string, bool> outerNumeric)
    {
        if (outerNumeric == null)
            return System.Collections.Immutable.ImmutableHashSet<string>.Empty;

        var real = new NumericLocalAnalysis();
        real.Collect(function);
        var proven = real.Resolve(count: false);

        var imported = new NumericLocalAnalysis { outerNumericNames = outerNumeric };
        imported.Collect(function);
        var withOuter = imported.Resolve(count: false);

        if (withOuter.Count == 0 && !AnyPopulationEnabled)
            return System.Collections.Immutable.ImmutableHashSet<string>.Empty;

        var gained = new HashSet<string>(withOuter, System.StringComparer.Ordinal);
        gained.ExceptWith(proven);
        return gained;
    }

    /// <summary>Whether any of item 3-1's candidate populations is switched on.</summary>
    private static bool AnyPopulationEnabled
        => ElementReadNumericLocals.Enabled
            || ParameterNumericLocals.Enabled
            || PropertyReadNumericLocals.Enabled
            || CallResultNumericLocals.Enabled;

    public static IReadOnlySet<string> AnalyzeSpeculative(in NumericSource function)
    {
        var real = new NumericLocalAnalysis();
        real.Collect(function);
        var proven = real.Resolve(count: false);

        var optimistic = new NumericLocalAnalysis { assumeOuterNamesAreNumeric = true };
        optimistic.Collect(function);
        var withOuter = optimistic.Resolve(count: false);

        if (withOuter.Count == 0)
            return System.Collections.Immutable.ImmutableHashSet<string>.Empty;

        var speculative = new HashSet<string>(withOuter, System.StringComparer.Ordinal);
        speculative.ExceptWith(proven);

        // Item 3-1's widening, unioned in rather than replacing: the two populations are refused
        // for different conjuncts and are measured apart, so a run can have either, both or
        // neither. `0108` refutes CallResult, NeverOffered and PropertyRead at the bound, so no
        // pass here offers them.
        if (ElementReadNumericLocals.Enabled)
        {
            var widened = new NumericLocalAnalysis { assumeElementReadsAreNumeric = true };
            widened.Collect(function);
            var withElements = widened.Resolve(count: false);

            foreach (var name in withElements)
            {
                if (!proven.Contains(name))
                    speculative.Add(name);
            }
        }

        // Item 3-1's remaining candidate populations, each measured apart from the others for the
        // same reason: the read cost is a property of a population, and a run that mixes two
        // cannot attribute it.
        AddPopulation(function, proven, speculative, ParameterNumericLocals.Enabled, p => p.assumeParametersAreNumeric = true);
        AddPopulation(function, proven, speculative, PropertyReadNumericLocals.Enabled, p => p.assumePropertyReadsAreNumeric = true);
        AddPopulation(function, proven, speculative, CallResultNumericLocals.Enabled, p => p.assumeCallResultsAreNumeric = true);

        return speculative;
    }

    /// <summary>
    /// Runs one optimistic pass and unions the names it keeps that the sound analysis does not.
    /// </summary>
    private static void AddPopulation(
        in NumericSource function,
        IReadOnlySet<string> proven,
        HashSet<string> speculative,
        bool enabled,
        System.Action<NumericLocalAnalysis> assume)
    {
        if (!enabled)
            return;

        var pass = new NumericLocalAnalysis();
        assume(pass);
        pass.Collect(function);

        foreach (var name in pass.Resolve(count: false))
        {
            if (!proven.Contains(name))
                speculative.Add(name);
        }
    }

    /// <summary>
    /// Whether an identifier this function neither declares nor takes as a parameter is assumed
    /// to hold a number. Set only for <see cref="AnalyzeSpeculative"/>'s second pass.
    /// </summary>
    private bool assumeOuterNamesAreNumeric;

    /// <summary>
    /// Whether a computed ELEMENT read is assumed to hold a number — item 3-1's widening
    /// (docs/performance-roadmap.md item 3-1). Set only for
    /// <see cref="AnalyzeSpeculative"/>'s element-read pass.
    /// </summary>
    /// <remarks>
    /// It is an assumption and not a proof: <c>a[i]</c> can hold anything, which is exactly why the
    /// names it keeps go to the SPECULATIVE representation and never to the sound tier. The cascade
    /// needs no rule of its own — the pass is a fixed point, so a name kept only because a widened
    /// one was kept is kept with it, which is the same freeness item 3-8a's pass already relies on.
    /// </remarks>
    private bool assumeElementReadsAreNumeric;

    /// <summary>
    /// Whether a PARAMETER of this function is assumed to hold a number — item 3-1's fourth
    /// candidate population (docs/performance-roadmap.md item 3-1). Set only for
    /// <see cref="AnalyzeSpeculative"/>'s parameter pass.
    /// </summary>
    /// <remarks>
    /// Item 3-8a excluded parameters from its own optimistic pass on the grounds that they want a
    /// guard at entry rather than at an initializer. That is a statement about where the ideal
    /// guard goes, not about whether the dual representation reaches them — and the dual
    /// representation tests the value wherever it enters, so it does reach them. Whether it is
    /// worth reaching them is the read cost, which is what this pass exists to measure.
    /// </remarks>
    private bool assumeParametersAreNumeric;

    /// <summary>
    /// Whether a NAMED property read is assumed to hold a number — the population `0108` refused
    /// on a bound `0110` voided (docs/performance-roadmap.md item 3-1).
    /// </summary>
    private bool assumePropertyReadsAreNumeric;

    /// <summary>
    /// Whether a CALL's or <c>new</c>'s return value is assumed to hold a number — same provenance
    /// (docs/performance-roadmap.md item 3-1).
    /// </summary>
    private bool assumeCallResultsAreNumeric;

    /// <summary>
    /// This function's parameter names, so a drop caused by reading one is attributed to the
    /// parameter rather than lumped in with globals (docs/performance-roadmap.md item 3-8).
    /// </summary>
    private readonly HashSet<string> parameterNames = new(System.StringComparer.Ordinal);

    /// <summary>
    /// Every name this function declares at any depth, whether or not it was ever offered as a
    /// numeric candidate. Item 3-8a's optimistic pass needs it to tell a name from OUTSIDE the
    /// function — the thing it assumes numeric — from one inside it that simply never qualified
    /// (<c>var a = []</c>). Without the distinction the pass would assume the second numeric too
    /// and report a population that no run-time test on an enclosing value could ever reach.
    /// </summary>
    private readonly HashSet<string> declaredNames = new(System.StringComparer.Ordinal);

    /// <summary>
    /// Item 3-9: asks the ENCLOSING scope chain whether a name is already a raw <c>double</c>
    /// there. <c>null</c> on every pass but the imported one, so the analysis is unchanged for
    /// every other caller.
    /// </summary>
    private System.Func<string, bool> outerNumericNames;

    /// <summary>
    /// Every name that was ever offered as a numeric candidate. A drop caused by reading one of
    /// these is a CASCADE — the name is dropped because its source was — and wants no guard of
    /// its own, which is the distinction item 3-8's premise does not make.
    /// </summary>
    private readonly HashSet<string> everOffered = new(System.StringComparer.Ordinal);

    /// <summary>
    /// Why each name the analysis did not admit was refused, kept per NAME so the refusal can be
    /// weighted by the boxes it costs at run time (docs/performance-roadmap.md item 3-1, `0106`).
    /// </summary>
    /// <remarks>
    /// The existing counters answer "how many names does each cause refuse", which is what item
    /// 3-6 asked. This answers "which refusal is on the hot path", which is what `0105` made the
    /// question: 44.36% of the corpus's root boxes are consumed by a local, and a per-name census
    /// weights a name refused in initialization code the same as one refused inside a ten-million
    /// iteration loop.
    /// </remarks>
    private readonly Dictionary<string, NumericLocalMiss> misses = new(System.StringComparer.Ordinal);

    private void Collect(in NumericSource source) => Collect(source.Node, source.Plans);

    private void OfferConfinedDeclaration(string name, NumericUse init, object block)
    {
        if (init.Kind == NumericUseKind.None)
        {
            // `var x;` leaves x as undefined, which a double cannot represent.
            rejected.Add(name);
            return;
        }

        // Already confined to some other block: two nested declarations, and neither
        // block dominates the other. Give up rather than reason about which one wins.
        if (confinedTo.ContainsKey(name))
        {
            rejected.Add(name);
            return;
        }

        // Already offered at function-body top level, which dominates this block. Leave it
        // unconfined — Collector.VisitVariableDeclarator still records this declaration's
        // value, so a non-numeric one here still drops the name.
        if (candidates.Contains(name))
            return;

        candidates.Add(name);
        confinedTo[name] = block;
        assignments.Add((name, init));
    }

    /// <summary>
    /// Records a write to <paramref name="name"/>. A const declared at body top level cannot
    /// be assigned, so a write to one means the program is relying on the cell's TypeError and
    /// the name must keep its cell.
    /// </summary>
    private void NoteWrite(string name)
    {
        if (constants.Contains(name))
            rejected.Add(name);
    }

    private void OfferDeclaration(string name, NumericUse init)
    {
        if (init.Kind == NumericUseKind.None)
        {
            // `var x;` leaves x as undefined, which a double cannot represent.
            rejected.Add(name);
            return;
        }

        // Declared twice at DOMINATING positions — `var s = 0; { var s = 5; }`, or two
        // body-level declarations. That is not the hazard the old wording feared ("the
        // second may sit somewhere the first does not dominate"): every declaration offered
        // here dominates everything after itself, and `declared` opens at whichever comes
        // first in source order, so a read before all of them is still rejected and a read
        // after `declared` opens is after some initializer has run. The collector records
        // each declaration's value, so a non-numeric one still drops the name. Rejecting
        // here instead would undo the re-declaration case
        // `NumericLocalWriteVisibilityTests.ANumericReDeclarationKeepsTheLocalSpecialized`
        // pins — which is what caught it.
        candidates.Add(name);
        dominatingNames.Add(name);
        dominatingInits.Add(init.Node);
        assignments.Add((name, init));
    }

    /// <summary>
    /// What defeated <paramref name="expression"/>'s numeric proof, attributed to the first leaf
    /// the analysis will not type (docs/performance-roadmap.md item 3-8).
    /// </summary>
    /// <remarks>
    /// Mirrors <see cref="IsNumeric"/> branch for branch — it descends exactly where that method
    /// recurses and stops exactly where it returns false — so the two cannot disagree about which
    /// sub-expression is responsible. For a binary or a conditional the LEFT/consequent side is
    /// checked first, matching evaluation order, so `a.x + f()` is charged to the property read.
    /// </remarks>
    private NumericDropCause Classify(in NumericUse expression)
    {
        switch (expression.Kind)
        {
            case NumericUseKind.None:
                return NumericDropCause.Other;

            case NumericUseKind.Number:
                return NumericDropCause.Other;

            case NumericUseKind.OtherLiteral:
                return NumericDropCause.NonNumericLiteral;

            case NumericUseKind.Name:
                var name = expression.Name;
                return everOffered.Contains(name) ? NumericDropCause.DroppedCandidate
                    : parameterNames.Contains(name) ? NumericDropCause.Parameter
                    : NumericDropCause.OtherName;

            case NumericUseKind.Element:
                return NumericDropCause.ElementRead;

            case NumericUseKind.Property:
                return NumericDropCause.PropertyRead;

            case NumericUseKind.Call:
                return NumericDropCause.CallResult;

            case NumericUseKind.NonNumeric:
                return NumericDropCause.NonNumericLiteral;

            case NumericUseKind.Sequence:
                return Classify(expression.Last);

            // The operators IsNumericUnary types from their operand. `!x` is not one of
            // them — it is a boolean — so it falls through to UnhandledOperator below.
            case NumericUseKind.Unary
                when expression.UnaryOperator is UnaryOperator.Minus or UnaryOperator.BitwiseNot
                    or UnaryOperator.Increment or UnaryOperator.Decrement:
                return Classify(expression.Operand);

            case NumericUseKind.Unary:
                return NumericDropCause.UnhandledOperator;

            case NumericUseKind.Binary:
                return ClassifyBinary(expression);

            case NumericUseKind.Conditional:
                return !IsNumeric(expression.Consequent)
                    ? Classify(expression.Consequent)
                    : Classify(expression.Alternate);

            default:
                return NumericDropCause.Other;
        }
    }

    private NumericDropCause ClassifyBinary(in NumericUse binary)
    {
        switch (binary.Operator)
        {
            // The operators IsNumericBinary types from both operands.
            case TokenTypes.Plus:
            case TokenTypes.Minus:
            case TokenTypes.Multiply:
            case TokenTypes.Divide:
            case TokenTypes.Mod:
            case TokenTypes.Power:
            case TokenTypes.BitwiseAnd:
            case TokenTypes.BitwiseOr:
            case TokenTypes.Xor:
            case TokenTypes.LeftShift:
            case TokenTypes.RightShift:
            case TokenTypes.UnsignedRightShift:
            case TokenTypes.AssignAdd:
            case TokenTypes.AssignSubtract:
            case TokenTypes.AssignMultiply:
            case TokenTypes.AssignDivide:
            case TokenTypes.AssignMod:
            case TokenTypes.AssignPower:
            case TokenTypes.AssignBitwideAnd:
            case TokenTypes.AssignBitwideOr:
            case TokenTypes.AssignXor:
            case TokenTypes.AssignLeftShift:
            case TokenTypes.AssignRightShift:
            case TokenTypes.AssignUnsignedRightShift:
                return !IsNumeric(binary.Left) ? Classify(binary.Left) : Classify(binary.Right);

            // A plain assignment's value is its right-hand side alone.
            case TokenTypes.Assign:
                return Classify(binary.Right);

            default:
                return NumericDropCause.UnhandledOperator;
        }
    }

    private static NumericLocalMiss ToMiss(NumericDropCause cause) => cause switch
    {
        NumericDropCause.DroppedCandidate => NumericLocalMiss.DroppedCandidate,
        NumericDropCause.Parameter => NumericLocalMiss.Parameter,
        NumericDropCause.PropertyRead => NumericLocalMiss.PropertyRead,
        NumericDropCause.ElementRead => NumericLocalMiss.ElementRead,
        NumericDropCause.CallResult => NumericLocalMiss.CallResult,
        NumericDropCause.OtherName => NumericLocalMiss.OtherName,
        NumericDropCause.NonNumericLiteral => NumericLocalMiss.NonNumericLiteral,
        NumericDropCause.UnhandledOperator => NumericLocalMiss.UnhandledOperator,
        _ => NumericLocalMiss.OtherDrop,
    };

    /// <summary>
    /// Every name this analysis refused, and why. A name it declared and never offered as a
    /// candidate reads <see cref="NumericLocalMiss.NeverOffered"/>; a survivor is absent.
    /// </summary>
    private IReadOnlyDictionary<string, NumericLocalMiss> Misses(IReadOnlySet<string> survivors)
    {
        foreach (var name in declaredNames)
        {
            if (!survivors.Contains(name) && !misses.ContainsKey(name))
                misses[name] = NumericLocalMiss.NeverOffered;
        }

        return misses;
    }

    private IReadOnlySet<string> Resolve(bool count = true)
    {
        // Item 3-6 splits "not proven numeric" in two, because the halves call for opposite
        // responses. A name never OFFERED is one whose declaration is not numeric at all —
        // `var a = []`, `var s = ''` — and no analysis makes a string a double. A name offered
        // and then DROPPED is one the fixed point could not keep, and that is the only part a
        // stronger analysis could reach.
        if (count)
            CompilerSpecializationDiagnostics.RecordNumericCandidatesOffered(candidates.Count);

        // The step between "offered" and "dropped" that had no counter, and it is the larger of
        // the two: a name any rejection path named — read before its initializer, bound through
        // a pattern, `delete`d, a written `const`, a for-in head — leaves here rather than in
        // the fixed point. Item 3-6 read survivors as offered MINUS dropped and so counted this
        // removal as nothing; with it counted, offered = rejected + dropped + surviving exactly
        // (docs/performance-roadmap.md item 3-7).
        var beforeRejection = candidates.Count;
        foreach (var name in rejected)
        {
            if (candidates.Contains(name))
                misses[name] = NumericLocalMiss.Rejected;
        }

        candidates.ExceptWith(rejected);
        if (count)
            CompilerSpecializationDiagnostics.RecordNumericCandidatesRejected(beforeRejection - candidates.Count);
        if (candidates.Count == 0)
        {
            if (count)
            {
                CompilerSpecializationDiagnostics.RecordNumericCandidatesDropped(0);
                CompilerSpecializationDiagnostics.RecordNumericCandidatesSurviving(0);
            }
            return System.Collections.Immutable.ImmutableHashSet<string>.Empty;
        }

        var beforeFixedPoint = candidates.Count;
        // Item 3-8 needs to tell a name dropped because a PROPERTY READ reached it from one
        // dropped because another dropped candidate did. Snapshot the survivors of the rejection
        // pass, so an identifier met during classification can be told apart from a global.
        everOffered.UnionWith(candidates);

        // Optimistic fixed point: drop any candidate whose assigned value is not numeric
        // under the current assumption, and repeat, because dropping one can invalidate
        // the assignments that read it.
        bool changed;
        do
        {
            changed = false;
            foreach (var (name, value) in assignments)
            {
                if (!candidates.Contains(name))
                    continue;

                if (!IsNumeric(value))
                {
                    candidates.Remove(name);
                    // Classified at the moment of the drop, because this is the assignment that
                    // removed the name — a later sweep would find a different one.
                    var cause = Classify(value);
                    misses[name] = ToMiss(cause);
                    if (count)
                        CompilerSpecializationDiagnostics.RecordNumericDropCause(cause);
                    changed = true;
                }
            }
        }
        while (changed && candidates.Count > 0);

        if (count)
        {
            CompilerSpecializationDiagnostics.RecordNumericCandidatesDropped(beforeFixedPoint - candidates.Count);
            CompilerSpecializationDiagnostics.RecordNumericCandidatesSurviving(candidates.Count);
        }
        return candidates;
    }

    /// <summary>
    /// Whether <paramref name="expression"/> can only evaluate to a JavaScript number,
    /// assuming every name currently in <see cref="candidates"/> holds one.
    /// </summary>
    private bool IsNumeric(NumericUse expression) => expression.Kind switch
    {
        NumericUseKind.Number => true,

        NumericUseKind.Name => candidates.Contains(expression.Name)
            // Item 3-8a's optimistic pass. A name this function neither declares nor takes as a
            // parameter comes from an enclosing scope or from the global object, and the whole
            // question the item asks is what happens if it holds a number. Parameters are
            // deliberately excluded: they are item 3-3's one acknowledged gap and want a guard at
            // entry rather than at an initializer, so counting them here would inflate the set
            // with a population this item does not serve.
            // Item 3-1's fourth population: the caller picks a parameter's type, so this is an
            // assumption tested at run time by the dual representation and never a proof.
            || (assumeParametersAreNumeric && parameterNames.Contains(expression.Name))
            || (assumeOuterNamesAreNumeric
                && !parameterNames.Contains(expression.Name)
                && !declaredNames.Contains(expression.Name))
            // Item 3-9's static pass. Same exclusions for the same reason — a name this function
            // declares or takes as a parameter is a DIFFERENT binding that merely shares a
            // spelling, and typing it from the outer one would be a wrong answer rather than a
            // missed opportunity — but the outer name has to have been PROVED numeric rather than
            // assumed, so this needs no run-time test and produces an ordinary numeric local.
            || (outerNumericNames != null
                && !parameterNames.Contains(expression.Name)
                && !declaredNames.Contains(expression.Name)
                && outerNumericNames(expression.Name)),

        // Parenthesised / sequence: the value is the last element.
        NumericUseKind.Sequence => IsNumeric(expression.Last),

        NumericUseKind.Unary => IsNumericUnary(expression),

        NumericUseKind.Binary => IsNumericBinary(expression),

        // A conditional is numeric only if both arms are.
        NumericUseKind.Conditional =>
            IsNumeric(expression.Consequent) && IsNumeric(expression.Alternate),

        // Item 3-1's widening. A computed element read is the refusal `0108` measured at a
        // cost/saving of 0.04 over 6 908 985 boxed writes — the largest independent cause in the
        // tier and the cheapest to serve. Assumed here, tested at run time by the dual
        // representation, and never admitted to the sound tier.
        NumericUseKind.Element when assumeElementReadsAreNumeric => true,

        // The two causes `0108` refused on a bound `0110` voided. Assumptions, tested at run time
        // by the dual representation, never admitted to the sound tier.
        NumericUseKind.Property when assumePropertyReadsAreNumeric => true,

        NumericUseKind.Call when assumeCallResultsAreNumeric => true,

        _ => false,
    };

    private bool IsNumericUnary(in NumericUse unary) => unary.UnaryOperator switch
    {
        // `-x` and `~x` on a number are numbers. On a BigInt they are BigInts, which is
        // why the operand has to be provably numeric rather than merely "not a string".
        // UnaryOperator.Negate is `!`, not `-`: its value is a boolean whatever the operand
        // was, so `var b = !1` is a boolean local holding false. Typing it numeric stored
        // the 0 that DoubleValue(false) produces, and every read then answered 0 rather
        // than false — which is what a minifier's `!0`/`!1` spelling of the booleans runs
        // into (test262 TypedArray prototype find/reduce predicate-not-called cases).
        UnaryOperator.Minus or UnaryOperator.BitwiseNot => IsNumeric(unary.Operand),

        // `++x` / `--x` yield ToNumeric(x); numeric in, numeric out.
        UnaryOperator.Increment or UnaryOperator.Decrement => IsNumeric(unary.Operand),

        _ => false,
    };

    private bool IsNumericBinary(in NumericUse binary)
    {
        switch (binary.Operator)
        {
            // With both operands provably numbers there is no ToPrimitive, no string
            // concatenation and no BigInt path left — the result is a double.
            case TokenTypes.Plus:
            case TokenTypes.Minus:
            case TokenTypes.Multiply:
            case TokenTypes.Divide:
            case TokenTypes.Mod:
            case TokenTypes.Power:
            case TokenTypes.BitwiseAnd:
            case TokenTypes.BitwiseOr:
            case TokenTypes.Xor:
            case TokenTypes.LeftShift:
            case TokenTypes.RightShift:
            case TokenTypes.UnsignedRightShift:
                return IsNumeric(binary.Left) && IsNumeric(binary.Right);

            // A compound assignment's VALUE is what it stored, so it is numeric exactly
            // when the store was. The store itself was recorded separately.
            case TokenTypes.Assign:
                return IsNumeric(binary.Right);

            case TokenTypes.AssignAdd:
            case TokenTypes.AssignSubtract:
            case TokenTypes.AssignMultiply:
            case TokenTypes.AssignDivide:
            case TokenTypes.AssignMod:
            case TokenTypes.AssignPower:
            case TokenTypes.AssignBitwideAnd:
            case TokenTypes.AssignBitwideOr:
            case TokenTypes.AssignXor:
            case TokenTypes.AssignLeftShift:
            case TokenTypes.AssignRightShift:
            case TokenTypes.AssignUnsignedRightShift:
                return IsNumeric(binary.Left) && IsNumeric(binary.Right);

            default:
                return false;
        }
    }
}
