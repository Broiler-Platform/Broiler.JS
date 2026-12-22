using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using System.Collections.Generic;
using System;
using System.Globalization;
using System.Linq;
using Lib = Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    class SwitchInfo(FastPool.Scope scope)
    {
        public Sequence<BExpression> Tests = [];
        public Sequence<BExpression> Body;
        public readonly BLabelTarget Label = BExpression.Label("case-start");
    }

    protected override BExpression VisitSwitchStatement(AstSwitchStatement switchStatement)
    {
        if (TryLowerShared(switchStatement, out var lowered))
            return lowered;

        var cases = new Sequence<CaseUse>(switchStatement.Cases.Count);
        var casesEn = switchStatement.Cases.GetFastEnumerator();
        while (casesEn.MoveNext(out var c))
            cases.Add(new CaseUse(c.Test == null ? null : CaseTestOf(c.Test), ItemsOf(c.Statements), CollectBlockFunctionDeclarationNames(c.Statements), c.Statements, null));

        // Rows DE1 and SC1 (commit 3d): the switch's declarations are the model's Switch scope's; a switch the for-loop pass
        // rebuilt has none, as before.
        return Switch(switchStatement.Target, cases, CollectSwitchLexicalBindings(switchStatement.Cases),
            IsRebuiltByForLoopPass(switchStatement) ? Sequence<StringSpan>.Empty : SwitchDeclarationsAt(switchStatement.Start.Span.Offset),
            switchStatement.Start.Start.Line);
    }

    // Row SC1 (commit 5b): one case of a switch, in either tree: its test, unvisited (null for `default`), its items, the
    // names of the functions it declares, in the order its statements declare them, and its statements, from which
    // DeclaresPlainFunction reads, as bridged nodes or as the library's nodes.
    private sealed record CaseUse(CaseTest Test, ItemList Items, HashSet<string> FunctionNames,
        IFastEnumerable<AstStatement> Statements, IReadOnlyList<Lib.Statement> SharedStatements);

    // Row SC1 (commit 5b): what a case's test is, as the dispatch reads it: a number or a string written as a literal (a
    // number with a sign too), `true`, `false`, or any other expression, lowered as one.
    private enum CaseTestKind
    {
        Expression,
        Number,
        String,
        True,
        False,
    }

    // The number is the literal's own value, before a minus sign, which IsInteger reads, and Value after it.
    private sealed record CaseTest(CaseTestKind Kind, AstExpression Expression, double Literal, double Value, string Text);

    private static CaseTest CaseTestOf(AstExpression test)
    {
        switch (test.Type)
        {
            case FastNodeType.UnaryExpression:
                var unary = test as AstUnaryExpression;
                if (unary.Operator is UnaryOperator.Plus or UnaryOperator.Minus
                    && unary.Argument.Type == FastNodeType.Literal
                    && unary.Argument is AstLiteral { TokenType: TokenTypes.Number } l)
                {
                    var n = l.NumericValue;
                    return new CaseTest(CaseTestKind.Number, test, n, unary.Operator == UnaryOperator.Minus ? -n : n, null);
                }

                return new CaseTest(CaseTestKind.Expression, test, 0, 0, null);

            case FastNodeType.Literal:
                var literal = test as AstLiteral;
                return literal.TokenType switch
                {
                    TokenTypes.String => new CaseTest(CaseTestKind.String, test, 0, 0, literal.StringValue),
                    TokenTypes.Number => new CaseTest(CaseTestKind.Number, test, literal.NumericValue, literal.NumericValue, null),
                    TokenTypes.True => new CaseTest(CaseTestKind.True, test, 0, 0, null),
                    TokenTypes.False => new CaseTest(CaseTestKind.False, test, 0, 0, null),
                    // null / bigint / regexp / etc. literal case: evaluate it and compare via strict-equals like a general
                    // expression case.
                    _ => new CaseTest(CaseTestKind.Expression, test, 0, 0, null),
                };

            default:
                return new CaseTest(CaseTestKind.Expression, test, 0, 0, null);
        }
    }

    // Row SC1 (commit 5b): the body of both paths, given the discriminant as a bridged node, the cases, the names the
    // switch's let, const, using and class declarations bind, its declarations and its line.
    private BExpression Switch(AstExpression switchTarget, Sequence<CaseUse> switchCases, HashSet<string> lexicalBindings,
        IFastEnumerable<StringSpan> hoistingScope, int line)
    {
        bool allStrings = true;
        bool allNumbers = true;
        bool allIntegers = true;

        // The discriminant Expression is evaluated in the enclosing environment,
        // BEFORE the CaseBlock's lexical environment is entered (spec
        // sec-switch-statement-runtime-semantics-evaluation steps 1–6). Compile it
        // now, while the switch's own block scope (with its `let`/`const`/class
        // bindings) is not yet on the stack, so e.g.
        // `switch (f = () => x, null) { case …: let x; }` captures the OUTER `x`.
        var discriminant = VisitExpression(switchTarget);

        var switchLexicalScope = scope.Push(new FastFunctionScope(scope.Top));
        CreateSwitchFunctionBindings(switchCases, switchLexicalScope);
        if (hoistingScope != null)
        {
            var hoisted = hoistingScope.GetFastEnumerator();
            while (hoisted.MoveNext(out var name))
            {
                // Made above: a case's function declaration.
                if (switchLexicalScope.TryGetOwnVariable(name, out _))
                    continue;

                var isLexical = lexicalBindings.Contains(name.Value);
                var variable = switchLexicalScope.CreateVariable(name, null, true, initialize: isLexical == false);
                variable.IsLexical = isLexical;
            }
        }

        var switchPoolScope = pool.NewScope();

        try
        {
            Sequence<BExpression> defBody = null;
            // Textual position of the `default` clause among the closed `cases`,
            // so its body can be emitted at its original position in the
            // fall-through sequence even when it is not the last clause.
            int defaultInsertIndex = -1;
            var @break = BExpression.Label();
            var completionVar = BExpression.Variable(typeof(JSValue), "#cv");
            var outerCompletionVars = GetCompletionVariables();
            var ls = new LoopScope(@break, null, true) { CompletionVariable = completionVar };
            var cases = new Sequence<SwitchInfo>(switchCases.Count + 2);
            using var completion = completionScopes.Push(completionVar);
            using var bt = scope.Top.Loop.Push(ls);
            SwitchInfo lastCase = new(switchPoolScope);
            foreach (var c in switchCases)
            {
                var body = new Sequence<BExpression>(c.Items.Count);

                // A case's statements track their own values, as a block's do; the compiled
                // value of one is not its completion value (see TrackCompletion). A function
                // declaration, labelled or not, is compiled as a block's is: its function is
                // in the switch's binding from the switch's entry (#912), and the statement
                // copies that binding to the Annex B one where it stands (B.3.2.1), which an
                // entry at another case never does.
                foreach (var item in c.Items)
                    body.Add(item.Node == null ? LowerHeld(item.Held) : VisitStatement(item.Node));

                if (c.Test == null)
                {
                    defBody = body;
                    defaultInsertIndex = cases.Count;
                    lastCase = new SwitchInfo(switchPoolScope);

                    continue;
                }

                // The dispatch reads the case's test as it was written (CaseTest), and lowers any other expression.
                BExpression test;
                switch (c.Test.Kind)
                {
                    case CaseTestKind.Number:
                        // Answer 179a (commit 5e): a number case closes the strings' dispatch, as a string case closes the
                        // numbers'. It did not, so a switch with a number case and a string case took the strings' and
                        // its number failed to convert ("Specified method is not supported"): the switch did not compile.
                        allStrings = false;
                        if ((c.Test.Literal % 1) != 0)
                            allIntegers = false;

                        test = BExpression.Constant(c.Test.Value);
                        break;

                    case CaseTestKind.String:
                        allNumbers = false;
                        test = BExpression.Constant(c.Test.Text);
                        break;

                    case CaseTestKind.True:
                    case CaseTestKind.False:
                        allNumbers = false;
                        allStrings = false;
                        allIntegers = false;
                        test = c.Test.Kind == CaseTestKind.True ? JSBooleanBuilder.True : JSBooleanBuilder.False;
                        break;

                    default:
                        test = VisitExpression(c.Test.Expression);
                        allNumbers = false;
                        allStrings = false;
                        allIntegers = false;
                        break;
                }

                lastCase.Tests.Add(test);

                if (body.Count > 0)
                {
                    cases.Add(lastCase);
                    body.Insert(0, BExpression.Label(lastCase.Label));
                    lastCase.Body = body;
                    lastCase = new SwitchInfo(switchPoolScope);
                }
            }

            if (lastCase.Tests.Any())
            {
                lastCase.Body =
                [
                    BExpression.Label(lastCase.Label),
                    BExpression.Empty
                ];
                cases.Add(lastCase);
            }

            System.Reflection.MethodInfo equalsMethod = null;

            foreach (var @case in cases)
            {
                if (allNumbers)
                {
                    if (allIntegers)
                    {
                        @case.Tests = @case.Tests.ConvertToInteger(switchPoolScope);
                    }
                    else
                    {
                        // convert every case to double..
                        @case.Tests = @case.Tests.ConvertToNumber(switchPoolScope);
                    }
                }
                else
                {
                    if (allStrings)
                    {
                        // force everything to string if it isn't
                        @case.Tests = @case.Tests.ConvertToString(switchPoolScope);
                    }
                    else
                    {
                        @case.Tests = @case.Tests.ConvertToJSValue(switchPoolScope);
                        // SwitchStatement uses the Strict Equality Comparison (===),
                        // so e.g. `case null` must not match an `undefined`
                        // discriminant.
                        equalsMethod = JSValueBuilder.StaticStrictEquals;
                    }
                }
            }

            var lastLine = line;

            // The switch is lowered into (1) a dispatch that jumps to the matching
            // clause's label and (2) the clause bodies emitted in TEXTUAL order as
            // sequential statements. The native BExpression.Switch is used purely
            // as the dispatcher: every arm — and the default arm — is a plain Goto,
            // so the dispatch is void and stack-neutral. Fall-through is then just
            // ordinary sequencing, which makes a non-last `default:` clause fall
            // through into the following clause for free.
            BLabelTarget defLabel = defBody != null
                ? BExpression.Label(string.Create(CultureInfo.InvariantCulture, $"default-start-{lastLine}"))
                : null;

            BExpression NoMatch() => BExpression.Goto(defLabel ?? @break);

            BExpression DispatchSwitch(BExpression target) =>
                BExpression.Switch(target, NoMatch(), equalsMethod,
                    [.. cases.Select(x => BExpression.SwitchCase(BExpression.Goto(x.Label), x.Tests))]);

            BExpression dispatch;
            if (allNumbers || allStrings)
            {
                // The numeric/string "fast path" compares with the typed IL
                // operator (int Beq / string hash) after coercing the
                // discriminant. Coercion is lossy, but switch matching is the
                // Strict Equality Comparison (===): a discriminant of the wrong
                // type — or a number that is not an exact in-range integer for the
                // integer path (NaN, Infinity, fractional, out of range) — must
                // match no case. Evaluate the discriminant once into a temp, then
                // only enter the typed switch when the value can match by ===;
                // otherwise jump straight to the default/break.
                var discVar = BExpression.Variable(typeof(JSValue), "#switch-disc");

                // The guards are nested rather than &&-combined so the inner
                // coercions are only evaluated once the type is known (reading the
                // numeric value of e.g. a BigInt would throw).
                BExpression guarded;
                if (allNumbers)
                {
                    if (allIntegers)
                    {
                        // Number, and an exact integer (DoubleValue round-trips
                        // through IntValue) — excludes NaN/Infinity/fractional and
                        // values outside the int range.
                        var isExactInteger = BExpression.Equal(
                            JSValueBuilder.DoubleValue(discVar),
                            BExpression.Convert(JSValueBuilder.IntValue(discVar), typeof(double)));
                        var integerDispatch = BExpression.Conditional(
                            isExactInteger,
                            DispatchSwitch(JSValueBuilder.IntValue(discVar)),
                            NoMatch(), typeof(void));
                        guarded = BExpression.Conditional(
                            JSValueBuilder.IsNumber(discVar), integerDispatch, NoMatch(), typeof(void));
                    }
                    else
                    {
                        guarded = BExpression.Conditional(
                            JSValueBuilder.IsNumber(discVar),
                            DispatchSwitch(JSValueBuilder.DoubleValue(discVar)),
                            NoMatch(), typeof(void));
                    }
                }
                else
                {
                    guarded = BExpression.Conditional(
                        JSValueBuilder.IsString(discVar),
                        DispatchSwitch(ObjectBuilder.ToString(discVar)),
                        NoMatch(), typeof(void));
                }

                dispatch = BExpression.Block(
                    new Sequence<BParameterExpression> { discVar },
                    new Sequence<BExpression>
                    {
                        BExpression.Assign(discVar, discriminant),
                        guarded
                    });
            }
            else
            {
                // Mixed/object cases compare via JSValue.StaticStrictEquals, which
                // is already type-correct, so no guard is needed.
                dispatch = DispatchSwitch(discriminant);
            }

            var switchBody = new Sequence<BExpression> { dispatch };
            for (int i = 0; i <= cases.Count; i++)
            {
                if (defLabel != null && i == defaultInsertIndex)
                {
                    defBody.Insert(0, BExpression.Label(defLabel));
                    switchBody.Add(BExpression.Block(defBody));
                }

                if (i < cases.Count)
                    switchBody.Add(BExpression.Block(cases[i].Body));
            }

            var statements = new Sequence<BExpression>
            {
                BExpression.Assign(completionVar, JSUndefinedBuilder.Value)
            };
            statements.Add(
                BExpression.TailCallTransparentTryFinally(
                    BExpression.Block(switchBody),
                    PropagateCompletion(completionVar, outerCompletionVars)));
            statements.Add(BExpression.Label(@break));
            statements.Add(completionVar);

            var r = BExpression.Block(new Sequence<BParameterExpression> { completionVar }, statements);
            return Scoped(switchLexicalScope, new Sequence<BExpression> { r });
        }
        finally
        {
            switchPoolScope.Dispose();
            switchLexicalScope.Dispose();
        }
    }

    // The switch's own binding of each function its cases declare, whose function the switch's entry stores in it. Read from
    // the statements, not from the model's list, which a switch the for-loop pass rebuilt does not have. In eval code the
    // Annex B binding is made here too, as VisitBlock makes a block function's: EvalDeclarationInstantiation makes it at the
    // eval's entry, whether or not the switch comes to the declaration.
    // From commit 5b each case gives its function names, from its statements in either tree.
    private void CreateSwitchFunctionBindings(Sequence<CaseUse> cases, FastFunctionScope switchScope)
    {
        foreach (var @case in cases)
        {
            foreach (var name in @case.FunctionNames)
            {
                if (isDirectEvalCompilation
                    && switchScope.Function == null
                    && !IsStrictMode
                    && !IsAnnexBHoistingBlocked(name)
                    && (@case.SharedStatements != null ? DeclaresPlainFunction(@case.SharedStatements, name) : DeclaresPlainFunction(@case.Statements, name)))
                    GetOrCreateDirectEvalRootVariable(name);

                var binding = switchScope.CreateVariable(name, null, newScope: true, initialize: true);
                binding.IsLexical = false;
                binding.IsSwitchFunction = true;
            }
        }
    }

    private static HashSet<string> CollectSwitchLexicalBindings(IFastEnumerable<Case> cases)
    {
        var lexicalBindings = new HashSet<string>(StringComparer.Ordinal);
        var casesEn = cases.GetFastEnumerator();

        while (casesEn.MoveNext(out var @case))
        {
            var statements = @case.Statements.GetFastEnumerator();
            while (statements.MoveNext(out var statement))
            {
                switch (statement)
                {
                    case AstVariableDeclaration { Kind: FastVariableKind.Let or FastVariableKind.Const } declaration:
                        var declarators = declaration.Declarators.GetFastEnumerator();
                        while (declarators.MoveNext(out var declarator))
                            CollectBindingNames(declarator.Identifier, lexicalBindings);
                        break;

                    // Only a ClassDeclaration introduces a lexical binding; a
                    // named ClassExpression statement does not.
                    case AstExpressionStatement { Expression: AstClassExpression { Identifier: { } identifier, IsDeclaration: true } }:
                        lexicalBindings.Add(identifier.Name.Value);
                        break;
                }
            }
        }

        return lexicalBindings;
    }
}
