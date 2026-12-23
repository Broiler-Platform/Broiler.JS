using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private BExpression LowerNew(Lib.NewExpression @new)
    {
        var constructor = Visit(@new.Callee);
        var args = ArgumentList(null, @new.Arguments);

        return JSValueBuilder.CreateInstance(constructor, args);
    }
}
