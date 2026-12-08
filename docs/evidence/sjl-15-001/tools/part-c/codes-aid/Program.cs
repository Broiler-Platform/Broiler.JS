// SJL-15.5 stage A-3, the codes reading aid (scratch; not a run of bundle sjl-15-001's rule, decides nothing).
//
// Part C's rows are read by the shared library's first code (a0/part-c/notes.md, point 1). W2's aid
// (docs/evidence/sjl-14-001/base/part-c/scripts/bridge-codes/Program.cs) reached the bridge's request by reflection and
// never set BuildSemanticModel. This aid is built against the published packages only (Broiler.ECMAScript.Frontend
// 0.1.0-preview.13, and Broiler.Unicode.* and Broiler.Regex 0.1.0-preview.6, the versions Broiler.JS pins) and writes out,
// by hand, the request SJL-15.5's commit 1 gives the compiler's own parse (Broiler.JS/Broiler.JavaScript.Compiler/
// Syntax/CompilerSyntax.cs on branch sjl-15-5): the Script goal, or the Module goal for a module variant; the goal's
// switches with forced strictness off and the top-level-await switch as the request asks; Broiler.JS's proposal flags
// (decorators, auto-accessors, import.source and import.defer calls); the m suffix; the library's default limits;
// BuildSemanticModel on; no inherited context (a corpus input is never eval code: the tool runs no eval-flag variant).
// The two places it cannot take Broiler.JS's own objects are its providers: the Unicode tables are generated from the
// tree's own pin data/unicode/pins/unicode.pin by Broiler.Unicode.Generation (the pin Broiler.JS embeds its tables from,
// held equal to them byte for byte by its UnicodeTableRegenerationTests), and the regular-expression validator is
// Broiler.Regex's validate entry over those tables at its maximum nesting limit, as the compiler's and the portable
// compiler's are.
//
// Two requests, since the tool's two entry points differ for a module: K (CoreScript.Compile with isModule and no
// options) compiles a module without top-level-await permission, and P (FastParser.ParseModule) parses it with it. For
// every other variant both requests are the Script goal without the permission, and the two lines are equal.
//
// args: <tree root> <manifest> <test262 root> <ids file: id TAB variant per line> <out K tsv> <out P tsv>
// One line per wanted input variant, in manifest order: id, variant, the library's outcome, then each diagnostic as
// code:messageId in the library's order (the first is the one a refusal carries), as W2's aid wrote them.
using Broiler.ECMAScript.Syntax;
using Broiler.Unicode.Algorithms;
using Broiler.Unicode.Generation;
using ParseCorpus;

if (args.Length != 6)
{
    Console.Error.WriteLine("usage: codes-aid <tree root> <manifest> <test262 root> <ids file> <out K tsv> <out P tsv>");
    return 2;
}

var tables = Tables.Generate(args[0]);
var manifest = Manifest.Read(args[1]);
var wanted = File.ReadAllLines(args[3]).Where(l => l.Length > 0).Select(l => l.Split('\t')).Select(f => (f[0], f[1])).ToHashSet();
var linesK = new List<string>();
var linesP = new List<string>();
var failure = (Exception?)null;
var thread = new Thread(() =>
{
    try
    {
        foreach (var row in manifest.Rows)
            foreach (var variant in row.Variants)
            {
                if (!wanted.Contains((row.Id, variant)))
                    continue;
                var source = manifest.Load(args[2], row);
                var composed = variant == "strict" ? manifest.StrictPrologue + source : source;
                var module = variant == "module";
                linesK.Add(Line(row.Id, variant, SyntaxParser.Parse(Request.For(composed, module, topLevelAwait: false, tables))));
                linesP.Add(Line(row.Id, variant, SyntaxParser.Parse(Request.For(composed, module, topLevelAwait: module, tables))));
            }
    }
    catch (Exception exception)
    {
        failure = exception;
    }
}, 256 * 1024 * 1024);
thread.Start();
thread.Join();
if (failure != null)
{
    Console.Error.WriteLine("codes-aid: " + failure);
    return 1;
}

