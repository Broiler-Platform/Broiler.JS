using System;
using System.Reflection;
using System.Reflection.Emit;
using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.ExpressionCompiler.Generator;

public partial class ILCodeGenerator
{
    protected override CodeInfo VisitMemberInit(BMemberInitExpression memberInitExpression)
    {
        var type = memberInitExpression.Target.Type;
        VisitPending(memberInitExpression.Target);
        var be = memberInitExpression.Bindings.GetFastEnumerator();
        while(be.MoveNext(out var b))
        {
            switch (b.BindingType)
            {
                case BindingType.MemberAssignment:
                    var ma = b as BMemberAssignment;
                    il.Emit(OpCodes.Dup);
                    Pend(type);
                    Visit(ma.Value);
                    Unpend(1);
                    switch (b.Member)
                    {
                        case FieldInfo field:
                            il.Emit(OpCodes.Stfld, field);
                            break;
                        case PropertyInfo property:
                            il.Emit(OpCodes.Callvirt, property.SetMethod);
                            break;
                        default:
                            throw new NotImplementedException();
                    }
                    break;
                case BindingType.MemberListInit:
                    il.Emit(OpCodes.Dup);
                    switch (b.Member)
                    {
                        case FieldInfo field:
                            il.Emit(OpCodes.Ldfld, field);
                            Pend(field.FieldType);
                            break;
                        case PropertyInfo property:
                            il.Emit(OpCodes.Callvirt, property.GetMethod);
                            Pend(property.PropertyType);
                            break;
                        default:
                            throw new NotImplementedException();
                    }

                    var la = b as BMemberElementInit;
                    foreach(var ei in la.Elements)
                    {
                        il.Emit(OpCodes.Dup);
                        Pend(pendingOperands[^1]);
                        var en = ei.Arguments.GetFastEnumerator();
                        while(en.MoveNext(out var p))
                        {
                            VisitPending(p);
                        }
                        Unpend(1 + ei.Arguments.Count);
                        il.EmitCall(ei.AddMethod);
                    }
                    Unpend(1);
                    il.Emit(OpCodes.Pop);
                    break;
                case BindingType.ElementInit:
                    il.Emit(OpCodes.Dup);
                    Pend(type);
                    var el = b as BElementInit;
                    {
                        var en = el.Arguments.GetFastEnumerator();
                        while(en.MoveNext(out var item))
                        {
                            VisitPending(item);
                        }
                    }
                    Unpend(1 + el.Arguments.Count);
                    il.EmitCall(el.AddMethod);
                    break;
                default:
                    throw new NotSupportedException();
            }
        }
        Unpend(1);
        return true;
    }
}
