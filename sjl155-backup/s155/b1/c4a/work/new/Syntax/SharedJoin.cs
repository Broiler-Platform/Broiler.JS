using System;
using System.Collections.Generic;
using System.Globalization;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The join of one compile's two trees (milestone SJL-15.5, commit 4; row SC1; answers 132a, 164a and 165a): each
/// expression node of the compiler's tree that the parser bridge built from a node of the shared library's tree, paired
/// with that node once, before the for-loop pass, so that the expression lowering reads the shared tree's nodes while
/// every other part of the lowering keeps the bridged tree. The two maps are held beside the trees, never on a node.
/// </summary>
/// <remarks>
/// <para>
/// <b>The pairing is ordered</b>, not keyed by offset, since an offset is unique for a name's token but not for an
/// expression (<c>a.b.c</c>, <c>a+b+c</c> and <c>f()()</c> share a start). The shared tree's side
/// (<see cref="LibraryOrder"/>, made on the parse thread) lists, builder by builder in the bridge's own order, each
/// shared-tree node from which the bridge builds an expression node of the compiler's tree, with the class of that
/// node; the bridged side (<see cref="Pair"/>) lists the compiler's tree's expression nodes in the same order by a
/// read-only walk; the two lists are zipped. Each pair must have the same class, a name's pair the same offset and
/// name, a literal's the same offset; the first difference of length, class, place or name drops the join for the whole
/// compile, and every expression then keeps the bridged lowering.
/// </para>
/// <para>
/// <b>The bridge's many-to-one and one-to-none shapes</b> are mirrored on the shared tree's side: a shorthand
/// property's key stands for its value (the bridge builds one node for both); an object binding pattern's rest is one
/// node; an assignment pattern has a node of its own only as an array pattern's element; an elision, a decorator, a
/// labelled statement's label and a module specifier's name have none; a class's static block is one function node; a
/// parenthesised expression is its inner node, but for a sequence, which is listed with the parentheses' span. The
/// bridged side lists a node it reaches twice once, as the for-loop pass's own walk does, and skips every empty
/// expression.
/// </para>
/// <para>
/// <b>The for-loop heads</b>: a pair reached through a <c>for</c> statement's init, test or update, or a <c>for-in</c>
/// or <c>for-of</c> statement's left side, is compared but not recorded, so every expression in a head keeps the
/// bridged lowering; the nodes the for-loop pass makes or rebuilds there are in neither map.
/// </para>
/// <para>
/// <b>The diagnosis switch</b> <see cref="Mode"/>, read once from <see cref="EnvironmentVariable"/>: unset, nothing
/// changes; <c>check</c> makes a dropped pairing throw, naming the first pair that differs; <c>off</c> never pairs, so
/// every expression keeps the bridged lowering. No gated step sets it.
/// </para>
/// </remarks>
internal sealed class SharedJoin
{
    /// <summary>The environment variable the diagnosis switch is read from, once per process.</summary>
    internal const string EnvironmentVariable = "BROILER_JS_SHARED_JOIN";

    /// <summary>What the diagnosis switch asks.</summary>
    internal enum JoinMode
    {
        /// <summary>
        /// Not set: a compile whose two orders differ keeps the bridged lowering for every expression.
        /// </summary>
        Unset,

        /// <summary>
        /// <c>check</c>: a compile whose two orders differ throws, naming the first pair that differs.
        /// </summary>
        Check,

        /// <summary><c>off</c>: no compile pairs, so every expression keeps the bridged lowering.</summary>
        Off,
    }

    /// <summary>The diagnosis switch, read once from <see cref="EnvironmentVariable"/>.</summary>
    internal static readonly JoinMode Mode = ReadMode();

