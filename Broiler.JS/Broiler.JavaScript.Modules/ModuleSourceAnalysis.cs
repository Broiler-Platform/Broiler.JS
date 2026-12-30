using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser.SharedSyntax;
using Sem = Broiler.ECMAScript.Semantics;

namespace Broiler.JavaScript.Modules;

/// <summary>A ModuleRequest Record: a specifier, the module type its attributes assert, and its phase.</summary>
internal sealed record ModuleRequest(string Specifier, string Type, ImportPhase Phase = ImportPhase.Evaluation)
{
    public bool IsDeferred => Phase == ImportPhase.Defer;

    /// <summary>Whether the request is for the module's source object, so that neither its requests nor its body matter.</summary>
    public bool IsSource => Phase == ImportPhase.Source;

    /// <summary>The key of [[LoadedModules]]: requests are equal when their specifiers and
    /// attributes are (ModuleRequestsEqual), whatever their phases.</summary>
    public string CacheKey => Type == null ? Specifier : Specifier + "\0" + Type;
}

/// <summary>An ImportEntry Record. A null <see cref="ImportName"/> is ~namespace-object~.</summary>
/// <remarks>So it is for ~source~ too, which <see cref="ModuleRequest.IsSource"/> tells apart.</remarks>
internal sealed record ImportEntry(ModuleRequest Request, string ImportName, string LocalName);

/// <summary>An ExportEntry Record. For an indirect entry a null <see cref="ImportName"/> is ~all~
/// (<c>export * as ns from</c>).</summary>
internal sealed record ExportEntry(string ExportName, ModuleRequest Request, string ImportName, string LocalName);

/// <summary>
/// The static structure of an ECMAScript module, as ParseModule (ES2024 16.2.1.6.1) records it: its
/// requested modules in source order, its import entries, and its export entries split into local,
/// indirect and star entries.
/// </summary>
/// <remarks>
/// It is the shared semantic model's module record (milestone SJL-15.5, commit 7b; row MR1; answer 194a), with each request
/// reduced to what the loader tells modules apart by. Until 7b it was read here from the shared library's tree.
/// </remarks>
internal sealed class ModuleSourceAnalysis
{
    public readonly List<ModuleRequest> RequestedModules = [];
    public readonly List<ImportEntry> ImportEntries = [];
    public readonly List<ExportEntry> LocalExportEntries = [];
    public readonly List<ExportEntry> IndirectExportEntries = [];
    public readonly List<ExportEntry> StarExportEntries = [];

    /// <summary>[[HasTLA]]: whether the module body contains <c>await</c> outside any function.</summary>
    public bool HasTopLevelAwait { get; }

    private readonly Dictionary<Sem.ModuleRequest, ModuleRequest> requests = new(ReferenceEqualityComparer.Instance);

    /// <summary>Parses <paramref name="code"/> with the module goal and reads its record. The
    /// source must already have compiled, so every early error has been reported.</summary>
    public static ModuleSourceAnalysis Parse(string code)
    {
        var span = new StringSpan(code);
        var request = SyntaxRequests.For(span, ParseGoal.Module, topLevelAwait: true, buildSemanticModel: true);
        return SyntaxThread.OnParseThread(() =>
        {
            var result = SyntaxParser.Parse(request);
            if (result.Outcome == ParseOutcome.Accepted && result.Model?.Module is { } record)
                return new ModuleSourceAnalysis(record);

            throw SyntaxThread.Refusal(result, span, module: true);
        });
    }

    private ModuleSourceAnalysis(Sem.ModuleRecord record)
    {
        HasTopLevelAwait = record.HasTopLevelAwait;

        // Two requests the record tells apart by an attribute other than `type`, which the compile refuses, would be one here.
        var known = new HashSet<ModuleRequest>();
        foreach (var requested in record.RequestedModules)
        {
            string type = null;
            foreach (var attribute in requested.Attributes)
            {
                if (attribute.Key == "type")
                    type = attribute.Value;
            }

            var request = new ModuleRequest(requested.Specifier, type, requested.Phase);
            if (known.Add(request))
                RequestedModules.Add(request);

            requests[requested] = request;
        }

        // ImportName is null for ~namespace-object~ in the record too.
        foreach (var entry in record.ImportEntries)
            ImportEntries.Add(new ImportEntry(requests[entry.ModuleRequest], entry.ImportName, entry.LocalName));

        // An export of an imported binding is among the indirect entries, as one of the module it was imported from.
        Read(record.LocalExportEntries, LocalExportEntries);
        Read(record.IndirectExportEntries, IndirectExportEntries);
        Read(record.StarExportEntries, StarExportEntries);
    }

    private void Read(IReadOnlyList<Sem.ExportEntry> entries, List<ExportEntry> into)
    {
        foreach (var entry in entries)
            into.Add(new ExportEntry(entry.ExportName, entry.ModuleRequest == null ? null : requests[entry.ModuleRequest], entry.ImportName, entry.LocalName));
    }
}
