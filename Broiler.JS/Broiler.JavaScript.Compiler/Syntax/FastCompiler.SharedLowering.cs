using Broiler.JavaScript.ExpressionCompiler;
using System;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 4a to 10b; answers 132a, 164a, 171a, 183a, 192a, 197a and 215a): the lowering of the shared
// library's tree. A parent enters each child here, by the child's own node; parentheses are passed through.
partial class FastCompiler
{
    /// <summary>The join of this compile's two trees, from which the compiler's scopes take a function's and an element's bridged node.</summary>
    private readonly SharedJoin sharedJoin;

    /// <summary>The text the spans of the library's nodes are offsets into.</summary>
    private readonly string sourceText;

    /// <summary>Whether the code compiled here is strict mode code.</summary>
    public bool IsStrictMode { get; set; }

    // The lowering goes one level deeper for each level of the source's nesting, so a deep tree would use up the compiling thread's
    // stack: past the segment's limit it continues on a fresh one.
    private StackSegment segment;

    /// <summary>Lowers an expression; null for none.</summary>
    private BExpression Visit(Lib.Expression node)
        => node == null ? null : Guarded(WithoutParentheses(node), null);

    /// <summary>Lowers a statement; null for none. A loop's label is handed down by the label above it.</summary>
    private BExpression Visit(Lib.Statement node, string label = null)
        => node == null ? null : Guarded(node, label);

    private BExpression VisitExpression(Lib.Expression node) => Visit(node);

    private BExpression VisitStatement(Lib.Statement node) => Visit(node);

    private unsafe BExpression Guarded(Lib.SyntaxNode node, string label)
    {
        int self;
        var current = (nint)(&self);
        var outermost = !segment.IsAnchored;
        if (segment.ShouldSegment(current))
            return segment.Continue(() => Lower(node, label));

        if (!outermost)
            return Lower(node, label);

        try
        {
            return Lower(node, label);
        }
        finally
        {
            segment.Release();
        }
    }

    private BExpression Lower(Lib.SyntaxNode node, string label)
        => node is Lib.Statement statement ? Lower(statement, label) : Lower((Lib.Expression)node);

    private BExpression Lower(Lib.Statement node, string label) => node switch
    {
        Lib.ExpressionStatement statement => LowerExpressionStatement(statement),
        Lib.EmptyStatement => LowerEmptyStatement(),
        Lib.IfStatement statement => LowerIf(statement),
        Lib.WhileStatement statement => While(statement.Test, statement.Body, label),
        Lib.DoWhileStatement statement => DoWhile(statement.Body, statement.Test, label),
        Lib.ReturnStatement statement => Return(statement.Argument),
        Lib.ThrowStatement statement => Throw(statement.Argument),
        Lib.WithStatement statement => With(statement.Object, statement.Body),
        Lib.LabelledStatement statement => LowerLabelled(statement),
        Lib.BreakStatement statement => Break(statement.Label?.Name),
        Lib.ContinueStatement statement => Continue(statement.Label?.Name),
        Lib.DebuggerStatement => JSDebuggerBuilder.RaiseBreak(),
        Lib.BlockStatement statement => LowerBlock(statement),
        Lib.SwitchStatement statement => LowerSwitch(statement),
        Lib.TryStatement statement => LowerTry(statement),
        Lib.VariableDeclaration statement => LowerVariableDeclaration(statement),
        Lib.FunctionDeclaration statement => LowerFunctionDeclaration(statement),
        Lib.ClassDeclaration statement => LowerClassDeclaration(statement),
        Lib.ImportDeclaration or Lib.ExportAllDeclaration => BExpression.Empty,
        Lib.ExportNamedDeclaration statement => LowerExport(statement),
        Lib.ExportDefaultDeclaration statement => LowerExportDefault(statement),
        Lib.ForStatement statement => LowerFor(statement, label),
        Lib.ForInStatement statement => LowerForIn(statement, label),
        Lib.ForOfStatement statement => LowerForOf(statement, label),
        _ => throw NotLowered(node),
    };

    private BExpression Lower(Lib.Expression node) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => LowerIdentifier(node),
        Lib.TemplateLiteral template => LowerTemplate(template),
        Lib.MetaProperty meta => meta.Meta.Name == "import" ? ImportMeta() : LowerNewTarget(meta),
        Lib.ImportCall import => ImportCall(import.Source, import.Options),
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => LowerLiteral(node),
        Lib.UnaryExpression unary => LowerUnary(unary),
        Lib.UpdateExpression update => LowerUpdate(update),
        Lib.BinaryExpression binary => Operation(NumericUse.Of(binary)),
        Lib.LogicalExpression logical => Operation(NumericUse.Of(logical)),
        Lib.PrivateInExpression privateIn => LowerPrivateIn(privateIn),
        Lib.ConditionalExpression conditional => LowerConditional(conditional),
        Lib.SequenceExpression sequence => LowerSequence(sequence),
        Lib.AwaitExpression @await => BExpression.Await(Visit(@await.Argument)),
        Lib.YieldExpression @yield => LowerYield(@yield),
        Lib.AssignmentExpression assignment => LowerAssignment(assignment),
        Lib.MemberExpression member => Member(MemberOf(member)),
        Lib.CallExpression call => LowerCall(call),
        Lib.NewExpression @new => LowerNew(@new),
        Lib.ChainExpression chain => JSValueBuilder.UnwrapOptionalChain(Visit(chain.Expression)),
        Lib.TaggedTemplateExpression tagged => LowerTaggedTemplate(tagged),
        Lib.SuperExpression => scope.Top.ThisExpression,
        Lib.ArrayLiteral array => LowerArray(array),
        Lib.ObjectLiteral @object => LowerObject(@object),
        Lib.FunctionExpression => CreateFunction(node),
        // Arrow functions have no super binding of their own; they inherit the
        // lexical [[HomeObject]] super of the enclosing method/initializer.
        Lib.ArrowFunctionExpression => CreateFunction(node, scope.Top.Super),
        Lib.ClassExpression expression => CreateClass(expression.Class),
        _ => throw NotLowered(node),
    };

    // The library's grammar has the node and this compiler has no lowering for it, or its static rules let through what they refuse.
    private static InvalidOperationException NotLowered(Lib.SyntaxNode node, string what = "No lowering")
        => new(what + ": the " + node?.Kind + " at " + node?.Span.Offset + ".");

    // Parentheses are nodes of the library's tree and mean nothing to most of the lowering, which tests the expression inside them.
    internal static Lib.Expression WithoutParentheses(Lib.Expression node)
    {
        while (node is Lib.ParenthesizedExpression parenthesized)
            node = parenthesized.Expression;

        return node;
    }
}