    // Where each kind of the shared tree's nodes stands in the order (the routine of LibraryWalk that lists it), or why
    // it is never listed. The static constructor compares the table with every member of SyntaxKind, as the compiler's
    // typed walk over the shared tree does with its own switch, so a kind the order does not place throws at the first
    // compile, never as a silently misaligned pairing.
    private static readonly (Lib.SyntaxKind Kind, string Placement)[] Placements =
    [
        (Lib.SyntaxKind.Program, "the root, never listed: its statements are walked"),
        (Lib.SyntaxKind.Identifier, "Expression, and CoverPattern through a target pattern"),
        (Lib.SyntaxKind.BindingIdentifier, "BindingPattern, CoverPattern, a function's or a class's name, a catch parameter, an import's bindings"),
        (Lib.SyntaxKind.IdentifierName, "Key, BindingKey, a member's property, a meta property's names, a break or continue label, an export-all name"),
        (Lib.SyntaxKind.PrivateIdentifier, "Key, a member's property, a private-in expression's name"),
        (Lib.SyntaxKind.ThisExpression, "Expression, as an identifier named this"),
        (Lib.SyntaxKind.SuperExpression, "Expression"),
        (Lib.SyntaxKind.NullLiteral, "Expression"),
        (Lib.SyntaxKind.BooleanLiteral, "Expression"),
        (Lib.SyntaxKind.NumericLiteral, "Expression, Key, BindingKey"),
        (Lib.SyntaxKind.StringLiteral, "Expression, Key, BindingKey, a module source, an attribute's value, an export-all name"),
        (Lib.SyntaxKind.RegularExpressionLiteral, "Expression"),
        (Lib.SyntaxKind.TemplateLiteral, "Expression"),
        (Lib.SyntaxKind.TemplateElement, "TemplateParts, as a literal"),
        (Lib.SyntaxKind.TaggedTemplateExpression, "Expression"),
        (Lib.SyntaxKind.ArrayLiteral, "Expression; an elision is never listed"),
        (Lib.SyntaxKind.ObjectLiteral, "Expression"),
        (Lib.SyntaxKind.PropertyDefinition, "never listed: its key and value are (Property)"),
        (Lib.SyntaxKind.ComputedPropertyName, "never listed: its expression is"),
        (Lib.SyntaxKind.SpreadElement, "Expression"),
        (Lib.SyntaxKind.ParenthesizedExpression, "never listed: its inner node is, or the sequence it holds"),
        (Lib.SyntaxKind.FunctionExpression, "Expression, and an object literal's method (Property)"),
        (Lib.SyntaxKind.ArrowFunctionExpression, "Expression"),
        (Lib.SyntaxKind.ClassExpression, "Expression"),
        (Lib.SyntaxKind.MemberExpression, "Expression"),
        (Lib.SyntaxKind.CallExpression, "Expression"),
        (Lib.SyntaxKind.ChainExpression, "Expression, as an optional chain"),
        (Lib.SyntaxKind.NewExpression, "Expression"),
        (Lib.SyntaxKind.MetaProperty, "Expression, then its two names"),
        (Lib.SyntaxKind.ImportCall, "Expression"),
        (Lib.SyntaxKind.UpdateExpression, "Expression, as a unary expression"),
        (Lib.SyntaxKind.UnaryExpression, "Expression"),
        (Lib.SyntaxKind.AwaitExpression, "Expression"),
        (Lib.SyntaxKind.BinaryExpression, "Expression"),
        (Lib.SyntaxKind.LogicalExpression, "Expression, as a binary expression"),
        (Lib.SyntaxKind.PrivateInExpression, "Expression, as a binary expression"),
        (Lib.SyntaxKind.ConditionalExpression, "Expression"),
        (Lib.SyntaxKind.AssignmentExpression, "Expression, as a binary expression"),
        (Lib.SyntaxKind.SequenceExpression, "Expression, and a parenthesised one with its parentheses' span"),
        (Lib.SyntaxKind.YieldExpression, "Expression"),
        (Lib.SyntaxKind.Decorator, "never listed: the bridge drops decorators"),
        (Lib.SyntaxKind.ArrayPattern, "BindingPattern, CoverPattern; an elision is never listed"),
        (Lib.SyntaxKind.ObjectPattern, "BindingPattern, CoverPattern"),
        (Lib.SyntaxKind.PatternProperty, "never listed: its key, its value unless shorthand, and its initialiser are"),
        (Lib.SyntaxKind.AssignmentPattern, "BindingPattern and CoverPattern as an array pattern's element, as a binary expression; never in a parameter list or a property's value"),
        (Lib.SyntaxKind.RestElement, "BindingPattern and CoverPattern, as a spread element; never an object cover pattern's rest, whose target is listed alone"),
        (Lib.SyntaxKind.TargetPattern, "never listed: its target is (CoverPattern)"),
        (Lib.SyntaxKind.Function, "a declaration's or a class method's function (Function, Method)"),
        (Lib.SyntaxKind.Class, "a declaration's class (Class)"),
        (Lib.SyntaxKind.MethodDefinition, "never listed: its key and function are (Element)"),
        (Lib.SyntaxKind.FieldDefinition, "never listed: its key and value are (Element)"),
        (Lib.SyntaxKind.StaticBlock, "Element, as a function"),
        (Lib.SyntaxKind.BlockStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.VariableDeclaration, "never listed: a statement, walked"),
        (Lib.SyntaxKind.VariableDeclarator, "never listed: its target and initialiser are"),
        (Lib.SyntaxKind.EmptyStatement, "never listed: a statement with no expression"),
        (Lib.SyntaxKind.ExpressionStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.IfStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.DoWhileStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.WhileStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.ForStatement, "never listed: a statement, walked, its head compared and not recorded"),
        (Lib.SyntaxKind.ForInStatement, "never listed: a statement, walked, its left side compared and not recorded"),
        (Lib.SyntaxKind.ForOfStatement, "never listed: a statement, walked, its left side compared and not recorded"),
        (Lib.SyntaxKind.ContinueStatement, "never listed: a statement, its label listed"),
        (Lib.SyntaxKind.BreakStatement, "never listed: a statement, its label listed"),
        (Lib.SyntaxKind.ReturnStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.WithStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.SwitchStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.SwitchCase, "never listed: its test and statements are walked"),
        (Lib.SyntaxKind.LabelledStatement, "never listed: its label is a token of the bridged tree, not a node"),
        (Lib.SyntaxKind.ThrowStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.TryStatement, "never listed: a statement, walked"),
        (Lib.SyntaxKind.CatchClause, "never listed: its parameter and body are walked"),
        (Lib.SyntaxKind.DebuggerStatement, "never listed: a statement with no expression"),
        (Lib.SyntaxKind.FunctionDeclaration, "never listed itself: its function is (Function)"),
        (Lib.SyntaxKind.ClassDeclaration, "never listed itself: its class is (Class)"),
        (Lib.SyntaxKind.ImportDeclaration, "never listed: its bindings, source and attribute values are"),
        (Lib.SyntaxKind.ImportSpecifier, "never listed: the bridge keeps its names as text"),
        (Lib.SyntaxKind.ImportAttribute, "never listed: its value is"),
        (Lib.SyntaxKind.ExportNamedDeclaration, "never listed: its declaration, or its source and attribute values, are"),
        (Lib.SyntaxKind.ExportDefaultDeclaration, "never listed: its declaration is"),
        (Lib.SyntaxKind.ExportAllDeclaration, "never listed: its name, source and attribute values are"),
        (Lib.SyntaxKind.ExportSpecifier, "never listed: the bridge keeps its names as text"),
    ];

    static SharedJoin()
    {
        var placed = new HashSet<Lib.SyntaxKind>();
        foreach (var (kind, _) in Placements)
            placed.Add(kind);

        foreach (var kind in Enum.GetValues<Lib.SyntaxKind>())
        {
            if (!placed.Contains(kind))
                throw new InvalidOperationException("The join's order places no node of the kind " + Enum.GetName(kind) + ": a kind the order does not know would misalign the two trees.");
        }
    }

    private static JoinMode ReadMode()
    {
        var value = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (string.Equals(value, "check", StringComparison.Ordinal))
            return JoinMode.Check;

        return string.Equals(value, "off", StringComparison.Ordinal) ? JoinMode.Off : JoinMode.Unset;
    }

    /// <summary>
    /// One shared-tree node of the order: the node, the class of the bridged node the bridge builds from it, and
    /// whether it stands in a for-loop head (compared, not recorded).
    /// </summary>
    internal readonly record struct Entry(Lib.SyntaxNode Node, FastNodeType Class, bool InHead);

    /// <summary>
    /// The shared tree's side of the join: its nodes in the bridge's order, the source text every span is a part of,
    /// and, where the walk met a shape the bridge builds no node for, why (the join is then dropped).
    /// </summary>
    internal sealed class Order(List<Entry> entries, string source, string failure)
    {
        internal List<Entry> Entries { get; } = entries;

        internal string Source { get; } = source;

        internal string Failure { get; } = failure;
    }

    // Each bridged expression node the join pairs, with the shared-tree node it was built from, and the reverse; both
    // by identity, made once per compile, read only after it.
    private readonly Dictionary<AstNode, Lib.SyntaxNode> sharedOf;
    private readonly Dictionary<Lib.SyntaxNode, AstNode> bridgedOf;

    // The source string every span of both trees is a part of: the text a literal or a name is written with.
    private readonly string source;

    private SharedJoin(string source, int capacity)
    {
        this.source = source;
        sharedOf = new Dictionary<AstNode, Lib.SyntaxNode>(capacity, System.Collections.Generic.ReferenceEqualityComparer.Instance);
        bridgedOf = new Dictionary<Lib.SyntaxNode, AstNode>(capacity, System.Collections.Generic.ReferenceEqualityComparer.Instance);
    }

