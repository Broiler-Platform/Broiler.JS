using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 6a; answers 132a, 164a and 183a): a function in either tree, as CreateFunction reads it.
// CreateFunction has one body, which reads the function's name, its text, its position, its parameters and its body from here.
// A function the join pairs gives them from the library's node, and each expression and statement in it is entered through its
// bridged node, as the expressions and the statements are; a function the for-loop pass rebuilt and one of a compile whose join
// was dropped give them from the bridged node. A class's static block, a function in the bridged tree, is one here too (6b).
partial class FastCompiler
{
    // One parameter: its target, a name, a pattern or a rest of either, and the bridged node of its default, or null.
    private readonly record struct ParameterUse(PatternUse Target, AstExpression Init);

    private readonly struct FunctionUse(AstFunctionExpression bridged, Lib.SyntaxNode shared, bool isDeclaration, NameUse? name,
        in StringSpan code, int line, int column, Sequence<ParameterUse> parameters, bool hasBlockBody)
    {
        /// <summary>
        /// The bridged function: the compiler's scopes tell functions apart by it, and the numeric tier, the tiering and the
        /// deferral still read it (commits 9 and 10).
        /// </summary>
        internal readonly AstFunctionExpression Bridged = bridged;

        /// <summary>The library's node, a function or a static block, where the function is read from the library's tree; null otherwise.</summary>
        internal readonly Lib.SyntaxNode Shared = shared;

        /// <summary>Whether the function, where it has a name, declares it around itself: a declaration, not an expression.</summary>
        internal readonly bool IsDeclaration = isDeclaration;

        internal readonly NameUse? Name = name;

        /// <summary>The function's source text, which <c>toString</c> answers.</summary>
        internal readonly StringSpan Code = code;

        internal readonly int Line = line;

        internal readonly int Column = column;

        internal readonly Sequence<ParameterUse> Parameters = parameters;

        /// <summary>Whether the body is a statement list; false for an arrow's expression.</summary>
        internal readonly bool HasBlockBody = hasBlockBody;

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

    private FunctionUse FunctionUseOf(AstFunctionExpression function)
    {
        var owner = sharedJoin?.SharedOf(function);
        var shared = owner switch
        {
            Lib.FunctionNode node => node,
            Lib.FunctionExpression expression => expression.Function,
            Lib.ArrowFunctionExpression arrow => arrow.Function,
            _ => null,
        };

        if (owner is Lib.StaticBlock block)
        {
            var staticBlock = new FunctionUse(function, block, false, default(NameUse?), Written(block), block.Span.Line, block.Span.Column, new Sequence<ParameterUse>(), true);
            if (SharedJoin.IsChecking)
                CheckSame(staticBlock, BridgedFunctionUseOf(function));

            return staticBlock;
        }

        if (shared == null)
            return BridgedFunctionUseOf(function);

        var parameters = new Sequence<ParameterUse>(shared.Parameters.Count);
        foreach (var parameter in shared.Parameters)
        {
            parameters.Add(parameter is Lib.AssignmentPattern assignment
                ? new ParameterUse(PatternOf(assignment.Target), PartnerOf(assignment.Initializer))
                : new ParameterUse(PatternOf(parameter), null));
        }

        // The join keeps an expression's function by its expression, and a declaration's and a method's by the function's own
        // node; a method's has no name.
        var use = new FunctionUse(function, shared, owner is Lib.FunctionNode && shared.Name != null, shared.Name == null ? default(NameUse?) : BindingNameOf(shared.Name),
            Written(shared), shared.Span.Line, shared.Span.Column, parameters, shared.ExpressionBody == null);
        if (SharedJoin.IsChecking)
            CheckSame(use, BridgedFunctionUseOf(function));

        return use;
    }

    private static FunctionUse BridgedFunctionUseOf(AstFunctionExpression function)
    {
        var parameters = new Sequence<ParameterUse>(function.Params.Count);
        var en = function.Params.GetFastEnumerator();
        while (en.MoveNext(out var parameter))
            parameters.Add(new ParameterUse(PatternOf(parameter.Identifier), parameter.Init));

        var position = function.Start.Start;
        return new FunctionUse(function, null, function.IsStatement && function.Id != null, function.Id == null ? default(NameUse?) : function.Id, function.Code,
            position.Line, position.Column, parameters, function.Body is AstBlock);
    }

    // In the join's check mode: every fact CreateFunction reads of a library function is the bridged function's.
    private void CheckSame(in FunctionUse shared, in FunctionUse bridged)
    {
        var same = shared.IsDeclaration == bridged.IsDeclaration
            && shared.Name.HasValue == bridged.Name.HasValue
            && (shared.Name is not { } name || (name.Offset == bridged.Name.Value.Offset && SameName(name.Name, bridged.Name.Value.Name)))
            && SameName(shared.Code, bridged.Code)
            && shared.Line == bridged.Line
            && shared.Column == bridged.Column
            && shared.HasBlockBody == bridged.HasBlockBody
            && shared.Length == bridged.Length
            && shared.Parameters.Count == bridged.Parameters.Count;
        if (!same)
            throw new InvalidOperationException("The function at " + shared.Shared.Span.Offset + " reads differently from the shared tree.");

        for (var i = 0; i < shared.Parameters.Count; i++)
        {
            CheckSamePattern(shared.Parameters[i].Target, bridged.Parameters[i].Target);
            CheckSameChild(shared.Parameters[i].Init, bridged.Parameters[i].Init);
        }
    }

    // A function's body: an arrow's expression, which returns its value, or a statement list.
    private BExpression VisitBody(in FunctionUse function)
    {
        if (function.Shared == null)
            return VisitStatement(function.Bridged.Body);

        if (function.Shared is Lib.FunctionNode { ExpressionBody: { } expression })
        {
            if (SharedJoin.IsChecking)
                CheckSameChild(PartnerOf(expression), ((AstReturnStatement)function.Bridged.Body).Argument);

            return Return(PartnerOf(expression));
        }

        // The bridged tree holds the list in a block, which the numeric tier's test for a function's own block still reads.
        var block = (AstBlock)function.Bridged.Body;
        var body = function.Shared is Lib.StaticBlock staticBlock ? staticBlock.Body : ((Lib.FunctionNode)function.Shared).Body;
        var items = ItemsOf(body, block.Statements);
        if (items.Count == 0)
            return BExpression.Empty;

        var offset = function.Shared.Span.Offset;
        var lexicalBindings = NamesAt(scopeDeclarations?.BodyLexicalNames, offset);
        var functionNames = NamesAt(scopeDeclarations?.BodyFunctionNames, offset);
        if (SharedJoin.IsChecking
            && (!ReferenceEquals(BodyDeclarationsOf(function.Bridged), DeclarationsOf(block, scope.Top.Function))
                || !lexicalBindings.SetEquals(CollectTopLevelLexicalBindings(block.Statements))
                || !functionNames.SetEquals(CollectBlockFunctionDeclarationNames(block.Statements))))
        {
            throw new InvalidOperationException("The body of the function at " + offset + " declares other names in the shared tree.");
        }

        return Block(block, items, BodyDeclarationsOf(function.Bridged), lexicalBindings, functionNames, body);
    }

    // The name a declaration declares, from the library's node where the join pairs its function.
    private StringSpan DeclaredNameOf(AstFunctionExpression declaration)
        => sharedJoin?.SharedOf(declaration) is Lib.FunctionNode { Name: { } name } ? BindingNameOf(name).Name : declaration.Id.Name;

    // A function declaration's statement: the function, whose object the scope's entry made, and the Annex B copy-out.
    private BExpression LowerFunctionDeclaration(Lib.FunctionDeclaration statement, AstStatement bridged)
    {
        var function = (AstFunctionExpression)sharedJoin.BridgedOf(statement.Function)
            ?? throw new InvalidOperationException("The join holds a function declaration and not its function.");
        if (SharedJoin.IsChecking)
            CheckSameChild(function, ((AstExpressionStatement)bridged).Expression);

        return FunctionDeclarationStatement(function, BindingNameOf(statement.Function.Name).Name, StatementExpression(function, false));
    }
}
