using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5b; answers 132a, 164a and 171a): blocks, the program's statement list, `switch`,
// `try` and variable declarations lowered from the shared library's tree. Each reads its statements, its names and its
// facts from the library's node and the model.
partial class FastCompiler
{
    // One item of a statement list: a statement, or one a loop's plan adds, which is lowered here; and its position.
    private readonly record struct ListItem(Lib.Statement Statement, Func<BExpression> Made, int Line, int Column)
    {
        internal static ListItem MadeAt(in Lib.SourceSpan span, Func<BExpression> lower) => new(null, lower, span.Line, span.Column);
    }

    private BExpression VisitItem(in ListItem item) => item.Made != null ? item.Made() : Visit(item.Statement);

    // The items of a block's or the program's list: an empty statement or an empty block is dropped, but the first one while the directive prologue is
    // open is held, and kept where a literal's expression statement follows it. A case's list keeps every statement.
    private Sequence<ListItem> ItemsOf(IReadOnlyList<Lib.Statement> body, bool keepsEvery = false)
    {
        var items = new Sequence<ListItem>(body.Count);
        Lib.Statement held = null;
        var prologuePossible = !keepsEvery;
        foreach (var statement in body)
        {
            if (keepsEvery)
            {
                items.Add(ItemOf(statement));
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
                    items.Add(ItemOf(held));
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

        return items;
    }

    // A statement the lowering makes nothing of: an empty statement, or a block whose statements are all such.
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

    // A list's item and its position.
    private ListItem ItemOf(Lib.Statement statement)
    {
        // A decorated class declaration's position is its first token's after its last decorator (commit 6b).
        if (statement is Lib.ClassDeclaration { Class: { Decorators.Count: > 0 } @class })
        {
            var (_, line, column) = StartOf(@class.Span, @class.Decorators);
            return new ListItem(statement, null, line, column);
        }

        return new ListItem(statement, null, statement.Span.Line, statement.Span.Column);
    }

    private BExpression LowerBlock(Lib.BlockStatement statement)
    {
        var items = ItemsOf(statement.Body);
        if (items.Count == 0)
            return BExpression.Empty;

        // The block's declarations are its Block scope's.
        var offset = statement.Span.Offset;
        return Block(false, items, BlockDeclarationsAt(offset), NamesAt(scopeDeclarations?.BlockLexicalNames, offset),
            NamesAt(scopeDeclarations?.BlockFunctionNames, offset), statement.Body);
    }

    private BExpression LowerSwitch(Lib.SwitchStatement statement)
    {
        var cases = new Sequence<CaseUse>(statement.Cases.Count);
        foreach (var @case in statement.Cases)
            cases.Add(new CaseUse(@case.Test == null ? null : CaseTestOf(@case.Test), ItemsOf(@case.Consequent, keepsEvery: true), FunctionNamesOf(@case.Consequent), @case.Consequent));

        var offset = statement.Span.Offset;
        return Switch(statement.Discriminant, cases, NamesAt(scopeDeclarations?.SwitchLexicalNames, offset), SwitchDeclarationsAt(offset), statement.Span.Line);
    }

    // A case's test as the dispatch reads it.
    private CaseTest CaseTestOf(Lib.Expression test)
    {
        test = WithoutParentheses(test);
        switch (test)
        {
            case Lib.UnaryExpression { Operator: Lib.UnaryOperator.Plus or Lib.UnaryOperator.Minus } unary
                when WithoutParentheses(unary.Operand) is Lib.NumericLiteral number && IsNumber(number):
                return new CaseTest(CaseTestKind.Number, test, number.Value,
                    unary.Operator == Lib.UnaryOperator.Minus ? -number.Value : number.Value, null);
            case Lib.StringLiteral @string:
                return new CaseTest(CaseTestKind.String, test, 0, 0, @string.Value);
            case Lib.NumericLiteral number when IsNumber(number):
                return new CaseTest(CaseTestKind.Number, test, number.Value, number.Value, null);
            case Lib.BooleanLiteral boolean:
                return new CaseTest(boolean.Value ? CaseTestKind.True : CaseTestKind.False, test, 0, 0, null);
            default:
                return new CaseTest(CaseTestKind.Expression, test, 0, 0, null);
        }
    }

    // A numeric literal that is a Number, not a BigInt nor one with the decimal suffix.
    internal static bool IsNumber(Lib.NumericLiteral number)
        => (number.Flags & (Lib.NumericLiteralFlags.BigInt | Lib.NumericLiteralFlags.DecimalSuffix)) == 0;

    // The names of the functions a list declares, labelled or not, in the order it declares them.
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

    // Whether one of a list's own function declarations, labelled or
    // not, is a plain function (not a generator, not async; the model's facts) named `name`: the only kind Annex B gives a
    // binding outside the block.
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
                catchPattern = PatternOf(handler.Parameter, isBinding: true);
                break;
        }

        return Try(new TryUse(() => Visit(statement.Block), catchName, catchPattern, handler == null ? null : () => Visit(handler.Body),
            statement.Finalizer == null ? null : () => Visit(statement.Finalizer)));
    }

    private BExpression LowerVariableDeclaration(Lib.VariableDeclaration statement)
    {
        var (kind, dispose, async) = KindOf(statement);
        var declarators = new Sequence<DeclaratorUse>(statement.Declarations.Count);
        foreach (var declarator in statement.Declarations)
            declarators.Add(DeclaratorUseOf(declarator));

        return VariableDeclaration(kind, dispose, async, declarators);
    }

    private static (FastVariableKind Kind, bool Dispose, bool Async) KindOf(Lib.VariableDeclaration declaration) => declaration.DeclarationKind switch
    {
        Lib.DeclarationKind.Let => (FastVariableKind.Let, false, false),
        Lib.DeclarationKind.Const => (FastVariableKind.Const, false, false),
        Lib.DeclarationKind.Using => (FastVariableKind.Const, true, false),
        Lib.DeclarationKind.AwaitUsing => (FastVariableKind.Const, true, true),
        _ => (FastVariableKind.Var, false, false),
    };

    private DeclaratorUse DeclaratorUseOf(Lib.VariableDeclarator declarator)
        => declarator.Target is Lib.BindingIdentifier identifier
            ? new DeclaratorUse(BindingNameOf(identifier), null, NumericUse.Of(declarator.Initializer))
            : new DeclaratorUse(null, PatternOf(declarator.Target, isBinding: true), NumericUse.Of(declarator.Initializer));

    // A binding name: the source's span where the source spells it so, the cooked name where
    // it is escaped.
    private NameUse BindingNameOf(Lib.BindingIdentifier identifier)
        => new(identifier.Span.Offset, identifier.IsEscaped ? new StringSpan(identifier.Name) : Written(identifier));
}
