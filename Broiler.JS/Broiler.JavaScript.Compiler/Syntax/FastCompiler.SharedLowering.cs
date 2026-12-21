using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 4a to 4d; answers 132a and 164a): the expressions lowered from the shared library's tree.
// A visitor of the bridged tree asks here first; an expression the join pairs, of a kind that has moved, is lowered from the
// library's node, and any other by the visitor's own body, which stays for the families that move later, for the `for`
// heads and for a compile whose join was dropped.
partial class FastCompiler
{
    /// <summary>The join of this compile's two trees, or null where it has none (<see cref="SharedJoin"/>).</summary>
    private readonly SharedJoin sharedJoin;

    /// <summary>The text the spans of the library's nodes are offsets into.</summary>
    private readonly string sourceText;

    private bool TryLowerShared(AstExpression node, out BExpression lowered)
    {
        if (sharedJoin?.SharedOf(node) is Lib.Expression shared && IsLoweredShared(shared))
        {
            lowered = LowerShared(shared, node);
            return true;
        }

        lowered = null;
        return false;
    }

    // Whether an expression's kind has moved. It reads the library's node alone, so a parent that enters a child through the
    // child's bridged node (VisitBridgedOf) reaches the visitor's own body for a kind that has not, and never loops.
    private static bool IsLoweredShared(Lib.Expression node) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => true,
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => true,
        Lib.TemplateLiteral template => IsCooked(template),
        Lib.MetaProperty meta => meta.Meta.Name == "new" && meta.Property.Name == "target",
        Lib.UnaryExpression or Lib.UpdateExpression or Lib.BinaryExpression or Lib.LogicalExpression or Lib.PrivateInExpression => true,
        Lib.ConditionalExpression or Lib.SequenceExpression or Lib.AwaitExpression or Lib.YieldExpression => true,
        Lib.AssignmentExpression => true,
        Lib.MemberExpression or Lib.NewExpression or Lib.ChainExpression or Lib.TaggedTemplateExpression or Lib.SuperExpression => true,
        Lib.CallExpression call => IsLoweredCall(call),
        Lib.ArrayLiteral or Lib.ObjectLiteral => true,
        _ => false,
    };

    private static BExpression NotMoved(Lib.Expression node)
        => throw new InvalidOperationException("No lowering from the shared tree for a node of the kind " + node.Kind + ".");

    private BExpression LowerShared(Lib.Expression node, AstExpression bridged) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => LowerIdentifier(node),
        Lib.TemplateLiteral template => LowerTemplate(template),
        Lib.MetaProperty => LowerNewTarget(bridged.Start),
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => LowerLiteral(node),
        Lib.UnaryExpression unary => LowerUnary(unary),
        Lib.UpdateExpression update => LowerUpdate(update),
        Lib.BinaryExpression binary => Operation((AstBinaryExpression)bridged, OperatorOf(binary.Operator), PartnerOf(binary.Left), PartnerOf(binary.Right)),
        Lib.LogicalExpression logical => Operation((AstBinaryExpression)bridged, OperatorOf(logical.Operator), PartnerOf(logical.Left), PartnerOf(logical.Right)),
        Lib.PrivateInExpression privateIn => LowerPrivateIn(privateIn),
        Lib.ConditionalExpression conditional => LowerConditional(conditional),
        Lib.SequenceExpression sequence => LowerSequence(sequence),
        Lib.AwaitExpression @await => BExpression.Await(VisitBridgedOf(@await.Argument)),
        Lib.YieldExpression @yield => LowerYield(@yield),
        Lib.AssignmentExpression assignment => LowerAssignment(assignment),
        Lib.MemberExpression member => LowerMember(member, bridged),
        Lib.CallExpression call => LowerCall(call, bridged),
        Lib.NewExpression @new => LowerNew(@new),
        Lib.ChainExpression chain => JSValueBuilder.UnwrapOptionalChain(VisitBridgedOf(chain.Expression)),
        Lib.TaggedTemplateExpression tagged => LowerTaggedTemplate(tagged),
        Lib.SuperExpression => scope.Top.ThisExpression,
        Lib.ArrayLiteral array => LowerArray(array),
        Lib.ObjectLiteral @object => LowerObject(@object, bridged),
        _ => NotMoved(node),
    };

    // Lowers a child of an expression lowered from the shared tree. Every child is entered through its bridged node, so that
    // the walk's own guard (AstMapVisitor.Visit) measures the depth of both paths and continues a deep one on a fresh stack.
    private BExpression VisitBridgedOf(Lib.Expression node) => Visit(PartnerOf(node));

    // The bridged node of a child. An operand or a value is handed on by it where the numeric tier, the guarded trees or a
    // member's own lowering, which still read the bridged tree, decide how it is lowered.
    private AstExpression PartnerOf(Lib.SyntaxNode node)
    {
        if (node is Lib.Expression expression)
            node = WithoutParentheses(expression);

        return (AstExpression)sharedJoin.BridgedOf(node)
            ?? throw new InvalidOperationException("The join holds an expression and not its child of the kind " + node.Kind + ".");
    }

    // The bridged tree has no node for parentheses, so a child is tested and entered through the expression inside them.
    private static Lib.Expression WithoutParentheses(Lib.Expression node)
    {
        while (node is Lib.ParenthesizedExpression parenthesized)
            node = parenthesized.Expression;

        return node;
    }
}
