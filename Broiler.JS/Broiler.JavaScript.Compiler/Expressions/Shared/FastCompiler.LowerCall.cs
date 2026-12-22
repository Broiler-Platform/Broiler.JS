using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4c; answers 132a and 164a): calls, `new`, optional chains and tagged templates lowered
// from the shared library's tree, and `super(...)` from commit 6b. A direct eval's call keeps the bridged lowering, which
// moves with eval (commit 8).
partial class FastCompiler
{
    /// <summary>The arguments of a call or a <c>new</c>, from either tree; each is entered by its bridged node.</summary>
    private readonly struct ArgumentsUse
    {
        internal readonly IFastEnumerable<AstExpression> Bridged;
        internal readonly IReadOnlyList<Lib.Expression> Shared;

        internal ArgumentsUse(IFastEnumerable<AstExpression> bridged) => Bridged = bridged;

        internal ArgumentsUse(IReadOnlyList<Lib.Expression> shared) => Shared = shared;

        internal int Count => Shared?.Count ?? Bridged.Count;
    }

    // Whether a call moves: a direct eval's call is the family's that moves later.
    private static bool IsLoweredCall(Lib.CallExpression call) => WithoutParentheses(call.Callee) switch
    {
        Lib.Identifier { Name: "eval" } => call.IsOptional,
        _ => true,
    };

    private BExpression LowerCall(Lib.CallExpression call, AstExpression bridged)
    {
        var inChain = InOptionalChain(call);
        if (SharedJoin.IsChecking)
            CheckSame(call, inChain, (AstCallExpression)bridged);

        var arguments = new ArgumentsUse(call.Arguments);
        var callee = WithoutParentheses(call.Callee);

        // `(a?.b)()` calls `a.b` with `this` being `a`: the parentheses close the chain, and its member is the call's
        // Reference (InvokeChainBoundaryCall).
        var chainBoundary = false;
        if (callee is Lib.ChainExpression { Expression: Lib.MemberExpression chained })
        {
            callee = chained;
            chainBoundary = true;
        }

        if (callee is Lib.MemberExpression member)
            return CallMember(MemberOf(member), chainBoundary, arguments, call.IsOptional, inChain);

        // The bridged lowering reads the `this` binding here, before it tells the other callees apart, and reading it may
        // capture it; it is read here too, so that both lower a call the same.
        var @this = scope.Top.ThisExpression;
        if (callee is Lib.SuperExpression)
            return SuperCall(@this, arguments);

        if (TryGetNameUse(callee, out var name) && CallsThroughWith(name))
            return CallThroughWith(name, arguments, call.IsOptional);

        return CallValue(PartnerOf(callee), arguments, call.IsOptional, inChain);
    }

    private BExpression LowerNew(Lib.NewExpression @new)
        => NewInstance(PartnerOf(@new.Callee), new ArgumentsUse(@new.Arguments));

    private BExpression LowerTaggedTemplate(Lib.TaggedTemplateExpression tagged)
    {
        var quasi = tagged.Quasi;
        var count = quasi.Quasis.Count + quasi.Expressions.Count;
        var args = new Sequence<BExpression>(count);
        var parts = new Sequence<BElementInit>(count);
        var raw = new Sequence<BExpression>(count);
        args.Add(null);

        // The hash of the raw texts, folded into the strings object's key as the bridged lowering folds it.
        var rawHash = unchecked((int)2166136261);
        for (var i = 0; i < quasi.Quasis.Count; i++)
        {
            // A piece's raw text is the source over it, trimmed as the bridged lowering trims its token's text, not the
            // library's raw value: the two differ where a piece begins with `}` (the divergence answer 168a keeps).
            var piece = quasi.Quasis[i];
            AddTemplatePiece(Written(piece).Value, piece.Cooked, parts, raw, ref rawHash);
            if (i < quasi.Expressions.Count)
                args.Add(VisitBridgedOf(quasi.Expressions[i]));
        }

        // Its site is its first piece's offset, which is where the bridged tagged template begins; keyed by the tag's,
        // the two sites of f`x``y` would share one strings object.
        CompleteTemplateArguments(args, parts, raw, rawHash, quasi.Quasis[0].Span.Offset);

        // `(o?.m)`x`` calls o.m with `this` being `o`, as a call does (InvokeChainBoundaryTag).
        var tag = WithoutParentheses(tagged.Tag);
        var chainBoundary = false;
        if (tag is Lib.ChainExpression { Expression: Lib.MemberExpression chained })
        {
            tag = chained;
            chainBoundary = true;
        }

        return tag is Lib.MemberExpression member
            ? TagMember(MemberOf(member), chainBoundary, args)
            : TagValue(PartnerOf(tag), args);
    }

    // In the join's check mode, a call's links are compared with the bridged node's (CheckSame of a member).
    private static void CheckSame(Lib.CallExpression call, bool inChain, AstCallExpression bridged)
    {
        if (call.IsOptional != bridged.Coalesce || inChain != bridged.InOptionalChain)
        {
            throw new InvalidOperationException(
                "The call at " + call.Span.Offset + " reads differently from the shared tree: " + bridged + ".");
        }
    }
}
