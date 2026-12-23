using System;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Rows DE1, DE2 and SC1 (milestone SJL-15.5, commits 9g and 10b; answers 132a, 180a and 215a): the loops whose head declares
// lexical variables, lowered from the shared library's loop and its plan (LoopPlan, whose remarks say why). What a plan adds, the
// iteration's declaration, the moved update and test and the copy back, is lowered here without a node of its own.
partial class FastCompiler
{
    // The names a head's update is read under, while it is lowered beside the iteration and not in it: each head name's temporary.
    private IReadOnlyDictionary<string, string> updateCarriers;

    // The C-style `using` loop whose block is open, so that it is wrapped in one once.
    private Lib.ForStatement openUsingLoop;

    private BExpression LowerLetLoop(Lib.ForStatement loop, LoopPlan plan, string label)
    {
        var head = (Lib.VariableDeclaration)loop.Init;

        // The head's environment: each declarator, and a temporary from each name it binds. A closure made in the head sees the
        // names; the iterations go on from the temporaries.
        var declarators = new Sequence<DeclaratorUse>();
        var places = new Lib.SourceSpan[plan.Names.Length];
        var next = 0;
        foreach (var declarator in head.Declarations)
        {
            declarators.Add(DeclaratorUseOf(declarator));
            var bound = new List<string>();
            AddBoundNames(declarator.Target, bound);
            foreach (var name in bound)
            {
                places[next] = declarator.Target.Span;
                declarators.Add(Carry(plan.Carriers[next], name, places[next]));
                next++;
            }
        }

        if (plan.StartedFlag != null)
            declarators.Add(new DeclaratorUse(new NameUse(head.Span.Offset, plan.StartedFlag), null, NumericUse.MadeBoolean(false)));

        // The iteration's own statements, before the body: its names from the temporaries, a moved update but in the first
        // iteration, and the test.
        var iteration = new Sequence<DeclaratorUse>();
        for (var i = 0; i < plan.Names.Length; i++)
            iteration.Add(Carry(plan.Names[i], plan.Carriers[i], places[i]));
        var before = new List<ListItem>
        {
            ListItem.MadeAt(head.Span, () => LoopBookkeeping(() => VariableDeclaration(FastVariableKind.Let, false, false, iteration))),
        };
        var update = loop.Update == null ? null : WithoutParentheses(loop.Update);
        if (plan.StartedFlag != null)
        {
            var started = new NameUse(head.Span.Offset, plan.StartedFlag);
            before.Add(ListItem.MadeAt(update.Span, () => LoopBookkeeping(() => If(VisitIdentifier(started, true),
                () => TrackCompletion(StatementExpression(update, update is Lib.AssignmentExpression)),
                () => AssignName(started, NumericUse.MadeBoolean(true))))));
        }

        if (loop.Test != null)
        {
            var test = WithoutParentheses(loop.Test);
            before.Add(ListItem.MadeAt(test.Span, () => LoopBookkeeping(() => If(
                BExpression.Condition(JSValueBuilder.BooleanValue(Visit(test)), JSBooleanBuilder.False, JSBooleanBuilder.True), () => Break(null), null))));
        }

        // After it, what the body left in the names goes back to the temporaries, for the next iteration.
        var after = new List<ListItem>();
        for (var i = 0; i < plan.Names.Length; i++)
        {
            var (carrier, name, place) = (new NameUse(places[i].Offset, plan.Carriers[i]), plan.Names[i], places[i]);
            after.Add(ListItem.MadeAt(place, () => LoopBookkeeping(() => AssignName(carrier, NumericUse.Named(name, place.Offset)))));
        }

        var beside = plan.StartedFlag != null ? null : update;
        return For(() => VariableDeclaration(FastVariableKind.Let, false, false, declarators), true, null,
            beside == null ? null : () => LowerCarriedUpdate(beside, plan),
            beside is Lib.AssignmentExpression,
            () => LowerIteration(loop.Body, plan, head, before, after, true), label);
    }

    // A declarator a plan adds: `name = from`.
    private static DeclaratorUse Carry(string name, string from, in Lib.SourceSpan place)
        => new(new NameUse(place.Offset, name), null, NumericUse.Named(from, place.Offset));

    // An assignment a plan adds, `name = value`, as a statement.
    private BExpression AssignName(NameUse name, NumericUse value)
    {
        discardAssignmentResult = true;
        var assigned = VisitAssignmentExpression(new TargetUse(TargetKind.Name, null, name, false), TokenTypes.Assign, value);
        discardAssignmentResult = false;
        return TrackCompletion(assigned);
    }

    // A statement a loop's plan adds takes no
    // part in the completion value. Where one is tracked it is compiled above a null boundary, so that
    // TrackCompletion and PropagateCompletion reach no completion variable from inside it, and typed void,
    // so that it yields no value either (no statement tracks its body's compiled value; see TrackCompletion).
    // In a function's body nothing is tracked, and the statement compiles as any other.
    private BExpression LoopBookkeeping(Func<BExpression> lower)
    {
        if (completionScopes.Top?.Item == null)
            return lower();

        using (completionScopes.Push(null))
            return WithoutValue(lower());
    }

    private static BExpression WithoutValue(BExpression lowered)
        => lowered == null || lowered.Type == typeof(void) ? lowered : BExpression.Block(lowered, BExpression.Empty);

