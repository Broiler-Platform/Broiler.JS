using System.Collections.Generic;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// Whether the instance field initializers of a class with a written constructor must run in a function of their own,
    /// compiled in the class's scope, in place of being compiled into the constructor where they are installed.
    /// </summary>
    /// <remarks>
    /// An initializer is a method of its own whose scope is the class's (ECMA-262 15.7.10, ClassFieldDefinitionEvaluation): it
    /// sees none of the constructor's parameters and variables, nor those of an arrow or a block around a <c>super()</c> that
    /// installs it. Compiled into the constructor, it is compiled in the scope of the place that installs it, so it can do so
    /// only where it names none of them. Over-approximation is safe and costs a call per object: the constructor's names are
    /// every name it binds anywhere, the initializers' every name they mention, and a direct eval in an initializer can name
    /// anything.
    /// </remarks>
    private bool InitializersNeedTheirOwnScope(in ElementUse constructor, IFastEnumerable<AstClassProperty> memberInits)
    {
        var initializers = new List<Lib.Expression>();
        var en = memberInits.GetFastEnumerator();
        while (en.MoveNext(out var member))
        {
            if (ElementOf(member).Value is { } value)
                initializers.Add(value);
        }

        return InitializersNeedTheirOwnScope((Lib.FunctionNode)constructor.Function, initializers);
    }

    // A field as the class's scopes hold it (until commit 10c).
    private ElementUse ElementOf(AstClassProperty scopeElement) => ElementUseOf(sharedJoin.SharedOf(scopeElement));
}
