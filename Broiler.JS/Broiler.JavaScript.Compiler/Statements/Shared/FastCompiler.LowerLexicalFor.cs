using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using AstDeclarator = Broiler.JavaScript.Ast.VariableDeclarator;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Rows DE1, DE2 and SC1 (milestone SJL-15.5, commit 9g; answers 132a and 180a): the loops whose head declares lexical variables,
// lowered from the shared library's loop and its plan (LoopPlan), in the shape the for-loop pass gives them, whose remarks
// (ForLoopPreparation) say why. The statements a plan adds, the iteration's declaration, the moved update and test and the copy
// back, are made here as bridged nodes, since every child is entered by one until the bridge leaves the compiler (commit 10).
partial class FastCompiler
{
    // The names a head's update is read under, while it is lowered beside the iteration and not in it: each head name's temporary.
    private IReadOnlyDictionary<string, string> updateCarriers;

    // The C-style `using` loop whose block is open, so that it is wrapped in one once.
    private Lib.ForStatement openUsingLoop;

    private static AstIdentifier MadeName(FastToken at, string name) => new(at, name);

    // A temporary that stands for a head's name, which an anonymous function assigned to it takes.
    private static AstIdentifier MadeCarrier(FastToken at, string carrier, string name) => new(at, carrier) { InferenceName = name };

    private BExpression LowerLetLoop(Lib.ForStatement loop, AstForStatement bridged, LoopPlan plan, string label)
    {
        var head = (AstVariableDeclaration)bridged.Init;
        var declarations = ((Lib.VariableDeclaration)loop.Init).Declarations;

        // The head's environment: each declarator, and a temporary from each name it binds. A closure made in the head sees the
        // names; the iterations go on from the temporaries.
        var declarators = new Sequence<DeclaratorUse>();
        var places = new FastToken[plan.Names.Length];
        var next = 0;
        for (var i = 0; i < declarations.Count; i++)
        {
            declarators.Add(DeclaratorUseOf(declarations[i]));
            var place = head.Declarators[i].Identifier.Start;
            var bound = new List<string>();
            AddBoundNames(declarations[i].Target, bound);
            foreach (var name in bound)
            {
                places[next] = place;
                declarators.Add(new DeclaratorUse(MadeCarrier(place, plan.Carriers[next], name), null, MadeName(place, name)));
                next++;
            }
        }

        if (plan.StartedFlag != null)
            declarators.Add(new DeclaratorUse(MadeName(head.Start, plan.StartedFlag), null, new AstLiteral(TokenTypes.False, head.Start)));

        // The iteration's own statements, before the body: its names from the temporaries, a moved update but in the first
        // iteration, and the test.
        var iteration = new Sequence<AstDeclarator>();
        for (var i = 0; i < plan.Names.Length; i++)
            iteration.Add(new AstDeclarator(MadeName(places[i], plan.Names[i]), MadeCarrier(places[i], plan.Carriers[i], plan.Names[i])));
        var before = new List<AstStatement>
        {
            new AstVariableDeclaration(head.Start, head.End, iteration, FastVariableKind.Let) { IsLoopBookkeeping = true },
        };
        if (plan.StartedFlag != null)
        {
            var at = bridged.Update.Start;
            before.Add(new AstIfStatement(at, bridged.Update.End, MadeName(head.Start, plan.StartedFlag),
                new AstExpressionStatement(bridged.Update),
                new AstExpressionStatement(new AstBinaryExpression(MadeName(head.Start, plan.StartedFlag), TokenTypes.Assign, new AstLiteral(TokenTypes.True, head.Start))))
            {
                IsLoopBookkeeping = true,
            });
        }

        if (loop.Test != null)
        {
            var test = bridged.Test;
            before.Add(new AstIfStatement(test.Start, test.End, new AstUnaryExpression(test.Start, test, UnaryOperator.Negate), new AstBreakStatement(test.Start, test.End))
            {
                IsLoopBookkeeping = true,
            });
        }

        // After it, what the body left in the names goes back to the temporaries, for the next iteration.
        var after = new List<AstStatement>();
        for (var i = 0; i < plan.Names.Length; i++)
        {
            after.Add(new AstExpressionStatement(new AstBinaryExpression(MadeName(places[i], plan.Carriers[i]), TokenTypes.Assign, MadeName(places[i], plan.Names[i])))
            {
                IsLoopBookkeeping = true,
            });
        }

        var update = plan.StartedFlag != null || loop.Update == null ? null : WithoutParentheses(loop.Update);
        return For(() => VariableDeclaration(FastVariableKind.Let, false, false, declarators), true, null,
            update == null ? null : () => LowerCarriedUpdate(update, plan),
            update is Lib.AssignmentExpression,
            () => LowerIteration(loop.Body, bridged.Body, plan, head, before, after, true), label);
    }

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
            : Visit(PartnerOf(update));

