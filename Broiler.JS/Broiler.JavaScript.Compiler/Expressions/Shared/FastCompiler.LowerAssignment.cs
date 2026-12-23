using System;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 4b and 4c; answers 132a and 164a): assignments lowered from the shared library's tree,
// and the target an assignment or an update takes from either tree, a member's facts included (MemberUse, 4c).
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
    /// The target of an assignment or an update. The lowering of both reads the target's kind, its name and its parentheses
    /// from here, so it takes one from either tree and has one body.
    /// </summary>
    private readonly struct TargetUse(TargetKind kind, AstExpression node, NameUse name, bool isParenthesized, MemberUse member = default,
        Lib.SyntaxNode sharedPattern = null)
    {
        internal readonly TargetKind Kind = kind;

        /// <summary>The bridged node, by which the target is entered where it is evaluated.</summary>
        internal readonly AstExpression Node = node;

        /// <summary>The name, where the target is one.</summary>
        internal readonly NameUse Name = name;

        internal readonly bool IsParenthesized = isParenthesized;

        /// <summary>The member, where the target is one (<see cref="TargetKind.Member"/>).</summary>
        internal readonly MemberUse Member = member;

        /// <summary>
        /// The library's pattern, where the target is one of the library's tree (<see cref="TargetKind.Pattern"/>; commit 5d,
        /// answer 177a), which the destructuring engine reads.
        /// </summary>
        internal readonly Lib.SyntaxNode SharedPattern = sharedPattern;

        public static implicit operator TargetUse(AstExpression node) => node switch
        {
            AstIdentifier identifier => new(TargetKind.Name, node, identifier, node.WasParenthesized),
            AstMemberExpression member => new(TargetKind.Member, node, default, node.WasParenthesized, member),
            AstCallExpression => new(TargetKind.Call, node, default, node.WasParenthesized),
            { Type: FastNodeType.ArrayPattern or FastNodeType.ObjectPattern } => new(TargetKind.Pattern, node, default, node.WasParenthesized),
            _ => new(TargetKind.Other, node, default, node.WasParenthesized),
        };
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
        var node = PartnerOf(target);
        if (kind == TargetKind.Pattern)
            return new TargetUse(kind, node, name, isParenthesized, default, target);

        if (target is not Lib.MemberExpression member)
            return new TargetUse(kind, node, name, isParenthesized);

        var memberUse = MemberOf(member);
        if (SharedJoin.IsChecking)
            CheckSame(memberUse, (AstMemberExpression)node);

        return new TargetUse(kind, node, name, isParenthesized, memberUse);
    }

    private BExpression LowerAssignment(Lib.AssignmentExpression assignment)
        => VisitAssignmentExpression(TargetOf(assignment.Target), OperatorOf(assignment.Operator), PartnerOf(assignment.Value));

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
