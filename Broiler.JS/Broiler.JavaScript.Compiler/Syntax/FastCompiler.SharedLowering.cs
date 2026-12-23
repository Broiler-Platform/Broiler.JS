using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 4a to 4d, 5a to 5e, 6a to 6f and 7a; answers 132a, 164a, 171a, 183a and 192a): the expressions and the statements
// lowered from the shared library's tree. A visitor of the bridged tree asks here first; a node the join pairs, of a kind that
// has moved, is lowered from the library's node, and any other by the visitor's own body, which stays for the families that
// move later, for the `for` heads, for the nodes the for-loop pass makes or rebuilds and for a compile whose join was
// dropped.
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
        Lib.MetaProperty or Lib.ImportCall => true,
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

    private bool TryLowerShared(AstStatement node, out BExpression lowered, string label = null)
    {
        if (sharedJoin?.SharedOf(node) is Lib.Statement shared && IsLoweredShared(shared))
        {
            if (SharedJoin.IsChecking)
                CheckSameStatement(shared, node);

            lowered = LowerShared(shared, node, label);
            return true;
        }

        lowered = null;
        return false;
    }

    // Whether a statement's kind has moved (commits 5a to 5c, 6a's and 6b's declarations, and 7a's module items). Like the expressions' test, it reads the library's node alone.
    // A loop whose head declares lexical bindings stays with the for-loop pass until 5d.
    private static bool IsLoweredShared(Lib.Statement node) => node switch
    {
        Lib.ForStatement loop => !SharedJoin.IsLexicalHead(loop.Init),
        Lib.ForInStatement loop => !SharedJoin.IsLexicalHead(loop.Left),
        Lib.ForOfStatement loop => !SharedJoin.IsLexicalHead(loop.Left),
        _ => node is Lib.ExpressionStatement or Lib.EmptyStatement
            or Lib.IfStatement or Lib.WhileStatement or Lib.DoWhileStatement or Lib.ReturnStatement or Lib.ThrowStatement
            or Lib.WithStatement or Lib.LabelledStatement or Lib.BreakStatement or Lib.ContinueStatement or Lib.DebuggerStatement
            or Lib.BlockStatement or Lib.SwitchStatement or Lib.TryStatement or Lib.VariableDeclaration or Lib.FunctionDeclaration
            or Lib.ClassDeclaration
            or Lib.ImportDeclaration or Lib.ExportNamedDeclaration or Lib.ExportDefaultDeclaration or Lib.ExportAllDeclaration,
    };

    // A loop's label is handed down by the label above it, as the bridged visitors hand it down.
    private BExpression LowerShared(Lib.Statement node, AstStatement bridged, string label) => node switch
    {
        Lib.ExpressionStatement statement => LowerExpressionStatement(statement),
        Lib.EmptyStatement => LowerEmptyStatement(),
        Lib.IfStatement statement => LowerIf(statement, (AstIfStatement)bridged),
        Lib.WhileStatement statement => While(PartnerOf(statement.Test), StatementPartnerOf(statement.Body), label),
        Lib.DoWhileStatement statement => DoWhile(StatementPartnerOf(statement.Body), PartnerOf(statement.Test), label),
        Lib.ReturnStatement statement => Return(statement.Argument == null ? null : PartnerOf(statement.Argument)),
        Lib.ThrowStatement statement => Throw(PartnerOf(statement.Argument)),
        Lib.WithStatement statement => With(PartnerOf(statement.Object), StatementPartnerOf(statement.Body)),
        Lib.LabelledStatement statement => LowerLabelled(statement),
        Lib.BreakStatement statement => Break(statement.Label?.Name),
        Lib.ContinueStatement statement => Continue(statement.Label?.Name),
        Lib.DebuggerStatement => JSDebuggerBuilder.RaiseBreak(),
        Lib.BlockStatement statement => LowerBlock(statement, (AstBlock)bridged),
        Lib.SwitchStatement statement => LowerSwitch(statement, (AstSwitchStatement)bridged),
        Lib.TryStatement statement => LowerTry(statement),
        Lib.VariableDeclaration statement => LowerVariableDeclaration(statement),
        Lib.FunctionDeclaration statement => LowerFunctionDeclaration(statement, bridged),
        Lib.ClassDeclaration statement => LowerClassDeclaration(statement, bridged),
        Lib.ImportDeclaration or Lib.ExportAllDeclaration => BExpression.Empty,
        Lib.ExportNamedDeclaration statement => LowerExport(statement, bridged),
        Lib.ExportDefaultDeclaration statement => LowerExportDefault(statement, bridged),
        Lib.ForStatement statement => LowerFor(statement, (AstForStatement)bridged, label),
        Lib.ForInStatement statement => LowerForIn(statement, (AstForInStatement)bridged, label),
        Lib.ForOfStatement statement => LowerForOf(statement, (AstForOfStatement)bridged, label),
        _ => throw new InvalidOperationException("No lowering from the shared tree for a statement of the kind " + node.Kind + "."),
    };

    private BExpression LowerShared(Lib.Expression node, AstExpression bridged) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => LowerIdentifier(node),
        Lib.TemplateLiteral template => LowerTemplate(template),
        Lib.MetaProperty meta => meta.Meta.Name == "import" ? ImportMeta() : LowerNewTarget(bridged.Start),
        Lib.ImportCall import => ImportCall(PartnerOf(import.Source), import.Options == null ? null : PartnerOf(import.Options)),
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
