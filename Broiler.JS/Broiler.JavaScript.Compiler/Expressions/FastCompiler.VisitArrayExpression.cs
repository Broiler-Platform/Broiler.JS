using System;
using System.Globalization;
using System.Text;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// Element count at which an all-constant ArrayLiteral is emitted as a template rather than
    /// element by element.
    /// </summary>
    /// <remarks>
    /// Below it the inline form is the faster one: it builds the elements with no decode step at
    /// all, and its IL is small enough that nothing downstream notices. The cost the template
    /// avoids is superlinear in the method it is emitted into, so the threshold only has to be
    /// low enough to catch a literal used as a data table — where the counts are in the
    /// thousands, not near any number that could be argued about.
    /// </remarks>
    private const int ConstantArrayTemplateThreshold = 256;

    private static BExpression NewArray(Sequence<BElementInit> list)
    {
        if (list.Count > 0)
            return BExpression.ListInit(BExpression.New(JSArrayBuilder._New), list);

        return BExpression.New(JSArrayBuilder._New);
    }

    private static void EncodeConstantString(string text, StringBuilder builder)
    {
        builder.Append('s');
        builder.Append(text.Length.ToString(CultureInfo.InvariantCulture));
        builder.Append(':');
        builder.Append(text);
    }

    private static void EncodeConstantNumber(double value, StringBuilder builder)
    {
        builder.Append('d');
        builder.Append(BitConverter.DoubleToInt64Bits(value).ToString("X16", CultureInfo.InvariantCulture));
    }
}
