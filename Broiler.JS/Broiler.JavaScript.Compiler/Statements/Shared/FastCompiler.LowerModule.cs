using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;

namespace Broiler.JavaScript.Compiler;

// Rows SC1, MR1 and MR2 (milestone SJL-15.5, commit 7a; answers 178a and 192a): module items, what the module prologue makes
// and publishes, `import()` and `import.meta`, and the program's own lists, read from the shared library's tree and the
// model. The bodies are the bridged visitors', given these, so each is written once.
partial class FastCompiler
{
    /// <summary>
    /// What the module prologue reads of a module (rows MR1 and SC1), copied from the model and the library's tree when the
    /// compile starts: each name an import declaration binds, each local name an export declaration exports, both in source
    /// order, and the function of <c>export default function () {}</c>, which has no name of its own.
    /// </summary>
    private sealed record ModuleNames(Sequence<StringSpan> Imports, Sequence<string> Exports, AstFunctionExpression AnonymousDefault);

    /// <summary>The module's names, or null for other code.</summary>
    private readonly ModuleNames moduleNames;

    private ModuleNames ModuleNamesOf(Sem.SemanticModel model, AstProgram program)
    {
        if (SharedProgramOf(program) is not { } shared)
            return BridgedModuleNamesOf(program);

        var record = model.Module ?? throw new InvalidOperationException("The semantic model of a module holds no module record.");
        var imports = new Sequence<StringSpan>(record.ImportEntries.Count);
        foreach (var entry in record.ImportEntries)
            imports.Add(BindingNameOf(entry.Node).Name);

        // An exported declaration's names and the default export's are the record's local entries. An export list's are read
        // from its specifiers, since the record rewrites an exported import to an indirect entry, which has no local name.
        var exports = new Sequence<string>();
        AstFunctionExpression anonymousDefault = null;
        var locals = record.LocalExportEntries;
        var next = 0;
        foreach (var statement in shared.Body)
        {
            switch (statement)
            {
                case Lib.ExportNamedDeclaration { Declaration: null, Source: null } list:
                    foreach (var specifier in list.Specifiers)
                        exports.Add(ExportedLocalName(specifier.Local));
                    break;
                case Lib.ExportDefaultDeclaration { Declaration: Lib.FunctionDeclaration { Function: { Name: null } function } }:
                    anonymousDefault = (AstFunctionExpression)PartnerOf(function);
                    break;
            }

            var end = statement.Span.Offset + statement.Span.Length;
            for (; next < locals.Count && locals[next].Node.Span.Offset < end; next++)
            {
                if (locals[next].Node is not Lib.ExportSpecifier)
                    exports.Add(locals[next].LocalName);
            }
        }

        var names = new ModuleNames(imports, exports, anonymousDefault);
        if (SharedJoin.IsChecking)
            CheckSame(names, BridgedModuleNamesOf(program));

        return names;
    }

    private static ModuleNames BridgedModuleNamesOf(AstProgram program)
    {
        var imports = new Sequence<StringSpan>();
        var exports = new Sequence<string>();
        AstFunctionExpression anonymousDefault = null;
        var statements = program.Statements.GetFastEnumerator();
        while (statements.MoveNext(out var statement))
        {
            switch (statement)
            {
                case AstImportStatement import:
                    if (import.Default != null)
                        imports.Add(import.Default.Name);

                    if (import.All != null)
                        imports.Add(import.All.Name);

                    if (import.Members != null)
                    {
                        var members = import.Members.GetFastEnumerator();
                        while (members.MoveNext(out var member))
                            imports.Add(member.asName);
                    }

                    break;

                case AstExportStatement export:
                    if (export.IsDefault && export.Declaration is AstFunctionExpression { IsStatement: true, Id: null } anonymous)
                        anonymousDefault = anonymous;

                    foreach (var name in LocalExportNames(export))
                        exports.Add(name);
                    break;
            }
        }

        return new ModuleNames(imports, exports, anonymousDefault);
    }

    // In the join's check mode: the names read from the model are the bridged statements', in their order. An exported pattern
    // that binds a name twice gives it once there, so the exports are compared as the prologue publishes them, each once.
    private static void CheckSame(ModuleNames names, ModuleNames bridged)
    {
        var same = names.Imports.Count == bridged.Imports.Count
            && ReferenceEquals(names.AnonymousDefault, bridged.AnonymousDefault)
            && SameOrder([.. names.Exports], [.. bridged.Exports]);
        for (var i = 0; same && i < names.Imports.Count; i++)
            same = SameName(names.Imports[i], bridged.Imports[i]);

        if (!same)
            throw new InvalidOperationException("The module's imports or exports read differently from the shared tree.");
    }

    // The name an export list's entry exports: an IdentifierName or an IdentifierReference, never a string (row EE0181).
    private static string ExportedLocalName(Lib.SyntaxNode name) => name switch
    {
        Lib.IdentifierName identifierName => identifierName.Name,
        Lib.Identifier identifier => identifier.Name,
        _ => throw new InvalidOperationException("Not the name of a local export: " + name.Kind + "."),
    };

