using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using System.Collections.Generic;
using System;
using System.Globalization;
using System.Linq;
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
        bool allStrings = true;
        bool allNumbers = true;
        bool allIntegers = true;

        // The discriminant Expression is evaluated in the enclosing environment,
        // BEFORE the CaseBlock's lexical environment is entered (spec
        // sec-switch-statement-runtime-semantics-evaluation steps 1–6). Compile it
        // now, while the switch's own block scope (with its `let`/`const`/class
        // bindings) is not yet on the stack, so e.g.
        // `switch (f = () => x, null) { case …: let x; }` captures the OUTER `x`.
        var discriminant = VisitExpression(switchStatement.Target);

        var switchLexicalScope = scope.Push(new FastFunctionScope(scope.Top));
        var lexicalBindings = CollectSwitchLexicalBindings(switchStatement.Cases);
        // Rows DE1 and SC1 (commit 3d): the switch's declarations are the model's Switch scope's; a switch the for-loop pass
        // rebuilt has none, as before.
        var hoistingScope = IsRebuiltByForLoopPass(switchStatement) ? Sequence<StringSpan>.Empty : SwitchDeclarationsAt(switchStatement.Start.Span.Offset);
        CreateSwitchFunctionBindings(switchStatement.Cases, switchLexicalScope);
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
            var cases = new Sequence<SwitchInfo>(switchStatement.Cases.Count + 2);
            using var completion = completionScopes.Push(completionVar);
            using var bt = scope.Top.Loop.Push(ls);
            SwitchInfo lastCase = new(switchPoolScope);
            var casesEn = switchStatement.Cases.GetFastEnumerator();

            while (casesEn.MoveNext(out var c))
            {
                var body = new Sequence<BExpression>(c.Statements.Count);
                var en = c.Statements.GetFastEnumerator();

                while (en.MoveNext(out var es))
                {
                    switch (es)
                    {
                        // A case's statements track their own values, as a block's do; the compiled
                        // value of one is not its completion value (see TrackCompletion). A function
                        // declaration, labelled or not, is compiled as a block's is: its function is
                        // in the switch's binding from the switch's entry (#912), and the statement
                        // copies that binding to the Annex B one where it stands (B.3.2.1), which an
                        // entry at another case never does.
                        case AstStatement stmt:
                            body.Add(VisitStatement(stmt));
                            break;

                        default:
                            throw new FastParseException(es.Start, $"Invalid statement {es.Type}");
                    }
                }

                if (c.Test == null)
                {
                    defBody = body;
                    defaultInsertIndex = cases.Count;
                    lastCase = new SwitchInfo(switchPoolScope);

                    continue;
                }

                BExpression test = null;
                switch (c.Test.Type)
                {
                    case FastNodeType.UnaryExpression:
                        var unary = c.Test as AstUnaryExpression;
                        var isTestSet = false;

                        switch (unary.Operator)
                        {
                            case UnaryOperator.Plus:
                            case UnaryOperator.Minus:
                                if (unary.Argument.Type == FastNodeType.Literal)
                                {
                                    var l = unary.Argument as AstLiteral;

                                    if (l.TokenType == TokenTypes.Number)
                                    {
                                        var n = l.NumericValue;
                                        if ((n % 1) != 0)
                                            allIntegers = false;

                                        var ln = l.NumericValue;
                                        if (unary.Operator == UnaryOperator.Minus)
                                            ln = -ln;

                                        test = BExpression.Constant(ln);
                                        isTestSet = true;
                                        break;
                                    }
                                }

                                break;
                        }

                        if (!isTestSet)
                        {
                            test = VisitExpression(c.Test);
                            allNumbers = false;
                            allStrings = false;
                            allIntegers = false;
                        }

                        break;

                    case FastNodeType.Literal:
                        var literal = c.Test as AstLiteral;

                        switch (literal.TokenType)
                        {
                            case TokenTypes.String:
                                allNumbers = false;
                                // allStrings = allStrings && true ;
                                test = BExpression.Constant(literal.StringValue);
                                break;

                            case TokenTypes.Number:
                                var n = literal.NumericValue;
                                if ((n % 1) != 0)
                                    allIntegers = false;

                                test = BExpression.Constant(literal.NumericValue);
                                break;

                            case TokenTypes.True:
                                allNumbers = false;
                                allStrings = false;
                                allIntegers = false;
                                test = JSBooleanBuilder.True;
                                break;

                            case TokenTypes.False:
                                allNumbers = false;
                                allStrings = false;
                                allIntegers = false;
                                test = JSBooleanBuilder.False;
                                break;

                            default:
                                // null / bigint / regexp / etc. literal case:
                                // evaluate it and compare via strict-equals like a
                                // general expression case.
                                test = VisitExpression(c.Test);
                                allNumbers = false;
                                allStrings = false;
                                allIntegers = false;
                                break;
                        }

                        break;
                    default:
                        test = VisitExpression(c.Test);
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

            var lastLine = switchStatement.Start.Start.Line;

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
    private void CreateSwitchFunctionBindings(IFastEnumerable<Case> cases, FastFunctionScope switchScope)
    {
        var casesEn = cases.GetFastEnumerator();
        while (casesEn.MoveNext(out var @case))
        {
            foreach (var name in CollectBlockFunctionDeclarationNames(@case.Statements))
            {
                if (isDirectEvalCompilation
                    && switchScope.Function == null
                    && !IsStrictMode
                    && !IsAnnexBHoistingBlocked(name)
                    && DeclaresPlainFunction(@case.Statements, name))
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
