using System.Collections.Generic;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Exp = Broiler.JavaScript.ExpressionCompiler.Expressions.BExpression;
using Expression = Broiler.JavaScript.ExpressionCompiler.Expressions.BExpression;

namespace Broiler.JavaScript.LinqExpressions.LinqExpressions.GeneratorsV2;


public class MethodRewriter : BExpressionMapVisitor
{
    public static Expression Rewrite(Expression exp)
    {
        var rw = new MethodRewriter();
        return rw.Visit(exp);
    }

    protected override Exp VisitLambda(BLambdaExpression yLambdaExpression) => yLambdaExpression;

    protected override Exp VisitAssign(BAssignExpression yAssignExpression)
    {
        var left = yAssignExpression.Left;
        var right = yAssignExpression.Right;

        // A yield inside the assignment target (e.g. `obj[yield] = v`) must be
        // hoisted into temporaries so the rewritten left stays a valid
        // assignable reference instead of collapsing into a block. A yield in the
        // value (`f()[g()] = yield`) suspends after the target's parts were
        // evaluated, so they are hoisted ahead of it.
        if (left.NodeType != BExpressionType.Parameter && (left.HasYield() || right.HasYield()))
        {
            var bb = new BBlockBuilder();
            var newLeft = RewriteAssignTarget(left, bb, right);
            var newRight = bb.ConvertToVariable(Visit(right));
            bb.AddExpression(Expression.Assign(newLeft, newRight));
            return bb.Build();
        }

        // nested assign should be converted to block if it contains yield...
        if (right.NodeType == BExpressionType.Assign && right.HasYield())
        {
            // we need to break the right..
            right = BreakAssign(right as BAssignExpression);

            var bb = new BBlockBuilder();
            right = bb.ConvertToVariable(right);

            bb.AddExpression(Expression.Assign(Visit(yAssignExpression.Left), right));
            return bb.Build();
        }

        return base.VisitAssign(yAssignExpression);
    }

    // Rebuilds an assignment target that contains a yield expression, hoisting
    // the target object and any index arguments into temporaries (preserving
    // evaluation order) so the returned reference is still assignable.
    private Exp RewriteAssignTarget(Exp left, BBlockBuilder bb, Exp right)
    {
        switch (left.NodeType)
        {
            case BExpressionType.Index:
                var index = (BIndexExpression)left;
                var indexTarget = Hoist(index.Target, bb, index.Arguments, 0, right);
                var args = HoistAll(index.Arguments, bb, right);
                return Expression.Index(indexTarget, index.Property, args);

            case BExpressionType.Property:
                var property = (BPropertyExpression)left;
                if (property.IsStatic)
                    return property;

                var propertyTarget = Hoist(property.Target, bb, null, 0, right);
                return Expression.Property(propertyTarget, property.PropertyInfo);

            case BExpressionType.Field:
                var field = (BFieldExpression)left;
                if (field.FieldInfo.IsStatic)
                    return field;

                var fieldTarget = Hoist(field.Target, bb, null, 0, right);
                return Expression.Field(fieldTarget, field.FieldInfo);

            case BExpressionType.ArrayIndex:
                var arrayIndex = (BArrayIndexExpression)left;
                var arrayTarget = Hoist(arrayIndex.Target, bb, arrayIndex.Index.AsSequence(), 0, right);
                var arrayIdx = Hoist(arrayIndex.Index, bb, null, 0, right);
                return Expression.ArrayIndex(arrayTarget, arrayIdx);
        }

        return Visit(left);
    }

    // Evaluates an operand ahead of the operands after it, one of which suspends: the value an operand had is gone when the
    // body resumes, and one left in place would run only then. Those operands are followers[next..] and last.
    private Exp Hoist(Exp operand, BBlockBuilder bb, IFastEnumerable<Exp> followers, int next, Exp last = null)
    {
        // Evaluating these later gives the same value and has no effect.
        if (operand is BFieldExpression { FieldInfo: { IsStatic: true, IsInitOnly: true } })
            return operand;

        var value = bb.ConvertToVariable(Visit(operand));

        // ConvertToVariable hands back an operand that is, or ends in, a variable as it is. A later operand may write that
        // variable: a pooled temporary is used again as soon as the expression that took it has been compiled.
        if (value is not BParameterExpression variable || variable.Type.IsByRef)
            return value;

        var written = last != null && VariableWriteFinder.Writes(last, variable);
        for (var i = next; !written && followers != null && i < followers.Count; i++)
            written = VariableWriteFinder.Writes(followers[i], variable);

        if (!written)
            return variable;

        var copy = Expression.Parameter(variable.Type);
        bb.AddVariable(copy);
        bb.AddExpression(Expression.Assign(copy, variable));
        return copy;
    }

