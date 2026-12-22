using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using AstDeclarator = Broiler.JavaScript.Ast.VariableDeclarator;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The expressions of one parse, each bridged node joined with the shared library's node the bridge built it from
/// (milestone SJL-15.5, commit 4a; rows SC1 and RS1, answers 132a and 164a). The expression lowering enters at a bridged
/// node, since the statements around it are still lowered from the bridged tree, and reads the library's node from here.
/// </summary>
/// <remarks>
/// <para>
/// <b>How it is made.</b> One walk takes both trees together, on the parse thread, after the bridge has built its tree and
/// before anything changes it: at each library node it expects the node the bridge builds for it
/// (<c>BridgeTreeBuilder</c>) and steps into both. A name and a literal are also compared by offset, and a name by its
/// text. The join is by identity and holds nothing in either tree, so a node the for-loop pass makes or rebuilds later is
/// in no pair.
/// </para>
/// <para>
/// <b>It never refuses a program.</b> At the first difference the whole join is dropped, and the compile keeps the bridged
/// lowering for every expression. <see cref="Mode"/> set to <c>check</c> makes a drop throw instead, so that a test run can
/// show that none happens.
/// </para>
/// <para>
/// <b>What is left out.</b> Until commit 5c the expressions in a <c>for</c> head were compared but not kept, since the for-loop
/// pass renames and rebuilds some of them. From 5c a head that declares no lexical bindings is kept, and from 5d a lexical
/// head's expressions too, with everything in them: a node the pass rebuilds is a new one, in no pair. The patterns a
/// lexical head declares, and their keys, are still not kept, since the pass renames their leaves in place. So are names and patterns that bind, and property names, which
/// are no expressions.
/// </para>
/// <para>
/// <b>Statements</b> (commit 5a). Each statement is kept with the bridged statement built from it, so that the statement
/// lowering, too, reads the library's node. A statement the for-loop pass rebuilds later, and one it adds, is in no pair.
/// From commit 5b the program, its module items and every binding pattern outside a <c>for</c> head are kept too: the program
/// and the statement lists are read from the library's tree, and a declaration or a <c>catch</c> hands the destructuring
/// engine the pattern the bridge built.
/// </para>
/// <para>
/// <b>Functions</b> (commit 6a). Every function is kept with its bridged function, a declaration's and a method's too, so that
/// CreateFunction reads its parameters and its body from the library's node.
/// </para>
/// <para>
/// <b>Classes</b> (commit 6b). Every class is kept, each of its elements by its bridged element, and a static block with the
/// function the bridge makes of it.
/// </para>
/// <para>It goes when the compiler no longer reads the bridged tree (commit 10).</para>
/// </remarks>
internal sealed class SharedJoin
{
    /// <summary>Selects a diagnosis: <c>check</c> throws where a join would be dropped; <c>off</c> makes none.</summary>
    internal const string EnvironmentVariable = "BROILER_JS_SHARED_JOIN";

    private static readonly string Mode = Environment.GetEnvironmentVariable(EnvironmentVariable);

    /// <summary>
    /// Whether the mode is <c>check</c>, in which the lowering also compares the facts it reads of a library node with the
    /// bridged node's, where the lowered tree would not show a difference.
    /// </summary>
    internal static readonly bool IsChecking = string.Equals(Mode, "check", StringComparison.Ordinal);

    private readonly Dictionary<AstNode, Lib.SyntaxNode> sharedOf = new(System.Collections.Generic.ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Lib.SyntaxNode, AstNode> bridgedOf = new(System.Collections.Generic.ReferenceEqualityComparer.Instance);

    private SharedJoin()
    {
    }

    /// <summary>The library's node <paramref name="node"/> was built from, or null where the join holds none.</summary>
    internal Lib.SyntaxNode SharedOf(AstNode node) => sharedOf.GetValueOrDefault(node);

    /// <summary>The bridged node built from <paramref name="node"/>, or null where the join holds none.</summary>
    internal AstNode BridgedOf(Lib.SyntaxNode node) => bridgedOf.GetValueOrDefault(node);

    // A head that declares let, const, using or await using bindings, which the for-loop pass rewrites: the loop is lowered
    // from the bridged tree until the pass is ported (commit 9, answer 180a), and the head's patterns are not kept. Any other
    // head the pass leaves as the bridge built it.
    internal static bool IsLexicalHead(Lib.SyntaxNode head)
        => head is Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var };

