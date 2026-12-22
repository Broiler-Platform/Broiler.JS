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

// Row SC1 (milestone SJL-15.5, commit 5b; answers 132a, 164a and 171a): blocks, the program's statement list, `switch`,
// `try` and variable declarations lowered from the shared library's tree. Each reads its statements, its names and its
// facts from the library's node and the model, and enters each child through the child's bridged node, as commit 5a's
// statements do. The bodies are the bridged visitors', given these, so each is written once.
partial class FastCompiler
{
    // One item of a statement list, in either tree: its bridged node, as the for-loop pass left it, and its position; or, for
    // an empty statement or an empty block the bridge holds in a list, that statement of the library's tree, with no node.
    private readonly struct ListItem
    {
        private readonly int line;
        private readonly int column;

        private ListItem(AstStatement node, Lib.Statement held, int line, int column)
        {
            Node = node;
            Held = held;
            this.line = line;
            this.column = column;
        }

        internal AstStatement Node { get; }

        internal Lib.Statement Held { get; }

        // A bridged item's position is its token's, read where a step is made; a library item's is its span's, which counts
        // lines as the bridge's tokens do (ECMA-262 clause 12.3, CR LF as one, from the parse's base offset).
        internal int Line => Held == null && line == 0 ? Node.Start.Start.Line : line;

        internal int Column => Held == null && line == 0 ? Node.Start.Start.Column : column;

        internal static ListItem Bridged(AstStatement node) => new(node, null, 0, 0);

        internal static ListItem Shared(AstStatement node, Lib.Statement statement) => new(node, null, statement.Span.Line, statement.Span.Column);

        internal static ListItem At(AstStatement node, int line, int column) => new(node, null, line, column);

        internal static ListItem HeldEmpty(Lib.Statement statement) => new(null, statement, statement.Span.Line, statement.Span.Column);
    }

    // A statement list in either tree: the items read from the library's tree, or the bridged list itself, read item by
    // item as it is enumerated, so that a list lowered from the bridged tree is not copied.
    private readonly struct ItemList
    {
        private readonly Sequence<ListItem> shared;
        private readonly IFastEnumerable<AstStatement> bridged;

        internal ItemList(Sequence<ListItem> shared) => this.shared = shared;

        internal ItemList(IFastEnumerable<AstStatement> bridged) => this.bridged = bridged;

        internal int Count => shared?.Count ?? bridged.Count;

        public Enumerator GetEnumerator() => new(shared, bridged);

        internal struct Enumerator
        {
            private readonly Sequence<ListItem> shared;
            private readonly IFastEnumerator<AstStatement> bridged;
            private int index;

            internal Enumerator(Sequence<ListItem> shared, IFastEnumerable<AstStatement> bridged)
            {
                this.shared = shared;
                this.bridged = shared == null ? bridged.GetFastEnumerator() : null;
                index = -1;
                Current = default;
            }

            public ListItem Current { get; private set; }

            public bool MoveNext()
            {
                if (shared != null)
                {
                    if (++index >= shared.Count)
                        return false;

                    Current = shared[index];
                    return true;
                }

                if (!bridged.MoveNext(out var statement))
                    return false;

                Current = ListItem.Bridged(statement);
                return true;
            }
        }
    }

    private static ItemList ItemsOf(IFastEnumerable<AstStatement> statements) => new(statements);