    // ---- the program's own lists ---------------------------------------------------------------------------------------

    private Lib.ProgramNode SharedProgramOf(AstProgram program) => sharedJoin?.SharedOf(program) as Lib.ProgramNode;

    /// <summary>
    /// The names the program's let, const, using and class declarations bind, a module's exported ones and its
    /// <c>*default*</c> among them, in source order: the order their bindings are made in (answer 178a).
    /// </summary>
    private HashSet<string> ProgramLexicalNames(AstProgram program)
    {
        if (SharedProgramOf(program) == null)
            return CollectTopLevelLexicalBindings(program.Statements);

        var names = scopeDeclarations.ProgramLexicalNames;
        if (SharedJoin.IsChecking && !SameOrder(names, CollectTopLevelLexicalBindings(program.Statements)))
            throw new InvalidOperationException("The program declares other lexical names in the semantic model.");

        return names;
    }

    // The names of the functions the program's list declares, an exported or a labelled one not among them, in source order.
    private Sequence<StringSpan> ProgramFunctionNames(AstProgram program)
    {
        var bridged = SharedProgramOf(program) is not { } shared || SharedJoin.IsChecking ? BridgedProgramFunctionNames(program) : null;
        if (SharedProgramOf(program) is not { } tree)
            return bridged;

        var names = new Sequence<StringSpan>();
        foreach (var statement in tree.Body)
        {
            if (statement is Lib.FunctionDeclaration { Function.Name: { } name })
                names.Add(BindingNameOf(name).Name);
        }

        if (bridged != null)
        {
            var same = names.Count == bridged.Count;
            for (var i = 0; same && i < names.Count; i++)
                same = SameName(names[i], bridged[i]);

            if (!same)
                throw new InvalidOperationException("The program declares other functions in the shared tree.");
        }

        return names;
    }

    private static Sequence<StringSpan> BridgedProgramFunctionNames(AstProgram program)
    {
        var names = new Sequence<StringSpan>();
        var statements = program.Statements.GetFastEnumerator();
        while (statements.MoveNext(out var statement))
        {
            if (statement is AstExpressionStatement { Expression: AstFunctionExpression { IsStatement: true, Id: { } id } })
                names.Add(id.Name);
        }

        return names;
    }

    // Row MR2: whether the program awaits at its top level, an `await` of an async arrow not counted.
    private bool HasTopLevelAwait(AstProgram program)
    {
        if (SharedProgramOf(program) is not { } shared)
            return program.IsAsync;

        if (SharedJoin.IsChecking && shared.HasTopLevelAwait != program.IsAsync)
            throw new InvalidOperationException("The program awaits at its top level in one tree alone.");

        return shared.HasTopLevelAwait;
    }

    // ---- items and expressions -----------------------------------------------------------------------------------------

    private BExpression LowerExport(Lib.ExportNamedDeclaration statement, AstStatement bridged)
    {
        // Export lists and re-exports are resolved by the linker and run nothing.
        if (statement.Declaration == null)
            return BExpression.Empty;

        var declaration = DeclarationPartnerOf(statement.Declaration);
        if (SharedJoin.IsChecking)
            CheckSameChild(declaration, ((AstExportStatement)bridged).Declaration);

        return ExportedDeclaration(declaration, statement.Declaration is Lib.FunctionDeclaration);
    }

    private BExpression LowerExportDefault(Lib.ExportDefaultDeclaration statement, AstStatement bridged)
    {
        var declaration = statement.Declaration is Lib.Expression expression ? PartnerOf(expression) : DeclarationPartnerOf(statement.Declaration);
        if (SharedJoin.IsChecking)
            CheckSameChild(declaration, ((AstExportStatement)bridged).Declaration);

        switch (statement.Declaration)
        {
            // The prologue made it.
            case Lib.FunctionDeclaration { Function.Name: null }:
                return BExpression.Empty;
            case Lib.FunctionDeclaration or Lib.ClassDeclaration { Class.Name: not null }:
                return ExportedDeclaration(declaration, statement.Declaration is Lib.FunctionDeclaration);
        }

        // NamedEvaluation's name is the model's answer (row NE1).
        var isNamed = declaration is AstFunctionExpression or AstClassExpression && NamedEvaluationNameOf((AstExpression)declaration) != null;
        if (SharedJoin.IsChecking && isNamed != IsAnonymousDefault(declaration))
            throw Differs(statement);

        return InitializeDefaultExport((AstExpression)declaration, isNamed);
    }

    // The bridged node of an exported declaration, which the bridge holds without a statement around it.
    private AstNode DeclarationPartnerOf(Lib.SyntaxNode declaration) => declaration switch
    {
        Lib.VariableDeclaration variables => StatementPartnerOf(variables),
        Lib.FunctionDeclaration function => PartnerOf(function.Function),
        Lib.ClassDeclaration @class => PartnerOf(@class.Class),
        _ => throw new InvalidOperationException("Not an exported declaration: " + declaration.Kind + "."),
    };
}
