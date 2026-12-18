using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Rows SC1 and RS1 (milestone SJL-15.5, commit 4a; answers 132a and 164a): names lowered from the shared library's tree.
partial class FastCompiler
{
    /// <summary>
    /// One use of a name: where it stands, which is the key of the model's answer for it, and the name. The identifier
    /// lowering reads nothing else of its node, so it takes one of these from either tree and has one body.
    /// </summary>
    private readonly struct NameUse(int offset, in StringSpan name)
    {
        internal readonly int Offset = offset;

        internal readonly StringSpan Name = name;

        public static implicit operator NameUse(AstIdentifier identifier) => new(identifier.Start.Span.Offset, identifier.Name);
    }

    private BExpression LowerIdentifier(Lib.Identifier identifier)
        => VisitIdentifier(new NameUse(identifier.Span.Offset, identifier.IsEscaped ? identifier.Name : Written(identifier)), true);

    // `this` is an identifier of that name in the bridged tree, and the identifier lowering answers it.
    private BExpression LowerThis(Lib.ThisExpression @this) => VisitIdentifier(new NameUse(@this.Span.Offset, Written(@this)), true);

    // A node's text as a span of the source, so that the key made of a name reads the script's own text and needs no constant
    // of its own. A name written with an escape has no such text, and is its cooked name.
    private StringSpan Written(Lib.SyntaxNode node) => new(sourceText, node.Span.Offset, node.Span.Length);
}
