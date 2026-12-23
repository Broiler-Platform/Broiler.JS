using System;
using System.Collections.Generic;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Rows SC1 and RS1 (milestone SJL-15.5, commit 6d; answers 132a, 164a and 183a): the lowering's scans over the code of functions
// and classes, read from the shared library's tree. Each decides how code is lowered, never what it means, and errs to the safe
// side: a name counted once too often keeps a cell, and one missed would leave a captured binding in a raw local.
partial class FastCompiler
{
    /// <summary>A scan, whose walk continues on a fresh stack where the tree is deep, as the bridged tree's walks do.</summary>
    internal abstract class SharedScan : SharedTreeWalk.Visitor
    {
        private StackSegment segment;

        internal sealed override unsafe void Visit(Lib.SyntaxNode node)
        {
            if (node == null)
                return;

            int self;
            var current = (nint)(&self);
            var outermost = !segment.IsAnchored;
            if (segment.ShouldSegment(current))
            {
                segment.Continue(() =>
                {
                    Enter(node);
                    return true;
                });
                return;
            }

            if (!outermost)
            {
                Enter(node);
                return;
            }

            try
            {
                Enter(node);
            }
            finally
            {
                segment.Release();
            }
        }

        /// <summary>What the scan does at a node; it steps into the node's children with <see cref="Children"/>.</summary>
        protected abstract void Enter(Lib.SyntaxNode node);

        protected void Children(Lib.SyntaxNode node) => base.Visit(node);
    }

    /// <summary>
    /// The names a function's nested functions mention, and whether it holds one, or code that can reach a name it does not
    /// mention: a <c>with</c>, a <c>debugger</c>, or a nested function with one of these or a direct eval.
    /// </summary>
    /// <remarks>
    /// A name is any identifier of a nested function's code, a property's and an element's name among them: a capture names
    /// the binding, so the set holds every one. Decorators are left out, since none runs, and `new.target`, which names nothing. A catch parameter that is one name
    /// is the clause's own binding and no mention; a pattern's keys and defaults are expressions like any other.
    /// </remarks>
    private sealed class CapturedNameScan(HashSet<string> captured) : SharedScan
    {
        private int depth;

        public bool HasNestedFunction { get; private set; }

        /// <summary>Whether code scanned can reach a name it does not mention.</summary>
        public bool Dynamic { get; private set; }

        /// <summary>Scans <paramref name="node"/> as a nested function's code.</summary>
        public void VisitNested(Lib.SyntaxNode node)
        {
            depth++;
            Visit(node);
            depth--;
        }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.FunctionNode or Lib.StaticBlock:
                    HasNestedFunction = true;
                    depth++;
                    Children(node);
                    depth--;
                    return;
                case Lib.Decorator or Lib.MetaProperty:
                    return;
                case Lib.WithStatement or Lib.DebuggerStatement:
                    Dynamic = true;
                    break;
                case Lib.CatchClause { Parameter: Lib.BindingIdentifier } clause:
                    Visit(clause.Body);
                    return;
                case Lib.CallExpression call when depth > 0 && WithoutParentheses(call.Callee) is Lib.Identifier { Name: "eval" }:
                    Dynamic = true;
                    break;
            }

