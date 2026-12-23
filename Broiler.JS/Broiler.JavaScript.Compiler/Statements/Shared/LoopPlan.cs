using System;
using System.Collections.Generic;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// How a loop whose head declares <c>let</c> variables, or a <c>for</c>-<c>in</c> or <c>for</c>-<c>of</c> whose head declares
    /// any lexical ones, is lowered with fresh variables for each iteration: what the for-loop pass
    /// (<see cref="ForLoopPreparation"/>, whose remarks give the reasons) decides, read from the shared library's loop
    /// (milestone SJL-15.5, commit 9d; rows DE1, DE2 and SC1, answer 180a).
    /// </summary>
    /// <param name="names">The head's names, in source order.</param>
    /// <param name="carriers">
    /// The temporaries that carry a value from one iteration to the next: one per name of a <c>let</c> head, and one per
    /// declarator of a <c>for</c>-<c>in</c> or <c>for</c>-<c>of</c> head.
    /// </param>
    /// <param name="startedFlag">The temporary that tells the first iteration apart, where the update moves into the body, or null.</param>
    /// <param name="isBodyNested">Whether the body keeps a block of its own inside the iteration's, since it declares a name that the head declares or reads.</param>
    /// <param name="copiesInFinally">Whether the copy back into the carriers runs in a <c>finally</c>, since the body can <c>continue</c>.</param>
    internal sealed class LoopPlan(string[] names, string[] carriers, string startedFlag, bool isBodyNested, bool copiesInFinally)
    {
        internal string[] Names { get; } = names;

        internal string[] Carriers { get; } = carriers;

        internal string StartedFlag { get; } = startedFlag;

        internal bool IsBodyNested { get; } = isBodyNested;

        internal bool CopiesInFinally { get; } = copiesInFinally;

        internal bool Equals(LoopPlan other)
            => Names.AsSpan().SequenceEqual(other.Names) && Carriers.AsSpan().SequenceEqual(other.Carriers) && StartedFlag == other.StartedFlag
                && IsBodyNested == other.IsBodyNested && CopiesInFinally == other.CopiesInFinally;
    }

    /// <summary>
    /// Makes the plan of every such loop of a program, in one walk. The temporaries are numbered in the pass's order: source
    /// order, and a loop after everything inside it (decision D22).
    /// </summary>
    private sealed class LoopPlanner(int directEvalDepth) : SharedScan
    {
        private readonly Dictionary<Lib.Statement, LoopPlan> plans = new(System.Collections.Generic.ReferenceEqualityComparer.Instance);
        private int temporaries;
        private int continues;

        internal static Dictionary<Lib.Statement, LoopPlan> PlansOf(Lib.ProgramNode program, int directEvalDepth)
        {
            var planner = new LoopPlanner(directEvalDepth);
            planner.Visit(program);
            return planner.plans;
        }

        private string NewTemporary() => ForLoopPreparation.TemporaryName(directEvalDepth, ++temporaries);

        private string[] NewTemporaries(int count)
        {
            var made = new string[count];
            for (var i = 0; i < count; i++)
                made[i] = NewTemporary();
            return made;
        }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.Decorator:
                    return;
                case Lib.ContinueStatement:
                    continues++;
                    return;
                case Lib.ForStatement { Init: Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Let } head } loop:
                {
                    // Only the body's count, a function's in it among them, as the bridge counts them.
                    Visit(head);
                    Visit(loop.Test);
                    Visit(loop.Update);
                    var before = continues;
                    Visit(loop.Body);
                    plans.Add(loop, LetLoop(loop, head, continues != before));
                    return;
                }
                case Lib.ForInStatement { Left: Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var } head } loop:
                    Children(node);
                    plans.Add(loop, IterationLoop(head, loop.Body));
                    return;
                case Lib.ForOfStatement { Left: Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var } head } loop:
                    Children(node);
                    plans.Add(loop, IterationLoop(head, loop.Body));
                    return;
                default:
                    Children(node);
                    return;
            }
        }

        private LoopPlan LetLoop(Lib.ForStatement loop, Lib.VariableDeclaration head, bool containsContinue)
        {
            var names = NamesOf(head);
            var carriers = NewTemporaries(names.Length);
            var read = new HeadNameScan();
            read.Visit(loop.Update);
            // An update that holds a function captures the iteration's variables, and a direct eval's code reads them at run time.
            var updateMoves = loop.Update != null && (read.HasFunction || read.Names.Contains("eval"));
            var startedFlag = updateMoves ? NewTemporary() : null;
            read.Visit(loop.Test);
            return new LoopPlan(names, carriers, startedFlag, DeclaresAny(loop.Body, names, read.Names), names.Length > 0 && (updateMoves || containsContinue));
        }

        private LoopPlan IterationLoop(Lib.VariableDeclaration head, Lib.Statement body)
        {
            var names = NamesOf(head);
            return new LoopPlan(names, NewTemporaries(head.Declarations.Count), null, DeclaresAny(body, names, null), false);
        }

        private static string[] NamesOf(Lib.VariableDeclaration declaration)
        {
            var names = new List<string>();
            foreach (var declarator in declaration.Declarations)
                AddBoundNames(declarator.Target, names);
            return names.ToArray();
        }

        // Whether a body that is a block declares, itself, a name of the head's or one its test or update reads. Where one of
        // them names `eval`, it may read any.
        private static bool DeclaresAny(Lib.Statement body, string[] headNames, HashSet<string> readNames)
        {
            if (body is not Lib.BlockStatement block)
                return false;

            var readsAny = readNames != null && readNames.Contains("eval");
            var declared = new List<string>();
            foreach (var statement in block.Body)
            {
                switch (statement)
                {
                    case Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var } lexical:
                        foreach (var declarator in lexical.Declarations)
                            AddBoundNames(declarator.Target, declared);
                        break;
                    case Lib.ClassDeclaration { Class.Name: { } name }:
                        declared.Add(name.Name);
                        break;
                    case Lib.FunctionDeclaration { Function.Name: { } name }:
                        declared.Add(name.Name);
                        break;
                }
            }

            foreach (var name in declared)
            {
                if (readsAny || Array.IndexOf(headNames, name) >= 0 || (readNames != null && readNames.Contains(name)))
                    return true;
            }

            return false;
        }
    }

    /// <summary>The names a pattern binds, in source order.</summary>
    internal static void AddBoundNames(Lib.SyntaxNode pattern, List<string> names)
    {
        switch (pattern)
        {
            case Lib.BindingIdentifier identifier:
                names.Add(identifier.Name);
                break;
            case Lib.AssignmentPattern assignment:
                AddBoundNames(assignment.Target, names);
                break;
            case Lib.RestElement rest:
                AddBoundNames(rest.Argument, names);
                break;
            case Lib.ArrayPattern array:
                foreach (var element in array.Elements)
                    AddBoundNames(element, names);
                break;
            case Lib.ObjectPattern @object:
                foreach (var property in @object.Properties)
                    AddBoundNames(property is Lib.PatternProperty entry ? entry.Value : property, names);
                break;
        }
    }

    /// <summary>Every name in a loop's test or update, a property's among them, and whether a function stands there.</summary>
    private sealed class HeadNameScan : SharedScan
    {
        internal HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        internal bool HasFunction { get; private set; }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.Decorator or Lib.MetaProperty:
                    return;
                case Lib.FunctionNode or Lib.StaticBlock:
                    HasFunction = true;
                    break;
                case Lib.Identifier identifier:
                    Names.Add(identifier.Name);
                    return;
                case Lib.BindingIdentifier identifier:
                    Names.Add(identifier.Name);
                    return;
                case Lib.IdentifierName name:
                    Names.Add(name.Name);
                    return;
            }

            Children(node);
        }
    }

    // In the join's check mode: each loop's plan is what the for-loop pass did with the loop, and no loop has one alone.
    private static void CheckLoopPlans(Dictionary<Lib.Statement, LoopPlan> plans, ForLoopPreparation.Record record)
    {
        var byOffset = new Dictionary<int, LoopPlan>();
        foreach (var (loop, plan) in plans)
            byOffset.Add(loop.Span.Offset, plan);

        foreach (var (loop, prepared) in record.Loops)
        {
            if (!byOffset.TryGetValue(loop.Start.Span.Offset, out var plan) || !plan.Equals(prepared))
                throw new InvalidOperationException("The plan of the loop at " + loop.Start.Span.Offset + " differs from what the for-loop pass did.");
        }

        if (record.Loops.Count != plans.Count)
            throw new InvalidOperationException("The plans hold " + plans.Count + " loops, and the for-loop pass rewrote " + record.Loops.Count + ".");
    }
}
