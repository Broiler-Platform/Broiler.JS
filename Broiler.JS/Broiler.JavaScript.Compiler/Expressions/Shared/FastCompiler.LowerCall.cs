using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4c; answers 132a and 164a): calls, `new`, optional chains and tagged templates lowered
// from the shared library's tree, and `super(...)` from commit 6b and a direct eval's call from commit 8a.
partial class FastCompiler
{
    private BExpression LowerCall(Lib.CallExpression call)
    {
        var inChain = InOptionalChain(call);
        var arguments = call.Arguments;
        var callee = WithoutParentheses(call.Callee);
        if (!call.IsOptional && callee is Lib.Identifier { Name: "eval" } && TryGetNameUse(callee, out var evalName))
            return DirectEvalCall(evalName, arguments);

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

        // Read here, before the other callees are told apart: reading it may capture it.
        var @this = scope.Top.ThisExpression;
        if (callee is Lib.SuperExpression)
            return SuperCall(@this, arguments);

        if (TryGetNameUse(callee, out var name) && CallsThroughWith(name))
            return CallThroughWith(name, arguments, call.IsOptional);

        return CallValue(callee, arguments, call.IsOptional, inChain);
    }

    private BExpression LowerTaggedTemplate(Lib.TaggedTemplateExpression tagged)
    {
        var quasi = tagged.Quasi;
        var count = quasi.Quasis.Count + quasi.Expressions.Count;
        var args = new Sequence<BExpression>(count);
        var parts = new Sequence<BElementInit>(count);
        var raw = new Sequence<BExpression>(count);
        args.Add(null);

        // The hash of the raw texts, folded into the strings object's key.
        var rawHash = unchecked((int)2166136261);
        for (var i = 0; i < quasi.Quasis.Count; i++)
        {
            // A piece's raw text is the source over it, trimmed, not the
            // library's raw value: the two differ where a piece begins with `}` (the divergence answer 168a keeps).
            var piece = quasi.Quasis[i];
            AddTemplatePiece(Written(piece).Value, piece.Cooked, parts, raw, ref rawHash);
            if (i < quasi.Expressions.Count)
                args.Add(Visit(quasi.Expressions[i]));
        }

        // Its site is its first piece's offset, as it always was; keyed by the tag's,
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
            : TagValue(tag, args);
    }
}
