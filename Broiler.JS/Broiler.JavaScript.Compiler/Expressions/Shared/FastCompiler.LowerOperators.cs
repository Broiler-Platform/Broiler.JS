using System;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4b; answers 132a and 164a): the operators lowered from the shared library's tree.
partial class FastCompiler
{
    private BExpression LowerUnary(Lib.UnaryExpression unary)
    {
        var operand = WithoutParentheses(unary.Operand);
        switch (unary.Operator)
        {
            case Lib.UnaryOperator.Plus:
                return JSNumberBuilder.New(BExpression.UnaryPlus(DoubleValue(VisitBridgedOf(operand))), NumberBoxingConversionSite.UnaryOperator);

            case Lib.UnaryOperator.Minus:
                return operand switch
                {
                    Lib.NumericLiteral { Flags: var flags } number when (flags & Lib.NumericLiteralFlags.BigInt) != 0
                        => JSBigIntBuilder.New("-" + number.Text),
                    Lib.NumericLiteral { Flags: var flags } number when (flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0
                        => JSNumberBuilder.New(BExpression.Constant(-number.Value), NumberBoxingConversionSite.UnaryOperator),
                    Lib.StringLiteral
                        => JSNumberBuilder.New(BExpression.Negate(DoubleValue(VisitBridgedOf(operand))), NumberBoxingConversionSite.UnaryOperator),
                    _ => JSValueBuilder.Negate(VisitBridgedOf(operand)),
                };

            case Lib.UnaryOperator.BitwiseNot:
                return JSValueBuilder.BitwiseNot(VisitBridgedOf(operand));

            case Lib.UnaryOperator.LogicalNot:
                return BExpression.Condition(JSValueBuilder.BooleanValue(VisitBridgedOf(operand)), JSBooleanBuilder.False, JSBooleanBuilder.True);

            case Lib.UnaryOperator.Delete:
                return LowerDelete(operand);

            case Lib.UnaryOperator.Void:
                return IsLiteral(operand)
                    ? JSUndefinedBuilder.Value
                    : BExpression.Condition(BExpression.Equal(BExpression.Null, VisitBridgedOf(operand)), JSUndefinedBuilder.Value, JSUndefinedBuilder.Value);

            case Lib.UnaryOperator.Typeof:
                return JSValueBuilder.TypeOf(LowerTypeofOperand(operand));

            default:
                throw new InvalidOperationException();
        }
    }

    private static bool IsLiteral(Lib.Expression node)
        => node is Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral;

    private BExpression LowerDelete(Lib.Expression operand)
    {
        // `delete a?.b` deletes the last link of the chain, which short-circuits with it.
        if (operand is Lib.ChainExpression chain)
            operand = chain.Expression;

        if (IsLiteral(operand))
            return JSBooleanBuilder.True;

        if (TryGetNameUse(operand, out var name))
            return DeleteName(name);

        if (operand is not Lib.MemberExpression member)
            return BExpression.Block(VisitBridgedOf(operand), JSBooleanBuilder.True);

        var memberUse = MemberOf(member);
        if (SharedJoin.IsChecking)
            CheckSame(memberUse, (AstMemberExpression)PartnerOf(member));

        return DeleteMember(memberUse);
    }

    // `typeof` reads a name that is not declared without throwing.
    private BExpression LowerTypeofOperand(Lib.Expression operand)
        => TryGetNameUse(WithoutParentheses(operand), out var name) ? VisitIdentifier(name, false) : VisitBridgedOf(operand);

    private BExpression LowerUpdate(Lib.UpdateExpression update)
        => Update(TargetOf(update.Operand), update.Operator == Lib.UpdateOperator.Increment, update.IsPrefix);

    // `#name in object` tests for the private name and reads no variable.
    private BExpression LowerPrivateIn(Lib.PrivateInExpression privateIn)
        => JSObjectBuilder.PrivateNameIn(KeyOfPrivateName(privateIn.Name.Name), ToJSValueExpression(VisitBridgedOf(privateIn.Right)));

    private BExpression LowerConditional(Lib.ConditionalExpression conditional)
    {
        var test = LowerTest(WithoutParentheses(conditional.Test));
        var consequent = VisitBridgedOf(conditional.Consequent);
        var alternate = VisitBridgedOf(conditional.Alternate);
        return BExpression.Condition(test, consequent, alternate, typeof(JSValue));
    }

    private BExpression LowerTest(Lib.Expression test)
    {
        if (test is Lib.UnaryExpression { Operator: Lib.UnaryOperator.LogicalNot } not)
            return BExpression.Not(JSValueBuilder.BooleanValue(VisitBridgedOf(not.Operand)));

        if (test is Lib.BinaryExpression comparison
            && WithoutParentheses(comparison.Left) is Lib.UnaryExpression { Operator: Lib.UnaryOperator.Typeof } @typeof
            && WithoutParentheses(comparison.Right) is Lib.StringLiteral type
            && TypeofTest(type.Value, OperatorOf(comparison.Operator)) is { } typeofTest)
        {
            return typeofTest(LowerTypeofOperand(@typeof.Operand));
        }

        return JSValueBuilder.BooleanValue(VisitBridgedOf(test));
    }

    private BExpression LowerSequence(Lib.SequenceExpression sequence)
    {
        var list = new Sequence<BExpression>();
        foreach (var expression in sequence.Expressions)
            list.Add(VisitBridgedOf(expression));

        return BExpression.Block(list);
    }

    private BExpression LowerYield(Lib.YieldExpression @yield)
        => BExpression.Yield(@yield.Argument == null ? JSUndefinedBuilder.Value : VisitBridgedOf(@yield.Argument), @yield.IsDelegate);

    internal static TokenTypes OperatorOf(Lib.LogicalOperator @operator) => @operator switch
    {
        Lib.LogicalOperator.And => TokenTypes.BooleanAnd,
        Lib.LogicalOperator.Or => TokenTypes.BooleanOr,
        Lib.LogicalOperator.Coalesce => TokenTypes.Coalesce,
        _ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, "Not a logical operator."),
    };

