using System;
using System.Collections.Generic;
using Broiler.JavaScript.ExpressionCompiler;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Rows SC1 and RS1 (milestone SJL-15.5, commit 6d; answers 132a, 164a and 183a): the lowering's scans over the code of functions
// and classes, read from the shared library's tree. Each decides how code is lowered, never what it means, and errs to the safe
// side: a name counted once too often keeps a cell, and one missed would leave a captured binding in a raw local.
partial class FastCompiler
{
    /// <summary>A scan, whose walk continues on a fresh stack where the tree is deep.</summary>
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

    /// <summary>
    /// Whether an arrow uses the <c>this</c> around it, itself or in an arrow inside it; a <c>super</c> uses it too. Another
    /// function, a field's value and a static block have a <c>this</c> of their own.
    /// </summary>
    private sealed class OuterThisScan : SharedScan
    {
        private bool found;

        public static bool UsedBy(Lib.SyntaxNode arrow)
        {
            var scan = new OuterThisScan();
            scan.Visit(arrow);
            return scan.found;
        }

        protected override void Enter(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.ThisExpression or Lib.SuperExpression:
                    found = true;
                    return;
                case Lib.FunctionNode { IsArrow: false } or Lib.StaticBlock or Lib.Decorator:
                    return;
                case Lib.FieldDefinition field:
                    Visit(field.Key);
                    return;
            }

            if (!found)
                Children(node);
        }
    }

    // TryPlanScalarReplacement for code that holds no direct eval and no `with`, of a function that does not suspend.
    //
    // A function declaration at the body's own top level exists from the function's entry, so what it captures can be read before the
    // variable's initializer runs (docs/performance-roadmap.md item 3-7). One further in, in a block, an `if`, a loop, a `try` or a
    // `switch`, has its binding hoisted (Annex B) but not its value. A labelled one hoists as one without a label does.
    private static bool TryPlanScalarReplacement(Lib.SyntaxNode function, out IReadOnlySet<string> capturedNames,
        out IReadOnlySet<string> hoistedCapturedNames, out bool hasNestedFunction)
    {
        var captured = new HashSet<string>(StringComparer.Ordinal);
        var scan = new CapturedNameScan(captured);
        var body = function is Lib.StaticBlock block ? block.Body : ((Lib.FunctionNode)function).Body;
        foreach (var statement in body)
            scan.Visit(statement);
        scan.Visit((function as Lib.FunctionNode)?.ExpressionBody);

        hasNestedFunction = scan.HasNestedFunction;
        capturedNames = NoCapturedNames;
        hoistedCapturedNames = NoCapturedNames;
        if (scan.Dynamic)
            return false;

        capturedNames = captured;
        HashSet<string> hoisted = null;
        foreach (var statement in body)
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

    /// <summary>The names a constructor binds anywhere in it.</summary>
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
    /// Whether eval code writes, updates, deletes or binds <c>arguments</c> outside its non-arrow functions (row RS2; commits
    /// 3b and 8a): such a program takes no inherited-arguments plan.
    /// </summary>
    /// <remarks>
    /// Outside a non-arrow function are the top level, its blocks, and arrows at any depth with their parameters. There it looks for
    /// an assignment whose target names <c>arguments</c>, an increment, a decrement or a <c>delete</c> of it, a for-in or for-of head
    /// that names it, and a binding of it: a function declaration, a declarator, a catch parameter, a parameter or a class. A
    /// non-arrow function is not entered, since it binds its own.
    /// </remarks>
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
        // too: it errs to the side of no plan. A member writes a property, not the binding.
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

    // Whether a program of eval code writes its caller's `arguments`. Every declaration of the name is a node of the tree.
    private static bool EvalCodeWritesArguments(Lib.ProgramNode program)
    {
        var scan = new ArgumentsWriteScan();
        scan.Visit(program);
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