    // The items of a block's or the program's list, read from the library's tree by the bridge's own rule (its
    // StatementList): an empty statement or an empty block is dropped, but the first one while the directive prologue is
    // open is held, and kept where a literal's expression statement follows it. A case's list keeps every statement.
    private ItemList ItemsOf(IReadOnlyList<Lib.Statement> body, IFastEnumerable<AstStatement> bridged, bool keepsEvery = false)
    {
        var items = new Sequence<ListItem>(body.Count);
        Lib.Statement held = null;
        var prologuePossible = !keepsEvery;
        foreach (var statement in body)
        {
            if (keepsEvery)
            {
                items.Add(IsElidable(statement) ? ListItem.HeldEmpty(statement) : ItemOf(statement));
                continue;
            }

            if ((!prologuePossible || held != null) && statement is Lib.EmptyStatement or Lib.BlockStatement { Body.Count: 0 })
                continue;

            var isElidable = IsElidable(statement);
            if (!prologuePossible)
            {
                if (!isElidable)
                    items.Add(ItemOf(statement));
                continue;
            }

            if (isElidable)
            {
                held ??= statement;
                continue;
            }

            if (statement is Lib.ExpressionStatement { Expression: var expression }
                && WithoutParentheses(expression) is Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral)
            {
                if (held != null)
                {
                    items.Add(ListItem.HeldEmpty(held));
                    held = null;
                    prologuePossible = false;
                }

                items.Add(ItemOf(statement));
                continue;
            }

            held = null;
            prologuePossible = false;
            items.Add(ItemOf(statement));
        }

        if (SharedJoin.IsChecking)
            CheckSameItems(items, bridged);

        return new ItemList(items);
    }

    // A statement the bridge builds as nothing: an empty statement, or a block whose statements are all such.
    internal static bool IsElidable(Lib.Statement statement)
    {
        if (statement is Lib.EmptyStatement)
            return true;

        if (statement is not Lib.BlockStatement block)
            return false;

        foreach (var item in block.Body)
        {
            if (!IsElidable(item))
                return false;
        }

        return true;
    }

    // A list item's bridged node: the statement the bridge built, or what the for-loop pass put in its place.
    private ListItem ItemOf(Lib.Statement statement)
    {
        var node = StatementPartnerOf(statement);
        if (forLoopRecord != null && forLoopRecord.ReplacedStatements.TryGetValue(node, out var replacement))
            node = replacement;

        // A decorated class declaration's position is its first token's after its last decorator (commit 6b).
        if (statement is Lib.ClassDeclaration { Class: { Decorators.Count: > 0 } @class })
        {
            var (_, line, column) = StartOf(@class.Span, @class.Decorators);
            return ListItem.At(node, line, column);
        }

        return ListItem.Shared(node, statement);
    }

    // A held empty statement lowers as the bridged one does: an empty statement as an expression statement of nothing, an
    // empty block to nothing.
    private BExpression LowerHeld(Lib.Statement statement)
        => statement is Lib.EmptyStatement ? LowerEmptyStatement() : BExpression.Empty;

    private BExpression LowerBlock(Lib.BlockStatement statement, AstBlock bridged)
    {
        var items = ItemsOf(statement.Body, bridged.Statements);
        if (items.Count == 0)
            return BExpression.Empty;

        // A block the join pairs is no function's body, no block the for-loop pass built and none it rebuilt, so its
        // declarations are its Block scope's.
        var offset = statement.Span.Offset;
        var lexicalBindings = NamesAt(scopeDeclarations?.BlockLexicalNames, offset);
        var blockFunctionNames = NamesAt(scopeDeclarations?.BlockFunctionNames, offset);
        if (SharedJoin.IsChecking)
        {
            if (offset != bridged.Start.Span.Offset
                || !ReferenceEquals(BlockDeclarationsAt(offset), DeclarationsOf(bridged, scope.Top.Function))
                || !lexicalBindings.SetEquals(CollectTopLevelLexicalBindings(bridged.Statements))
                || !blockFunctionNames.SetEquals(CollectBlockFunctionDeclarationNames(bridged.Statements)))
            {
                throw Differs(statement);
            }
        }

        return Block(bridged, items, BlockDeclarationsAt(offset), lexicalBindings, blockFunctionNames, statement.Body);
    }

