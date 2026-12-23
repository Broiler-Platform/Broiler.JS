using System.Reflection;
using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// 175 short scripts on names, scopes, <c>arguments</c> and direct eval, each with the answer it has to give (<c>EvalSnippets/</c>).
/// </summary>
/// <remarks>
/// They were written while milestone SJL-15.5's commit 3 moved the compiler's scope analysis to the shared semantic model, and commits
/// 3a to 3g were held to 82 of them. After that nothing ran them, and six answers were lost unseen. 159 of the answers are node 22's.
/// The others are the specification's where node differs, most of them on a block's function named <c>arguments</c> in an arrow: ECMA-262
/// B.3.2.1 makes no variable for it before the block runs, and node does.
/// </remarks>
public class EvalSnippetTests
{
    private const string Prefix = "EvalSnippets.";

    public static TheoryData<string> Names()
        => new(Assembly.GetExecutingAssembly().GetManifestResourceNames().Where(name => name.StartsWith(Prefix, StringComparison.Ordinal)).Select(name => name[Prefix.Length..]).Order(StringComparer.Ordinal));

    [Fact]
    public void Every_Snippet_Is_There() => Assert.Equal(175, Names().Count);

    [Theory]
    [MemberData(nameof(Names))]
    public void A_Snippet_Gives_Its_Answer(string name)
    {
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(Prefix + name)!);
        var source = reader.ReadToEnd().Replace("\r\n", "\n");
        var answer = source.IndexOf("/* =>\n", StringComparison.Ordinal);
        var expected = source[(answer + 6)..source.LastIndexOf("\n*/", StringComparison.Ordinal)];

        using var context = new JSContext();
        context.Eval("var printed = []; function print() { printed.push(Array.prototype.map.call(arguments, String).join(' ')) }");
        context.Eval(source[..answer]);
        Assert.Equal(expected, context.Eval("printed.join('|')").ToString());
    }
}
