using System.Collections.Generic;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser.SharedSyntax;
using Sem = Broiler.ECMAScript.Semantics;

#pragma warning disable BJS0002 // This file is one of the compiler's two obsolete types, which name the old tree's.

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The names a function references but does not itself bind: a facade over the shared library's semantic model.
/// </summary>
/// <remarks>
/// <para>
/// Until milestone SJL-15.5's commit 10e this was a walk of its own over the old tree. The model answers it now: the tree's tokens
/// hold the source, which is parsed again, and a function is found in it by its position. The compiler reads the model's names
/// without this type. Two answers differ from the walk's: <c>this</c> is no name of the model's, so it is in no set; and a name used
/// in a nested pattern's default or key, or in a decorator, is there, which the walk missed.
/// </para>
/// <para>
/// <b>Over-approximation is safe and under-approximation is a miscompile.</b> A function whose source cannot be parsed again, of a
/// tree made by hand or from a part of a source, is reported as <see cref="Dynamic"/>, which claims nothing about its names.
/// </para>
/// </remarks>
[System.Obsolete(CompilerObsoleteMarks.FreeNames, DiagnosticId = CompilerObsoleteMarks.DiagnosticId)]
public sealed class FreeNameScan
{
    /// <summary>Names referenced and not bound anywhere inside the function.</summary>
    public readonly HashSet<string> Free = new(System.StringComparer.Ordinal);

    /// <summary>The same names as <see cref="Free"/>, in the order of their first reference in the source.</summary>
    public readonly List<string> FreeInOrder = [];

    /// <summary>
    /// The function, or one inside it, can reach a binding it never names: a direct <c>eval</c> or a <c>with</c>. No set of names
    /// describes it, so it cannot be deferred.
    /// </summary>
    public bool Dynamic { get; internal set; }

    /// <summary>
    /// The function is a named function <em>expression</em> whose code references its own name, which is bound inside it and so is
    /// not in <see cref="Free"/>, though this engine keeps that binding outside the function.
    /// </summary>
    public bool SelfNameReferenced { get; internal set; }

    /// <summary>Every function in <paramref name="root"/>, with its own free names.</summary>
    public static Dictionary<AstFunctionExpression, FreeNameScan> ForProgram(AstNode root)
    {
        var all = new Dictionary<AstFunctionExpression, FreeNameScan>();
        var functions = new List<AstFunctionExpression>();
        new Functions(functions).Visit(root);
        if (functions.Count == 0)
            return all;

        var model = ModelOf(functions[0].Start.Span.Source, functions);
        foreach (var function in functions)
            all[function] = model.TryGetValue(function.Start.Span.Offset, out var scan) ? scan : new FreeNameScan { Dynamic = true };

        return all;
    }

    /// <summary>The free names of <paramref name="function"/> alone.</summary>
    public static FreeNameScan Of(AstFunctionExpression function)
        => ForProgram(function)[function];

    // The answers of the source's functions, by their position. The goal the tree was parsed with is not known: the first that
    // accepts the source and holds the functions is taken, eval code inside a function's among them.
    private static Dictionary<int, FreeNameScan> ModelOf(string source, List<AstFunctionExpression> functions)
    {
        if (source == null)
            return [];

        var code = new StringSpan(source);
        ParseRequest[] requests =
        [
            SyntaxRequests.For(code, ParseGoal.Script, buildSemanticModel: true),
            SyntaxRequests.For(code, ParseGoal.Module, topLevelAwait: true, buildSemanticModel: true),
            SyntaxRequests.For(code, ParseGoal.Script, topLevelAwait: true, buildSemanticModel: true),
            SyntaxRequests.For(code, ParseGoal.Eval, context: new InheritedContext { InFunction = true, InMethod = true, InDerivedConstructor = true }, buildSemanticModel: true),
        ];
        foreach (var request in requests)
        {
            var result = SyntaxThread.OnParseThread(() => SyntaxParser.Parse(request));
            if (result.Outcome != ParseOutcome.Accepted || result.Model == null)
                continue;

            var answers = AnswersOf(result.Model);
            if (functions.TrueForAll(function => answers.ContainsKey(function.Start.Span.Offset)))
                return answers;
        }

        return [];
    }

    private static Dictionary<int, FreeNameScan> AnswersOf(Sem.SemanticModel model)
    {
        var answers = new Dictionary<int, FreeNameScan>();
        foreach (var function in model.Functions)
        {
            if (function.Node is not (FunctionNode or StaticBlock))
                continue;

            var facts = model.EnvironmentOf(function.Node);
            var scan = new FreeNameScan { Dynamic = facts.DirectEvalOrWithWithin, SelfNameReferenced = facts.FunctionNameReferenced };
            foreach (var name in model.FreeNames(function.Node))
            {
                if (scan.Free.Add(name))
                    scan.FreeInOrder.Add(name);
            }

            answers[function.Node.Span.Offset] = scan;
        }

        return answers;
    }

    // Every function of a tree, one inside another among them.
    private sealed class Functions(List<AstFunctionExpression> functions) : AstReduce
    {
        protected override AstNode VisitFunctionExpression(AstFunctionExpression function)
        {
            functions.Add(function);
            var parameters = function.Params.GetFastEnumerator();
            while (parameters.MoveNext(out var parameter))
                VisitVariableDeclarator(parameter);

            Visit(function.Body);
            return function;
        }

        // AstReduce leaves these containers to the visitors that need them.
        protected override Broiler.JavaScript.Ast.VariableDeclarator VisitVariableDeclarator(Broiler.JavaScript.Ast.VariableDeclarator declarator)
        {
            Visit(declarator.Identifier);
            Visit(declarator.Init);
            return declarator;
        }

        protected override ObjectProperty VisitObjectProperty(ObjectProperty property)
        {
            Visit(property.Key);
            Visit(property.Value);
            Visit(property.Init);
            return property;
        }

        protected override Case VisitCase(Case @case)
        {
            Visit(@case.Test);
            var statements = @case.Statements.GetFastEnumerator();
            while (statements.MoveNext(out var statement))
                Visit(statement);
            return @case;
        }
    }
}