    /// <summary>The join of <paramref name="tree"/> and the program the bridge built from it, or null where it is dropped.</summary>
    /// <exception cref="InvalidOperationException">The trees differ, and the mode is <c>check</c>.</exception>
    internal static SharedJoin Of(Lib.ProgramNode tree, AstProgram program)
    {
        if (string.Equals(Mode, "off", StringComparison.Ordinal))
            return null;

        var join = new SharedJoin();
        var difference = new Walk(join).Program(tree, program);
        if (difference == null)
            return join;

        if (string.Equals(Mode, "check", StringComparison.Ordinal))
            throw new InvalidOperationException("The bridged tree differs from the shared tree it was built from: " + difference);

        return null;
    }

    // One method per builder of the bridge, taking the node it reads and the node it makes.
    private sealed class Walk(SharedJoin join)
    {
        private string difference;

        // Set in the patterns a lexical `for` head declares, which are not kept, nor their keys: the for-loop pass renames their
        // leaves in place. A C-style loop's `const` or `using` head is kept, since the pass leaves it as written. An expression
        // in the head, or in such a pattern, is no part of them: the pass only rebuilds it, so Expression clears this, and the
        // patterns inside a function, a class or an assignment there are kept as elsewhere.
        private bool inLexicalHead;

        internal string Program(Lib.ProgramNode tree, AstProgram program)
        {
            Keep(tree, program);
            Statements(tree.Body, program.Statements);
            return difference;
        }

        private void Differ(Lib.SyntaxNode node, AstNode bridged)
            => difference ??= node.Kind + " at " + node.Span.Offset + " meets " + (bridged == null ? "no node" : bridged.Type + " at " + bridged.Start.Span.Offset) + ".";

        // Whether the bridged node is of the type the bridge builds for `node`; false also once the trees have differed, so
        // that the walk ends without comparing anything more.
        private bool Is<T>(Lib.SyntaxNode node, AstNode bridged, out T typed)
            where T : AstNode
        {
            typed = difference == null ? bridged as T : null;
            if (typed != null)
                return true;

            Differ(node, bridged);
            return false;
        }

        private void Keep(Lib.SyntaxNode node, AstNode bridged)
        {
            if (!join.sharedOf.TryAdd(bridged, node) || !join.bridgedOf.TryAdd(node, bridged))
                Differ(node, bridged);
        }

        // ---- names and literals: the anchors --------------------------------------------------------

        private bool Name(Lib.SyntaxNode node, string name, AstNode bridged)
        {
            if (!Is<AstIdentifier>(node, bridged, out var identifier))
                return false;

            if (identifier.Start.Span.Offset == node.Span.Offset && identifier.Name.Equals(name))
                return true;

            Differ(node, bridged);
            return false;
        }

        private bool Literal(Lib.SyntaxNode node, AstNode bridged)
        {
            if (!Is<AstLiteral>(node, bridged, out var literal))
                return false;

            if (literal.Start.Span.Offset == node.Span.Offset)
                return true;

            Differ(node, bridged);
            return false;
        }

        // ---- statements -------------------------------------------------------------------------------

        // The bridge drops the empty statements and the empty blocks of a list, but for one it may keep before a directive.
        // Neither holds an expression, so both sides skip every one.
        private void Statements(IReadOnlyList<Lib.Statement> nodes, IFastEnumerable<AstStatement> bridged)
        {
            var statements = bridged.GetFastEnumerator();
            foreach (var node in nodes)
            {
                if (IsEmpty(node))
                    continue;

                if (!NextStatement(statements, out var statement))
                {
                    Differ(node, null);
                    return;
                }

                Statement(node, statement);
            }

            if (nodes.Count > 0 && NextStatement(statements, out var extra))
                Differ(nodes[^1], extra);
        }

        private static bool NextStatement(IFastEnumerator<AstStatement> statements, out AstStatement statement)
        {
            while (statements.MoveNext(out statement))
            {
                if (!IsEmpty(statement))
                    return true;
            }

            return false;
        }

        private static bool IsEmpty(Lib.Statement node)
        {
            if (node is Lib.EmptyStatement)
                return true;

            if (node is not Lib.BlockStatement block)
                return false;

            foreach (var statement in block.Body)
            {
                if (!IsEmpty(statement))
                    return false;
            }

            return true;
        }

        private static bool IsEmpty(AstStatement statement)
            => statement is AstBlock { Statements.Count: 0 } or AstExpressionStatement { Expression: AstEmptyExpression };

        private void OptionalStatement(Lib.Statement node, AstStatement bridged)
        {
            if (node != null)
                Statement(node, bridged);
        }

