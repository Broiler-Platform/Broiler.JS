using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Broiler.JavaScript.BuiltIns")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Modules")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Globals")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Extensions")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Clr")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Debugger")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Network")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Compiler")]

#if !WEB_ATOMS
[assembly: InternalsVisibleTo("Broiler.JavaScript.Core.Tests")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.Modules.Tests")]

// The script host, whose $262.agent runs agents that share memory.
[assembly: InternalsVisibleTo("BroilerJS")]

// used by Dynamic Assembly to access internals
[assembly: InternalsVisibleTo("Broiler.JavaScript.Runtime")]
[assembly: InternalsVisibleTo("Broiler.JavaScript.LinqExpressions")]
[assembly: InternalsVisibleTo("WebAtoms.XF")]
#endif