    private Sequence<Exp> HoistAll(IFastEnumerable<Exp> operands, BBlockBuilder bb, Exp last = null)
    {
        var hoisted = new Sequence<Exp>(operands.Count);
        for (var i = 0; i < operands.Count; i++)
            hoisted.Add(Hoist(operands[i], bb, operands, i + 1, last));

        return hoisted;
    }

    private static Sequence<Exp> Take(Sequence<Exp> values, ref int next, int count)
    {
        var taken = new Sequence<Exp>(count);
        for (var i = 0; i < count; i++)
            taken.Add(values[next++]);

        return taken;
    }

    private static bool AnyYields(IFastEnumerable<Exp> operands)
    {
        var en = operands.GetFastEnumerator();
        while (en.MoveNext(out var operand))
        {
            if (operand.HasYield())
                return true;
        }

        return false;
    }

    // Whether an expression assigns a variable itself or passes it on by reference. A function in it has no access to the
    // variables asked about, which are the method's own locals.
    private sealed class VariableWriteFinder(BParameterExpression variable) : BExpressionMapVisitor
    {
        private bool found;

        public static bool Writes(Exp expression, BParameterExpression variable)
        {
            var finder = new VariableWriteFinder(variable);
            finder.Visit(expression);
            return finder.found;
        }

        public override Exp VisitIn(Exp exp) => found ? exp : base.VisitIn(exp);

        protected override Exp VisitAssign(BAssignExpression node)
        {
            if (ReferenceEquals(node.Left, variable))
            {
                found = true;
                return node;
            }

            return base.VisitAssign(node);
        }

        protected override Exp VisitCall(BCallExpression node)
        {
            var parameters = node.Method.GetParameters();
            for (var i = 0; i < parameters.Length && i < node.Arguments.Count; i++)
            {
                if (parameters[i].ParameterType.IsByRef && !parameters[i].IsIn && ReferenceEquals(node.Arguments[i], variable))
                {
                    found = true;
                    return node;
                }
            }

            return base.VisitCall(node);
        }

        protected override Exp VisitLambda(BLambdaExpression node) => node;
    }

    private Exp BreakAssign(BAssignExpression assign)
    {
        var bb = new BBlockBuilder();
        var right = assign.Right;

        if (right.NodeType == BExpressionType.Assign && right.HasYield())
        {
            right = BreakAssign(right as BAssignExpression);
            right = bb.ConvertToVariable(Visit(right));

            bb.AddExpression(Expression.Assign(Visit(assign.Left), right));
            return bb.Build();
        }

        right = bb.ConvertToVariable(Visit(right));
        bb.AddExpression(Expression.Assign(Visit(assign.Left), right));
        return bb.Build();
    }

    protected override Expression VisitNew(BNewExpression node)
    {
        if (!node.HasYield())
            return base.VisitNew(node);

        var bb = new BBlockBuilder();
        var args = HoistAll(node.args, bb);
        bb.AddExpression(Expression.New(node.constructor, args));
        return bb.Build();
    }

    /// <summary>
    /// An array initializer whose elements hold a suspension, hoisted the same way a
    /// constructor's arguments are.
    /// </summary>
    /// <remarks>
    /// This is how a call's argument list is built once there are more than four arguments,
    /// and how it is built at any length once one of them is a spread — so
    /// <c>f(1, 2, 3, 4, await p)</c> and <c>f(...[await p])</c> both arrived here. Left
    /// nested, the suspension's `return state; &lt;jump label&gt;; value` sits between the
    /// `newarr`/`dup`/index of one element and the store of the next, where the resume goto
    /// lands with none of that on the stack: the CLR rejected the whole method as an invalid
    /// program, which is a crash rather than a wrong answer.
    /// </remarks>
    protected override Exp VisitNewArray(BNewArrayExpression node)
    {
        if (node.Elements == null || !node.HasYield())
            return base.VisitNewArray(node);

        var bb = new BBlockBuilder();
        var elements = HoistAll(node.Elements, bb);
        bb.AddExpression(new BNewArrayExpression(node.ElementType, elements));
        return bb.Build();
    }

