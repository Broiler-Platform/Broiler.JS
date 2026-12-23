using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// A function as the numeric tier's analyses read it: from the library's tree, with the plans of its loops
/// (<see cref="FastCompiler.LoopPlan"/>), or, where the join holds none, from the bridged tree the for-loop pass prepared.
/// </summary>
internal readonly record struct NumericSource(AstFunctionExpression Bridged, Lib.SyntaxNode Shared, IReadOnlyDictionary<Lib.Statement, FastCompiler.LoopPlan> Plans);

// Rows SC1 and RS1 (milestone SJL-15.5, commit 9e; answers 132a, 164a and 180a): what the analysis collects of a function, from the
// library's tree. It meets every name where the bridged tree's walk (Collector) meets it, a property's name and a loop's
// temporaries among them, so both give one answer: the names stay names, though the model could tell two bindings of one apart.
internal sealed partial class NumericLocalAnalysis
{
    private void Collect(Lib.SyntaxNode function, IReadOnlyDictionary<Lib.Statement, FastCompiler.LoopPlan> plans)
    {
        // A static block has neither parameters nor an expression for a body.
        var body = (function as Lib.StaticBlock)?.Body;
        if (function is Lib.FunctionNode node)
        {
            foreach (var parameter in node.Parameters)
            {
                var (target, init) = parameter is Lib.AssignmentPattern assignment ? (assignment.Target, assignment.Initializer) : (parameter, null);
                CollectParameterNames(target);
                RejectEveryNameIn(target, null);
                RejectEveryNameIn(init, null);
            }

            if (node.ExpressionBody != null)
                return;

            body = node.Body;
        }

        OfferDominatedDeclarations(body, isFunctionBody: true);
        new SharedCollector(this, plans).VisitFunctionBody(function, body);
    }