    private BExpression LowerSwitch(Lib.SwitchStatement statement, AstSwitchStatement bridged)
    {
        var cases = new Sequence<CaseUse>(statement.Cases.Count);
        var bridgedCases = bridged.Cases.GetFastEnumerator();
        foreach (var @case in statement.Cases)
        {
            bridgedCases.MoveNext(out var bridgedCase);
            var test = @case.Test == null ? null : CaseTestOf(@case.Test);
            if (SharedJoin.IsChecking && (test == null ? bridgedCase.Test != null : test != CaseTestOf(bridgedCase.Test)))
                throw Differs(statement);

            cases.Add(new CaseUse(test, ItemsOf(@case.Consequent, bridgedCase.Statements, keepsEvery: true), FunctionNamesOf(@case.Consequent), null, @case.Consequent));
        }

        var offset = statement.Span.Offset;
        var lexicalBindings = NamesAt(scopeDeclarations?.SwitchLexicalNames, offset);
        if (SharedJoin.IsChecking)
        {
            if (offset != bridged.Start.Span.Offset
                || statement.Span.Line != bridged.Start.Start.Line
                || !lexicalBindings.SetEquals(CollectSwitchLexicalBindings(bridged.Cases)))
            {
                throw Differs(statement);
            }

            var bridgedEn = bridged.Cases.GetFastEnumerator();
            foreach (var @case in cases)
            {
                bridgedEn.MoveNext(out var bridgedCase);
                if (!SameOrder(@case.FunctionNames, CollectBlockFunctionDeclarationNames(bridgedCase.Statements)))
                    throw Differs(statement);
            }
        }

        return Switch(PartnerOf(statement.Discriminant), cases, lexicalBindings, SwitchDeclarationsAt(offset), statement.Span.Line);
    }

    // A case's test as the dispatch reads it, from the library's node; the bridged node's for any other expression.
    private CaseTest CaseTestOf(Lib.Expression test)
    {
        test = WithoutParentheses(test);
        switch (test)
        {
            case Lib.UnaryExpression { Operator: Lib.UnaryOperator.Plus or Lib.UnaryOperator.Minus } unary
                when WithoutParentheses(unary.Operand) is Lib.NumericLiteral number && IsNumber(number):
                return new CaseTest(CaseTestKind.Number, PartnerOf(test), number.Value,
                    unary.Operator == Lib.UnaryOperator.Minus ? -number.Value : number.Value, null);
            case Lib.StringLiteral @string:
                return new CaseTest(CaseTestKind.String, PartnerOf(test), 0, 0, @string.Value);
            case Lib.NumericLiteral number when IsNumber(number):
                return new CaseTest(CaseTestKind.Number, PartnerOf(test), number.Value, number.Value, null);
            case Lib.BooleanLiteral boolean:
                return new CaseTest(boolean.Value ? CaseTestKind.True : CaseTestKind.False, PartnerOf(test), 0, 0, null);
            default:
                return new CaseTest(CaseTestKind.Expression, PartnerOf(test), 0, 0, null);
        }
    }

    // A numeric literal that is a Number, not a BigInt nor one with the decimal suffix.
    internal static bool IsNumber(Lib.NumericLiteral number)
        => (number.Flags & (Lib.NumericLiteralFlags.BigInt | Lib.NumericLiteralFlags.DecimalSuffix)) == 0;

