using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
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
/// An expression of either tree, as the numeric tier reads it (milestone SJL-15.5, commit 9e; rows SC1 and RS1, answers 132a and
/// 164a): its kind, and for each kind the parts the tier asks for. A name may also be one the lowering makes, a loop's temporary
/// (<see cref="Named"/>).
/// </summary>
internal readonly struct NumericUse
{
    private readonly AstExpression bridged;
    private readonly Lib.Expression shared;
    private readonly string made;

    // The names a loop's update is read under, where the for-loop pass renames them to their temporaries, or null.
    private readonly IReadOnlyDictionary<string, string> renames;

    private NumericUse(NumericUseKind kind, AstExpression bridged, Lib.Expression shared, string made, IReadOnlyDictionary<string, string> renames)
    {
        Kind = kind;
        this.bridged = bridged;
        this.shared = shared;
        this.made = made;
        this.renames = renames;
    }

    internal NumericUseKind Kind { get; }

    /// <summary>The bridged node, where the expression is read from it.</summary>
    internal AstExpression Bridged => bridged;

    /// <summary>The library's node, where the expression is read from it.</summary>
    internal Lib.Expression Shared => shared;

    /// <summary>A string literal's value, or null.</summary>
    internal string StringValue => shared != null
        ? (shared as Lib.StringLiteral)?.Value
        : bridged is AstLiteral { TokenType: TokenTypes.String } literal ? literal.StringValue : null;

    /// <summary>The node, by which an initializer is told from any other.</summary>
    internal object Identity => (object)shared ?? bridged;

    internal static NumericUse Of(AstExpression node) => new(KindOf(node), node, null, null, null);

    internal static NumericUse Of(Lib.Expression node, IReadOnlyDictionary<string, string> renames = null)
    {
        if (node != null)
            node = FastCompiler.WithoutParentheses(node);

        return new(KindOf(node), null, node, null, renames);
    }

    /// <summary>A name the lowering makes a read of.</summary>
    internal static NumericUse Named(string name) => new(NumericUseKind.Name, null, null, name, null);

    /// <summary>A literal the lowering makes that is no number.</summary>
    internal static NumericUse MadeLiteral => new(NumericUseKind.OtherLiteral, null, null, null, null);

    private static NumericUseKind KindOf(AstExpression node) => node switch
    {
        null => NumericUseKind.None,
        AstLiteral { TokenType: TokenTypes.Number } => NumericUseKind.Number,
        AstLiteral => NumericUseKind.OtherLiteral,
        AstIdentifier => NumericUseKind.Name,
        AstMemberExpression member => member.Computed ? NumericUseKind.Element : NumericUseKind.Property,
        AstCallExpression or AstNewExpression => NumericUseKind.Call,
        AstObjectLiteral or AstArrayExpression or AstFunctionExpression or AstTemplateExpression => NumericUseKind.NonNumeric,
        AstSequenceExpression => NumericUseKind.Sequence,
        AstUnaryExpression => NumericUseKind.Unary,
        AstBinaryExpression => NumericUseKind.Binary,
        AstConditionalExpression => NumericUseKind.Conditional,
        _ => NumericUseKind.Other,
    };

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
    internal double Number => shared != null ? ((Lib.NumericLiteral)shared).Value : ((AstLiteral)bridged).NumericValue;

    internal string Name
    {
        get
        {
            if (made != null)
                return made;

            if (shared == null)
                return ((AstIdentifier)bridged).Name.Value;

            var name = shared is Lib.Identifier identifier ? identifier.Name : "this";
            return renames != null && renames.TryGetValue(name, out var renamed) ? renamed : name;
        }
    }

    /// <summary>A sequence's last expression, which is its value.</summary>
    internal NumericUse Last
    {
        get
        {
            if (shared is Lib.SequenceExpression sequence)
                return Child(sequence.Expressions[sequence.Expressions.Count - 1]);

            AstExpression last = null;
            var en = ((AstSequenceExpression)bridged).Expressions.GetFastEnumerator();
            while (en.MoveNext(out var item))
                last = item;
            return Of(last);
        }
    }

    internal UnaryOperator UnaryOperator => shared switch
    {
        null => ((AstUnaryExpression)bridged).Operator,
        Lib.UpdateExpression update => update.Operator == Lib.UpdateOperator.Increment ? UnaryOperator.Increment : UnaryOperator.Decrement,
        _ => ((Lib.UnaryExpression)shared).Operator switch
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
    internal NumericUse Operand => shared switch
    {
        null => Of(((AstUnaryExpression)bridged).Argument),
        Lib.UpdateExpression update => Child(update.Operand),
        _ => Child(((Lib.UnaryExpression)shared).Operand),
    };

    internal TokenTypes Operator => shared switch
    {
        null => ((AstBinaryExpression)bridged).Operator,
        Lib.BinaryExpression binary => FastCompiler.OperatorOf(binary.Operator),
        Lib.LogicalExpression logical => FastCompiler.OperatorOf(logical.Operator),
        Lib.AssignmentExpression assignment => FastCompiler.OperatorOf(assignment.Operator),
        _ => TokenTypes.In,
    };

    /// <summary>The left operand, or an assignment's target, which is <see cref="NumericUseKind.Other"/> where it is a pattern.</summary>
    internal NumericUse Left => shared switch
    {
        null => Of(((AstBinaryExpression)bridged).Left),
        Lib.BinaryExpression binary => Child(binary.Left),
        Lib.LogicalExpression logical => Child(logical.Left),
        Lib.AssignmentExpression { Target: Lib.Expression target } => Child(target),
        _ => new(NumericUseKind.Other, null, shared, null, renames),
    };

    internal NumericUse Right => shared switch
    {
        null => Of(((AstBinaryExpression)bridged).Right),
        Lib.BinaryExpression binary => Child(binary.Right),
        Lib.LogicalExpression logical => Child(logical.Right),
        Lib.AssignmentExpression assignment => Child(assignment.Value),
        _ => Child(((Lib.PrivateInExpression)shared).Right),
    };

    internal NumericUse Consequent => shared != null
        ? Child(((Lib.ConditionalExpression)shared).Consequent)
        : Of(((AstConditionalExpression)bridged).True);

    internal NumericUse Alternate => shared != null
        ? Child(((Lib.ConditionalExpression)shared).Alternate)
        : Of(((AstConditionalExpression)bridged).False);
}