    /// <summary>
    /// The shared-tree node <paramref name="node"/> was built from, where the join pairs it; null otherwise.
    /// </summary>
    internal Lib.SyntaxNode SharedOf(AstNode node)
        => node != null && sharedOf.TryGetValue(node, out var shared) ? shared : null;

    /// <summary>The bridged node built from <paramref name="node"/>, where the join pairs it; null otherwise.</summary>
    internal AstNode BridgedOf(Lib.SyntaxNode node)
        => node != null && bridgedOf.TryGetValue(node, out var bridged) ? bridged : null;

    /// <summary>
    /// The name the bridged identifier built from <paramref name="node"/> (an identifier or <c>this</c>) holds: the
    /// cooked name where it is written with an escape, otherwise the source's text at its span, as the bridge's token
    /// holds it.
    /// </summary>
    internal StringSpan TokenNameOf(Lib.Expression node)
    {
        if (node is Lib.Identifier { IsEscaped: true } escaped)
            return escaped.Name;

        var offset = node.Span.Offset;
        return new StringSpan(source, offset, Math.Min(source.Length - offset, node.Span.Length));
    }

    /// <summary>The source's text at <paramref name="node"/>'s span, as the bridge's token over it holds it.</summary>
    internal string TextOf(Lib.SyntaxNode node)
    {
        var offset = node.Span.Offset;
        return source.Substring(offset, Math.Min(source.Length - offset, node.Span.Length));
    }

    /// <summary>
    /// The class of the bridged node the bridge builds from <paramref name="node"/>: parentheses are transparent, and
    /// <c>this</c> is an identifier, a logical, private-in or assignment expression a binary one, an update a unary
    /// one; <see cref="FastNodeType.Node"/> for a shape the bridge builds no expression from.
    /// </summary>
    internal static FastNodeType ClassOf(Lib.Expression node) => node switch
    {
        Lib.Identifier or Lib.ThisExpression => FastNodeType.Identifier,
        Lib.SuperExpression => FastNodeType.Super,
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => FastNodeType.Literal,
        Lib.TemplateLiteral => FastNodeType.TemplateExpression,
        Lib.TaggedTemplateExpression => FastNodeType.TaggedTemplateExpression,
        Lib.MemberExpression => FastNodeType.MemberExpression,
        Lib.CallExpression => FastNodeType.CallExpression,
        Lib.ChainExpression => FastNodeType.OptionalChain,
        Lib.ArrayLiteral => FastNodeType.ArrayExpression,
        Lib.ObjectLiteral => FastNodeType.ObjectLiteral,
        Lib.ParenthesizedExpression parenthesized => ClassOf(parenthesized.Expression),
        Lib.FunctionExpression or Lib.ArrowFunctionExpression => FastNodeType.FunctionExpression,
        Lib.ClassExpression => FastNodeType.ClassStatement,
        Lib.NewExpression => FastNodeType.NewExpression,
        Lib.MetaProperty => FastNodeType.Meta,
        Lib.ImportCall => FastNodeType.ImportCall,
        Lib.UpdateExpression or Lib.UnaryExpression => FastNodeType.UnaryExpression,
        Lib.AwaitExpression => FastNodeType.AwaitExpression,
        Lib.YieldExpression => FastNodeType.YieldExpression,
        Lib.BinaryExpression or Lib.LogicalExpression or Lib.PrivateInExpression or Lib.AssignmentExpression => FastNodeType.BinaryExpression,
        Lib.ConditionalExpression => FastNodeType.ConditionalExpression,
        Lib.SequenceExpression => FastNodeType.SequenceExpression,
        Lib.SpreadElement => FastNodeType.SpreadElement,
        _ => FastNodeType.Node,
    };

    /// <summary>
    /// The shared tree's side of the join, made on the parse thread where the compiler holds the shared tree: its nodes
    /// in the bridge's order. Null when the diagnosis switch is <c>off</c>.
    /// </summary>
    internal static Order LibraryOrder(Lib.ProgramNode tree, in StringSpan code)
    {
        if (Mode == JoinMode.Off || tree == null)
            return null;

        var walk = new LibraryWalk();
        walk.Statements(tree.Body);
        return new Order(walk.Entries, code.Source ?? string.Empty, walk.Failure);
    }

    /// <summary>
    /// Pairs <paramref name="order"/> with <paramref name="program"/>, the bridged tree as the bridge built it, before
    /// the for-loop pass: the join, or null where the two orders differ anywhere (with the switch at <c>check</c>, a
    /// throw naming the first difference), where the switch is <c>off</c>, or where no order was made.
    /// </summary>
    internal static SharedJoin Pair(Order order, AstProgram program)
    {
        if (order == null || program == null || Mode == JoinMode.Off)
            return null;

        if (order.Failure != null)
            return Drop(order.Failure);

        var walk = new BridgedWalk();
        walk.Visit(program);
        var shared = order.Entries;
        var bridged = walk.Entries;
        if (shared.Count != bridged.Count)
        {
            return Drop("the shared tree's order lists " + shared.Count.ToString(CultureInfo.InvariantCulture)
                + " nodes and the compiler's tree's " + bridged.Count.ToString(CultureInfo.InvariantCulture));
        }

        var join = new SharedJoin(order.Source, shared.Count);
        for (var i = 0; i < shared.Count; i++)
        {
            var entry = shared[i];
            var (node, inHead) = bridged[i];
            if (node.Type != entry.Class || inHead != entry.InHead || !Anchored(entry.Node, node))
                return Drop(Describe(i, entry, node, inHead));

            if (entry.InHead)
                continue;

            if (!join.sharedOf.TryAdd(node, entry.Node) || !join.bridgedOf.TryAdd(entry.Node, node))
                return Drop(Describe(i, entry, node, inHead) + ", a node paired a second time");
        }

        return join;
    }

    // A name's pair: the same offset and name; a literal's or super's: the same offset; any other pair is anchored by
    // the leaves around it.
    private static bool Anchored(Lib.SyntaxNode shared, AstNode bridged) => bridged switch
    {
        AstIdentifier identifier => identifier.Start.Span.Offset == shared.Span.Offset
            && AnchorNameOf(shared) is { } name
            && identifier.Name.Equals(name),
        AstLiteral or AstSuper => bridged.Start.Span.Offset == shared.Span.Offset,
        _ => true,
    };

    private static string AnchorNameOf(Lib.SyntaxNode node) => node switch
    {
        Lib.Identifier identifier => identifier.Name,
        Lib.IdentifierName name => name.Name,
        Lib.BindingIdentifier binding => binding.Name,
        Lib.PrivateIdentifier @private => @private.Name,
        Lib.ThisExpression => "this",
        _ => null,
    };

    private static SharedJoin Drop(string difference)
    {
        if (Mode == JoinMode.Check)
            throw new InvalidOperationException("The shared tree and the compiler's tree are not paired (" + EnvironmentVariable + "=check): " + difference + ".");

        return null;
    }