    // An update that holds no function and no direct eval runs beside the iteration, on the temporaries: for its lowering each
    // head name is the temporary's variable, in the head's own scope, which emits what the update makes there.
    private BExpression LowerCarriedUpdate(Lib.Expression update, LoopPlan plan)
    {
        var outer = updateCarriers;
        var carriers = new Dictionary<string, string>(System.StringComparer.Ordinal);
        var head = scope.Top;
        var own = new FastFunctionScope.VariableScope[plan.Names.Length];
        for (var i = 0; i < plan.Names.Length; i++)
        {
            carriers.TryAdd(plan.Names[i], plan.Carriers[i]);
            own[i] = head.SwapVariable(plan.Names[i], head.GetVariable(plan.Carriers[i]));
        }

        updateCarriers = carriers;
        try
        {
            return UpdateOf(update);
        }
        finally
        {
            updateCarriers = outer;
            for (var i = 0; i < plan.Names.Length; i++)
                head.SwapVariable(plan.Names[i], own[i]);
        }
    }

    private BExpression UpdateOf(Lib.Expression update)
        => update is Lib.UpdateExpression counter
            ? Update(TargetOf(counter.Operand), counter.Operator == Lib.UpdateOperator.Increment, counter.IsPrefix, discardResult: true)
            : Visit(update);

    // A for-in's or for-of's head as the loop gives each value to it: the temporary, from which the iteration declares the names.
    private static HeadUse CarrierHead(Lib.VariableDeclaration head, LoopPlan plan)
        => new(PatternUse.Named(new NameUse(head.Declarations[0].Target.Span.Offset, plan.Carriers[0])), true, null);

    private BExpression LowerIterationOf(Lib.Statement body, Lib.VariableDeclaration head, LoopPlan plan)
    {
        var target = head.Declarations[0].Target;
        var from = NumericUse.Named(plan.Carriers[0], target.Span.Offset);
        var declarators = new Sequence<DeclaratorUse>(1)
        {
            target is Lib.BindingIdentifier identifier ? new DeclaratorUse(BindingNameOf(identifier), null, from) : new DeclaratorUse(null, PatternOf(target, isBinding: true), from),
        };
        var (kind, dispose, async) = KindOf(head);
        var before = new List<ListItem>
        {
            ListItem.MadeAt(head.Span, () => LoopBookkeeping(() => VariableDeclaration(kind, dispose, async, declarators))),
        };
        return LowerIteration(body, plan, head, before, [], false);
    }

    // One iteration's block. A body that is a block gives it its statements and its declarations, from the library's block and the
    // model, unless the plan keeps it a block of its own.
    private BExpression LowerIteration(Lib.Statement body, LoopPlan plan, Lib.VariableDeclaration head, List<ListItem> before, List<ListItem> after, bool declaresNames)
    {
        var spliced = plan.IsBodyNested ? null : body as Lib.BlockStatement;
        var items = new Sequence<ListItem>();
        foreach (var item in before)
            items.Add(item);

        var bodyItems = spliced == null ? new Sequence<ListItem>(1) { ItemOf(body) } : ItemsOf(spliced.Body);
        var bodyLexicalNames = spliced == null ? EmptyNames : NamesAt(scopeDeclarations?.BlockLexicalNames, spliced.Span.Offset);
        var bodyFunctionNames = spliced == null ? EmptyNames : NamesAt(scopeDeclarations?.BlockFunctionNames, spliced.Span.Offset);
        IReadOnlyList<Lib.Statement> bodyStatements = spliced == null ? [] : spliced.Body;
        if (plan.CopiesInFinally)
            items.Add(ListItem.MadeAt(head.Span, CopyInFinally));
        else
        {
            foreach (var item in bodyItems)
                items.Add(item);
            foreach (var item in after)
                items.Add(item);
        }

        var names = new Sequence<StringSpan>(plan.Names.Length);
        foreach (var name in plan.Names)
            names.Add(name);
        var holdsBody = spliced != null && !plan.CopiesInFinally;
        var lexicalNames = new HashSet<string>(plan.Names, StringComparer.Ordinal);
        if (holdsBody)
            lexicalNames.UnionWith(bodyLexicalNames);
        return Block(false, items, Combine(declaresNames ? names : null, spliced == null ? null : BlockDeclarationsAt(spliced.Span.Offset)), lexicalNames,
            holdsBody ? bodyFunctionNames : EmptyNames, holdsBody ? bodyStatements : []);

        // The try that runs the copy back on a `continue` holds the body itself: it is built without a completion
        // variable of its own, which would turn a body that completed empty into undefined, and the body's
        // statements set the value as they would without it.
        BExpression CopyInFinally()
        {
            var copies = new Sequence<ListItem>();
            foreach (var item in after)
                copies.Add(item);
            var use = new TryUse(
                () => bodyItems.Count == 0 ? BExpression.Empty : Block(false, bodyItems, BlockDeclarationsAt(head.Span.Offset), bodyLexicalNames, bodyFunctionNames, bodyStatements),
                null, null, null,
                () => Block(false, copies, BlockDeclarationsAt(head.Span.Offset), EmptyNames, EmptyNames, []));
            return completionScopes.Top?.Item == null ? Try(use) : WithoutValue(BuildTryCore(use, null));
        }
    }

    // A C-style loop whose head declares `using` resources runs once in one environment, which a block around it, and around its
    // labels, disposes of.
    private bool TryLowerUsingLoop(Lib.Statement statement, out BExpression lowered)
    {
        var inner = statement;
        while (inner is Lib.LabelledStatement labelled)
            inner = labelled.Body;

        lowered = null;
        if (inner is not Lib.ForStatement { Init: Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Using or Lib.DeclarationKind.AwaitUsing } } loop
            || ReferenceEquals(loop, openUsingLoop))
        {
            return false;
        }

        var outer = openUsingLoop;
        openUsingLoop = loop;
        lowered = Block(false, new Sequence<ListItem>(1) { ItemOf(statement) }, BlockDeclarationsAt(statement.Span.Offset), EmptyNames, EmptyNames, [statement]);
        openUsingLoop = outer;
        return true;
    }
}
