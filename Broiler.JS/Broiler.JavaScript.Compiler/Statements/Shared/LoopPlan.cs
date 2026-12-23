using System.Globalization;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Misc;
using System;
using System.Collections.Generic;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// How a loop whose head declares <c>let</c> variables, or a <c>for</c>-<c>in</c> or <c>for</c>-<c>of</c> whose head declares
    /// any lexical ones, is lowered with fresh variables for each iteration, read from the shared library's loop
    /// (milestone SJL-15.5, commit 9d; rows DE1, DE2 and SC1, answer 180a).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>A <c>let</c> loop.</b> The head's own scope binds its names once, so that a closure made in an initializer sees them
    /// (<c>for (let i = (f = () => i, 0); …)</c>), and beside them a temporary for each, a carrier, which takes the value from
    /// one iteration to the next. Each iteration's block binds the names again from the carriers. ForBodyEvaluation copies the
    /// variables after the body and before the update, so what the body leaves in a name goes back to its carrier at the end of
    /// the body: without the copy <c>for (let x = 0; x &lt; 10;) { x++; }</c> never ended. A <c>continue</c> jumps past the end
    /// of the body, so a body that holds one takes the copy in a <c>finally</c>; any other keeps the hot shape free of it.
    /// </para>
    /// <para>
    /// <b>The test</b> is evaluated at the top of the iteration's block, since a closure made in it captures that iteration's
    /// variables. <b>The update</b> runs beside the iterations, on the carriers, unless it holds a function, which captures the
    /// variables of the iteration it precedes, or a direct eval, whose code finds the names at run time: then it runs at the top of
    /// the iteration's block, before the test, and a flag skips it in the first iteration.
    /// </para>
    /// <para>
    /// <b>The body</b> gives its statements to the iteration's block, unless it declares, itself, a name of the head's, or one the
    /// test or the update reads: it then keeps a block of its own. A <c>var</c> cannot collide.
    /// </para>
    /// <para>
    /// <b>Completion values.</b> A loop completes with ForBodyEvaluation's V: the last value other than empty that an iteration of
    /// its body completed with, or the value a <c>break</c> carries, by UpdateEmpty. What a plan adds is not the body's, so the
    /// lowering keeps it out of V (<see cref="LoopBookkeeping"/>).
    /// </para>
    /// <para>
    /// <b>Temporaries' names</b> (Broiler.VM's JSD-0080, decision D22) are <c>&lt;d&gt;:&lt;n&gt;</c>: <c>d</c> is the direct-eval
    /// depth the code is compiled at, and <c>n</c> counts the temporaries of one program, from 1. A name with a colon is never an
    /// identifier, so no program can name, declare or shadow one. A direct eval's code is compiled at one more than the depth of the
    /// code that calls it, and any other code at 0, so along a chain of direct evals the names differ from those of every
    /// compilation around them: a temporary that eval code declares in its caller's variable environment never shares a name with
    /// the caller's own, however late the caller runs.
    /// </para>
    /// </remarks>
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
    }

    /// <summary>
    /// Makes the plan of every such loop of a program, in one walk. The temporaries are numbered in source
    /// order, and a loop's after those of everything inside it (decision D22).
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

        private string NewTemporary() => directEvalDepth.ToString(CultureInfo.InvariantCulture) + ":" + (++temporaries).ToString(CultureInfo.InvariantCulture);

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
                    // Only the body's count, a function's in it among them: one counted too many costs a `finally`, and one
                    // missed would skip the copy back.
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

    // A block's declarations where a loop's names and its body's meet in it: the loop's first, then the body's, each once; null where
    // neither has a name.
    private static IFastEnumerable<StringSpan> Combine(IFastEnumerable<StringSpan> loopNames, IFastEnumerable<StringSpan> bodyNames)
    {
        var hasLoop = loopNames != null && loopNames.Count > 0;
        var hasBody = bodyNames != null && bodyNames.Count > 0;
        if (!hasLoop || !hasBody)
            return hasLoop ? loopNames : hasBody ? bodyNames : null;

        var combined = new Sequence<StringSpan>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var names in new[] { loopNames, bodyNames })
        {
            var en = names.GetFastEnumerator();
            while (en.MoveNext(out var name))
            {
                if (seen.Add(name.Value))
                    combined.Add(name);
            }
        }

        return combined;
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
}