    // A for-in's or for-of's head as the loop gives each value to it: the temporary, from which the iteration declares the names.
    private static AstVariableDeclaration CarrierHead(AstVariableDeclaration head, LoopPlan plan)
    {
        var declarators = new Sequence<AstDeclarator>(plan.Carriers.Length);
        for (var i = 0; i < plan.Carriers.Length; i++)
            declarators.Add(new AstDeclarator(MadeName(head.Declarators[i].Identifier.Start, plan.Carriers[i]), head.Declarators[i].Init));
        return new AstVariableDeclaration(head.Start, head.End, declarators, FastVariableKind.Var);
    }

    private BExpression LowerIterationOf(Lib.Statement body, AstStatement bridgedBody, AstVariableDeclaration head, LoopPlan plan)
    {
        var declarators = new Sequence<AstDeclarator>(plan.Carriers.Length);
        for (var i = 0; i < plan.Carriers.Length; i++)
            declarators.Add(new AstDeclarator(head.Declarators[i].Identifier, MadeName(head.Declarators[i].Identifier.Start, plan.Carriers[i])));
        var before = new List<AstStatement>
        {
            new AstVariableDeclaration(head.Start, head.End, declarators, head.Kind, head.Using, head.AwaitUsing) { IsLoopBookkeeping = true },
        };
        return LowerIteration(body, bridgedBody, plan, head, before, [], false);
    }

    // One iteration's block. A body that is a block gives it its statements and its declarations, from the library's block and the
    // model, unless the plan keeps it a block of its own.
    private BExpression LowerIteration(Lib.Statement body, AstStatement bridgedBody, LoopPlan plan, AstVariableDeclaration head,
        List<AstStatement> before, List<AstStatement> after, bool declaresNames)
    {
        var spliced = plan.IsBodyNested ? null : body as Lib.BlockStatement;
        var statements = new Sequence<AstStatement>();
        var items = new Sequence<ListItem>();
        foreach (var statement in before)
        {
            statements.Add(statement);
            items.Add(ListItem.Bridged(statement));
        }

        if (plan.CopiesInFinally)
        {
            var bodyBlock = new AstBlock(head.Start, head.End, spliced != null ? ((AstBlock)bridgedBody).Statements : new Sequence<AstStatement>(1) { bridgedBody });
            var copies = new Sequence<AstStatement>();
            foreach (var statement in after)
                copies.Add(statement);
            items.Add(ListItem.Bridged(new AstTryStatement(head.Start, head.End, bodyBlock, null, null, new AstBlock(head.Start, head.End, copies))
            {
                IsLoopBookkeeping = true,
            }));
        }
        else
        {
            if (spliced == null)
                items.Add(ItemOf(body));
            else
            {
                foreach (var item in ItemsOf(spliced.Body, ((AstBlock)bridgedBody).Statements))
                    items.Add(item);
            }

            foreach (var statement in after)
                items.Add(ListItem.Bridged(statement));
        }

        var names = new Sequence<StringSpan>(plan.Names.Length);
        foreach (var name in plan.Names)
            names.Add(name);
        var declarations = ForLoopPreparation.CombineHoisting(declaresNames ? names : null, spliced == null ? null : BlockDeclarationsAt(spliced.Span.Offset));
        var holdsBody = spliced != null && !plan.CopiesInFinally;
        var lexicalNames = new HashSet<string>(plan.Names, System.StringComparer.Ordinal);
        if (holdsBody)
            lexicalNames.UnionWith(NamesAt(scopeDeclarations?.BlockLexicalNames, spliced.Span.Offset));
        return Block(new AstBlock(head.Start, head.End, statements), new ItemList(items), declarations, lexicalNames,
            holdsBody ? NamesAt(scopeDeclarations?.BlockFunctionNames, spliced.Span.Offset) : EmptyNames, holdsBody ? spliced.Body : []);
    }

    // A C-style loop whose head declares `using` resources runs once in one environment, which a block around it, and around its
    // labels, disposes of.
    private bool TryLowerUsingLoop(Lib.Statement statement, AstStatement bridged, out BExpression lowered)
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
        var items = new Sequence<ListItem>(1) { ListItem.Shared(bridged, statement) };
        lowered = Block(new AstBlock(bridged.Start, bridged.End, new Sequence<AstStatement>(1) { bridged }), new ItemList(items),
            BlockDeclarationsAt(statement.Span.Offset), EmptyNames, EmptyNames, [statement]);
        openUsingLoop = outer;
        return true;
    }
}
