using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitImportCall(AstImportCall node)
    {
        if (TryLowerShared(node, out var lowered))
            return lowered;

        return ImportCall(node.Source, node.Options);
    }

    // Row SC1 (commit 7a): the body of both paths, given the bridged nodes of the specifier and of the options, or null.
    private BExpression ImportCall(AstExpression source, AstExpression options)
    {
        var specifier = VisitExpression(source);

        // Resolve the host-provided `import` loader the way a bare identifier reference would:
        // inside a module it is the injected loader parameter; in a plain script it resolves to
        // the (absent) global, so actually calling it throws — but `import(...)` still compiles,
        // which is all an unexecuted ImportCall (e.g. one inside an uncalled arrow) needs.
        var importVar = scope.Top.GetVariable("import");
        var importFn = importVar?.Expression ?? JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName("import"));

        // import(specifier) → import(undefined-this, specifier). A second options argument, when
        // present, is evaluated (for its observable side effects) and forwarded; the loader
        // ignores any extra argument. The host import function returns a Promise.
        var args = options != null
            ? ArgumentsBuilder.New(JSUndefinedBuilder.Value, specifier, VisitExpression(options))
            : ArgumentsBuilder.New(JSUndefinedBuilder.Value, specifier);

        return JSFunctionBuilder.InvokeFunction(importFn, args);
    }
}
