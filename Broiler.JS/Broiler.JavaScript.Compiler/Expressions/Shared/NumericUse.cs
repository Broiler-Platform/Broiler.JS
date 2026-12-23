using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>What the numeric tier tells apart in an expression.</summary>
internal enum NumericUseKind
{
    /// <summary>No expression.</summary>
    None,

    /// <summary>A Number literal.</summary>
    Number,

    /// <summary>Any other literal.</summary>
    OtherLiteral,

    Name,

    /// <summary>A computed member, <c>a[i]</c>.</summary>
    Element,

    /// <summary>A named member, <c>a.b</c>.</summary>
    Property,

    /// <summary>A call or a <c>new</c>.</summary>
    Call,

    /// <summary>An object, an array, a function or a template, none of which is ever a number.</summary>
    NonNumeric,

    Sequence,
    Unary,

    /// <summary>A binary or a logical operation, or an assignment.</summary>
    Binary,

    Conditional,

    /// <summary>Anything else.</summary>
    Other,
}

/// <summary>
/// An expression as the numeric tier reads it (milestone SJL-15.5, commit 9e; rows SC1 and RS1, answers 132a and 164a): its kind,
/// and for each kind the parts the tier asks for. It may also be a name or a literal that a loop's plan makes, which no node of the
/// tree is (<see cref="Named"/>, <see cref="MadeBoolean"/>).
/// </summary>
internal readonly struct NumericUse
{
    private readonly Lib.Expression node;
    private readonly string made;

    // The names a loop's update is read under, where each stands for its temporary, or null.
    private readonly IReadOnlyDictionary<string, string> renames;

    private NumericUse(NumericUseKind kind, Lib.Expression node, string made = null, int offset = 0, IReadOnlyDictionary<string, string> renames = null)
    {
        Kind = kind;
        this.node = node;
        this.made = made;
        Offset = offset;
        this.renames = renames;
    }

    internal NumericUseKind Kind { get; }

    /// <summary>The expression, without the parentheses around it; null for none and for one a loop's plan makes.</summary>
    internal Lib.Expression Node => node;

    /// <summary>Where a name that a loop's plan makes stands.</summary>
    internal int Offset { get; }

    /// <summary>A string literal's value, or null.</summary>
    internal string StringValue => (node as Lib.StringLiteral)?.Value;

    internal static NumericUse Of(Lib.Expression node, IReadOnlyDictionary<string, string> renames = null)
    {
        if (node != null)
            node = FastCompiler.WithoutParentheses(node);

        return new(KindOf(node), node, renames: renames);
    }

    /// <summary>A read of a name that a loop's plan makes.</summary>
    internal static NumericUse Named(string name, int offset = 0) => new(NumericUseKind.Name, null, name, offset);

    /// <summary><c>true</c> or <c>false</c>, made by a loop's plan.</summary>
    internal static NumericUse MadeBoolean(bool value) => new(NumericUseKind.OtherLiteral, null, value ? "true" : "false");

    /// <summary>The value of <see cref="MadeBoolean"/>.</summary>
    internal bool IsMadeTrue => made == "true";

    private static NumericUseKind KindOf(Lib.Expression node) => node switch
    {
        null => NumericUseKind.None,
        Lib.NumericLiteral { Flags: var flags } when (flags & (Lib.NumericLiteralFlags.BigInt | Lib.NumericLiteralFlags.DecimalSuffix)) == 0 => NumericUseKind.Number,
        Lib.NumericLiteral or Lib.NullLiteral or Lib.BooleanLiteral or Lib.StringLiteral or Lib.RegularExpressionLiteral => NumericUseKind.OtherLiteral,
        Lib.Identifier or Lib.ThisExpression => NumericUseKind.Name,
        Lib.MemberExpression member => member.IsComputed ? NumericUseKind.Element : NumericUseKind.Property,
        Lib.CallExpression or Lib.NewExpression => NumericUseKind.Call,
        Lib.ObjectLiteral or Lib.ArrayLiteral or Lib.FunctionExpression or Lib.ArrowFunctionExpression or Lib.TemplateLiteral => NumericUseKind.NonNumeric,
        Lib.SequenceExpression => NumericUseKind.Sequence,
        Lib.UnaryExpression or Lib.UpdateExpression => NumericUseKind.Unary,
        Lib.BinaryExpression or Lib.LogicalExpression or Lib.PrivateInExpression or Lib.AssignmentExpression => NumericUseKind.Binary,
        Lib.ConditionalExpression => NumericUseKind.Conditional,
        _ => NumericUseKind.Other,
    };

    private NumericUse Child(Lib.Expression node) => Of(node, renames);

    /// <summary>A Number literal's value.</summary>
    internal double Number => ((Lib.NumericLiteral)node).Value;

    internal string Name
    {
        get
        {
            if (made != null)
                return made;

            var name = node is Lib.Identifier identifier ? identifier.Name : "this";
            return renames != null && renames.TryGetValue(name, out var renamed) ? renamed : name;
        }
    }

    /// <summary>A sequence's last expression, which is its value.</summary>
    internal NumericUse Last
    {
        get
        {
            var sequence = (Lib.SequenceExpression)node;
            return Child(sequence.Expressions[^1]);
        }
    }

    internal UnaryOperator UnaryOperator => node switch
    {
        Lib.UpdateExpression update => update.Operator == Lib.UpdateOperator.Increment ? UnaryOperator.Increment : UnaryOperator.Decrement,
        _ => ((Lib.UnaryExpression)node).Operator switch
        {
            Lib.UnaryOperator.Delete => UnaryOperator.delete,
            Lib.UnaryOperator.Void => UnaryOperator.@void,
            Lib.UnaryOperator.Typeof => UnaryOperator.@typeof,
            Lib.UnaryOperator.Plus => UnaryOperator.Plus,
            Lib.UnaryOperator.Minus => UnaryOperator.Minus,
            Lib.UnaryOperator.BitwiseNot => UnaryOperator.BitwiseNot,
            _ => UnaryOperator.Negate,
        },
    };

    /// <summary>A unary operator's operand.</summary>
    internal NumericUse Operand => node switch
    {
        Lib.UpdateExpression update => Child(update.Operand),
        _ => Child(((Lib.UnaryExpression)node).Operand),
    };

    internal TokenTypes Operator => node switch
    {
        Lib.BinaryExpression binary => FastCompiler.OperatorOf(binary.Operator),
        Lib.LogicalExpression logical => FastCompiler.OperatorOf(logical.Operator),
        Lib.AssignmentExpression assignment => FastCompiler.OperatorOf(assignment.Operator),
        _ => TokenTypes.In,
    };

    /// <summary>The left operand, or an assignment's target, which is <see cref="NumericUseKind.Other"/> where it is a pattern.</summary>
    internal NumericUse Left => node switch
    {
        Lib.BinaryExpression binary => Child(binary.Left),
        Lib.LogicalExpression logical => Child(logical.Left),
        Lib.AssignmentExpression { Target: Lib.Expression target } => Child(target),
        _ => new(NumericUseKind.Other, node, renames: renames),
    };

    internal NumericUse Right => node switch
    {
        Lib.BinaryExpression binary => Child(binary.Right),
        Lib.LogicalExpression logical => Child(logical.Right),
        Lib.AssignmentExpression assignment => Child(assignment.Value),
        _ => Child(((Lib.PrivateInExpression)node).Right),
    };

    internal NumericUse Consequent => Child(((Lib.ConditionalExpression)node).Consequent);

    internal NumericUse Alternate => Child(((Lib.ConditionalExpression)node).Alternate);
}
