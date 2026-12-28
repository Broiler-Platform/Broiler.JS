using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Function;

/// <summary>
/// A function object with an [[IsHTMLDDA]] internal slot (ECMA-262 B.3.6), as a browser's <c>document.all</c> is: its
/// <c>typeof</c> is <c>"undefined"</c>, it is false as a condition and it equals <c>null</c> and <c>undefined</c> by
/// <c>==</c>. By everything else, <c>===</c> and <c>??</c> among them, it is the callable object it is. No script can make
/// one; a host creates one for a web page's or a test's needs.
/// </summary>
public sealed class JSHtmlDdaFunction(JSFunctionDelegate call, string name = "")
    : JSFunction(call, name, $"function {name}() {{ [native code] }}", 0, createPrototype: false)
{
    public override bool IsHTMLDDA => true;

    public override bool BooleanValue => false;

    public override JSValue TypeOf() => JSConstants.Undefined;

    public override bool Equals(JSValue value) => value.IsNullOrUndefined || base.Equals(value);
}
