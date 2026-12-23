#nullable enable

using System.Collections.Generic;

namespace Broiler.JavaScript.Parser.Bridge;

/// <summary>The goal a bridged parse starts from (the shared library's <c>ParseGoal</c>, in this engine's terms).</summary>
internal enum BridgeGoal
{
    /// <summary>A script, the goal of every compile that is not a module's.</summary>
    Script,

    /// <summary>A module.</summary>
    Module,

    /// <summary>Eval code, which inherits its caller's context (<see cref="BridgeRequest"/>'s flags).</summary>
    Eval,
}

/// <summary>
/// What one bridged parse is asked (milestone SJL-14.2, decision D44): its goal, its permission to await at the top
/// level, and, for eval code, the context it inherits from its caller as this engine's direct-eval support computes it.
/// </summary>
/// <remarks>
/// <para>
/// The caller's strictness reaches the library as its forced-strictness switch; the function, method,
/// derived-constructor and field-initialiser flags as its inherited context; the visible private names as its
/// private-name set, which this engine checks at the parse of eval code today (bundle <c>sjl-14-001</c>'s
/// inherited-context probes), so they are passed. The caller's lexical names are not (decision D16).
/// </para>
/// </remarks>
internal sealed record BridgeRequest
{
    /// <summary>A script without top-level <c>await</c>.</summary>
    internal static BridgeRequest Script { get; } = new();

    /// <summary>A module, which may <c>await</c> at its top level.</summary>
    internal static BridgeRequest Module { get; } = new() { Goal = BridgeGoal.Module, AllowTopLevelAwait = true };

    /// <summary>The goal.</summary>
    internal BridgeGoal Goal { get; init; }

    /// <summary>Whether <c>await</c> may stand at the top level of a script or module.</summary>
    internal bool AllowTopLevelAwait { get; init; }

    /// <summary>Whether the code is strict from its start: eval code whose caller is strict.</summary>
    internal bool ForcedStrict { get; init; }

    /// <summary>Eval code's caller is in a non-arrow function: <c>new.target</c> is admitted.</summary>
    internal bool InFunction { get; init; }

    /// <summary>Eval code's caller has a super binding: a <c>super</c> property is admitted.</summary>
    internal bool InMethod { get; init; }

    /// <summary>Eval code's caller is a derived class's constructor: <c>super()</c> is admitted.</summary>
    internal bool InDerivedConstructor { get; init; }

    /// <summary>Eval code's caller is a class field initialiser: <c>arguments</c> is refused.</summary>
    internal bool InClassFieldInitializer { get; init; }

    /// <summary>The private names visible to eval code's caller, each with its <c>#</c>; null where not given.</summary>
    internal IReadOnlyList<string>? VisiblePrivateNames { get; init; }

    /// <summary>
    /// The Unicode provider the parse reads identifiers over; null for this engine's own tables. <c>FastParser</c>'s facade
    /// passes its options' provider (window W2, decision D50), as the old parser's scanner read it.
    /// </summary>
    internal Broiler.Unicode.Algorithms.IUnicodeTables? UnicodeTables { get; init; }

    /// <summary>
    /// Whether the parse also builds the shared library's semantic model, so that the model's early errors refuse the
    /// source at the parse, in the library's order; false by default (milestone SJL-15.5, decision PR-155-6: the obsolete
    /// parser facade requests the model by a per-request flag). The facade's whole-text parses set it; the
    /// token chains never do.
    /// </summary>
    internal bool BuildSemanticModel { get; init; }
}
