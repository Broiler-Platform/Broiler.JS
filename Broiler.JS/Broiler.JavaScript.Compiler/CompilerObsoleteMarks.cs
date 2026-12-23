namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The obsolete marks of this package's public types that stand on the old syntax tree (milestone SJL-15.5, commit 10): the
/// identifier and the removal version of the tree's own marks (<c>ObsoleteMarks</c> in <c>Broiler.JavaScript.Ast</c>).
/// </summary>
internal static class CompilerObsoleteMarks
{
    internal const string DiagnosticId = "BJS0002";

    internal const string FreeNames =
        "FreeNameScan is a facade over the shared syntax library's semantic model (SemanticModel.FreeNames and EnvironmentOf), "
        + "and is removed in version 1.0.0.";

    internal const string PooledList =
        "The pool is not read, and its type goes with Broiler.JavaScript.Parser's obsolete types: this overload is removed in version 1.0.0.";

    internal const string Scope =
        "FastFunctionScope is no longer used by the compiler, whose scopes are internal and hold the shared syntax library's nodes, "
        + "and is removed in version 1.0.0.";
}
