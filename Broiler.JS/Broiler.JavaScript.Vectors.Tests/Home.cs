using Broiler.ECMAScript.Conformance;
using Broiler.ECMAScript.Runners;

namespace Broiler.JavaScript.Vectors.Tests;

/// <summary>The corpus in its home, loaded and validated once for every test that reads it.</summary>
public static class Home
{
    /// <summary>conformance/vectors/ in the Broiler.ECMAScript submodule, found from the test assembly's directory.</summary>
    public static string Root { get; } = Find(AppContext.BaseDirectory);

    /// <summary>This repository's root, which holds the submodule.</summary>
    public static string Repository { get; } = Path.GetFullPath(Path.Combine(Root, "..", "..", ".."));

    private static readonly Lazy<VectorCorpus> Loaded = new(() => CorpusDirectory.Load(Root));

    public static VectorCorpus Corpus => Loaded.Value;

    /// <summary>The script every engine-level runner evaluates before a vector's own.</summary>
    public static string Prelude => CorpusDirectory.Prelude(Root);

    private static string Find(string start)
    {
        for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "Broiler.ECMAScript", "conformance", "vectors");
            if (File.Exists(Path.Combine(candidate, "SCHEMA.md")))
                return candidate;
        }

        throw new DirectoryNotFoundException("no Broiler.ECMAScript/conformance/vectors/SCHEMA.md above " + start + "; is the submodule checked out?");
    }
}