    private static string Describe(int index, Entry shared, AstNode bridged, bool bridgedInHead)
        => "pair " + index.ToString(CultureInfo.InvariantCulture)
            + ": the shared tree's " + Enum.GetName(shared.Node.Kind)
            + " at " + shared.Node.Span.Offset.ToString(CultureInfo.InvariantCulture)
            + (shared.InHead ? " in a for-loop head" : string.Empty)
            + ", built as " + Enum.GetName(shared.Class)
            + ", against the compiler's " + Enum.GetName(bridged.Type)
            + " at " + (bridged.Start == null ? -1 : bridged.Start.Span.Offset).ToString(CultureInfo.InvariantCulture)
            + (bridgedInHead ? " in a for-loop head" : string.Empty);

    /// <summary>
    /// The shared tree's side, one routine per builder of the parser bridge (statements, expressions, keys, binding
    /// keys, binding patterns, cover patterns, parameters, arrow parameters, functions, methods, classes and their
    /// elements, template parts and the module parts), each listing, in that builder's order, exactly the nodes it
    /// builds an expression node from. It recurses on the parse thread, as the bridge does over the same tree.
    /// </summary>
    private sealed class LibraryWalk
    {
        internal readonly List<Entry> Entries = new();

        internal string Failure;

        // Above zero inside a for-loop head.
        private int head;

        private void Add(Lib.SyntaxNode node, FastNodeType type) => Entries.Add(new Entry(node, type, head > 0));

        private void Fail(Lib.SyntaxNode node)
            => Failure ??= "the shared tree holds " + (node == null ? "no node" : "a " + Enum.GetName(node.Kind))
                + " where the parser bridge builds none";

        internal void Statements(IReadOnlyList<Lib.Statement> statements)
        {
            if (statements == null)
                return;

            for (var i = 0; i < statements.Count; i++)
                Statement(statements[i]);
        }

        private void Statement(Lib.Statement statement)
        {
            switch (statement)
            {
                case Lib.BlockStatement block:
                    Statements(block.Body);
                    return;
                case Lib.EmptyStatement:
                case Lib.DebuggerStatement:
                    return;
                case Lib.ExpressionStatement expression:
                    Expression(expression.Expression);
                    return;
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration);
                    return;
                case Lib.FunctionDeclaration function:
                    Function(function.Function, function.Function);
                    return;
                case Lib.ClassDeclaration declaration:
                    Class(declaration.Class, declaration.Class);
                    return;
                case Lib.IfStatement @if:
                    Expression(@if.Test);
                    Statement(@if.Consequent);
                    if (@if.Alternate != null)
                        Statement(@if.Alternate);
                    return;
                case Lib.WhileStatement @while:
                    Expression(@while.Test);
                    Statement(@while.Body);
                    return;
                case Lib.DoWhileStatement doWhile:
                    Statement(doWhile.Body);
                    Expression(doWhile.Test);
                    return;
                case Lib.ForStatement @for:
                    head++;
                    ForInit(@for.Init);
                    Optional(@for.Test);
                    Optional(@for.Update);
                    head--;
                    Statement(@for.Body);
                    return;
                case Lib.ForInStatement forIn:
                    head++;
                    ForHead(forIn.Left);
                    head--;
                    Expression(forIn.Right);
                    Statement(forIn.Body);
                    return;
                case Lib.ForOfStatement forOf:
                    head++;
                    ForHead(forOf.Left);
                    head--;
                    Expression(forOf.Right);
                    Statement(forOf.Body);
                    return;
                case Lib.ContinueStatement @continue:
                    Label(@continue.Label);
                    return;
                case Lib.BreakStatement @break:
                    Label(@break.Label);
                    return;
                case Lib.ReturnStatement @return:
                    Optional(@return.Argument);
                    return;
                case Lib.ThrowStatement @throw:
                    Expression(@throw.Argument);
                    return;
                case Lib.TryStatement @try:
                    Try(@try);
                    return;
                case Lib.SwitchStatement @switch:
                    Expression(@switch.Discriminant);
                    for (var i = 0; i < @switch.Cases.Count; i++)
                    {
                        var @case = @switch.Cases[i];
                        Optional(@case.Test);
                        for (var j = 0; j < @case.Consequent.Count; j++)
                            Statement(@case.Consequent[j]);
                    }

                    return;
                case Lib.LabelledStatement labelled:
                    Statement(labelled.Body);
                    return;
                case Lib.WithStatement with:
                    Expression(with.Object);
                    Statement(with.Body);
                    return;
                case Lib.ImportDeclaration import:
                    Import(import);
                    return;
                case Lib.ExportNamedDeclaration export:
                    ExportNamed(export);
                    return;
                case Lib.ExportDefaultDeclaration export:
                    ExportDefault(export);
                    return;
                case Lib.ExportAllDeclaration export:
                    ExportAll(export);
                    return;
                default:
                    Fail(statement);
                    return;
            }
        }

        private void Declaration(Lib.VariableDeclaration declaration)
        {
            for (var i = 0; i < declaration.Declarations.Count; i++)
            {
                var declarator = declaration.Declarations[i];
                BindingPattern(declarator.Target);
                Optional(declarator.Initializer);
            }
        }