    internal static TokenTypes OperatorOf(Lib.BinaryOperator @operator) => @operator switch
    {
        Lib.BinaryOperator.Exponent => TokenTypes.Power,
        Lib.BinaryOperator.Multiply => TokenTypes.Multiply,
        Lib.BinaryOperator.Divide => TokenTypes.Divide,
        Lib.BinaryOperator.Remainder => TokenTypes.Mod,
        Lib.BinaryOperator.Add => TokenTypes.Plus,
        Lib.BinaryOperator.Subtract => TokenTypes.Minus,
        Lib.BinaryOperator.LeftShift => TokenTypes.LeftShift,
        Lib.BinaryOperator.SignedRightShift => TokenTypes.RightShift,
        Lib.BinaryOperator.UnsignedRightShift => TokenTypes.UnsignedRightShift,
        Lib.BinaryOperator.LessThan => TokenTypes.Less,
        Lib.BinaryOperator.GreaterThan => TokenTypes.Greater,
        Lib.BinaryOperator.LessThanOrEqual => TokenTypes.LessOrEqual,
        Lib.BinaryOperator.GreaterThanOrEqual => TokenTypes.GreaterOrEqual,
        Lib.BinaryOperator.Instanceof => TokenTypes.InstanceOf,
        Lib.BinaryOperator.In => TokenTypes.In,
        Lib.BinaryOperator.Equal => TokenTypes.Equal,
        Lib.BinaryOperator.NotEqual => TokenTypes.NotEqual,
        Lib.BinaryOperator.StrictEqual => TokenTypes.StrictlyEqual,
        Lib.BinaryOperator.StrictNotEqual => TokenTypes.StrictlyNotEqual,
        Lib.BinaryOperator.BitwiseAnd => TokenTypes.BitwiseAnd,
        Lib.BinaryOperator.BitwiseXor => TokenTypes.Xor,
        Lib.BinaryOperator.BitwiseOr => TokenTypes.BitwiseOr,
        _ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, "Not a binary operator."),
    };
}
