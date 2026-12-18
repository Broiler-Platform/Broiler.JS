using System;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Row SC1 (milestone SJL-15.5, commit 4; answers 132a, 164a and 165a): the entry, the first line of each ported
    // override. A node the join pairs, of a kind lowered on the shared tree, is lowered from its shared-tree node; any
    // other node keeps the bridged lowering of the override's body, unchanged.
    private bool TryLowerShared(AstNode node, out BExpression result)
    {
        if (sharedJoin != null && sharedJoin.SharedOf(node) is Lib.Expression shared && SharedLowers(shared))
        {
            result = LowerShared(shared, node.WasParenthesized);
            return true;
        }

        result = null;
        return false;
    }

    // Row SC1 (commit 4; answers 164a and 165a): whether a shared-tree node's kind is lowered on the shared tree, a
    // pure function of the node. Answer 165a's first part takes names (an identifier, `this`), literals, untagged
    // templates and `new.target`; every other kind keeps the bridged lowering, the family boundaries among them (a
    // direct-eval or super call, `import()`, `import.meta`, function, arrow and class expressions, a bare spread
    // element). It is the only place a node falls back: no port enters its own partner, and a port that meets a child
    // of another kind enters that child's partner, whose entry answers false here and runs the bridged body.
    private static bool SharedLowers(Lib.Expression node) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => true,
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => true,
        Lib.TemplateLiteral => true,
        Lib.MetaProperty meta => IsNewTarget(meta),
        _ => false,
    };

    private static bool IsNewTarget(Lib.MetaProperty meta)
        => string.Equals(meta.Meta.Name, "new", StringComparison.Ordinal)
            && string.Equals(meta.Property.Name, "target", StringComparison.Ordinal);

    // Row SC1 (commit 4; answers 132a and 165a): the dispatcher, one port per kind SharedLowers admits; parenthesized
    // is the bridged node's own WasParenthesized. Every child a port lowers is entered through its partner,
    // Visit(PartnerOf(Unwrap(child))), so that the partner's override runs its entry and every step of the shared path
    // passes the bridged visitor's own stack guard; the shared path keeps no per-thread state.
    private BExpression LowerShared(Lib.Expression node, bool parenthesized) => node switch
    {
        Lib.Identifier identifier => LowerIdentifier(identifier),
        Lib.ThisExpression thisExpression => LowerThis(thisExpression),
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => LowerLiteral(node),
        Lib.TemplateLiteral template => LowerTemplate(template),
        Lib.MetaProperty meta => LowerNewTarget(meta),
        _ => throw new InvalidOperationException("No lowering on the shared tree for a " + Enum.GetName(node.Kind) + ": the dispatcher lowers only the kinds SharedLowers admits."),
    };

    // Row SC1 (commit 4; answer 165a): the bridged node the join pairs with a shared-tree node. A port reads only its
    // identity, to enter its override, and a refusal's token where the bridged lowering refuses at that token. Every
    // child of a paired node is paired (a for-loop head is never entered from a paired node), so a miss is a fault.
    private AstNode PartnerOf(Lib.SyntaxNode node)
        => sharedJoin.BridgedOf(node) ?? throw new InvalidOperationException("No bridged node is paired with this node of the shared tree: the join pairs every child of a paired node.");

    // Parentheses are transparent: a parenthesised expression is its inner node, a parenthesised sequence the sequence,
    // as the bridge builds them.
    private static Lib.Expression Unwrap(Lib.Expression node)
    {
        while (node is Lib.ParenthesizedExpression parenthesized)
            node = parenthesized.Expression;

        return node;
    }

    // Row SC1 (commit 4; answers 132a and 165a): what a child is on the bridged tree, which every type, operator or
    // flag test a port makes on a child reads: the class of its bridged node (this an identifier; a logical, private-in
    // or assignment expression a binary one; an update a unary one), its inner node and whether it was parenthesised.
    // The bridged lowering tests children after the bridge has dropped their parentheses and merged those classes, so
    // the ports test them so too; under the join this class is the partner's.
    private readonly record struct BridgedClass(FastNodeType Class, Lib.Expression Inner, bool Parenthesized);

    private static BridgedClass BridgedView(Lib.Expression child)
    {
        var inner = Unwrap(child);
        return new BridgedClass(SharedJoin.ClassOf(inner), inner, !ReferenceEquals(inner, child));
    }
}
