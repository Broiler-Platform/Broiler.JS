using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 6a; answers 132a, 164a and 183a): a function as CreateFunction reads it: its name, its text,
// its position, its parameters and its body. A class's static block is one here too (6b).
partial class FastCompiler
{
    // One parameter: its target, a name, a pattern or a rest of either, and its default, or null.
    private readonly record struct ParameterUse(PatternUse Target, Lib.Expression Init);

    /// <param name="node">The function, or a static block.</param>
    /// <param name="isDeclaration">Whether the function, where it has a name, declares it around itself: a declaration, not an expression.</param>
    /// <param name="code">The function's source text, which <c>toString</c> answers.</param>
    private readonly struct FunctionUse(Lib.SyntaxNode node, bool isDeclaration, NameUse? name, in StringSpan code, Sequence<ParameterUse> parameters)
    {
        internal readonly Lib.SyntaxNode Node = node;
        internal readonly bool IsDeclaration = isDeclaration;
        internal readonly NameUse? Name = name;
        internal readonly StringSpan Code = code;
        internal readonly Sequence<ParameterUse> Parameters = parameters;

        internal int Line => Node.Span.Line;

        internal int Column => Node.Span.Column;

        /// <summary>Whether the body is a statement list; false for an arrow's expression.</summary>
        internal bool HasBlockBody => Node is not Lib.FunctionNode { ExpressionBody: not null };

        /// <summary>The function's <c>length</c>: its parameters before the first default or rest.</summary>
        internal int Length
        {
            get
            {
                var count = 0;
                foreach (var parameter in Parameters)
                {
                    if (parameter.Init != null || parameter.Target.Kind == PatternKind.Rest)
                        break;

                    count++;
                }

                return count;
            }
        }
    }

    // The function of an expression; a declaration's, a method's and a static block's is given itself.
    private static Lib.SyntaxNode FunctionOf(Lib.SyntaxNode owner) => owner switch
    {
        Lib.FunctionExpression expression => expression.Function,
        Lib.ArrowFunctionExpression arrow => arrow.Function,
        Lib.FunctionNode or Lib.StaticBlock => owner,
        _ => throw NotLowered(owner, "Not a function"),
    };

    // The bridged function, by which the compiler's scopes tell functions apart (until commit 10c).
    private AstFunctionExpression ScopeFunctionOf(Lib.SyntaxNode owner)
        => (AstFunctionExpression)sharedJoin.BridgedOf(owner) ?? throw NotLowered(owner, "The join holds no function");

    private FunctionUse FunctionUseOf(Lib.SyntaxNode owner)
    {
        if (FunctionOf(owner) is not Lib.FunctionNode function)
            return new FunctionUse(owner, false, null, Written(owner), new Sequence<ParameterUse>());

        var parameters = new Sequence<ParameterUse>(function.Parameters.Count);
        foreach (var parameter in function.Parameters)
        {
            parameters.Add(parameter is Lib.AssignmentPattern assignment
                ? new ParameterUse(PatternOf(assignment.Target, !function.IsArrow), assignment.Initializer)
                : new ParameterUse(PatternOf(parameter, !function.IsArrow), null));
        }

        // A declaration's function and a method's are given by the function's own node; a method's has no name.
        return new FunctionUse(function, owner is Lib.FunctionNode && function.Name != null, function.Name == null ? null : BindingNameOf(function.Name),
            Written(function), parameters);
    }

    // A function's body: an arrow's expression, which returns its value, or a statement list.
    private BExpression VisitBody(in FunctionUse function)
    {
        if (function.Node is Lib.FunctionNode { ExpressionBody: { } expression })
            return Return(expression);

        var body = function.Node is Lib.StaticBlock staticBlock ? staticBlock.Body : ((Lib.FunctionNode)function.Node).Body;
        var items = ItemsOf(body);
        if (items.Count == 0)
            return BExpression.Empty;

        var offset = function.Node.Span.Offset;
        return Block(true, items, BodyDeclarationsOf(offset), NamesAt(scopeDeclarations?.BodyLexicalNames, offset), NamesAt(scopeDeclarations?.BodyFunctionNames, offset), body);
    }

    // A function declaration's statement: the function, whose object the scope's entry made, and the Annex B copy-out.
    private BExpression LowerFunctionDeclaration(Lib.FunctionDeclaration statement)
        => FunctionDeclarationStatement(statement.Function, BindingNameOf(statement.Function.Name).Name, CreateFunction(statement.Function));
}
