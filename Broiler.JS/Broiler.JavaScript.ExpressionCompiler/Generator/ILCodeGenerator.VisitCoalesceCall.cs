using System.Reflection;
using System.Reflection.Emit;
using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.ExpressionCompiler.Generator;

public partial class ILCodeGenerator
{
    protected override CodeInfo VisitCoalesceCall(BCoalesceCallExpression node)
    {
        VisitPending(node.Target);
        il.Emit(OpCodes.Dup);
        Pend(node.Target.Type);
        // check if it is false ...
        var en = node.TestArguments.GetFastEnumerator();
        while(en.MoveNext(out var arg))
        {
            VisitPending(arg);
        }
        Unpend(1 + node.TestArguments.Count);

        // goto end...
        if (node.Test is PropertyInfo property)
        {
            il.EmitCall(property.GetMethod);
        }
        else
        {
            il.EmitCall(node.Test as MethodInfo);
        }

        var end = il.DefineLabel("end", il.Top);
        var falseStart = il.DefineLabel("falseStart", il.Top);
        il.Emit(OpCodes.Brfalse, falseStart);
        if (node.True != null)
        {
            var te = node.TrueArguments.GetFastEnumerator();
            while (te.MoveNext(out var arg))
            {
                VisitPending(arg);
            }
            Unpend(node.TrueArguments.Count);
            il.EmitCall(node.True);
        }
        il.Emit(OpCodes.Br, end);
        il.MarkLabel(falseStart);
        if (node.False != null)
        {
            var fe = node.FalseArguments.GetFastEnumerator();
            while(fe.MoveNext(out var arg))
                VisitPending(arg);
            Unpend(node.FalseArguments.Count);
            il.EmitCall(node.False);
        }
        Unpend(1);
        il.MarkLabel(end);
        return true;
    }
}