    protected override Exp VisitMemberInit(BMemberInitExpression node)
    {
        if (!node.HasYield())
            return base.VisitMemberInit(node);

        var bb = new BBlockBuilder();
        var newExpression = node.Target;
        if (newExpression.HasYield())
            newExpression = newExpression.Update(newExpression.constructor, HoistAll(newExpression.args, bb));

        // The values of all bindings, in order, so that each is hoisted with regard to every one after it.
        var values = new Sequence<Exp>();
        var be = node.Bindings.GetFastEnumerator();
        while (be.MoveNext(out var binding))
        {
            switch (binding)
            {
                case BElementInit element:
                    values.AddRange(element.Arguments);
                    break;
                case BMemberAssignment assignment:
                    values.Add(assignment.Value);
                    break;
                case BMemberElementInit list:
                    foreach (var item in list.Elements)
                        values.AddRange(item.Arguments);
                    break;
            }
        }

        values = HoistAll(values, bb);
        var next = 0;

        var args = new Sequence<BBinding>(node.Bindings.Count);
        var en = node.Bindings.GetFastEnumerator();

        while (en.MoveNext(out var member))
        {
            switch (member.BindingType)
            {
                case BindingType.ElementInit:
                    var ei = member as BElementInit;
                    ei = new BElementInit(ei.AddMethod, Take(values, ref next, ei.Arguments.Count));
                    args.Add(ei);
                    break;

                case BindingType.MemberAssignment:
                    var ma = member as BMemberAssignment;
                    ma = new BMemberAssignment(ma.Member, values[next++]);
                    args.Add(ma);
                    break;

                case BindingType.MemberListInit:
                    var ml = member as BMemberElementInit;
                    var el = new List<BElementInit>();
                    foreach (var item in ml.Elements)
                        el.Add(new BElementInit(item.AddMethod, Take(values, ref next, item.Arguments.Count)));

                    ml = new BMemberElementInit(ml.Member, el.ToArray());
                    args.Add(ml);
                    break;
            }
        }

        bb.AddExpression(new BMemberInitExpression(newExpression, args));
        return bb.Build();
    }

    protected override Exp VisitListInit(BListInitExpression node)
    {
        if (!node.HasYield())
            return node;

        var bb = new BBlockBuilder();
        var newExpression = node.NewExpression;
        if (newExpression.HasYield())
            newExpression = newExpression.Update(newExpression.constructor, HoistAll(newExpression.args, bb));

        // Each member is added before the next one is evaluated. Adding has effects of its own: it iterates a spread, copies
        // the properties of one in an object literal and converts a template's substitution to a string.
        var instance = Expression.Parameter(node.Type);
        bb.AddVariable(instance);
        bb.AddExpression(Expression.Assign(instance, newExpression));

        var en = node.Members.GetFastEnumerator();
        while (en.MoveNext(out var member))
        {
            var args = AnyYields(member.Arguments) ? HoistAll(member.Arguments, bb) : member.Arguments;
            if (member.AddMethod.IsStatic)
            {
                var withInstance = new Sequence<Exp>(args.Count + 1) { instance };
                withInstance.AddRange(args);
                bb.AddExpression(Expression.Call(null, member.AddMethod, withInstance));
                continue;
            }

            bb.AddExpression(Expression.Call(instance, member.AddMethod, args));
        }

        bb.AddExpression(instance);
        return bb.Build();
    }

    protected override Exp VisitBinary(BBinaryExpression node)
    {
        // && and || evaluate their right side only for one value of the left.
        if (!node.Right.HasYield() || node.Operator is BOperator.BooleanAnd or BOperator.BooleanOr)
            return base.VisitBinary(node);

        var bb = new BBlockBuilder();
        var left = Hoist(node.Left, bb, node.Right.AsSequence(), 0);
        var right = Hoist(node.Right, bb, null, 0);
        bb.AddExpression(node.Update(left, node.Operator, right));
        return bb.Build();
    }