            if (depth > 0 && NameOf(node) is { } name)
                captured.Add(name);
            Children(node);
        }

        private static string NameOf(Lib.SyntaxNode node) => node switch
        {
            Lib.Identifier identifier => identifier.Name,
            Lib.BindingIdentifier identifier => identifier.Name,
            Lib.IdentifierName name => name.Name,
            _ => null,
        };
    }

    // The plan of TryPlanScalarReplacement for a function of the library's tree.
    private static bool TryPlanScalarReplacement(Lib.FunctionNode function, out IReadOnlySet<string> capturedNames,
        out IReadOnlySet<string> hoistedCapturedNames, out bool hasNestedFunction)
    {
        var captured = new HashSet<string>(StringComparer.Ordinal);
        var scan = new CapturedNameScan(captured);
        foreach (var statement in function.Body)
            scan.Visit(statement);
        scan.Visit(function.ExpressionBody);

        hasNestedFunction = scan.HasNestedFunction;
        capturedNames = NoCapturedNames;
        hoistedCapturedNames = NoCapturedNames;
        if (scan.Dynamic)
            return false;

        capturedNames = captured;
        HashSet<string> hoisted = null;
        foreach (var statement in function.Body)
        {
            var current = statement;
            while (current is Lib.LabelledStatement labelled)
                current = labelled.Body;

            if (current is Lib.FunctionDeclaration declaration)
                new CapturedNameScan(hoisted ??= new HashSet<string>(StringComparer.Ordinal)).Visit(declaration.Function);
        }

        if (hoisted != null)
            hoistedCapturedNames = hoisted;
        return true;
    }

    // In the join's check mode: the scan finds every name and every hazard the bridged tree's scan finds. It may find more: a
    // catch pattern's, and a name the for-loop pass renamed; a name that is a loop's temporary, <depth>:<n>, is the pass's own
    // and is in no list of declarations these sets are asked for.
    private static void CheckCapturedNames(Lib.FunctionNode function, bool planned, IReadOnlySet<string> captured, IReadOnlySet<string> hoisted, bool hasNested,
        bool bridgedPlanned, IReadOnlySet<string> bridgedCaptured, IReadOnlySet<string> bridgedHoisted, bool bridgedHasNested)
    {
        var holds = (!planned || bridgedPlanned) && (hasNested || !bridgedHasNested);
        if (planned)
        {
            foreach (var name in bridgedCaptured)
                holds &= name.Contains(':') || name[0] == '#' || name == "this" || captured.Contains(name);
            foreach (var name in bridgedHoisted)
                holds &= name.Contains(':') || name[0] == '#' || name == "this" || hoisted.Contains(name);
        }

        if (!holds)
            throw new InvalidOperationException("The scan of the shared tree misses a name or a hazard of the function at " + function.Span.Offset + ".");
    }

    // In the join's check mode: the numeric tier answers alike of a function from either tree, with each name's reason and, where
    // its switches are off too, each population it could speculate on.
    private void CheckNumericSource(in NumericSource source, FunctionParameterFacts facts)
    {
        // The bridged tree's answer is of the function the for-loop pass prepared.
        var bridged = new NumericSource(preparedFunctions[source.Shared.Span.Offset], null, null);
        if (!NumericLocalAnalysis.SameAnswers(source, bridged)
            || !NumericLoopPlanner.Same(NumericLoopPlanner.TryCreate(source, facts.IsGenerator, facts.IsAsync), NumericLoopPlanner.TryCreate(bridged, facts.IsGenerator, facts.IsAsync))
            || TieringRecompileContract.Admits(source, false) != TieringRecompileContract.Admits(bridged, false))
        {
            throw new InvalidOperationException("The numeric tier reads the function at " + source.Shared.Span.Offset + " differently from the two trees.");
        }
    }

    /// <summary>Every function of a bridged tree, by its offset.</summary>
    private sealed class PreparedFunctions : Broiler.JavaScript.Ast.AstReduce
    {
        private readonly Dictionary<int, Broiler.JavaScript.Ast.Expressions.AstFunctionExpression> functions = [];

        internal static Dictionary<int, Broiler.JavaScript.Ast.Expressions.AstFunctionExpression> Of(Broiler.JavaScript.Ast.AstNode tree)
        {
            var walk = new PreparedFunctions();
            walk.Visit(tree);
            return walk.functions;
        }

        protected override Broiler.JavaScript.Ast.AstNode VisitFunctionExpression(Broiler.JavaScript.Ast.Expressions.AstFunctionExpression function)
        {
            functions.TryAdd(function.Start.Span.Offset, function);
            return base.VisitFunctionExpression(function);
        }

        protected override Broiler.JavaScript.Ast.VariableDeclarator VisitVariableDeclarator(Broiler.JavaScript.Ast.VariableDeclarator declarator)
        {
            Visit(declarator.Identifier);
            Visit(declarator.Init);
            return declarator;
        }

        protected override Broiler.JavaScript.Ast.ObjectProperty VisitObjectProperty(Broiler.JavaScript.Ast.ObjectProperty property)
        {
            Visit(property.Key);
            Visit(property.Value);
            Visit(property.Init);
            return property;
        }

        protected override Broiler.JavaScript.Ast.Misc.Case VisitCase(Broiler.JavaScript.Ast.Misc.Case @case)
        {
            Visit(@case.Test);
            foreach (var statement in @case.Statements)
                Visit(statement);
            return @case;
        }

        protected override Broiler.JavaScript.Ast.AstNode VisitTryStatement(Broiler.JavaScript.Ast.Statements.AstTryStatement tryStatement)
        {
            Visit(tryStatement.CatchParam);
            return base.VisitTryStatement(tryStatement);
        }
    }

    /// <summary>The names a constructor binds anywhere in it, as BindingNameCollector collects them from the bridged tree.</summary>
    private sealed class BoundNameScan : SharedScan
    {
        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        protected override void Enter(Lib.SyntaxNode node)
        {
            if (node is Lib.BindingIdentifier identifier)
                Names.Add(identifier.Name);
            Children(node);
        }
    }

    // InitializersNeedTheirOwnScope for a constructor and fields of the library's tree.
    private static bool InitializersNeedTheirOwnScope(Lib.FunctionNode constructor, List<Lib.Expression> initializers)
    {
        if (initializers.Count == 0)
            return false;

        var mentioned = new HashSet<string>(StringComparer.Ordinal);
        var scan = new CapturedNameScan(mentioned);
        foreach (var initializer in initializers)
            scan.VisitNested(initializer);

        if (scan.Dynamic)
            return true;

        var bound = new BoundNameScan();
        bound.Visit(constructor);
        return bound.Names.Overlaps(mentioned);
    }

    /// <summary>Whether a computed class key holds a store (ComputedKeyContainsStore), at any depth.</summary>
    private sealed class StoreScan : SharedScan
    {
        public bool Found { get; private set; }

        protected override void Enter(Lib.SyntaxNode node)
        {
            if (node is Lib.AssignmentExpression or Lib.UpdateExpression or Lib.UnaryExpression { Operator: Lib.UnaryOperator.Delete })
                Found = true;
            if (!Found)
                Children(node);
        }
    }

    /// <summary>
    /// Whether a computed class key suspends the function around it: an <c>await</c> or a <c>yield</c> outside any function
    /// in the key. A class in the key evaluates its superclass and its own computed keys there too.
    /// </summary>
    private sealed class SuspensionScan : SharedScan
    {
        public bool Found { get; private set; }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.AwaitExpression or Lib.YieldExpression:
                    Found = true;
                    return;
                case Lib.FunctionNode or Lib.StaticBlock or Lib.Decorator:
                    return;
                case Lib.FieldDefinition field:
                    Visit(field.Key);
                    return;
            }

            if (!Found)
                Children(node);
        }
    }

    /// <summary>
    /// Whether eval code writes, updates, deletes or binds <c>arguments</c> outside its non-arrow functions (row RS2; commit
    /// 8a): <see cref="EvalArgumentsWriteScan"/>'s rules over the shared tree, which that scan's remarks give.
    /// </summary>
    private sealed class ArgumentsWriteScan : SharedScan
    {
        private const string Arguments = "arguments";

        public bool Found { get; private set; }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                // A non-arrow function binds its own. A declaration's name is bound outside it, and an expression's inside.
                case Lib.FunctionDeclaration declaration:
                    Found |= declaration.Function.Name?.Name == Arguments;
                    return;
                case Lib.FunctionNode { IsArrow: false } or Lib.StaticBlock:
                    return;
                case Lib.BindingIdentifier { Name: Arguments }:
                    Found = true;
                    return;
                case Lib.AssignmentExpression assignment:
                    Found |= Names(assignment.Target);
                    break;
                case Lib.UpdateExpression update:
                    Found |= Names(update.Operand);
                    break;
                case Lib.UnaryExpression { Operator: Lib.UnaryOperator.Delete } delete:
                    Found |= Names(delete.Operand);
                    break;
                case Lib.ForInStatement { Left: not Lib.VariableDeclaration } loop:
                    Found |= Names(loop.Left);
                    break;
                case Lib.ForOfStatement { Left: not Lib.VariableDeclaration } loop:
                    Found |= Names(loop.Left);
                    break;
                case Lib.ObjectPattern pattern:
                    Found |= Names(pattern);
                    break;
            }

            if (!Found)
                Children(node);
        }

        // Whether a target is the name or a pattern with a target that is, at any depth. A pattern's key of that name counts
        // too, as the bridged scan counts it: it errs to the side of no plan. A member writes a property, not the binding.
        private static bool Names(Lib.SyntaxNode target)
        {
            switch (target)
            {
                case Lib.Expression expression when WithoutParentheses(expression) is Lib.Identifier identifier:
                    return identifier.Name == Arguments;
                case Lib.BindingIdentifier identifier:
                    return identifier.Name == Arguments;
                case Lib.TargetPattern pattern:
                    return Names(pattern.Target);
                case Lib.AssignmentPattern assignment:
                    return Names(assignment.Target);
                case Lib.RestElement rest:
                    return Names(rest.Argument);
                case Lib.ArrayPattern array:
                    foreach (var element in array.Elements)
                    {
                        if (element != null && Names(element))
                            return true;
                    }

                    return false;
                case Lib.ObjectPattern @object:
                    foreach (var property in @object.Properties)
                    {
                        if (property is Lib.PatternProperty { Key: var key, Value: var value }
                            ? key is Lib.IdentifierName { Name: Arguments } || Names(value)
                            : Names(property))
                            return true;
                    }

                    return false;
                default:
                    return false;
            }
        }
    }

    private bool EvalCodeWritesArguments(Broiler.JavaScript.Ast.AstProgram program)
    {
        if (SharedProgramOf(program) is not { } shared)
            return EvalArgumentsWriteScan.Finds(program, programDeclarations);

        // Every declaration of the name is a node of the tree, so the program's list of declarations is not asked.
        var scan = new ArgumentsWriteScan();
        scan.Visit(shared);
        if (SharedJoin.IsChecking && scan.Found != EvalArgumentsWriteScan.Finds(program, programDeclarations))
            throw new InvalidOperationException("The scan of the shared tree for a write to eval code's `arguments` answers differently.");

        return scan.Found;
    }

    /// <summary>
    /// Whether an object literal's method, getter or setter uses <c>super</c>, or a direct eval, which may: in its parameters
    /// and its body, through arrows, which take the home object of the method around them, and into no other function.
    /// </summary>
    private sealed class SuperScan : SharedScan
    {
        public bool Found { get; private set; }

        protected override void Enter(Lib.SyntaxNode node)
        {
            if (node is Lib.SuperExpression || (node is Lib.CallExpression call && WithoutParentheses(call.Callee) is Lib.Identifier { Name: "eval" }))
                Found = true;
            if (!Found && node is not (Lib.FunctionNode { IsArrow: false } or Lib.StaticBlock or Lib.Decorator))
                Children(node);
        }

        internal static bool Finds(Lib.ObjectLiteral literal)
        {
            var scan = new SuperScan();
            foreach (var property in literal.Properties)
            {
                if (property is not Lib.PropertyDefinition { PropertyKind: not (Lib.PropertyKind.Init or Lib.PropertyKind.Shorthand), Value: Lib.FunctionExpression { Function: var method } })
                    continue;

                foreach (var parameter in method.Parameters)
                    scan.Visit(parameter);
                foreach (var statement in method.Body)
                    scan.Visit(statement);
                if (scan.Found)
                    return true;
            }

            return false;
        }
    }
}