    private void OfferDominatedDeclarations(IReadOnlyList<Lib.Statement> statements, bool isFunctionBody)
    {
        foreach (var statement in statements)
        {
            switch (statement)
            {
                case Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var } lexical:
                    if (!isFunctionBody)
                        break;

                    if (lexical.DeclarationKind != Lib.DeclarationKind.Let)
                    {
                        foreach (var declarator in lexical.Declarations)
                        {
                            if (declarator.Target is Lib.BindingIdentifier identifier)
                                constants.Add(identifier.Name);
                        }
                    }

                    OfferDeclaration(lexical);
                    break;

                case Lib.VariableDeclaration declaration:
                    OfferDeclaration(declaration);
                    break;

                case Lib.ForStatement { Init: Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Var } head }:
                    OfferDeclaration(head);
                    break;

                case Lib.BlockStatement nested:
                    OfferDominatedDeclarations(nested.Body, isFunctionBody: false);
                    break;
            }
        }
    }

    private void OfferDeclaration(Lib.VariableDeclaration declaration)
    {
        foreach (var declarator in declaration.Declarations)
        {
            if (declarator.Target is Lib.BindingIdentifier identifier)
                OfferDeclaration(identifier.Name, NumericUse.Of(declarator.Initializer));
            else
                RejectEveryNameIn(declarator.Target, null);
        }
    }

    private void OfferBlockConfinedDeclarations(IReadOnlyList<Lib.Statement> statements, object block)
    {
        foreach (var statement in statements)
        {
            var declaration = statement switch
            {
                Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Var } direct => direct,
                Lib.ForStatement { Init: Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Var } head } => head,
                _ => null,
            };
            if (declaration == null)
                continue;

            foreach (var declarator in declaration.Declarations)
            {
                if (declarator.Target is Lib.BindingIdentifier identifier)
                    OfferConfinedDeclaration(identifier.Name, NumericUse.Of(declarator.Initializer), block);
                else
                    RejectEveryNameIn(declarator.Target, null);
            }
        }
    }

    private void RejectEveryNameIn(Lib.SyntaxNode node, IReadOnlyDictionary<string, string> renames)
    {
        if (node == null)
            return;

        foreach (var name in SharedNames.Of(node))
            rejected.Add(renames != null && renames.TryGetValue(name, out var renamed) ? renamed : name);
    }

    private void CollectParameterNames(Lib.SyntaxNode target)
    {
        foreach (var name in SharedNames.Of(target))
            parameterNames.Add(name);
    }

    /// <summary>Every name under a node, a property's among them; a catch parameter's are left out, as the bridged walk leaves them.</summary>
    internal sealed class SharedNames : FastCompiler.SharedScan
    {
        private readonly List<string> names = [];

        internal static List<string> Of(Lib.SyntaxNode node)
        {
            var scan = new SharedNames();
            scan.Visit(node);
            return scan.names;
        }

        internal static List<string> OfBody(Lib.FunctionNode function)
        {
            var scan = new SharedNames();
            scan.VisitAll(function.Body);
            scan.Visit(function.ExpressionBody);
            return scan.names;
        }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.Identifier identifier:
                    names.Add(identifier.Name);
                    return;
                case Lib.ThisExpression:
                    names.Add("this");
                    return;
                case Lib.BindingIdentifier identifier:
                    names.Add(identifier.Name);
                    return;
                case Lib.IdentifierName name:
                    names.Add(name.Name);
                    return;
                case Lib.Decorator or Lib.MetaProperty or Lib.BreakStatement or Lib.ContinueStatement:
                    return;
                case Lib.LabelledStatement labelled:
                    Visit(labelled.Body);
                    return;
                case Lib.CatchClause clause:
                    Visit(clause.Body);
                    return;
                default:
                    Children(node);
                    return;
            }
        }
    }

    /// <summary>The walk of <see cref="Collector"/> over the library's tree.</summary>
    private sealed class SharedCollector(NumericLocalAnalysis owner, IReadOnlyDictionary<Lib.Statement, FastCompiler.LoopPlan> plans) : FastCompiler.SharedScan
    {
        private readonly HashSet<string> declared = new(System.StringComparer.Ordinal);

        // The blocks open around the walk, outermost first: a node, or an object that stands for a block the lowering makes.
        private readonly List<object> openBlocks = [];
        private int functionDepth;

        // The names an update runs under, while it is read outside its iteration.
        private IReadOnlyDictionary<string, string> renames;

        internal void VisitFunctionBody(object function, IReadOnlyList<Lib.Statement> body)
        {
            openBlocks.Add(function);
            VisitAll(body);
            openBlocks.RemoveAt(openBlocks.Count - 1);
        }

        private NumericUse Use(Lib.Expression node) => NumericUse.Of(node, renames);

        private string NameOf(Lib.Identifier identifier)
            => renames != null && renames.TryGetValue(identifier.Name, out var renamed) ? renamed : identifier.Name;

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.Identifier identifier:
                    Read(NameOf(identifier));
                    return;
                case Lib.ThisExpression:
                    Read("this");
                    return;
                case Lib.BindingIdentifier identifier:
                    Read(identifier.Name);
                    return;
                case Lib.IdentifierName name:
                    Read(name.Name);
                    return;
                case Lib.Decorator or Lib.MetaProperty or Lib.BreakStatement or Lib.ContinueStatement:
                    return;
                case Lib.LabelledStatement labelled:
                    Visit(labelled.Body);
                    return;

                case Lib.FunctionDeclaration declaration:
                    if (declaration.Function.Name is { } declaredName)
                        owner.rejected.Add(declaredName.Name);
                    Visit(declaration.Function);
                    return;
                case Lib.FunctionNode function:
                    functionDepth++;
                    foreach (var parameter in function.Parameters)
                    {
                        if (parameter is Lib.AssignmentPattern withDefault)
                            Declarator(withDefault.Target, withDefault.Initializer);
                        else
                            Declarator(parameter, null);
                    }

                    Visit(function.Name);
                    if (function.ExpressionBody != null)
                        Visit(function.ExpressionBody);
                    else
                        VisitFunctionBody(function, function.Body);
                    functionDepth--;
                    return;
                case Lib.StaticBlock block:
                    functionDepth++;
                    VisitFunctionBody(block, block.Body);
                    functionDepth--;
                    return;

                case Lib.BlockStatement block:
                    Block(block, block.Body);
                    return;
                case Lib.VariableDeclaration declaration:
                    foreach (var declarator in declaration.Declarations)
                        Declarator(declarator.Target, declarator.Initializer);
                    return;

                case Lib.AssignmentExpression assignment:
                    Assignment(assignment);
                    return;
                // In a catch parameter's array pattern, as the bridged tree holds it there: an assignment of the default.
                case Lib.AssignmentPattern assignment:
                    if (assignment.Target is Lib.BindingIdentifier target)
                        Store(target.Name, Use(assignment.Initializer));
                    else
                        owner.RejectEveryNameIn(assignment.Target, renames);
                    Visit(assignment.Initializer);
                    return;
                case Lib.PatternProperty property:
                    Visit(property.Key);
                    if (property.Value is Lib.AssignmentPattern value)
                    {
                        Visit(value.Target);
                        Visit(value.Initializer);
                    }
                    else
                    {
                        Visit(property.Value);
                    }

                    return;

                case Lib.UpdateExpression update:
                    if (FastCompiler.WithoutParentheses(update.Operand) is Lib.Identifier updated)
                    {
                        // `x++` stores ToNumeric(x), which is numeric exactly when x already is.
                        Store(NameOf(updated), Use(update));
                        if (!declared.Contains(NameOf(updated)))
                            owner.rejected.Add(NameOf(updated));
                        return;
                    }

                    Visit(update.Operand);
                    return;
                case Lib.UnaryExpression { Operator: Lib.UnaryOperator.Delete or Lib.UnaryOperator.Typeof } unary:
                    owner.RejectEveryNameIn(unary.Operand, renames);
                    return;

                case Lib.ForStatement loop when plans.TryGetValue(loop, out var plan):
                    LetLoop(loop, plan);
                    return;
                case Lib.ForInStatement loop:
                    Iteration(loop, loop.Left, loop.Right, loop.Body);
                    return;
                case Lib.ForOfStatement loop:
                    Iteration(loop, loop.Left, loop.Right, loop.Body);
                    return;

                case Lib.TryStatement statement:
                    if (statement.Handler?.Parameter is not (null or Lib.BindingIdentifier))
                        Visit(statement.Handler.Parameter);
                    Visit(statement.Block);
                    Visit(statement.Handler?.Body);
                    Visit(statement.Finalizer);
                    return;

                default:
                    Children(node);
                    return;
            }
        }

        private void Block(object block, IReadOnlyList<Lib.Statement> statements)
        {
            openBlocks.Add(block);
            if (functionDepth == 0)
                owner.OfferBlockConfinedDeclarations(statements, block);
            VisitAll(statements);
            openBlocks.RemoveAt(openBlocks.Count - 1);
        }

        private void NoteReference(string name)
        {
            if (owner.confinedTo.TryGetValue(name, out var owningBlock) && !openBlocks.Exists(open => ReferenceEquals(open, owningBlock)))
                owner.rejected.Add(name);
        }

        private void Read(string name)
        {
            if (!declared.Contains(name))
                owner.rejected.Add(name);
            NoteReference(name);
        }

        private void Store(string name, NumericUse value)
        {
            owner.assignments.Add((name, value));
            owner.NoteWrite(name);
            NoteReference(name);
        }

        private void Declarator(Lib.Pattern target, Lib.Expression init)
        {
            Visit(init);
            if (target is Lib.BindingIdentifier identifier)
                Declare(identifier.Name, Use(init));
            else
                owner.RejectEveryNameIn(target, null);
        }

        private void Declare(string name, NumericUse init)
        {
            if (init.Kind != NumericUseKind.None)
                owner.assignments.Add((name, init));
            NoteReference(name);
            owner.declaredNames.Add(name);
            if (functionDepth == 0 && (!owner.HasDominatingDeclaration(name) || owner.IsDominatingInit(init)))
                declared.Add(name);
        }

        private void Assignment(Lib.AssignmentExpression assignment)
        {
            var target = assignment.Target is Lib.Expression expression ? FastCompiler.WithoutParentheses(expression) : assignment.Target;
            switch (target)
            {
                case Lib.Identifier identifier:
                    var name = NameOf(identifier);
                    Store(name, Use(assignment));
                    if (assignment.Operator != Lib.AssignmentOperator.Assign && !declared.Contains(name))
                        owner.rejected.Add(name);
                    break;
                case Lib.MemberExpression:
                    Visit(target);
                    break;
                default:
                    owner.RejectEveryNameIn(target, renames);
                    break;
            }

            Visit(assignment.Value);
        }

        // ---- the loops, as the lowering makes them ---------------------------------------------------

        private void Iteration(Lib.Statement loop, Lib.SyntaxNode left, Lib.Expression right, Lib.Statement body)
        {
            if (!plans.TryGetValue(loop, out var plan))
            {
                if (left is Lib.VariableDeclaration { Declarations: var declarators })
                {
                    foreach (var declarator in declarators)
                        owner.RejectEveryNameIn(declarator.Target, null);
                }
                else
                {
                    owner.RejectEveryNameIn(left, renames);
                }

                Visit(right);
                Visit(body);
                return;
            }

            // Each value goes to the temporary, and the iteration's block declares the head's names from it.
            foreach (var carrier in plan.Carriers)
                owner.rejected.Add(carrier);
            Visit(right);
            var block = new object();
            openBlocks.Add(block);
            var statements = BodyOf(body, plan);
            if (functionDepth == 0)
                owner.OfferBlockConfinedDeclarations(statements, block);
            var head = ((Lib.VariableDeclaration)left).Declarations;
            for (var i = 0; i < head.Count; i++)
            {
                Read(plan.Carriers[i]);
                if (head[i].Target is Lib.BindingIdentifier identifier)
                    Declare(identifier.Name, NumericUse.Named(plan.Carriers[i]));
                else
                    owner.RejectEveryNameIn(head[i].Target, null);
            }

            VisitAll(statements);
            openBlocks.RemoveAt(openBlocks.Count - 1);
        }

        // The statements the iteration's block holds directly.
        private static IReadOnlyList<Lib.Statement> BodyOf(Lib.Statement body, FastCompiler.LoopPlan plan)
            => body is Lib.BlockStatement block && !plan.IsBodyNested ? block.Body : [body];

        private void LetLoop(Lib.ForStatement loop, FastCompiler.LoopPlan plan)
        {
            // The head: each declarator, and a temporary from each name it binds.
            var next = 0;
            foreach (var declarator in ((Lib.VariableDeclaration)loop.Init).Declarations)
            {
                Declarator(declarator.Target, declarator.Initializer);
                for (var count = BoundNames(declarator.Target); count > 0; count--, next++)
                {
                    Read(plan.Names[next]);
                    Declare(plan.Carriers[next], NumericUse.Named(plan.Names[next]));
                }
            }

            if (plan.StartedFlag != null)
                Declare(plan.StartedFlag, NumericUse.MadeLiteral);
            else if (loop.Update != null)
            {
                var carriers = new Dictionary<string, string>(System.StringComparer.Ordinal);
                for (var i = 0; i < plan.Names.Length; i++)
                    carriers.TryAdd(plan.Names[i], plan.Carriers[i]);
                var outer = renames;
                renames = carriers;
                Visit(loop.Update);
                renames = outer;
            }

            // The iteration's block: its names from the temporaries, a moved update, the test, the body and the copy back.
            var statements = BodyOf(loop.Body, plan);
            openBlocks.Add(new object());
            if (functionDepth == 0 && !plan.CopiesInFinally)
                owner.OfferBlockConfinedDeclarations(statements, openBlocks[^1]);
            for (var i = 0; i < plan.Names.Length; i++)
            {
                Read(plan.Carriers[i]);
                Declare(plan.Names[i], NumericUse.Named(plan.Carriers[i]));
            }

            if (plan.StartedFlag != null)
            {
                Read(plan.StartedFlag);
                Visit(loop.Update);
                Store(plan.StartedFlag, NumericUse.MadeLiteral);
            }

            Visit(loop.Test);
            if (plan.CopiesInFinally)
                Block(new object(), statements);
            else
                VisitAll(statements);
            for (var i = 0; i < plan.Names.Length; i++)
            {
                Store(plan.Carriers[i], NumericUse.Named(plan.Names[i]));
                Read(plan.Names[i]);
            }

            openBlocks.RemoveAt(openBlocks.Count - 1);
        }

        private static int BoundNames(Lib.SyntaxNode pattern)
        {
            var names = new List<string>();
            FastCompiler.AddBoundNames(pattern, names);
            return names.Count;
        }
    }
}
