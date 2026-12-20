using System.Reflection.Emit;
using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.ExpressionCompiler.Generator;

public partial class ILCodeGenerator
{
    protected override CodeInfo VisitListInit(BListInitExpression node)
    {
        Visit(node.NewExpression);

        var me = node.Members.GetFastEnumerator();
        while(me.MoveNext(out var ei))
        {
            il.Emit(OpCodes.Dup);
            Pend(node.NewExpression.Type);
            Pend(node.NewExpression.Type);
            var ae = ei.Arguments.GetFastEnumerator();
            while(ae.MoveNext(out var p))
            {
                VisitPending(p);
            }
            Unpend(2 + ei.Arguments.Count);
            il.EmitCall(ei.AddMethod);
        }

        return true;
    }
}