        private void ForInit(Lib.SyntaxNode init)
        {
            switch (init)
            {
                case null:
                    return;
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration);
                    return;
                case Lib.Expression expression:
                    Expression(expression);
                    return;
                default:
                    Fail(init);
                    return;
            }
        }

        private void ForHead(Lib.SyntaxNode left)
        {
            switch (left)
            {
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration);
                    return;
                case Lib.Pattern pattern:
                    CoverPattern(pattern);
                    return;
                case Lib.Expression expression:
                    Expression(expression);
                    return;
                default:
                    Fail(left);
                    return;
            }
        }

        private void Label(Lib.IdentifierName label)
        {
            if (label != null)
                Add(label, FastNodeType.Identifier);
        }

        private void Try(Lib.TryStatement @try)
        {
            Statements(@try.Block.Body);
            if (@try.Handler is { } clause)
            {
                if (clause.Parameter is Lib.BindingIdentifier identifier)
                    Add(identifier, FastNodeType.Identifier);
                else if (clause.Parameter != null)
                    BindingPattern(clause.Parameter);

                Statements(clause.Body.Body);
            }

            if (@try.Finalizer != null)
                Statements(@try.Finalizer.Body);
        }

        // ---- the module parts: a binding is a name, a source and an attribute's value a literal ----

        private void Import(Lib.ImportDeclaration import)
        {
            if (import.DefaultBinding != null)
                Add(import.DefaultBinding, FastNodeType.Identifier);
            if (import.NamespaceBinding != null)
                Add(import.NamespaceBinding, FastNodeType.Identifier);
            Add(import.Source, FastNodeType.Literal);
            Attributes(import.Attributes);
        }

        private void ExportNamed(Lib.ExportNamedDeclaration export)
        {
            switch (export.Declaration)
            {
                case null:
                    break;
                case Lib.VariableDeclaration declaration:
                    Declaration(declaration);
                    return;
                case Lib.FunctionDeclaration function:
                    Function(function.Function, function.Function);
                    return;
                case Lib.ClassDeclaration declaration:
                    Class(declaration.Class, declaration.Class);
                    return;
                default:
                    Fail(export.Declaration);
                    return;
            }

            if (export.Source == null)
                return;

            Add(export.Source, FastNodeType.Literal);
            Attributes(export.Attributes);
        }

        private void ExportDefault(Lib.ExportDefaultDeclaration export)
        {
            switch (export.Declaration)
            {
                case Lib.FunctionDeclaration function:
                    Function(function.Function, function.Function);
                    return;
                case Lib.ClassDeclaration declaration:
                    Class(declaration.Class, declaration.Class);
                    return;
                case Lib.Expression expression:
                    Expression(expression);
                    return;
                default:
                    Fail(export.Declaration);
                    return;
            }
        }

        private void ExportAll(Lib.ExportAllDeclaration export)
        {
            switch (export.Exported)
            {
                case null:
                    break;
                case Lib.StringLiteral name:
                    Add(name, FastNodeType.Literal);
                    break;
                case Lib.IdentifierName name:
                    Add(name, FastNodeType.Identifier);
                    break;
                default:
                    Fail(export.Exported);
                    return;
            }

            Add(export.Source, FastNodeType.Literal);
            Attributes(export.Attributes);
        }

        private void Attributes(IReadOnlyList<Lib.ImportAttribute> attributes)
        {
            if (attributes == null)
                return;

            for (var i = 0; i < attributes.Count; i++)
                Add(attributes[i].Value, FastNodeType.Literal);
        }

        // ---- expressions ----

        private void Optional(Lib.Expression expression)
        {
            if (expression != null)
                Expression(expression);
        }

        private void Expressions(IReadOnlyList<Lib.Expression> expressions)
        {
            for (var i = 0; i < expressions.Count; i++)
                Expression(expressions[i]);
        }

        private void Expression(Lib.Expression expression)
        {
            switch (expression)
            {
                case Lib.Identifier or Lib.ThisExpression:
                    Add(expression, FastNodeType.Identifier);
                    return;
                case Lib.SuperExpression:
                    Add(expression, FastNodeType.Super);
                    return;
                case Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral:
                    Add(expression, FastNodeType.Literal);
                    return;
                case Lib.TemplateLiteral template:
                    Add(expression, FastNodeType.TemplateExpression);
                    TemplateParts(template);
                    return;
                case Lib.TaggedTemplateExpression tagged:
                    Add(expression, FastNodeType.TaggedTemplateExpression);
                    Expression(tagged.Tag);
                    TemplateParts(tagged.Quasi);
                    return;
                case Lib.MemberExpression member:
                    Add(expression, FastNodeType.MemberExpression);
                    Expression(member.Object);
                    MemberProperty(member.Property);
                    return;
                case Lib.CallExpression call:
                    Add(expression, FastNodeType.CallExpression);
                    Expression(call.Callee);
                    Expressions(call.Arguments);
                    return;
                case Lib.ChainExpression chain:
                    Add(expression, FastNodeType.OptionalChain);
                    Expression(chain.Expression);
                    return;
                case Lib.ArrayLiteral array:
                    Add(expression, FastNodeType.ArrayExpression);
                    for (var i = 0; i < array.Elements.Count; i++)
                    {
                        if (array.Elements[i] != null)
                            Expression(array.Elements[i]);
                    }

                    return;
                case Lib.ObjectLiteral @object:
                    Add(expression, FastNodeType.ObjectLiteral);
                    for (var i = 0; i < @object.Properties.Count; i++)
                    {
                        switch (@object.Properties[i])
                        {
                            case Lib.SpreadElement spread:
                                Expression(spread);
                                break;
                            case Lib.PropertyDefinition definition:
                                Property(definition);
                                break;
                            default:
                                Fail(@object.Properties[i]);
                                break;
                        }
                    }

                    return;
                case Lib.ParenthesizedExpression parenthesized:
                    if (parenthesized.Expression is Lib.SequenceExpression parenthesizedSequence)
                    {
                        Add(parenthesizedSequence, FastNodeType.SequenceExpression);
                        Expressions(parenthesizedSequence.Expressions);
                    }
                    else
                    {
                        Expression(parenthesized.Expression);
                    }

                    return;
                case Lib.FunctionExpression function:
                    Function(function, function.Function);
                    return;
                case Lib.ArrowFunctionExpression arrow:
                    Arrow(arrow);
                    return;
                case Lib.ClassExpression @class:
                    Class(@class, @class.Class);
                    return;
                case Lib.NewExpression @new:
                    Add(expression, FastNodeType.NewExpression);
                    Expression(@new.Callee);
                    if (@new.HasArgumentList)
                        Expressions(@new.Arguments);
                    return;
                case Lib.MetaProperty meta:
                    Add(expression, FastNodeType.Meta);
                    Add(meta.Meta, FastNodeType.Identifier);
                    Add(meta.Property, FastNodeType.Identifier);
                    return;
                case Lib.ImportCall import:
                    Add(expression, FastNodeType.ImportCall);
                    Expression(import.Source);
                    Optional(import.Options);
                    return;
                case Lib.UpdateExpression update:
                    Add(expression, FastNodeType.UnaryExpression);
                    Expression(update.Operand);
                    return;
                case Lib.UnaryExpression unary:
                    Add(expression, FastNodeType.UnaryExpression);
                    Expression(unary.Operand);
                    return;
                case Lib.AwaitExpression @await:
                    Add(expression, FastNodeType.AwaitExpression);
                    Expression(@await.Argument);
                    return;
                case Lib.YieldExpression @yield:
                    Add(expression, FastNodeType.YieldExpression);
                    Optional(@yield.Argument);
                    return;
                case Lib.BinaryExpression binary:
                    Add(expression, FastNodeType.BinaryExpression);
                    Expression(binary.Left);
                    Expression(binary.Right);
                    return;
                case Lib.LogicalExpression logical:
                    Add(expression, FastNodeType.BinaryExpression);
                    Expression(logical.Left);
                    Expression(logical.Right);
                    return;
                case Lib.PrivateInExpression privateIn:
                    Add(expression, FastNodeType.BinaryExpression);
                    Add(privateIn.Name, FastNodeType.Identifier);
                    Expression(privateIn.Right);
                    return;
                case Lib.ConditionalExpression conditional:
                    Add(expression, FastNodeType.ConditionalExpression);
                    Expression(conditional.Test);
                    Expression(conditional.Consequent);
                    Expression(conditional.Alternate);
                    return;
                case Lib.AssignmentExpression assignment:
                    Add(expression, FastNodeType.BinaryExpression);
                    switch (assignment.Target)
                    {
                        case Lib.Pattern pattern:
                            CoverPattern(pattern);
                            break;
                        case Lib.Expression simple:
                            Expression(simple);
                            break;
                        default:
                            Fail(assignment.Target);
                            break;
                    }

                    Expression(assignment.Value);
                    return;
                case Lib.SequenceExpression sequence:
                    Add(expression, FastNodeType.SequenceExpression);
                    Expressions(sequence.Expressions);
                    return;
                case Lib.SpreadElement spread:
                    Add(expression, FastNodeType.SpreadElement);
                    Expression(spread.Argument);
                    return;
                default:
                    Fail(expression);
                    return;
            }
        }

        private void MemberProperty(Lib.SyntaxNode property)
        {
            switch (property)
            {
                case Lib.IdentifierName or Lib.PrivateIdentifier:
                    Add(property, FastNodeType.Identifier);
                    return;
                case Lib.Expression computed:
                    Expression(computed);
                    return;
                default:
                    Fail(property);
                    return;
            }
        }

        // Every piece a literal, each substitution between two pieces.
        private void TemplateParts(Lib.TemplateLiteral template)
        {
            var quasis = template.Quasis;
            for (var i = 0; i < quasis.Count; i++)
            {
                Add(quasis[i], FastNodeType.Literal);
                if (i < template.Expressions.Count)
                    Expression(template.Expressions[i]);
            }
        }

        // An object literal's entry: its key first, then its value; a shorthand's key stands for its value.
        private void Property(Lib.PropertyDefinition definition)
        {
            Key(definition.Key);
            switch (definition.PropertyKind)
            {
                case Lib.PropertyKind.Shorthand:
                    return;
                case Lib.PropertyKind.Init:
                    Expression(definition.Value);
                    return;
                default:
                    if (definition.Value is Lib.FunctionExpression method)
                        Method(method, method.Function);
                    else
                        Fail(definition.Value);
                    return;
            }
        }

        // A property's or a class element's name.
        private void Key(Lib.SyntaxNode key)
        {
            switch (key)
            {
                case Lib.IdentifierName or Lib.PrivateIdentifier:
                    Add(key, FastNodeType.Identifier);
                    return;
                case Lib.StringLiteral or Lib.NumericLiteral:
                    Add(key, FastNodeType.Literal);
                    return;
                case Lib.ComputedPropertyName computed:
                    Expression(computed.Expression);
                    return;
                default:
                    Fail(key);
                    return;
            }
        }

        // A binding property's name.
        private void BindingKey(Lib.SyntaxNode key)
        {
            switch (key)
            {
                case Lib.IdentifierName:
                    Add(key, FastNodeType.Identifier);
                    return;
                case Lib.StringLiteral or Lib.NumericLiteral:
                    Add(key, FastNodeType.Literal);
                    return;
                case Lib.ComputedPropertyName computed:
                    Expression(computed.Expression);
                    return;
                default:
                    Fail(key);
                    return;
            }
        }

        // A declaration's, a parameter's or a catch clause's binding pattern.
        private void BindingPattern(Lib.Pattern pattern)
        {
            switch (pattern)
            {
                case Lib.BindingIdentifier:
                    Add(pattern, FastNodeType.Identifier);
                    return;
                case Lib.AssignmentPattern assignment:
                    Add(pattern, FastNodeType.BinaryExpression);
                    BindingPattern(assignment.Target);
                    Expression(assignment.Initializer);
                    return;
                case Lib.RestElement rest:
                    Add(pattern, FastNodeType.SpreadElement);
                    BindingPattern(rest.Argument);
                    return;
                case Lib.ArrayPattern array:
                    Add(pattern, FastNodeType.ArrayPattern);
                    for (var i = 0; i < array.Elements.Count; i++)
                    {
                        if (array.Elements[i] != null)
                            BindingPattern(array.Elements[i]);
                    }

                    return;
                case Lib.ObjectPattern @object:
                    Add(pattern, FastNodeType.ObjectPattern);
                    for (var i = 0; i < @object.Properties.Count; i++)
                    {
                        switch (@object.Properties[i])
                        {
                            case Lib.RestElement rest:
                                BindingPattern(rest);
                                break;
                            case Lib.PatternProperty entry:
                                BindingKey(entry.Key);
                                if (!entry.IsShorthand)
                                    BindingPattern(entry.Value is Lib.AssignmentPattern valued ? valued.Target : entry.Value);
                                if (entry.Value is Lib.AssignmentPattern withInitializer)
                                    Expression(withInitializer.Initializer);
                                break;
                            default:
                                Fail(@object.Properties[i]);
                                break;
                        }
                    }

                    return;
                default:
                    Fail(pattern);
                    return;
            }
        }

        // An assignment's pattern, a for-in or for-of head's target or an arrow's parameter: the cover's shapes.
        private void CoverPattern(Lib.Pattern pattern)
        {
            switch (pattern)
            {
                case Lib.TargetPattern target:
                    Expression(target.Target);
                    return;
                case Lib.BindingIdentifier:
                    Add(pattern, FastNodeType.Identifier);
                    return;
                case Lib.AssignmentPattern assignment:
                    Add(pattern, FastNodeType.BinaryExpression);
                    CoverPattern(assignment.Target);
                    Expression(assignment.Initializer);
                    return;
                case Lib.RestElement rest:
                    Add(pattern, FastNodeType.SpreadElement);
                    CoverPattern(rest.Argument);
                    return;
                case Lib.ArrayPattern array:
                    Add(pattern, FastNodeType.ArrayPattern);
                    for (var i = 0; i < array.Elements.Count; i++)
                    {
                        if (array.Elements[i] != null)
                            CoverPattern(array.Elements[i]);
                    }

                    return;
                case Lib.ObjectPattern @object:
                    Add(pattern, FastNodeType.ObjectPattern);
                    for (var i = 0; i < @object.Properties.Count; i++)
                    {
                        switch (@object.Properties[i])
                        {
                            case Lib.RestElement rest:
                                CoverPattern(rest.Argument);
                                break;
                            case Lib.PatternProperty entry:
                                Key(entry.Key);
                                if (!entry.IsShorthand)
                                    CoverPattern(entry.Value is Lib.AssignmentPattern valued ? valued.Target : entry.Value);
                                if (entry.Value is Lib.AssignmentPattern withInitializer)
                                    Expression(withInitializer.Initializer);
                                break;
                            default:
                                Fail(@object.Properties[i]);
                                break;
                        }
                    }

                    return;
                default:
                    Fail(pattern);
                    return;
            }
        }

        // ---- functions and classes ----

        // A function declaration's or expression's function: the function node, its name, its parameters, its body.
        private void Function(Lib.SyntaxNode listed, Lib.FunctionNode function)
        {
            Add(listed, FastNodeType.FunctionExpression);
            if (function.Name != null)
                Add(function.Name, FastNodeType.Identifier);
            Parameters(function.Parameters);
            Statements(function.Body);
        }

        // A method's, getter's or setter's function: no name of its own.
        private void Method(Lib.SyntaxNode listed, Lib.FunctionNode function)
        {
            Add(listed, FastNodeType.FunctionExpression);
            Parameters(function.Parameters);
            Statements(function.Body);
        }

        private void Parameters(IReadOnlyList<Lib.Pattern> parameters)
        {
            for (var i = 0; i < parameters.Count; i++)
            {
                if (parameters[i] is Lib.AssignmentPattern assignment)
                {
                    BindingPattern(assignment.Target);
                    Expression(assignment.Initializer);
                }
                else
                {
                    BindingPattern(parameters[i]);
                }
            }
        }

        // An arrow function: its parameters the cover's shapes, its expression body or its statements.
        private void Arrow(Lib.ArrowFunctionExpression arrow)
        {
            var function = arrow.Function;
            Add(arrow, FastNodeType.FunctionExpression);
            for (var i = 0; i < function.Parameters.Count; i++)
            {
                if (function.Parameters[i] is Lib.AssignmentPattern assignment)
                {
                    CoverPattern(assignment.Target);
                    Expression(assignment.Initializer);
                }
                else
                {
                    CoverPattern(function.Parameters[i]);
                }
            }

            if (function.ExpressionBody != null)
                Expression(function.ExpressionBody);
            else
                Statements(function.Body);
        }

        // A class: its name, its heritage, then each element; its decorators are dropped, as the bridge drops them.
        private void Class(Lib.SyntaxNode listed, Lib.ClassNode @class)
        {
            Add(listed, FastNodeType.ClassStatement);
            if (@class.Name != null)
                Add(@class.Name, FastNodeType.Identifier);
            Optional(@class.Heritage);
            for (var i = 0; i < @class.Elements.Count; i++)
                Element(@class.Elements[i]);
        }

        private void Element(Lib.SyntaxNode element)
        {
            switch (element)
            {
                case Lib.MethodDefinition method:
                    Key(method.Key);
                    Method(method.Function, method.Function);
                    return;
                case Lib.FieldDefinition field:
                    Key(field.Key);
                    Optional(field.Value);
                    return;
                case Lib.StaticBlock block:
                    Add(block, FastNodeType.FunctionExpression);
                    Statements(block.Body);
                    return;
                default:
                    Fail(element);
                    return;
            }
        }
    }

    /// <summary>
    /// The bridged side: a read-only pre-order walk of the bridged tree as the bridge built it, in the form of the
    /// for-loop pass's own walk (an explicit visit of declarators, case tests and bodies, the catch parameter, an
    /// object pattern's key, value and initialiser, a meta property's names, labels and every other child, in the
    /// bridge's build order), listing each expression node once. It runs on the bridged visitor's base, whose stack
    /// guard alone segments a deep walk.
    /// </summary>
    private sealed class BridgedWalk : AstMapVisitor<bool>
    {
        internal readonly List<(AstNode Node, bool InHead)> Entries = new();

        // Above zero inside a for-loop head.
        private int head;

        private bool Listed(AstExpression node)
        {
            Entries.Add((node, head > 0));
            return true;
        }

        private void Walk(AstNode node)
        {
            if (node != null)
                Visit(node);
        }

        private void Walk<T>(IFastEnumerable<T> nodes)
            where T : AstNode
        {
            if (nodes == null)
                return;

            for (var i = 0; i < nodes.Count; i++)
                Walk(nodes[i]);
        }

        private void Head(AstNode node)
        {
            head++;
            Walk(node);
            head--;
        }

        private void Declarators(IFastEnumerable<VariableDeclarator> declarators)
        {
            if (declarators == null)
                return;

            for (var i = 0; i < declarators.Count; i++)
            {
                var declarator = declarators[i];
                Walk(declarator.Identifier);
                Walk(declarator.Init);
            }
        }

        private void Attributes(IFastEnumerable<(StringSpan key, AstLiteral value)> attributes)
        {
            if (attributes == null)
                return;

            for (var i = 0; i < attributes.Count; i++)
                Walk(attributes[i].value);
        }

        // ---- statements: walked, never listed ----

        protected override bool VisitProgram(AstProgram program)
        {
            Walk(program.Statements);
            return true;
        }

        protected override bool VisitBlock(AstBlock block)
        {
            Walk(block.Statements);
            return true;
        }

        protected override bool VisitExpressionStatement(AstExpressionStatement expressionStatement)
        {
            Walk(expressionStatement.Expression);
            return true;
        }

        protected override bool VisitVariableDeclaration(AstVariableDeclaration variableDeclaration)
        {
            Declarators(variableDeclaration.Declarators);
            return true;
        }

        protected override bool VisitIfStatement(AstIfStatement ifStatement)
        {
            Walk(ifStatement.Test);
            Walk(ifStatement.True);
            Walk(ifStatement.False);
            return true;
        }

        protected override bool VisitWhileStatement(AstWhileStatement whileStatement, string label = null)
        {
            Walk(whileStatement.Test);
            Walk(whileStatement.Body);
            return true;
        }

        protected override bool VisitDoWhileStatement(AstDoWhileStatement doWhileStatement, string label = null)
        {
            Walk(doWhileStatement.Body);
            Walk(doWhileStatement.Test);
            return true;
        }

        protected override bool VisitForStatement(AstForStatement forStatement, string label = null)
        {
            Head(forStatement.Init);
            Head(forStatement.Test);
            Head(forStatement.Update);
            Walk(forStatement.Body);
            return true;
        }

        protected override bool VisitForInStatement(AstForInStatement forInStatement, string label = null)
        {
            Head(forInStatement.Init);
            Walk(forInStatement.Target);
            Walk(forInStatement.Body);
            return true;
        }

        protected override bool VisitForOfStatement(AstForOfStatement forOfStatement, string label = null)
        {
            Head(forOfStatement.Init);
            Walk(forOfStatement.Target);
            Walk(forOfStatement.Body);
            return true;
        }

        protected override bool VisitContinueStatement(AstContinueStatement continueStatement)
        {
            Walk(continueStatement.Label);
            return true;
        }

        protected override bool VisitBreakStatement(AstBreakStatement breakStatement)
        {
            Walk(breakStatement.Label);
            return true;
        }

        protected override bool VisitReturnStatement(AstReturnStatement returnStatement)
        {
            Walk(returnStatement.Argument);
            return true;
        }

        protected override bool VisitThrowStatement(AstThrowStatement throwStatement)
        {
            Walk(throwStatement.Argument);
            return true;
        }

        protected override bool VisitTryStatement(AstTryStatement tryStatement)
        {
            Walk(tryStatement.Block);
            Walk(tryStatement.CatchParam);
            Walk(tryStatement.Catch);
            Walk(tryStatement.Finally);
            return true;
        }

        protected override bool VisitSwitchStatement(AstSwitchStatement switchStatement)
        {
            Walk(switchStatement.Target);
            var cases = switchStatement.Cases;
            for (var i = 0; i < cases.Count; i++)
            {
                Walk(cases[i].Test);
                Walk(cases[i].Statements);
            }

            return true;
        }

        protected override bool VisitLabeledStatement(AstLabeledStatement labeledStatement)
        {
            Walk(labeledStatement.Body);
            return true;
        }

        protected override bool VisitWithStatement(AstWithStatement withStatement)
        {
            Walk(withStatement.Object);
            Walk(withStatement.Body);
            return true;
        }

        protected override bool VisitDebuggerStatement(AstDebuggerStatement debuggerStatement) => true;

        protected override bool VisitImportStatement(AstImportStatement astImportStatement)
        {
            Walk(astImportStatement.Default);
            Walk(astImportStatement.All);
            Walk(astImportStatement.Source);
            Attributes(astImportStatement.Attributes);
            return true;
        }

        protected override bool VisitExportStatement(AstExportStatement astExportStatement)
        {
            Walk(astExportStatement.Declaration);
            Walk(astExportStatement.Source);
            Attributes(astExportStatement.Attributes);
            return true;
        }

        // A class's or an object literal's entry: its key, then its value where it is not the key itself.
        protected override bool VisitClassProperty(AstClassProperty property)
        {
            Walk(property.Key);
            if (!ReferenceEquals(property.Init, property.Key))
                Walk(property.Init);
            return true;
        }

        // ---- expressions: listed, then their children ----

        protected override bool VisitIdentifier(AstIdentifier identifier) => Listed(identifier);

        protected override bool VisitLiteral(AstLiteral literal) => Listed(literal);

        protected override bool VisitSuper(AstSuper super) => Listed(super);

        protected override bool VisitEmptyExpression(AstEmptyExpression emptyExpression) => true;

        protected override bool VisitMeta(AstMeta astMeta)
        {
            Listed(astMeta);
            Walk(astMeta.Identifier);
            Walk(astMeta.Property);
            return true;
        }

        protected override bool VisitTemplateExpression(AstTemplateExpression templateExpression)
        {
            Listed(templateExpression);
            Walk(templateExpression.Parts);
            return true;
        }

        protected override bool VisitTaggedTemplateExpression(AstTaggedTemplateExpression astTaggedTemplateExpression)
        {
            Listed(astTaggedTemplateExpression);
            Walk(astTaggedTemplateExpression.Tag);
            Walk(astTaggedTemplateExpression.Arguments);
            return true;
        }

        protected override bool VisitMemberExpression(AstMemberExpression memberExpression)
        {
            Listed(memberExpression);
            Walk(memberExpression.Object);
            Walk(memberExpression.Property);
            return true;
        }

        protected override bool VisitCallExpression(AstCallExpression callExpression)
        {
            Listed(callExpression);
            Walk(callExpression.Callee);
            Walk(callExpression.Arguments);
            return true;
        }

        protected override bool VisitOptionalChain(AstOptionalChain node)
        {
            Listed(node);
            Walk(node.Expression);
            return true;
        }

        protected override bool VisitArrayExpression(AstArrayExpression arrayExpression)
        {
            Listed(arrayExpression);
            Walk(arrayExpression.Elements);
            return true;
        }

        protected override bool VisitObjectLiteral(AstObjectLiteral objectLiteral)
        {
            Listed(objectLiteral);
            Walk(objectLiteral.Properties);
            return true;
        }

        protected override bool VisitFunctionExpression(AstFunctionExpression functionExpression)
        {
            Listed(functionExpression);
            Walk(functionExpression.Id);
            Declarators(functionExpression.Params);
            Walk(functionExpression.Body);
            return true;
        }

        protected override bool VisitClassStatement(AstClassExpression classStatement)
        {
            Listed(classStatement);
            Walk(classStatement.Identifier);
            Walk(classStatement.Base);
            Walk(classStatement.Members);
            return true;
        }

        protected override bool VisitNewExpression(AstNewExpression newExpression)
        {
            Listed(newExpression);
            Walk(newExpression.Callee);
            Walk(newExpression.Arguments);
            return true;
        }

        protected override bool VisitImportCall(AstImportCall node)
        {
            Listed(node);
            Walk(node.Source);
            Walk(node.Options);
            return true;
        }

        protected override bool VisitUnaryExpression(AstUnaryExpression unaryExpression)
        {
            Listed(unaryExpression);
            Walk(unaryExpression.Argument);
            return true;
        }

        protected override bool VisitAwaitExpression(AstAwaitExpression node)
        {
            Listed(node);
            Walk(node.Argument);
            return true;
        }

        protected override bool VisitYieldExpression(AstYieldExpression yieldExpression)
        {
            Listed(yieldExpression);
            Walk(yieldExpression.Argument);
            return true;
        }

        protected override bool VisitBinaryExpression(AstBinaryExpression binaryExpression)
        {
            Listed(binaryExpression);
            Walk(binaryExpression.Left);
            Walk(binaryExpression.Right);
            return true;
        }

        protected override bool VisitConditionalExpression(AstConditionalExpression conditionalExpression)
        {
            Listed(conditionalExpression);
            Walk(conditionalExpression.Test);
            Walk(conditionalExpression.True);
            Walk(conditionalExpression.False);
            return true;
        }

        protected override bool VisitSequenceExpression(AstSequenceExpression sequenceExpression)
        {
            Listed(sequenceExpression);
            Walk(sequenceExpression.Expressions);
            return true;
        }

        protected override bool VisitSpreadElement(AstSpreadElement spreadElement)
        {
            Listed(spreadElement);
            Walk(spreadElement.Argument);
            return true;
        }

        protected override bool VisitArrayPattern(AstArrayPattern arrayPattern)
        {
            Listed(arrayPattern);
            Walk(arrayPattern.Elements);
            return true;
        }

        // An entry's key, then its value where it is not the key itself (a shorthand, a binding rest), then its
        // initialiser; a cover pattern's rest has no key.
        protected override bool VisitObjectPattern(AstObjectPattern objectPattern)
        {
            Listed(objectPattern);
            var properties = objectPattern.Properties;
            for (var i = 0; i < properties.Count; i++)
            {
                var property = properties[i];
                Walk(property.Key);
                if (!ReferenceEquals(property.Value, property.Key))
                    Walk(property.Value);
                Walk(property.Init);
            }

            return true;
        }
    }
}
