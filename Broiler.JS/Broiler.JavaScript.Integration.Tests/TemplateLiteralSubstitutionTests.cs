using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A literal substituted in a template is converted to a string as any other value is (ECMA-262 13.2.8.6). The parser holds it
/// as it holds the template's own text, and it was joined to that text as written.
/// </summary>
public class TemplateLiteralSubstitutionTests
{
    [Theory]
    [InlineData("`${0x10}`", "16")]
    [InlineData("`${(0b11)}`", "3")]
    [InlineData("`${1.50}|${.5}|${1_000}|${1e21}`", "1.5|0.5|1000|1e+21")]
    [InlineData("`a${5n}b`", "a5b")]
    [InlineData("`${/a\\/b/gi}`", "/a\\/b/gi")]
    [InlineData("`${null}${true}${false}${'\\x41'}${\"0x10\"}`", "nulltruefalseA0x10")]
    [InlineData("`${`${0x10}`}`", "16")]
    [InlineData("Object.keys({ [`${0x1F}`]: 1 })[0]", "31")]
    // A `for` head is lowered from the bridged tree, and the rest from the shared one.
    [InlineData("(() => { for (let s = `${0x10}${5n}${/a/g}${'b'}`; ;) return s; })()", "165/a/gb")]
    [InlineData("eval('`${0x10}`')", "16")]
    [InlineData("new Function('return `${0x10}`')()", "16")]
    // An eval whose whole code is an eval of a constant runs as that constant.
    [InlineData("eval('eval(`\"a${0x10}\"`)')", "a16")]
    [InlineData("eval('eval(`\"a${\"b\"}${null}\"`)')", "abnull")]
    public void A_Substituted_Literal_Is_Converted_To_A_String(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source).ToString());
    }

    [Fact]
    public void A_Regular_Expression_Is_Converted_By_Its_Own_ToString()
    {
        using var context = new JSContext();
        Assert.Equal("r", context.Eval("RegExp.prototype.toString = () => 'r'; `${/a/}`").ToString());
    }
}
