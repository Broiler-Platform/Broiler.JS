using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private BExpression ImportCall(Lib.Expression source, Lib.Expression options, Lib.ImportPhase phase)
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
        // ignores any extra argument. The host import function returns a Promise. import.defer(…)
        // and import.source(…) tell the loader their phase in a third argument.
        var args = phase != Lib.ImportPhase.Evaluation
            ? ArgumentsBuilder.New(JSUndefinedBuilder.Value, specifier, options != null ? VisitExpression(options) : JSUndefinedBuilder.Value,
                JSStringBuilder.New(BExpression.Constant(phase == Lib.ImportPhase.Defer ? "defer" : "source")))
            : options != null
            ? ArgumentsBuilder.New(JSUndefinedBuilder.Value, specifier, VisitExpression(options))
            : ArgumentsBuilder.New(JSUndefinedBuilder.Value, specifier);

        return JSFunctionBuilder.InvokeFunction(importFn, args);
    }
}
