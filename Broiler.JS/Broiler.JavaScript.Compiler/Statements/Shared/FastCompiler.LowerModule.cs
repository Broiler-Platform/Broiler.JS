using System;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;

namespace Broiler.JavaScript.Compiler;

// Rows SC1, MR1 and MR2 (milestone SJL-15.5, commit 7a; answers 178a and 192a): module items, what the module prologue makes
// and publishes, and the names of the program's functions, read from the shared library's tree and the model.
partial class FastCompiler
{
    /// <summary>
    /// What the module prologue reads of a module (rows MR1 and SC1), copied from the model and the library's tree when the
    /// compile starts: each name an import declaration binds, each local name an export declaration exports, both in source
    /// order, and the function of <c>export default function () {}</c>, which has no name of its own.
    /// </summary>
    private sealed record ModuleNames(Sequence<StringSpan> Imports, Sequence<string> Exports, Lib.FunctionNode AnonymousDefault);

    /// <summary>The module's names, or null for other code.</summary>
    private readonly ModuleNames moduleNames;

    private ModuleNames ModuleNamesOf(Sem.SemanticModel model, Lib.ProgramNode program)
    {
        var record = model.Module ?? throw new InvalidOperationException("The semantic model of a module holds no module record.");
        var imports = new Sequence<StringSpan>(record.ImportEntries.Count);
        foreach (var entry in record.ImportEntries)
            imports.Add(BindingNameOf(entry.Node).Name);

        // An exported declaration's names and the default export's are the record's local entries. An export list's are read
        // from its specifiers, since the record rewrites an exported import to an indirect entry, which has no local name.
        var exports = new Sequence<string>();
        Lib.FunctionNode anonymousDefault = null;
        var locals = record.LocalExportEntries;
        var next = 0;
        foreach (var statement in program.Body)
        {
            switch (statement)
            {
                case Lib.ExportNamedDeclaration { Declaration: null, Source: null } list:
                    foreach (var specifier in list.Specifiers)
                        exports.Add(ExportedLocalName(specifier.Local));
                    break;
                case Lib.ExportDefaultDeclaration { Declaration: Lib.FunctionDeclaration { Function: { Name: null } function } }:
                    anonymousDefault = function;
                    break;
            }

            var end = statement.Span.Offset + statement.Span.Length;
            for (; next < locals.Count && locals[next].Node.Span.Offset < end; next++)
            {
                if (locals[next].Node is not Lib.ExportSpecifier)
                    exports.Add(locals[next].LocalName);
            }
        }

        return new ModuleNames(imports, exports, anonymousDefault);
    }

    // The name an export list's entry exports: an IdentifierName or an IdentifierReference, never a string (row EE0181).
    private static string ExportedLocalName(Lib.SyntaxNode name) => name switch
    {
        Lib.IdentifierName identifierName => identifierName.Name,
        Lib.Identifier identifier => identifier.Name,
        _ => throw new InvalidOperationException("Not the name of a local export: " + name.Kind + "."),
    };

    // ---- the program's own lists ---------------------------------------------------------------------------------------

    // The names of the functions the program's list declares, an exported or a labelled one not among them, in source order.
    private Sequence<StringSpan> ProgramFunctionNames(Lib.ProgramNode program)
    {
        var names = new Sequence<StringSpan>();
        foreach (var statement in program.Body)
        {
            if (statement is Lib.FunctionDeclaration { Function.Name: { } name })
                names.Add(BindingNameOf(name).Name);
        }

        return names;
    }

    // ---- items and expressions -----------------------------------------------------------------------------------------

    // Export lists and re-exports are resolved by the linker and run nothing.
    private BExpression LowerExport(Lib.ExportNamedDeclaration statement)
        => statement.Declaration == null ? BExpression.Empty : ExportedDeclaration(statement.Declaration);

    private BExpression LowerExportDefault(Lib.ExportDefaultDeclaration statement) => statement.Declaration switch
    {
        // The prologue made it.
        Lib.FunctionDeclaration { Function.Name: null } => BExpression.Empty,
        Lib.FunctionDeclaration or Lib.ClassDeclaration { Class.Name: not null } => ExportedDeclaration(statement.Declaration),
        _ => InitializeDefaultExport(statement.Declaration),
    };
}