        private void Statement(Lib.Statement node, AstStatement bridged)
        {
            switch (node)
            {
                case Lib.ImportDeclaration:
                case Lib.ExportAllDeclaration:
                    // No expression in either: module names are read as names. Each is kept as an item of the program's
                    // list (commit 5b).
                    if (Is<AstStatement>(node, bridged, out var moduleItem))
                        Keep(node, moduleItem);
                    return;
                case Lib.EmptyStatement:
                    // Outside a list, where it is dropped, the bridge builds an empty expression's statement for it.
                    if (Is<AstExpressionStatement>(node, bridged, out var emptyStatement) && emptyStatement.Expression is AstEmptyExpression)
                        Keep(node, emptyStatement);
                    else
                        Differ(node, bridged);
                    return;
                case Lib.DebuggerStatement:
                    if (Is<AstDebuggerStatement>(node, bridged, out var debuggerStatement))
                        Keep(node, debuggerStatement);
                    return;
                case Lib.ContinueStatement:
                    // A label is read as a name.
                    if (Is<AstContinueStatement>(node, bridged, out var continueStatement))
                        Keep(node, continueStatement);
                    return;
                case Lib.BreakStatement:
                    if (Is<AstBreakStatement>(node, bridged, out var breakStatement))
                        Keep(node, breakStatement);
                    return;
                case Lib.BlockStatement block:
                    if (Is<AstBlock>(node, bridged, out var blockStatement))
                    {
                        Keep(node, blockStatement);
                        Statements(block.Body, blockStatement.Statements);
                    }

                    return;
                case Lib.ExpressionStatement expression:
                    if (Is<AstExpressionStatement>(node, bridged, out var expressionStatement))
                    {
                        Keep(node, expressionStatement);
                        Expression(expression.Expression, expressionStatement.Expression);
                    }

                    return;
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration, bridged);
                    return;
                case Lib.FunctionDeclaration function:
                    if (Is<AstExpressionStatement>(node, bridged, out var functionStatement))
                    {
                        Keep(node, functionStatement);
                        Function(function.Function, functionStatement.Expression);
                    }

                    return;
                case Lib.ClassDeclaration @class:
                    if (Is<AstExpressionStatement>(node, bridged, out var classStatement))
                    {
                        Keep(node, classStatement);
                        Class(@class.Class, classStatement.Expression);
                    }

                    return;
                case Lib.IfStatement @if:
                    if (Is<AstIfStatement>(node, bridged, out var ifStatement))
                    {
                        Keep(node, ifStatement);
                        Expression(@if.Test, ifStatement.Test);
                        Clause(@if.Consequent, ifStatement.True);
                        Clause(@if.Alternate, ifStatement.False);
                    }

                    return;
                case Lib.WhileStatement @while:
                    if (Is<AstWhileStatement>(node, bridged, out var whileStatement))
                    {
                        Keep(node, whileStatement);
                        Expression(@while.Test, whileStatement.Test);
                        Statement(@while.Body, whileStatement.Body);
                    }

                    return;
                case Lib.DoWhileStatement doWhile:
                    if (Is<AstDoWhileStatement>(node, bridged, out var doWhileStatement))
                    {
                        Keep(node, doWhileStatement);
                        Statement(doWhile.Body, doWhileStatement.Body);
                        Expression(doWhile.Test, doWhileStatement.Test);
                    }

                    return;
                case Lib.ForStatement @for:
                    For(@for, bridged);
                    return;
                case Lib.ForInStatement forIn:
                    if (Is<AstForInStatement>(node, bridged, out var forInStatement))
                    {
                        Keep(node, forInStatement);
                        ForHead(forIn.Left, forInStatement.Init);
                        Expression(forIn.Right, forInStatement.Target);
                        Statement(forIn.Body, forInStatement.Body);
                    }

                    return;
                case Lib.ForOfStatement forOf:
                    if (Is<AstForOfStatement>(node, bridged, out var forOfStatement))
                    {
                        Keep(node, forOfStatement);
                        ForHead(forOf.Left, forOfStatement.Init);
                        Expression(forOf.Right, forOfStatement.Target);
                        Statement(forOf.Body, forOfStatement.Body);
                    }

                    return;
                case Lib.ReturnStatement @return:
                    if (Is<AstReturnStatement>(node, bridged, out var returnStatement))
                    {
                        Keep(node, returnStatement);
                        Optional(node, @return.Argument, returnStatement.Argument);
                    }

                    return;
                case Lib.ThrowStatement @throw:
                    if (Is<AstThrowStatement>(node, bridged, out var throwStatement))
                    {
                        Keep(node, throwStatement);
                        Expression(@throw.Argument, throwStatement.Argument);
                    }

                    return;
                case Lib.TryStatement @try:
                    Try(@try, bridged);
                    return;
                case Lib.SwitchStatement @switch:
                    Switch(@switch, bridged);
                    return;
                case Lib.LabelledStatement labelled:
                    if (Is<AstLabeledStatement>(node, bridged, out var labeledStatement))
                    {
                        Keep(node, labeledStatement);
                        Statement(labelled.Body, labeledStatement.Body);
                    }

                    return;
                case Lib.WithStatement with:
                    if (Is<AstWithStatement>(node, bridged, out var withStatement))
                    {
                        Keep(node, withStatement);
                        Expression(with.Object, withStatement.Object);
                        Statement(with.Body, withStatement.Body);
                    }

                    return;
                case Lib.ExportNamedDeclaration export:
                    if (Is<AstStatement>(node, bridged, out var exportItem))
                    {
                        Keep(node, exportItem);
                        if (export.Declaration != null && Is<AstExportStatement>(node, bridged, out var exportStatement))
                            Exported(export.Declaration, exportStatement.Declaration);
                    }

                    return;
                case Lib.ExportDefaultDeclaration exportDefault:
                    if (Is<AstExportStatement>(node, bridged, out var exportDefaultStatement))
                    {
                        Keep(node, exportDefaultStatement);
                        Exported(exportDefault.Declaration, exportDefaultStatement.Declaration);
                    }

                    return;
                default:
                    Differ(node, bridged);
                    return;
            }
        }

