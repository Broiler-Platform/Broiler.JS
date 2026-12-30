using System;
using System.IO;
using System.Threading;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// A classic script's <c>import()</c> in a realm made for scripts, run by <see cref="JSModuleContext.RunClassicScript"/>.
/// </summary>
public sealed class ClassicScriptImportTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("broiler-classic-").FullName;

    private sealed class ScriptContext() : JSModuleContext(
        new SynchronizationContext(), JavaScriptFeatureFlags.AllExperimentalEs2026, new JSContextOptions { ScriptHostMode = true });

    public void Dispose() => Directory.Delete(folder, recursive: true);

    private void Write(string name, string source) => File.WriteAllText(Path.Combine(folder, name), source);

    // The script leaves what it saw in the global `log`, which is read after the run.
    private string Run(string script, bool allowTopLevelAwait = false)
    {
        using var context = new ScriptContext();
        context.RunClassicScript("var log = [];" + script, "script.js", folder, allowTopLevelAwait);
        return context.Eval("log.join()").ToString();
    }

    [Fact]
    public void Import_loads_a_module_and_its_dependencies_from_the_folder()
    {
        Write("a.js", "import { b } from './b.js'; export const a = b + 1;");
        Write("b.js", "export const b = 1;");
        Assert.Equal("sync,2", Run("import('./a.js').then(ns => log.push(ns.a)); log.push('sync');"));
    }

    [Fact]
    public void Two_imports_give_one_namespace_and_evaluate_the_module_once()
    {
        Write("a.js", "log.push('body');");
        Assert.Equal("body,true", Run("Promise.all([import('./a.js'), import('./a.js')]).then(([x, y]) => log.push(x === y));"));
    }

    [Theory]
    [InlineData("missing.js", null, "TypeError")]
    [InlineData("a.js", "0++;", "SyntaxError")]
    [InlineData("a.js", "import { none } from './a.js';", "SyntaxError")]
    [InlineData("a.js", "throw new RangeError();", "RangeError")]
    public void A_failed_import_rejects(string name, string source, string error)
    {
        if (source != null)
            Write(name, source);

        Assert.Equal(error, Run($"import('./{name}').catch(e => log.push(e.name));"));
    }

    [Fact]
    public void Jobs_and_later_imports_run_before_the_call_returns_on_the_calling_thread()
    {
        Write("a.js", "await null; thread(); export default 1;");
        Write("b.js", "thread(); export default 2;");
        using var context = new ScriptContext();
        var here = Environment.CurrentManagedThreadId;
        var others = 0;
        context[Storage.KeyStrings.GetOrCreate("thread")] = JSValue.CreateFunction((in Arguments a) =>
        {
            if (Environment.CurrentManagedThreadId != here)
                others++;
            return JSUndefined.Value;
        }, "thread");
        context.RunClassicScript(
            "var log = []; (async () => { log.push((await import('./a.js')).default); thread(); log.push((await import('./b.js')).default); })();",
            "script.js", folder);
        Assert.Equal("1,2", context.Eval("log.join()").ToString());
        Assert.Equal(0, others);
    }

    [Fact]
    public void Top_level_await_waits_for_an_import()
    {
        Write("a.js", "export default 3;");
        Assert.Equal("3", Run("log.push((await import('./a.js')).default);", allowTopLevelAwait: true));
    }

    [Fact]
    public void An_error_of_the_script_leaves_the_call()
    {
        using var context = new ScriptContext();
        Assert.Throws<JSException>(() => context.RunClassicScript("throw new TypeError('x');", "script.js", folder));
    }

    [Fact]
    public void The_global_object_has_the_properties_of_a_plain_realm()
    {
        const string names = "Reflect.ownKeys(globalThis).map(String).sort().join()";
        using var plain = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.AllExperimentalEs2026);
        var expected = plain.Eval(names).ToString();
        using var context = new ScriptContext();
        Assert.Equal(expected, context.Eval(names).ToString());
    }
}