    // The names of the functions a list declares, labelled or not, in the order it declares them, as
    // CollectBlockFunctionDeclarationNames reads them from the bridged statements.
    private static HashSet<string> FunctionNamesOf(IReadOnlyList<Lib.Statement> statements)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var statement in statements)
        {
            var current = statement;
            while (current is Lib.LabelledStatement labelled)
                current = labelled.Body;

            if (current is Lib.FunctionDeclaration { Function.Name: { } name })
                names.Add(name.Name);
        }

        return names;
    }

    // As DeclaresPlainFunction of the bridged statements: whether one of a list's own function declarations, labelled or
    // not, is a plain function (not a generator, not async; the model's facts) named `name`.
    private bool DeclaresPlainFunction(IReadOnlyList<Lib.Statement> statements, in StringSpan name)
    {
        foreach (var statement in statements)
        {
            var current = statement;
            while (current is Lib.LabelledStatement labelled)
                current = labelled.Body;

            if (current is Lib.FunctionDeclaration { Function: { Name: { } functionName } function }
                && name.Equals(functionName.Name)
                && FunctionFactsAt(function.Span.Offset) is { IsGenerator: false, IsAsync: false })
                return true;
        }

        return false;
    }

    private BExpression LowerTry(Lib.TryStatement statement)
    {
        var handler = statement.Handler;
        NameUse? catchName = null;
        PatternUse? catchPattern = null;
        switch (handler?.Parameter)
        {
            case Lib.BindingIdentifier identifier:
                catchName = BindingNameOf(identifier);
                break;
            case Lib.ArrayPattern or Lib.ObjectPattern:
                catchPattern = SharedPatternOf(handler.Parameter, PatternPartnerOf(handler.Parameter));
                break;
        }

        return Try(new TryUse(StatementPartnerOf(statement.Block), handler != null, catchName, catchPattern,
            handler == null ? null : StatementPartnerOf(handler.Body), statement.Finalizer == null ? null : StatementPartnerOf(statement.Finalizer)));
    }

    private BExpression LowerVariableDeclaration(Lib.VariableDeclaration statement)
    {
        var (kind, dispose, async) = statement.DeclarationKind switch
        {
            Lib.DeclarationKind.Let => (FastVariableKind.Let, false, false),
            Lib.DeclarationKind.Const => (FastVariableKind.Const, false, false),
            Lib.DeclarationKind.Using => (FastVariableKind.Const, true, false),
            Lib.DeclarationKind.AwaitUsing => (FastVariableKind.Const, true, true),
            _ => (FastVariableKind.Var, false, false),
        };

        var declarators = new Sequence<DeclaratorUse>(statement.Declarations.Count);
        foreach (var declarator in statement.Declarations)
        {
            var init = declarator.Initializer == null ? null : PartnerOf(declarator.Initializer);
            declarators.Add(declarator.Target is Lib.BindingIdentifier identifier
                ? new DeclaratorUse(BindingNameOf(identifier), null, init)
                : new DeclaratorUse(null, SharedPatternOf(declarator.Target, PatternPartnerOf(declarator.Target)), init));
        }

        return VariableDeclaration(kind, dispose, async, declarators);
    }

    // A binding name as the bridged tree holds it: the source's span where the source spells it so, the cooked name where
    // it is escaped.
    private NameUse BindingNameOf(Lib.BindingIdentifier identifier)
        => new(identifier.Span.Offset, identifier.IsEscaped ? new StringSpan(identifier.Name) : Written(identifier));

    // The bridged node of a binding pattern, which the destructuring engine still reads.
    private AstExpression PatternPartnerOf(Lib.Pattern pattern)
        => (AstExpression)sharedJoin.BridgedOf(pattern)
            ?? throw new InvalidOperationException("The join holds a statement and not its binding pattern of the kind " + pattern.Kind + ".");

    // In the join's check mode: the items read from the library's tree are the bridged list's, each where the list holds
    // it and at its token's position, and a held one is an empty statement or an empty block there.
    private static void CheckSameItems(Sequence<ListItem> items, IFastEnumerable<AstStatement> bridged)
    {
        if (items.Count != bridged.Count)
            throw new InvalidOperationException("A statement list read from the shared tree holds " + items.Count + " items and its bridged list " + bridged.Count + ".");

        var en = bridged.GetFastEnumerator();
        foreach (var item in items)
        {
            en.MoveNext(out var statement);
            if (item.Node == null)
            {
                if (statement is not (AstBlock { Statements.Count: 0 } or AstExpressionStatement { Expression: AstEmptyExpression }))
                    throw new InvalidOperationException("A statement list read from the shared tree holds an empty statement where its bridged list does not.");
                continue;
            }

            if (!ReferenceEquals(item.Node, statement) || item.Line != statement.Start.Start.Line || item.Column != statement.Start.Start.Column)
                throw new InvalidOperationException("A statement list read from the shared tree meets an item or a position its bridged list does not hold.");
        }
    }

    // Whether two name sets hold the same names in the same order, as the switch makes its function bindings in that order.
    private static bool SameOrder(HashSet<string> names, HashSet<string> others)
    {
        if (names.Count != others.Count)
            return false;

        using var en = others.GetEnumerator();
        foreach (var name in names)
        {
            en.MoveNext();
            if (!string.Equals(name, en.Current, StringComparison.Ordinal))
                return false;
        }

        return true;
    }
}