    protected override Exp VisitUnary(BUnaryExpression yUnaryExpression)
    {
        var target = yUnaryExpression.Target;

        if (!target.HasYield())
            return base.VisitUnary(yUnaryExpression);

        // break...
        var bb = new BBlockBuilder();
        target = bb.ConvertToVariable(Visit(target));

        bb.AddExpression(new BUnaryExpression(target, yUnaryExpression.Operator));
        return bb.Build();
    }

    protected override Exp VisitConditional(BConditionalExpression yConditionalExpression)
    {
        var test = yConditionalExpression.test;
        if (!test.HasYield())
            return base.VisitConditional(yConditionalExpression);

        var bb = new BBlockBuilder();
        test = bb.ConvertToVariable(Visit(test));

        bb.AddExpression(Expression.Condition(test, Visit(yConditionalExpression.@true), Visit(yConditionalExpression.@false)));
        return bb.Build();
    }

    protected override Exp VisitCoalesceCall(BCoalesceCallExpression node)
    {
        if (!node.HasYield())
            return base.VisitCoalesceCall(node);

        var bb = new BBlockBuilder();
        var target = bb.ConvertToVariable(Visit(node.Target));
        var testArgs = bb.ConvertToVariables(node.TestArguments, this);
        var trueArgs = bb.ConvertToVariables(node.TrueArguments, this);
        var falseArgs = bb.ConvertToVariables(node.FalseArguments, this);

        bb.AddExpression(Expression.CoalesceCall(target, node.Test, testArgs, node.True, trueArgs, node.False, falseArgs));
        return bb.Build();
    }

    protected override Exp VisitField(BFieldExpression yFieldExpression)
    {
        if (yFieldExpression.Target == null)
            return yFieldExpression;

        var target = Visit(yFieldExpression.Target);
        if (!target.HasYield())
            return yFieldExpression;

        var bb = new BBlockBuilder();
        target = bb.ConvertToVariable(target);

        bb.AddExpression(Expression.Field(target, yFieldExpression.FieldInfo));
        return bb.Build();
    }

    protected override Exp VisitProperty(BPropertyExpression yPropertyExpression)
    {
        var target = yPropertyExpression.Target;
        if (target == null)
            return yPropertyExpression;

        if (!target.HasYield())
            return yPropertyExpression;

        var bb = new BBlockBuilder();
        target = bb.ConvertToVariable(Visit(target));

        bb.AddExpression(Expression.Property(target, yPropertyExpression.PropertyInfo));
        return bb.Build();
    }

    protected override Exp VisitIndex(BIndexExpression yIndexExpression)
    {
        var hasYield = yIndexExpression.HasYield();
        if (!hasYield)
            return yIndexExpression;

        var bb = new BBlockBuilder();
        var target = Hoist(yIndexExpression.Target, bb, yIndexExpression.Arguments, 0);
        var args = HoistAll(yIndexExpression.Arguments, bb);

        bb.AddExpression(Expression.Index(target, yIndexExpression.Property, args));
        return bb.Build();
    }

    protected override Exp VisitArrayIndex(BArrayIndexExpression yArrayIndexExpression)
    {
        if (!yArrayIndexExpression.Target.HasYield() && !yArrayIndexExpression.Index.HasYield())
            return yArrayIndexExpression;

        var bb = new BBlockBuilder();
        var target = Hoist(yArrayIndexExpression.Target, bb, yArrayIndexExpression.Index.AsSequence(), 0);
        var index = Hoist(yArrayIndexExpression.Index, bb, null, 0);

        bb.AddExpression(Expression.ArrayIndex(target, index));
        return bb.Build();
    }

    protected override Expression VisitCall(BCallExpression node)
    {
        if (!node.HasYield())
            return node;

        // rewrite...
        var bb = new BBlockBuilder();

        // A method of a value type is called on the value where it stands.
        var target = node.Target;
        if (target != null)
        {
            target = target.HasYield() || (AnyYields(node.Arguments) && !target.Type.IsValueType)
                ? Hoist(target, bb, node.Arguments, 0)
                : Visit(target);
        }

        var args = HoistAll(node.Arguments, bb);

        bb.AddExpression(Expression.Call(target, node.Method, args));
        return bb.Build();
    }
}
