using System;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 4b and 4c; answers 132a and 164a): assignments lowered from the shared library's tree,
// and the target an assignment or an update takes, a member's facts included (MemberUse, 4c).
partial class FastCompiler
{
    private enum TargetKind
    {
        /// <summary>Anything that is no target. The static rules refuse most of them before the compile.</summary>
        Other,
        Name,
        Member,

        /// <summary>A call, which is evaluated and then throws a <c>ReferenceError</c>.</summary>
        Call,
        Pattern,
    }

    /// <summary>
    /// The target of an assignment or an update, from which the lowering of both reads its kind, its name and its parentheses.
    /// </summary>
    private readonly struct TargetUse(TargetKind kind, Lib.SyntaxNode node, NameUse name, bool isParenthesized, MemberUse member = default)
    {
        internal readonly TargetKind Kind = kind;

        /// <summary>The library's node; null for a name a loop's plan makes.</summary>
        internal readonly Lib.SyntaxNode Node = node;

        /// <summary>The name, where the target is one.</summary>
        internal readonly NameUse Name = name;

        internal readonly bool IsParenthesized = isParenthesized;

        /// <summary>The member, where the target is one (<see cref="TargetKind.Member"/>).</summary>
        internal readonly MemberUse Member = member;
    }

    private TargetUse TargetOf(Lib.SyntaxNode target)
    {
        var isParenthesized = target is Lib.ParenthesizedExpression;
        if (target is Lib.Expression expression)
            target = WithoutParentheses(expression);

        var kind = target switch
        {
            Lib.Identifier or Lib.ThisExpression => TargetKind.Name,
            Lib.MemberExpression => TargetKind.Member,
            Lib.CallExpression => TargetKind.Call,
            Lib.Pattern => TargetKind.Pattern,
            _ => TargetKind.Other,
        };
        TryGetNameUse(target, out var name);
        return new TargetUse(kind, target, name, isParenthesized, target is Lib.MemberExpression member ? MemberOf(member) : default);
    }

    private BExpression LowerAssignment(Lib.AssignmentExpression assignment)
        => VisitAssignmentExpression(TargetOf(assignment.Target), OperatorOf(assignment.Operator), NumericUse.Of(assignment.Value));

    internal static TokenTypes OperatorOf(Lib.AssignmentOperator @operator) => @operator switch
    {
        Lib.AssignmentOperator.Assign => TokenTypes.Assign,
        Lib.AssignmentOperator.MultiplyAssign => TokenTypes.AssignMultiply,
        Lib.AssignmentOperator.DivideAssign => TokenTypes.AssignDivide,
        Lib.AssignmentOperator.RemainderAssign => TokenTypes.AssignMod,
        Lib.AssignmentOperator.AddAssign => TokenTypes.AssignAdd,
        Lib.AssignmentOperator.SubtractAssign => TokenTypes.AssignSubtract,
        Lib.AssignmentOperator.LeftShiftAssign => TokenTypes.AssignLeftShift,
        Lib.AssignmentOperator.SignedRightShiftAssign => TokenTypes.AssignRightShift,
        Lib.AssignmentOperator.UnsignedRightShiftAssign => TokenTypes.AssignUnsignedRightShift,
        Lib.AssignmentOperator.BitwiseAndAssign => TokenTypes.AssignBitwideAnd,
        Lib.AssignmentOperator.BitwiseXorAssign => TokenTypes.AssignXor,
        Lib.AssignmentOperator.BitwiseOrAssign => TokenTypes.AssignBitwideOr,
        Lib.AssignmentOperator.ExponentAssign => TokenTypes.AssignPower,
        Lib.AssignmentOperator.AndAssign => TokenTypes.AssignBooleanAnd,
        Lib.AssignmentOperator.OrAssign => TokenTypes.AssignBooleanOr,
        Lib.AssignmentOperator.CoalesceAssign => TokenTypes.AssignCoalesce,
        _ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, "Not an assignment operator."),
    };
}