        private void Declaration(Lib.VariableDeclaration node, AstNode bridged)
        {
            if (!Is<AstVariableDeclaration>(node, bridged, out var declaration) || !Same(node, node.Declarations.Count, declaration.Declarators.Count))
                return;

            Keep(node, declaration);
            var declarators = declaration.Declarators.GetFastEnumerator();
            foreach (var declarator in node.Declarations)
            {
                declarators.MoveNext(out var item);
                BindingPattern(declarator.Target, item.Identifier);
                Optional(declarator, declarator.Initializer, item.Init);
            }
        }

        // An `if` clause that is a function declaration may stand in a block the bridge makes for it (Annex B.3.4).
        private void Clause(Lib.Statement node, AstStatement bridged)
        {
            if (node is Lib.FunctionDeclaration && bridged is AstBlock { IsSyntheticFunctionStatementBlock: true } block)
                bridged = block.Statements.FirstOrDefault();

            OptionalStatement(node, bridged);
        }

        private void For(Lib.ForStatement node, AstNode bridged)
        {
            if (!Is<AstForStatement>(node, bridged, out var statement))
                return;

            Keep(node, statement);
            var outerLexical = inLexicalHead;
            inLexicalHead = outerLexical || node.Init is Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Let };
            if (node.Init is Lib.VariableDeclaration declaration)
                Declaration(declaration, statement.Init);
            else
                Optional(node, (Lib.Expression)node.Init, statement.Init);
            Optional(node, node.Test, statement.Test);
            Optional(node, node.Update, statement.Update);
            inLexicalHead = outerLexical;
            Statement(node.Body, statement.Body);
        }

        private void ForHead(Lib.SyntaxNode node, AstNode bridged)
        {
            var outerLexical = inLexicalHead;
            inLexicalHead = outerLexical || IsLexicalHead(node);
            switch (node)
            {
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration, bridged);
                    break;
                case Lib.Pattern pattern:
                    CoverPattern(pattern, bridged);
                    // The head's pattern is kept, so that the loop lowered from the library's node hands the destructuring
                    // engine the pattern the bridge built (commit 5c).
                    if (pattern is Lib.ArrayPattern or Lib.ObjectPattern)
                        KeepPattern(pattern, bridged);
                    break;
                case Lib.Expression expression:
                    Expression(expression, bridged);
                    break;
                default:
                    Differ(node, bridged);
                    break;
            }

            inLexicalHead = outerLexical;
        }

        private void Try(Lib.TryStatement node, AstNode bridged)
        {
            if (!Is<AstTryStatement>(node, bridged, out var statement))
                return;

            Keep(node, statement);
            Statement(node.Block, statement.Block);
            if (node.Handler is { } handler)
            {
                if (handler.Parameter != null)
                    BindingPattern(handler.Parameter, statement.CatchParam);
                Statement(handler.Body, statement.Catch);
            }

            OptionalStatement(node.Finalizer, statement.Finally);
        }

        private void Switch(Lib.SwitchStatement node, AstNode bridged)
        {
            if (!Is<AstSwitchStatement>(node, bridged, out var statement))
                return;

            Keep(node, statement);
            Expression(node.Discriminant, statement.Target);
            if (!Same(node, node.Cases.Count, statement.Cases.Count))
                return;

            var cases = statement.Cases.GetFastEnumerator();
            foreach (var @case in node.Cases)
            {
                cases.MoveNext(out var item);
                Optional(@case, @case.Test, item.Test);
                Statements(@case.Consequent, item.Statements);
            }
        }

        private void Exported(Lib.SyntaxNode node, AstNode bridged)
        {
            switch (node)
            {
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration, bridged);
                    return;
                case Lib.FunctionDeclaration function:
                    Function(function.Function, bridged);
                    return;
                case Lib.ClassDeclaration @class:
                    Class(@class.Class, bridged);
                    return;
                case Lib.Expression expression:
                    Expression(expression, bridged);
                    return;
                default:
                    Differ(node, bridged);
                    return;
            }
        }

        private bool Same(Lib.SyntaxNode node, int count, int bridgedCount)
        {
            if (count == bridgedCount)
                return true;

            difference ??= node.Kind + " at " + node.Span.Offset + " holds " + count + " items and its bridged node " + bridgedCount + ".";
            return false;
        }

        // ---- functions, classes and patterns -----------------------------------------------------------

        // From commit 6a every function is kept: an expression's by the expression, `owner`, and a declaration's, a method's and
        // an accessor's by its own node.
        private void Function(Lib.FunctionNode node, AstNode bridged, Lib.Expression owner = null)
        {
            if (!Is<AstFunctionExpression>(node, bridged, out var function))
                return;

            Keep(owner != null ? owner : node, function);

            if (node.Name is { } name)
                Name(name, name.Name, function.Id);

            if (!Same(node, node.Parameters.Count, function.Params.Count))
                return;

            var parameters = function.Params.GetFastEnumerator();
            foreach (var parameter in node.Parameters)
            {
                parameters.MoveNext(out AstDeclarator item);
                var target = parameter;
                Lib.Expression initializer = null;
                if (parameter is Lib.AssignmentPattern assignment)
                    (target, initializer) = (assignment.Target, assignment.Initializer);

                // An arrow's parameters are its cover's conversion.
                if (node.IsArrow)
                    CoverPattern(target, item.Identifier);
                else
                    BindingPattern(target, item.Identifier);
                Optional(parameter, initializer, item.Init);
            }

            if (node.ExpressionBody is { } expression)
            {
                if (Is<AstReturnStatement>(node, function.Body, out var body))
                    Expression(expression, body.Argument);
            }
            else if (Is<AstBlock>(node, function.Body, out var body))
            {
                Statements(node.Body, body.Statements);
            }
        }

        // From commit 6b every class is kept: an expression's by the expression, `owner`, and a declaration's by its own node.
        private void Class(Lib.ClassNode node, AstNode bridged, Lib.Expression owner = null)
        {
            if (!Is<AstClassExpression>(node, bridged, out var @class))
                return;

            Keep(owner != null ? owner : node, @class);
            if (node.Name is { } name)
                Name(name, name.Name, @class.Identifier);
            Optional(node, node.Heritage, @class.Base);
            if (!Same(node, node.Elements.Count, @class.Members.Count))
                return;

            var members = @class.Members.GetFastEnumerator();
            foreach (var element in node.Elements)
            {
                members.MoveNext(out var member);

                // An element is looked up from its bridged node alone, and a static block's node is its function's partner.
                if (!join.sharedOf.TryAdd(member, element))
                    Differ(element, member);

                switch (element)
                {
                    case Lib.MethodDefinition method:
                        Key(method.Key, member.Key);
                        Function(method.Function, member.Init);
                        break;
                    case Lib.FieldDefinition field:
                        Key(field.Key, member.Key);
                        Optional(field, field.Value, member.Init);
                        break;
                    case Lib.StaticBlock block:
                        // The bridge makes a function of a static block.
                        if (Is<AstFunctionExpression>(block, member.Init, out var function) && Is<AstBlock>(block, function.Body, out var body))
                        {
                            Keep(block, function);
                            Statements(block.Body, body.Statements);
                        }

                        break;
                    default:
                        Differ(element, member);
                        break;
                }
            }
        }

        // A property's or an element's name. Only a computed one holds an expression.
        private void Key(Lib.SyntaxNode node, AstNode bridged)
        {
            switch (node)
            {
                case Lib.IdentifierName name:
                    Name(name, name.Name, bridged);
                    return;
                case Lib.PrivateIdentifier @private:
                    Name(@private, @private.Name, bridged);
                    return;
                case Lib.StringLiteral:
                case Lib.NumericLiteral:
                    Literal(node, bridged);
                    return;
                case Lib.ComputedPropertyName computed:
                    Expression(computed.Expression, bridged);
                    return;
                default:
                    Differ(node, bridged);
                    return;
            }
        }

        private void BindingPattern(Lib.Pattern node, AstNode bridged) => Pattern(node, bridged, isBinding: true);

        private void CoverPattern(Lib.Pattern node, AstNode bridged) => Pattern(node, bridged, isBinding: false);

        // The bridge builds a binding pattern and a cover's conversion with one difference here: the rest of a binding object
        // pattern is a spread, held as the entry's key and its value, and a cover's is the entry's value alone.
        private void Pattern(Lib.Pattern node, AstNode bridged, bool isBinding)
        {
            switch (node)
            {
                case Lib.BindingIdentifier identifier:
                    Name(identifier, identifier.Name, bridged);
                    return;
                case Lib.TargetPattern target:
                    Expression(target.Target, bridged);
                    return;
                case Lib.AssignmentPattern assignment:
                    if (Is<AstBinaryExpression>(node, bridged, out var withDefault))
                    {
                        Pattern(assignment.Target, withDefault.Left, isBinding);
                        Expression(assignment.Initializer, withDefault.Right);
                    }

                    return;
                case Lib.RestElement rest:
                    if (Is<AstSpreadElement>(node, bridged, out var spread))
                        Pattern(rest.Argument, spread.Argument, isBinding);
                    return;
                case Lib.ArrayPattern array:
                    if (!Is<AstArrayPattern>(node, bridged, out var arrayPattern) || !Same(node, array.Elements.Count, arrayPattern.Elements.Count))
                        return;

                    // A binding pattern is kept, so that a declaration or a `catch` lowered from the library's node hands
                    // the destructuring engine the pattern the bridge built (commit 5b).
                    if (isBinding)
                        KeepPattern(node, arrayPattern);

                    var elements = arrayPattern.Elements.GetFastEnumerator();
                    foreach (var element in array.Elements)
                    {
                        elements.MoveNext(out var item);
                        if (element != null)
                            Pattern(element, item, isBinding);
                    }

                    return;
                case Lib.ObjectPattern @object:
                    ObjectPattern(@object, bridged, isBinding);
                    return;
                default:
                    Differ(node, bridged);
                    return;
            }
        }

        private void ObjectPattern(Lib.ObjectPattern node, AstNode bridged, bool isBinding)
        {
            if (!Is<AstObjectPattern>(node, bridged, out var pattern) || !Same(node, node.Properties.Count, pattern.Properties.Count))
                return;

            if (isBinding)
                KeepPattern(node, pattern);

            var properties = pattern.Properties.GetFastEnumerator();
            foreach (var property in node.Properties)
            {
                properties.MoveNext(out var item);
                if (property is Lib.RestElement rest)
                {
                    Pattern(isBinding ? rest : rest.Argument, item.Value, isBinding);
                    continue;
                }

                var entry = (Lib.PatternProperty)property;
                Key(entry.Key, item.Key);

                // A key that is a name or a literal is kept too (commit 5d): the destructuring engine enters the key of a
                // pattern of the library's tree by its bridged node. A computed key is an expression, kept as one.
                if (entry.Key is not Lib.ComputedPropertyName)
                    KeepPattern(entry.Key, item.Key);
                var value = entry.Value;
                Lib.Expression initializer = null;
                if (value is Lib.AssignmentPattern assignment)
                    (value, initializer) = (assignment.Target, assignment.Initializer);

                // A shorthand entry's name is its target too, one bridged node for both.
                if (!entry.IsShorthand)
                    Pattern(value, item.Value, isBinding);
                Optional(entry, initializer, item.Init);
            }
        }

        // ---- expressions ---------------------------------------------------------------------------------

        private void Optional(Lib.SyntaxNode parent, Lib.Expression node, AstNode bridged)
        {
            if (node != null)
                Expression(node, bridged);
            else if (bridged != null)
                Differ(parent, bridged);
        }

        private void Expressions(Lib.SyntaxNode parent, IReadOnlyList<Lib.Expression> nodes, IFastEnumerable<AstExpression> bridged)
        {
            if (!Same(parent, nodes.Count, bridged.Count))
                return;

            var items = bridged.GetFastEnumerator();
            foreach (var node in nodes)
            {
                items.MoveNext(out var item);
                Optional(parent, node, item);
            }
        }

        private void Expression(Lib.Expression node, AstNode bridged)
        {
            var outerLexical = inLexicalHead;
            inLexicalHead = false;
            ExpressionCore(node, bridged);
            inLexicalHead = outerLexical;
        }

        private void ExpressionCore(Lib.Expression node, AstNode bridged)
        {
            switch (node)
            {
                case Lib.ParenthesizedExpression parenthesized:
                    // No node of its own: the expression inside is marked as parenthesised.
                    Expression(parenthesized.Expression, bridged);
                    return;
                case Lib.Identifier identifier:
                    if (Name(node, identifier.Name, bridged))
                        Keep(node, bridged);
                    return;
                case Lib.ThisExpression:
                    if (Name(node, "this", bridged))
                        Keep(node, bridged);
                    return;
                case Lib.SuperExpression:
                    if (Is<AstSuper>(node, bridged, out _))
                        Keep(node, bridged);
                    return;
                case Lib.NullLiteral:
                case Lib.BooleanLiteral:
                case Lib.NumericLiteral:
                case Lib.StringLiteral:
                case Lib.RegularExpressionLiteral:
                    if (Literal(node, bridged))
                        Keep(node, bridged);
                    return;
                case Lib.TemplateLiteral template:
                    if (Is<AstTemplateExpression>(node, bridged, out var templateExpression))
                    {
                        Keep(node, bridged);
                        TemplateParts(template, templateExpression.Parts);
                    }

                    return;
                case Lib.TaggedTemplateExpression tagged:
                    if (Is<AstTaggedTemplateExpression>(node, bridged, out var taggedTemplate))
                    {
                        Keep(node, bridged);
                        Expression(tagged.Tag, taggedTemplate.Tag);
                        TemplateParts(tagged.Quasi, taggedTemplate.Arguments);
                    }

                    return;
                case Lib.MemberExpression member:
                    if (Is<AstMemberExpression>(node, bridged, out var memberExpression))
                    {
                        Keep(node, bridged);
                        Expression(member.Object, memberExpression.Object);
                        if (member.Property is Lib.Expression computed)
                            Expression(computed, memberExpression.Property);
                        else
                            Key(member.Property, memberExpression.Property);
                    }

                    return;
                case Lib.CallExpression call:
                    if (Is<AstCallExpression>(node, bridged, out var callExpression))
                    {
                        Keep(node, bridged);
                        Expression(call.Callee, callExpression.Callee);
                        Expressions(node, call.Arguments, callExpression.Arguments);
                    }

                    return;
                case Lib.ChainExpression chain:
                    if (Is<AstOptionalChain>(node, bridged, out var optionalChain))
                    {
                        Keep(node, bridged);
                        Expression(chain.Expression, optionalChain.Expression);
                    }

                    return;
                case Lib.NewExpression @new:
                    if (Is<AstNewExpression>(node, bridged, out var newExpression))
                    {
                        Keep(node, bridged);
                        Expression(@new.Callee, newExpression.Callee);
                        Expressions(node, @new.Arguments, newExpression.Arguments);
                    }

                    return;
                case Lib.ArrayLiteral array:
                    if (Is<AstArrayExpression>(node, bridged, out var arrayExpression))
                    {
                        Keep(node, bridged);
                        Expressions(node, array.Elements, arrayExpression.Elements);
                    }

                    return;
                case Lib.ObjectLiteral @object:
                    ObjectLiteral(@object, bridged);
                    return;
                case Lib.FunctionExpression function:
                    Function(function.Function, bridged, function);
                    return;
                case Lib.ArrowFunctionExpression arrow:
                    Function(arrow.Function, bridged, arrow);
                    return;
                case Lib.ClassExpression @class:
                    Class(@class.Class, bridged, @class);
                    return;
                case Lib.MetaProperty meta:
                    if (Is<AstMeta>(node, bridged, out var metaProperty))
                    {
                        Keep(node, bridged);
                        Name(meta.Meta, meta.Meta.Name, metaProperty.Identifier);
                        Name(meta.Property, meta.Property.Name, metaProperty.Property);
                    }

                    return;
                case Lib.ImportCall import:
                    if (Is<AstImportCall>(node, bridged, out var importCall))
                    {
                        Keep(node, bridged);
                        Expression(import.Source, importCall.Source);
                        Optional(node, import.Options, importCall.Options);
                    }

                    return;
                case Lib.UpdateExpression update:
                    if (Is<AstUnaryExpression>(node, bridged, out var updateExpression))
                    {
                        Keep(node, bridged);
                        Expression(update.Operand, updateExpression.Argument);
                    }

                    return;
                case Lib.UnaryExpression unary:
                    if (Is<AstUnaryExpression>(node, bridged, out var unaryExpression))
                    {
                        Keep(node, bridged);
                        Expression(unary.Operand, unaryExpression.Argument);
                    }

                    return;
                case Lib.AwaitExpression @await:
                    if (Is<AstAwaitExpression>(node, bridged, out var awaitExpression))
                    {
                        Keep(node, bridged);
                        Expression(@await.Argument, awaitExpression.Argument);
                    }

                    return;
                case Lib.YieldExpression @yield:
                    if (Is<AstYieldExpression>(node, bridged, out var yieldExpression))
                    {
                        Keep(node, bridged);
                        Optional(node, @yield.Argument, yieldExpression.Argument);
                    }

                    return;
                case Lib.BinaryExpression binary:
                    Binary(node, binary.Left, binary.Right, bridged);
                    return;
                case Lib.LogicalExpression logical:
                    Binary(node, logical.Left, logical.Right, bridged);
                    return;
                case Lib.PrivateInExpression privateIn:
                    Binary(node, privateIn.Name, privateIn.Right, bridged);
                    return;
                case Lib.AssignmentExpression assignment:
                    Binary(node, assignment.Target, assignment.Value, bridged);
                    return;
                case Lib.ConditionalExpression conditional:
                    if (Is<AstConditionalExpression>(node, bridged, out var conditionalExpression))
                    {
                        Keep(node, bridged);
                        Expression(conditional.Test, conditionalExpression.Test);
                        Expression(conditional.Consequent, conditionalExpression.True);
                        Expression(conditional.Alternate, conditionalExpression.False);
                    }

                    return;
                case Lib.SequenceExpression sequence:
                    if (Is<AstSequenceExpression>(node, bridged, out var sequenceExpression))
                    {
                        Keep(node, bridged);
                        Expressions(node, sequence.Expressions, sequenceExpression.Expressions);
                    }

                    return;
                case Lib.SpreadElement spread:
                    if (Is<AstSpreadElement>(node, bridged, out var spreadElement))
                    {
                        Keep(node, bridged);
                        Expression(spread.Argument, spreadElement.Argument);
                    }

                    return;
                default:
                    Differ(node, bridged);
                    return;
            }
        }

        // A pattern, or a key of one, outside a lexical `for` head, whose patterns the for-loop pass renames in place.
        private void KeepPattern(Lib.SyntaxNode node, AstNode bridged)
        {
            if (!inLexicalHead)
                Keep(node, bridged);
        }

        private void KeepIfSame(Lib.SyntaxNode node, AstNode bridged)
        {
            if (difference == null)
                Keep(node, bridged);
        }

        // A binary, a logical, a `#name in` and an assignment expression are each a bridged binary expression. A private name
        // is no expression, and a destructuring target is a pattern, kept because the assignment is lowered with it.
        private void Binary(Lib.Expression node, Lib.SyntaxNode left, Lib.Expression right, AstNode bridged)
        {
            if (!Is<AstBinaryExpression>(node, bridged, out var binary))
                return;

            Keep(node, bridged);
            switch (left)
            {
                case Lib.PrivateIdentifier name:
                    Name(name, name.Name, binary.Left);
                    break;
                case Lib.Pattern pattern:
                    CoverPattern(pattern, binary.Left);
                    KeepIfSame(pattern, binary.Left);
                    break;
                default:
                    Expression((Lib.Expression)left, binary.Left);
                    break;
            }

            Expression(right, binary.Right);
        }

        // The pieces of text and the substitutions in turn. A piece is a literal over its own text and no expression.
        private void TemplateParts(Lib.TemplateLiteral node, IFastEnumerable<AstExpression> parts)
        {
            if (!Same(node, node.Quasis.Count + node.Expressions.Count, parts.Count))
                return;

            var items = parts.GetFastEnumerator();
            for (var i = 0; i < node.Quasis.Count; i++)
            {
                items.MoveNext(out var piece);
                Literal(node.Quasis[i], piece);
                if (i < node.Expressions.Count)
                {
                    items.MoveNext(out var substitution);
                    Expression(node.Expressions[i], substitution);
                }
            }
        }

        private void ObjectLiteral(Lib.ObjectLiteral node, AstNode bridged)
        {
            if (!Is<AstObjectLiteral>(node, bridged, out var literal) || !Same(node, node.Properties.Count, literal.Properties.Count))
                return;

            Keep(node, bridged);
            var items = literal.Properties.GetFastEnumerator();
            foreach (var property in node.Properties)
            {
                items.MoveNext(out var item);
                if (property is Lib.SpreadElement spread)
                {
                    Expression(spread, item);
                    continue;
                }

                var definition = (Lib.PropertyDefinition)property;
                if (!Is<AstClassProperty>(definition, item, out var entry))
                    return;

                Key(definition.Key, entry.Key);
                switch (definition.PropertyKind)
                {
                    case Lib.PropertyKind.Shorthand:
                        // The entry's name is its value too, one bridged node for both.
                        break;
                    case Lib.PropertyKind.Init:
                        Expression(definition.Value, entry.Init);
                        break;
                    default:
                        Function(((Lib.FunctionExpression)definition.Value).Function, entry.Init);
                        break;
                }
            }
        }
    }
}