File.WriteAllLines(args[4], linesK);
File.WriteAllLines(args[5], linesP);
var differ = linesK.Zip(linesP).Count(pair => pair.First != pair.Second);
Console.Error.WriteLine($"codes-aid: {linesK.Count} of {wanted.Count} input variant(s); K and P lines differ for {differ}; tables {tables.UnicodeVersion}");
return linesK.Count == wanted.Count ? 0 : 3;

static string Line(string id, string variant, ParseResult result)
    => string.Join('\t', id, variant, result.Outcome.ToString(),
        string.Join(';', result.Diagnostics.Select(d => d.Code + ":" + d.MessageId)));

internal static class Request
{
    // Broiler.JS's proposal flags (decision D17), as the compiler's request and the bridge's give them.
    private const ProposalFlags Proposals = ProposalFlags.Decorators | ProposalFlags.AutoAccessors
        | ProposalFlags.ImportSourceCalls | ProposalFlags.ImportDeferCalls;

    internal static ParseRequest For(string text, bool module, bool topLevelAwait, IUnicodeTables tables)
    {
        var goal = module ? ParseGoal.Module : ParseGoal.Script;
        return new ParseRequest(new SourceText(text, string.Empty, 0), goal, tables, new RegularExpressions(tables))
        {
            Switches = ParseSwitches.For(goal) with { ForcedStrict = false, TopLevelAwait = topLevelAwait },
            Context = null,
            Proposals = Proposals,
            RetainTokens = false,
            Extensions = LexerExtensions.DecimalSuffix,
            Limits = ParseLimits.Default,
            FunctionKind = DynamicFunctionKind.Normal,
            BuildSemanticModel = true,
        };
    }

    // Broiler.Regex's validate entry over the tables, at its maximum nesting limit, answered as the library's verdict
    // with the compiler's refusal form (catalogue row EE0019).
    private sealed class RegularExpressions(IUnicodeTables tables) : IRegularExpressionValidator
    {
        public RegularExpressionVerdict Validate(string pattern, string flags)
            => Broiler.Regex.BroilerRegex.Validate(pattern, flags, tables, Broiler.Regex.BroilerRegex.MaximumNestingLimit, out _, out _)
                == Broiler.Regex.RegexStatus.Success
                ? RegularExpressionVerdict.Valid
                : RegularExpressionVerdict.Invalid("regexp.literal.invalid", "/" + pattern + "/" + flags, 0, 0, inFlags: false);
    }
}

// The tree's Unicode tables as Broiler.Unicode.Generation writes them from its pin (the form of
// Broiler.ECMAScript/runners/UnicodeDataHome.cs, which reads the same pin; the generator checks every file's length and
// SHA-256 against the pin before it reads it).
internal static class Tables
{
    internal const string PinPath = "data/unicode/pins/unicode.pin";

    internal static IUnicodeTables Generate(string root)
    {
        var pinFile = Path.Combine(root, PinPath);
        var pin = UnicodePin.Parse(File.ReadAllText(pinFile));
        var directory = Path.GetDirectoryName(pinFile)!;
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var entry in pin.Entries)
            files[entry.Name] = File.ReadAllBytes(entry.Kind == "file" ? Path.Combine(directory, entry.Name) : Path.Combine(root, entry.Name));

        var generated = new Dictionary<UnicodeTable, byte[]>();
        foreach (var (table, bytes) in UnicodeTableGenerator.Generate(pin, files))
            generated[table] = bytes;
        return new Generated(pin.Version, generated);
    }

    private sealed class Generated(string version, IReadOnlyDictionary<UnicodeTable, byte[]> tables) : IUnicodeTables
    {
        public string UnicodeVersion => version;

        public ReadOnlySpan<byte> Table(UnicodeTable table) => tables.TryGetValue(table, out var bytes) ? bytes : ReadOnlySpan<byte>.Empty;
    }
}
