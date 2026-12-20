using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.ExpressionCompiler.Generator;

public partial class ILCodeGenerator
{
    protected override CodeInfo VisitIndex(BIndexExpression yIndexExpression)
    {
        EmitTargetAndParameters(yIndexExpression.Target, yIndexExpression.GetMethod, yIndexExpression.Arguments, yIndexExpression.Type);
        il.EmitCall(yIndexExpression.GetMethod);
        return true;
    }
}
