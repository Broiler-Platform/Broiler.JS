# Public API reference

Broiler.JS exposes its public API through .NET assemblies rather than a single monolith. Consumers should reference the smallest assembly that matches their integration point, or `Broiler.JavaScript.All` when they want the aggregate distribution.

## Primary packages and boundaries

| Assembly | Boundary | Public surface to use |
| --- | --- | --- |
| `Broiler.JavaScript.All` | Aggregate package | Convenience reference for applications that want the complete engine surface. |
| `Broiler.JavaScript.Minimal` | Reduced package graph | Deliberately non-conformant host package for consumers that accept the documented minimal profile. |
| `Broiler.JavaScript.Engine` | Execution host | `JSEngine`, `JSContext`, `JavaScriptBootstrap`, context builders/profiles, feature flags, and engine-level extensions. |
| `Broiler.JavaScript.Runtime` | Runtime values | `JSValue`, `Arguments`, value factories, and runtime conversion helpers. |
| `Broiler.JavaScript.Parser` | Source parsing | `FastParser` and parser primitives that produce AST structures. |
| `Broiler.JavaScript.Ast` | Syntax tree model | Expression, statement, pattern, and misc AST nodes used by parser and compiler projects; and the Unicode tables and the regular-expression checks the parser and the built-ins share, with two public types in the namespace `Broiler.JavaScript.Runtime`, `RegExpUnicodeValidator` and `CancellableDisposableAction`, which `Runtime` forwards here *(added 2026-10-21, at milestone SJL-12.5, when they moved from `Runtime`; see "Public API changes, 2026-10-21" below)*. |
| `Broiler.JavaScript.Expressions` | Backend-neutral expression model | `BExpression` nodes, converters, and backend contracts used by the JavaScript compiler and execution back ends. |
| `Broiler.JavaScript.ExpressionCompiler` | Dynamic-IL emission backend | The `System.Reflection.Emit` implementation; consumers that need only the model should reference `Broiler.JavaScript.Expressions`. |
| `Broiler.JavaScript.LinqExpressions` | JavaScript expression lowering helpers | Builders that connect runtime values to the expression compiler. |
| `Broiler.JavaScript.Compiler` | Compilation | `FastCompiler` and compiler services that lower parsed programs into executable forms. |
| `Broiler.JavaScript.BuiltIns` | ECMAScript built-ins | Built-in object implementations such as `Array`, `Map`, `Set`, `Promise`, `RegExp`, `String`, `Symbol`, and typed arrays. |
| `Broiler.JavaScript.Globals` | Global functions and objects | The generated global surface registered into a full context. |
| `Broiler.JavaScript.Extensions` | Runtime/property helpers | Optional fast-property and host extension helpers used by higher layers. |
| `Broiler.JavaScript.Modules` | Module system | Module registry/cache behavior and module graph execution. |
| `Broiler.JavaScript.ModuleExtensions` | Host module extensions | Optional host integrations that extend module loading without coupling them to core execution. |
| `Broiler.JavaScript.Clr` | .NET interop | CLR binding and conversion services for host-object access. |
| `Broiler.JavaScript.Debugger` | Debugging | Debugger-facing abstractions and testable debugging support. |
| `Broiler.JavaScript.Storage` | Property storage | Property key and storage primitives used across runtime and engine code. |
| `Broiler.JavaScript.Portable` | Offline numeric bytecode runtime | Reflection-free interpreter for the explicitly limited portable numeric language. |
| `Broiler.JavaScript.Portable.Compiler` | Offline portable compiler | Converts the supported numeric JavaScript subset to validated portable bytecode before deployment. |

## Compatibility promise

The public API follows assembly boundaries: lower-level projects (`Storage`, `Ast`, `Parser`, `Runtime`) must not depend on higher-level feature assemblies. New APIs should preserve this direction so compliance work can improve individual language areas without forcing a monolithic dependency graph.

`JavaScriptBootstrapProfile.Full` is the supported full host surface.
`FullEager` is a comparison/compatibility mode, and `Minimal` intentionally omits
features. `Broiler.JavaScript.Portable` is not the full engine and must not be presented
as Native AOT support for general JavaScript. See
[Performance measurement and execution modes](roadmap/Measurement.md).

**No Broiler.VM integration of this engine is planned**: no package of this engine references
Broiler.VM, and Broiler.VM references none of this engine's packages. What they share is the
**shared JavaScript libraries** of the repository [Broiler.ECMAScript](https://github.com/Broiler-Platform/Broiler.ECMAScript), `Broiler.ECMAScript.Algorithms`,
`.Intl`, `.Frontend` and the test-only `.Generation` and `.Conformance`, which name neither engine and which both this
engine and Broiler.VM's JavaScript profile consume ([`SharedLibraries.md`](roadmap/SharedLibraries.md)).
They version separately from the `Broiler.JavaScript.*` packages, and their compatibility promise -
semantic versioning, an API baseline and package validation against the last published version,
which none of this engine's current packages has - is below *(revised 2026-12-27; it read "What is planned is", "will host" and "is added here at the
programme's milestone SJL-2")*.
`JavaScript` and `WebAssembly` are Broiler.VM **language profiles**; execution-only and
runtime-compiler choices are deployment/compiler **compositions**; neither is a
`JavaScriptBootstrapProfile`.

*Revised 2026-10-12, at milestone SJL-0 of the shared JavaScript libraries programme. The paragraph
read: "No Broiler.VM integration is planned for this component, and none changes that statement.
`JavaScript` and `WebAssembly` will be VM **language profiles**; execution-only and runtime-compiler
choices will be deployment/compiler **compositions**; neither is a `JavaScriptBootstrapProfile`.
Planned package names and APIs remain hypotheses until the this component's assembly and AOT gates
close."*

## The shared libraries' packages (`Broiler.ECMAScript.*`)

*(Noted 2026-12-28: the libraries moved from this repository to one of their own, which this one has as the submodule
`Broiler.ECMAScript/`. A path `Broiler.ECMAScript/...` in the entries below is a path in that repository.)*

The shared JavaScript libraries live in [their own repository](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/README.md),
apart from this engine's projects, and are consumed by this engine and by Broiler.VM's JavaScript
profile. They are not part of the `Broiler.JavaScript.*` set above and do not share its version.

| Package | State | Public surface |
| --- | --- | --- |
| `Broiler.ECMAScript.Algorithms` | Published since `0.1.0-preview.1`, the numerics area from `0.1.0-preview.2`, the text area from `0.1.0-preview.3`, the Date area from `0.1.0-preview.4`, the time-zone and calendar area from `0.1.0-preview.5` and the Temporal core from `0.1.0-preview.6` *(revised 2026-12-27; read "`0.1.0-preview.1` to `0.1.0-preview.7` published")* *(revised 2026-10-19, when `0.1.0-preview.7` was published; read "`0.1.0-preview.1` to `0.1.0-preview.6` published")* *(revised 2026-10-19, at milestone SJL-10.5; read "`0.1.0-preview.1` to `0.1.0-preview.4` published, the numerics area from `0.1.0-preview.2`, the text area from `0.1.0-preview.3` and the Date area from `0.1.0-preview.4`")* *(corrected 2026-10-16; read "`0.1.0-preview.1` and `0.1.0-preview.2`, with the numerics area, published; `0.1.0-preview.3`, with the text area, the next"; corrected 2026-10-14, read "`0.2.0`, with the numerics area, the next version (Broiler.VM's committed feed holds its `0.2.0-preview.1`)")*; this engine's `Ast`, `Parser`, `Runtime`, `BuiltIns`, `Storage` and `Expressions` reference it *(`Ast` added 2026-10-16, at milestone SJL-7.5, for `StringSpan`'s obsolete trims)* | The contract types `WorkCharge`, `ResultStatus`, `Failure`, `LengthLimit` and `DepthLimit`; the number-conversion area, namespace `Broiler.ECMAScript.Numbers`: `NumberText`, `NumberParsing`, `NumericLiterals`, `NumericKeys`; the numerics area, in the same namespace: `IntegerConversions`, `Float16`, `MathKernels`, `PreciseSum`, `ExactRounding` with `RoundingMode` and `UnsignedRoundingMode`, `BigIntMath`, `BigIntText` and `BigIntPolicy`; the text area, namespace `Broiler.ECMAScript.Text`: `Utf16` with `CodePointRecord`, `StringPadding` with `PadPlacement`, `RelativeIndex`, `ReplacementTemplate` with `ReplacementPart` and `ReplacementPartKind`, `UriCodec`, `Base64Codec` with `Base64Alphabet` and `LastChunkHandling`, `JsonReader` with `JsonToken`, and `JsonText`; and the Date area, namespace `Broiler.ECMAScript.Time`: `EcmaTime`, `IsoCalendarMath`, `ILocalTimeProvider` with `FixedOffsetLocalTimeProvider` and `EcmaLocalTime`, `EcmaDateParser` with `DateParseDialect`, `EcmaParsedKind` and `EcmaParsedDate`, and `EcmaDateFormatter` *(added 2026-10-16)*; and, from `0.1.0-preview.5`, the time-zone and calendar area in the same namespace: `ITimeZoneDatabase` and `TimeZoneDatabase` with `TimeZoneId`, `ITimeZoneRules` and `FixedOffsetTimeZoneRules`, `OffsetTimeZones`, `ZonedTime` with `IsoDate`, `IsoTime`, `IsoDateTime`, `Disambiguation` and `TimeStatus`, and `ICalendarTables`, `CalendarTables`, `CalendarYears`, `CalendarYear` and `TableCalendar`, which this engine's `BuiltIns` calls from milestone SJL-8.6 *(added 2026-10-17; revised 2026-10-19, at milestone SJL-10.5, where it read "and, in the stream's next version `0.1.0-preview.5`, not yet published, the time-zone and calendar area")*; and, from `0.1.0-preview.6`, the Temporal core, namespace `Broiler.ECMAScript.Temporal`, every member of which its `PublicAPI.txt` lists, which this engine's `BuiltIns` calls from milestone SJL-10.5 *(added 2026-10-19)* |
| `Broiler.ECMAScript.Intl` | Published since `0.1.0-preview.9`; this engine's `BuiltIns` references it *(revised 2026-12-27; it read that no version was published yet)* | The Intl algorithms, namespace `Broiler.ECMAScript.Intl`, every member of which its `PublicAPI.txt` lists; "Public API changes, 2026-11-10" below names what this engine calls |
| `Broiler.ECMAScript.Frontend` | Published since `0.1.0-preview.9`; this engine's `Parser`, `Compiler` and `Portable.Compiler` reference it *(added 2026-12-27)* | The tokenizer, the parser, the syntax tree, the early errors and the semantic model; every member is in its `PublicAPI.txt` |
| `Broiler.ECMAScript.Generation` | Published since `0.1.0-preview.5`, for tests only: engines' tests run it, and no product project references it *(added 2026-12-27)* | The data homes' generators; every member is in its `PublicAPI.txt` |
| `Broiler.ECMAScript.Conformance` | Test-only; not packed at this version | The corpus reader, the validator, the engine-level and library-level runners and their report |

**Their compatibility promise is stronger than this engine's**, and it is enforced rather than stated
([the conventions](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/docs/conventions.md), 16):

- **Semantic versioning.** A public API removal or a binary-breaking change is a major version; a
  new API is a minor version; a correction toward the specification is a minor version with its own
  changelog entry under "Observable changes"; a data-version change is a minor version with its own
  entry under "Data". The changelog is [`Broiler.ECMAScript/CHANGELOG.md`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/CHANGELOG.md),
  with the headings Added, Changed, Observable changes and Data in every entry.
- **An API baseline, compared in both directions.** Each library's public types and members, read
  from its built assembly, are committed as `PublicAPI.txt` beside its project file. Rule SL6 fails
  the build's tests on anything public the baseline does not record and on anything the baseline
  records that no longer exists. An intended change regenerates the baseline
  (`BROILER_ECMASCRIPT_UPDATE_API=1 dotnet test Broiler.ECMAScript/Broiler.ECMAScript.Architecture.Tests`)
  and is reviewed as the API change it is.
- **Package validation** runs in every pack (`EnablePackageValidation`). Until a first version is
  published it runs without a baseline; from then on `PackageValidationBaselineVersion` names the
  last published version, and a binary-breaking change fails the pack.
- **Binary compatibility inside a major version is mandatory**, because a process that hosts both
  engines loads one copy of each shared assembly.

*Added 2026-10-12, at milestone SJL-2.13, as the paragraph above said it would be. Revised 2026-10-12,
at milestone SJL-3.5, when the number area moved in and this engine took its reference: the table's
first row read "| `Broiler.ECMAScript.Algorithms` | Contract types only, `0.1.0-preview.1` the first
version the stream will publish | `WorkCharge`, `ResultStatus`, `Failure`, `LengthLimit`,
`DepthLimit` |".* *Revised again 2026-10-13, at milestone SJL-4.5, when the numerics area moved in: the
row's second cell read "`0.1.0-preview.1`, the first version the stream will publish; this engine's
`Parser`, `Runtime`, `BuiltIns` and `Storage` reference it", and its third cell ended at
"`NumericKeys`".* *Revised again 2026-10-15, at milestone SJL-5.5, when the text area moved in: the
row's second cell began "`0.1.0-preview.1` published; `0.1.0-preview.2`, with the numerics area, the
next", and its third cell ended at "`BigIntText` and `BigIntPolicy`".*

## Public API changes, 2026-12-24 (properties an embedder supplies)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSObject.UseObservableSpreadCopy` | `Runtime` | protected; it was `private protected` | A class outside the engine can override it, as it can `GetAllKeys`, `GetOwnPropertyDescriptor` and `GetValue`. It returns true if those supply properties that are not in the property storage: object spread, object rest and `JSON.stringify` ask them then, where they read the storage before. Its overrides in `JSProxy`, `JSModuleNamespace` and `JSPrimitiveObject` are protected with it |

## Public API changes, 2026-12-23 (the engine leaves the bridge, milestone SJL-15.5, commit 11)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `ListOfExpressionsExtensions.ConvertToInteger`, `ConvertToNumber`, `ConvertToString` and `ConvertToJSValue`, the overloads with a `FastPool.Scope` | `Compiler` | obsolete (`BJS0002`), removed in 1.0.0 | Commit 11b: they never read the scope, whose type is one of the parser package's obsolete ones, and answer as before. The compiler calls overloads without it, which are internal but for `ConvertToInteger`'s |

## Public API changes, 2026-12-23 (the bridge leaves the compiler, milestone SJL-15.5, commit 10)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastCompiler`'s base class `AstMapVisitor<BExpression>`, with the members it gave: `Visit(AstNode)`, `Debug`, and the protected `Visit*` overrides | `Compiler` | removed | Commit 10b (the owner's answer 213a): the compiler lowers the shared library's tree and visits no `AstNode`, so an override could change nothing. A class that derives from `FastCompiler` for one no longer compiles, by design: kept, the overrides would be called for nothing. `IsStrictMode` stays, now `FastCompiler`'s own |
| `FastCompiler.ToNativeExpression(AstExpression)`; the protected `VisitArguments` (both) and `VisitCallExpression(AstExpression, ...)` | `Compiler` | removed | With the base class: they took nodes of the old tree. Nothing outside the compiler called them |
| `FastFunctionScope`, with its `VariableScope` | `Compiler` | obsolete (`BJS0002`), removed in 1.0.0 | Commit 10c: the compiler's scopes are an internal type that holds the shared library's nodes; nothing makes a `FastFunctionScope` any more. Its members are unchanged |
| `FreeNameScan` | `Compiler` | obsolete (`BJS0002`), removed in 1.0.0; a facade | Commit 10e (the owner's answer 214a): its members stay and answer from the semantic model, over the source its tree's tokens hold. Over 8,087 functions 1,442 sets differ from the walk's: in 1,433 `this` is gone, which is no name, and in 9 a name in a pattern's default or key, or in a decorator, is there that the walk missed. A function whose source cannot be parsed again is `Dynamic`, with no names |

## Public API changes, 2026-12-20 (the places of a direct eval's captured bindings, on branch `claude/eval-with-names`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `DirectEvalSupport.Execute(...)`, a new overload whose parameters are those of the overload with `string[] callerScopes` and `int inheritedContext` (below) with `int[] capturedBindingPositions` after them and before `tailCall`, none optional but `tailCall` | `Compiler` | added | The compiler emits it: after a 1 where a `with` may be around the call, else a 0, two numbers for each captured binding say how many `with` statements lie between the call and the binding, or -1 where the place does not matter, and where the outermost function between the two begins, so that the eval code's names find the innermost binding. Null where the call is in no `with`, no eval code and no function that holds a sloppy direct eval. The existing overloads are kept, for code compiled against them, and forward with every variable of a function inside every `with` object, as before |
| `JSFunction.CaptureEvalCodeScopes(JSValue)` and `JSFunctionBuilder.CaptureEvalCodeScopes(Expression)` | `BuiltIns`, `LinqExpressions` | added | The compiler emits the call for a function eval code creates: the function closes over the scopes around the direct eval call, the objects of `with` statements and the variables, in their order |

## Public API changes, 2026-12-17 (commit 3e's compiler scope member, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastFunctionScope.MentionsArguments` | `Compiler` | removed | Commit 3e's row FF3: the compiler reads the semantic model's `ArgumentsNeeded` and `ArgumentsMapped` in place of its own scan of a function for `arguments`, which set this property; that test of the scan is deleted with it. Nothing outside the compiler read it. No other member changes |

## Public API changes, 2026-12-17 (commit 3d's compiler scope members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, and the constructor `FastFunctionScope(FastPool, AstFunctionExpression, ...)`, which gains two optional parameters `bool isGeneratorFunction = false` and `bool isAsyncFunction = false` after `previousNewTarget` | `Compiler` | added (the properties); changed (the constructor's parameters) | The compiler's own scope record of commit 3d's row SC1: a function's generator and async kinds, the semantic model's facts, which the function's creator passes and a nested block's scope copies; the scope no longer reads the syntax tree's flags. They are public as the type's other members are; nothing outside the compiler calls them or the constructor |

## Public API changes, 2026-12-15 (commit 3b's direct-eval members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `DirectEvalSupport.InheritedArgumentsPlan` (a nested class whose constructor and members are internal), and `DirectEvalSupport.StoreInheritedArgumentsPlan(int)`, `PassOnInheritedArgumentsPlan(DirectEvalSupport.InheritedArgumentsPlan)`, `TakeProgramArgumentsPlan()`, `ClearProgramArgumentsPlan()` and `ResolveInheritedArguments(DirectEvalSupport.InheritedArgumentsPlan, bool)` | `Compiler` | added | The compiler emits calls to them for commit 3b's row RS2: a direct eval whose callee's answer has a `with` entry stores the with objects that lie inside the function owning `arguments`, the eval program takes them (or clears them, when it writes or binds `arguments` itself), and its `arguments` consults them before that function's `arguments`. They are public because the compiler finds them by `GetMethod` with no binding flags, as it finds `Execute`; nothing outside the compiler calls them. No existing member changes |

## Public API changes, 2026-12-15 (commit 3a's compiler scope members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastFunctionScope.CreatedArguments` and `FastFunctionScope.CreateCreatedArguments(BParameterExpression, bool)` | `Compiler` | added | The compiler's own scope record of commit 3a: the binding `arguments` that a block function named `arguments` creates in a holder's body scope, and the method that makes it. They are public as the type's other members are (`CreateEvalShadow` among them); nothing outside the compiler calls them |

## Public API changes, 2026-12-14 (direct eval's caller records, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

Work package SJL-15.5's commit 1 (milestone SJL-15; [`roadmap/SharedLibraries.md`](roadmap/SharedLibraries.md)) passes
the records of the code that calls eval, and the context that code's semantic model gives, to the eval code's request.
The row below is the one the session's reading (p) owes for it, filed by the work package's records commit after its
commit 2 and the merge of `main`.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `DirectEvalSupport.Execute(...)`, a new overload whose parameters are those of the overload added at W2 (below) with `string[] callerScopes` and `int inheritedContext` after `bool inDerivedConstructor` and before `tailCall`, none optional but `tailCall` | `Compiler` | added | The compiler emits it: the caller's records, encoded, and the context the caller's semantic model gives reach the eval code's validating parse and its compile (`inheritedContext`'s bit 4 says "described", and bits 0-3 are the four inherited flags: in a function, in a method, in a derived class's constructor, in a class field's initializer; `callerScopes` null is "no caller's records"). The flags the call already passes keep their run-time uses. The existing overloads are kept and forward with "not described", for code compiled against them |

*(Moved 2026-12-15, by the work package's records commit after its commit 3a, from after the section of 2026-11-19 to this place in the file's newest-first order; its row read "(above)" for "(below)".)*

## Public API changes, 2026-11-19 (window W2 of milestone SJL-14: the cut-over to the shared syntax library)

Window W2 (SJL-14.3 to SJL-14.5; Broiler.VM's JSD-0083; this repository's decisions D41 to D56 in
[`roadmap/SharedLibraries.md`](roadmap/SharedLibraries.md)) moves every parse to the shared syntax library,
`Broiler.ECMAScript.Frontend`, and makes `Broiler.JavaScript.Ast` and `Broiler.JavaScript.Parser` adapter packages over
it. Each public type and member is disposed of as bundle `sjl-14-001`'s
[`dispositions.md`](evidence/sjl-14-001/dispositions.md) records it (decision D50), under SJL-D-25: (a) a forwarder,
(b) obsolete with the removal version, (c) removal with a recorded consumer check. The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md), "The cut-over to the shared syntax library", K1 to K10 by row.

**The marks.** Every mark this section names carries the one diagnostic identifier `BJS0002` and names the removal
version `1.0.0` in its message; the repository root's `Directory.Build.props` suppresses `BJS0002` with its one
`NoWarn`, which every project under it inherits, until milestone SJL-15.5. A consumer outside this repository sees the
warning `BJS0002` where it names a marked type.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| Every public type of `Broiler.JavaScript.Parser`: `CharExtensions`, `DisposableList`, `Error`, `ErrorHandler`, `FastKeywordMap`, `FastList<T>`, `FastParser`, `FastParserGoal`, `FastParserOptions`, `FastPool` (with `FastPool.Scope`), `FastScanner` (with `FastScanner.State`), `FastScope`, `FastScopeItem`, `FastStack<T>`, `FastStringBuilder`, `FastTokenStream` (with `FastTokenStream.Marker`), `IParser`, `QueueExtensions`, and every member of each | `Parser` | (b) obsolete, removal `1.0.0` (`facade-obsolete`) | Kept, every member, as a facade over the bridge: `FastParser.ParseProgram` and `ParseModule` parse through the bridge, which builds this engine's tree from the library's and takes the hop to the library's parse thread; `FastScanner` and `FastTokenStream` read the library's tokens as the bridge makes them; `FastKeywordMap` reads `FastKeywords`' names; `FastScope` and `FastScopeItem` record nothing, refuse nothing and answer as a scope that declares no name. A refusal is still a `FastParseException`; `FastScanner` and `FastTokenStream` make their tokens at the first read, by a parse of the whole text, so a text the library refuses throws the refusal at the first read of a token (`FastTokenStream.Current`, `FastScanner.Token` and every member that reads them), where the old scanner tokenised any text and threw where scanning failed; a line terminator before the end of the text is a `LineTerminator` token before `EOF`, as the old scanner gave it. `FastParser.Combine`'s conditional form, which parsed the false branch, throws `NotSupportedException` *(Changed 2026-11-19, in review of W2: the row read "`FastScope` and `FastScopeItem` record names and refuse nothing", and did not name the first read's refusal)* |
| `FastTokenStream.UndoMark()` | `Parser` | kept obsolete without a removal version (`kept-obsolete-no-version`, JSD-0080's decision D20) | Its mark of SJL-12.5, unchanged; its type is now marked too |
| Every public type of `Broiler.JavaScript.Ast` but the non-tree types below and `FastParseException`: the tree's nodes, visitors and their helpers in `Broiler.JavaScript.Ast`, `.Ast.Expressions`, `.Ast.Patterns` and `.Ast.Statements`, and `Case`, `FastKeywords`, `FastNodeType`, `FastToken`, `SpanLocation` and `TokenTypesExtensions` in `Broiler.JavaScript.Ast.Misc` | `Ast` | (b) obsolete, removal `1.0.0` (`obsolete`) | Kept and built by the bridge from the shared tree; `TokenTypesExtensions` stays in `Ast` when `TokenTypes` moves |
| `StringSpan` (with `StringSpan.CharEnumerator`), `StringSpanReader`, `ArraySpan<T>` (with its `Enumerator`), `IPropertyAccessor`, `IPropertyValue`, `UnaryOperator` and `TokenTypes`, namespace `Broiler.JavaScript.Ast.Misc`; `CancellableDisposableAction` and `RegExpUnicodeValidator`, namespace `Broiler.JavaScript.Runtime` | moved from `Ast` to `Expressions`; `Ast` forwards each, and `Runtime` still forwards the last two | (a) forwarder (`moved-forwarded`) | Unchanged in name, namespace, signature and nullable annotations; not marked. A binary built against `Ast` (or `Runtime`) binds through the forwarders |
| `FastParseException`, namespace `Broiler.JavaScript.Ast.Misc` | `Ast` | kept, unchanged and unmarked | `dispositions.md` lists it as moved and forwarded; it cannot move, since its public field `Token` is a `FastToken`, which stays in `Ast`, and `Expressions` cannot name it. The bundle README's "Where W2's code departs" records the departure for the owner *(changed 2026-11-19, in review of W2: this read "`dispositions.md`'s note of 2026-11-19 records the departure", a note since removed from that file)* |
| `DirectEvalSupport.Execute(...)`, a new overload whose parameters are the existing one's with `bool inDerivedConstructor` before `tailCall`, none optional but `tailCall` | `Compiler` | added | The compiler emits it: the flag is whether the caller is a derived class's constructor, from the class's heritage, and a `super()` in a base class's constructor's eval code is a SyntaxError (row R24 of K10; the session's decision B10 of 2026-11-19). The existing overload is kept unchanged and forwards with the flag it always meant, for code compiled against it |
| `PortableCompiler.Compile(string)` | `Portable.Compiler` | kept, results corrected | It parses with the shared syntax library and reads its tree (decision D41), so a source with an early error the library checks is refused with a `FormatException` naming the library's diagnostic and its position, where it compiled or reached the subset checks; the subset is unchanged. Its request reads the engine's proposals and decimal suffix, so a source the engine parses but the subset lacks is refused with a `NotSupportedException`, not a `FormatException`. The project references `Broiler.ECMAScript.Frontend`, `Portable`, `Expressions` and `Broiler.Regex`, and no longer `Ast` or `Parser` (decision D53) |

**Package dependencies.** `Broiler.JavaScript.Parser` depends on `Broiler.ECMAScript.Frontend` at the shared stream's
`0.1.0-preview.12`, published from tag `ecmascript-v0.1.0-preview.12`, whose `Broiler.ECMAScript/` equals the default
branch's at W2's branch point `fefb4f9c`, and this branch's but for `Broiler.ECMAScript/Directory.Build.props`' suffix and
its comment (decision D30; the session's decision B5 of 2026-11-19 moved the stream's `VersionSuffix` from `preview.8`, which no
Frontend package ever had, to `preview.12`, and publishes nothing). `Broiler.JavaScript.Expressions` gains
`Broiler.Unicode.Algorithms` and `Broiler.Regex`; `Broiler.JavaScript.Ast` loses both and reaches them through
`Expressions`; `Broiler.JavaScript.Portable.Compiler` depends on the Frontend, `Expressions`, `Portable` and
`Broiler.Regex`.

*(Noted 2026-11-28, after the publication of the shared stream's `0.1.0-preview.13`: the paragraph above reads "depends
on `Broiler.ECMAScript.Frontend` at the shared stream's `0.1.0-preview.12`, published from tag
`ecmascript-v0.1.0-preview.12`". From the change that moves `Broiler.ECMAScript/Directory.Build.props`' suffix to
`preview.13`, the dependency is `0.1.0-preview.13`, and so is `Broiler.JavaScript.Portable.Compiler`'s on the Frontend.
That version was published by `Publish shared libraries` (run 46133866748) from `cc69a455` and tagged
`ecmascript-v0.1.0-preview.13`, whose `Broiler.ECMAScript/` equals this tree's but for that file's suffix and comment
and the shared changelog. The paragraph is left as written.)*

**Removed, all internal:** the test-only switch of W1 (`JSCompilationOptions.ParseThroughBridge`, `ParsesThroughBridge`
and `BridgeByDefault`, `JSContext.ParseThroughBridge`, the shell's `--parse-through-bridge` and the build property
`BroilerParseThroughBridge`), so `JSCompilationOptions`' synthesized `GetHashCode` folds in one `bool` fewer and hash
values return to what they were before W1; `SyntaxValidation`'s and `DirectEvalSupport`'s token re-scans and the eval
prefix with its skip sites; the old parser's partial files, scanner and keyword table; and the parser's half of
`FastScope`. No public member is removed.

**The consumer check** (SJL-D-25 (c) applies to no member here, as none is removed; recorded for the marks). Broiler.JSeal's
adapter calls `FastParser.ParseModule(string)` and reads `Ast`'s tree types, which stay, marked; Broiler.HtmlBridge names
neither package's types. Part G of bundle `sjl-14-001`'s rule runs both suites against the base and after candidates.

## Public API changes, 2026-11-17 (regular expressions move to Broiler.Regex, milestone SJL-11.5, on branch `sjl-11-5`, not merged)

*(Noted 2026-11-19, at window W2 of milestone SJL-14: the heading reads "on branch `sjl-11-5`, not merged". SJL-11.5
merged as `b2b226cd`, Broiler-Platform/Broiler.JS#1126, with this section as written; the heading is kept as it was
written.)*

Milestone SJL-11.5 compiles and matches every regular expression with Broiler.Regex and deletes the .NET translator,
its routing and the validators (Broiler.VM's JSD-0081, decisions D20 to D22). It applies decision SJL-D-25 to each
public member the move changes (decision D21). The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md), "Regular expressions move to Broiler.Regex", by row.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSRegExp.CreateRegex(string, string, out CaptureGroupMap)` and its overload with `out BroilerRegex` | `BuiltIns` | removed (SJL-D-25 (c)), with the consumer check below | Gone with the translator and the .NET `Regex` it returned; the constructor compiles through Broiler.Regex |
| `RegExpUnicodeValidator.IsValidUnicodePattern(string)`, namespace `Broiler.JavaScript.Runtime` | `Ast`; `Runtime` forwards it | kept, a forwarder (SJL-D-25 (a)) | A call of `BroilerRegex.Validate` under `u`, with this engine's Unicode tables and the nesting limit 512; it answers every early error, where it checked structure only. Neither the parser nor the constructor calls it now |
| `JSRegExp(string pattern, string flags)`, `JSRegExp.Match`, `Split` and `Replace`, `JSRegExp.CaptureGroupMap` | `BuiltIns` | kept, results corrected | Through Broiler.Regex, as the changelog's rows say; a limit reached is a `RangeError` and the nesting limit a `SyntaxError` (decisions D7 and D10) |
| `RegexTiering` and `RegexTieringDiagnostics` | `BuiltIns` | removed (SJL-D-25 (c)), with the consumer check below | Gone with the .NET `Regex` they tiered, with the switch `BROILER_JS_REGEX_TIERING`, their tests and the benchmark that measured them (decisions D20 and D21) |

**The consumer check** (decision D21; SJL-11.1's search was of 2026-10-19). On 2026-11-17 an organisation-wide code
search, `gh search code "CreateRegex" --owner Broiler-Platform`, found the member in this repository and in Broiler's
`docs/broiler-js-gaps-closed.md`, a document, and nowhere else; `gh search code "RegExpUnicodeValidator"` and
`"IsValidUnicodePattern"` found them in this repository only. The internal members the move deletes (`RegExpValidator`,
`RegExpGroupNames`, `JSUnicodePropertyNames`, the scanner's braced-escape decoding and the routing) were never public.

**Compatibility.** Removing `CreateRegex` is binary- and source-breaking for a caller of it, which the search found
none of. `Ast` and `Parser` now reference the `Broiler.Regex` package, its compile assets private, so a project that
references them compiles as before.

*(Noted 2026-11-17, on branch `sjl-11-5`.)* The table's row for `RegexTiering` and `RegexTieringDiagnostics` read
"kept on the branch" in its third cell and "Unchanged, and no longer reached by any `RegExp`, which has no .NET `Regex`
to tier; decision D21 names them for removal under SJL-D-25 (c), which the branch leaves to the owner" in its fourth.
The branch now removes them, as decisions D20 and D21 list them: their public members are `RegexTiering`'s
`EnvironmentVariable`, `PromotionThreshold`, `Enabled` and `ResetForTests`, and `RegexTieringDiagnostics`' `Enabled`,
`RacesRun`, `RacesPromoted`, `VerdictsReused`, `VerdictsReusedPromoted`, `RaceRounds`, `PatternsRebuilt`, `Races`,
`Reset` and `RaceRecord`. Their consumer check, on 2026-11-17: `gh search code "RegexTiering"`,
`"RegexTieringDiagnostics"` and `"BROILER_JS_REGEX_TIERING"`, each `--owner Broiler-Platform`, found them in this
repository only (its code, tests, benchmarks and records), so removing them breaks no caller the search found. It no
longer finds the Broiler.Unicode test-only copies that the search of 2026-10-19 found (decision D21's bullet in
[`roadmap/SharedLibraries.md`](roadmap/SharedLibraries.md)), and neither does the `CreateRegex` search above.

## Public API changes, 2026-11-15 (Intl.Collator moves to the shared collator, milestone SJL-17.5)

Milestone SJL-17.5 moves `Intl.Collator`'s comparison and the resolution of its `co`, `kf` and `kn` keys onto
`Broiler.ECMAScript.Intl`'s `UcaCollator` and ResolveLocale, for the locales and collations Broiler.VM's JSD-0084,
decision E3, lists, with an optional host provider for the rest. It applies decision SJL-D-25 (a), as JSD-0084's X6 and
decision E11 read it: **`JSIntlCollator` keeps every public member, and none changes its signature**. Every member of
the deletion list is private or internal (`JSIntlCollator`'s private `ResolveCompareInfo`, `NetCollationSuffix`,
`StripUnicodeExtension`, `StripIgnorablePunctuation`, `LocaleDefaultIgnorePunctuation`, `IsCollationAvailableForLocale`,
`TryGetOwnOption` and `TryGetUnicodeExtension`; `JSIntl`'s internal `GetUnicodeExtensionType`,
`RemoveUnicodeExtensionKeyword`, `ReflectExtensionKeyword`, `CanonicalizeCollation`, `CollatorRelevantKeys` and
`NoRelevantKeys`, and the internal `ResolveLocaleFromCanonical` loses its second parameter). The new members are
internal: the class `HostCollationProvider` (the optional host provider, where `NetCollationSuffix` moved) and
`JSIntlCollator`'s `BoundCompare`, `CompareStrings` and `SortedCollations`. No other assembly of the engine changes, and
no package reference moves: `BuiltIns` has referenced `Broiler.ECMAScript.Intl` since SJL-9.5, and that library is
unchanged. The observable corrections and data changes are in [`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md),
"`Intl.Collator` and `String.prototype.localeCompare` move to the shared collator", by row.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSIntlCollator(in Arguments)` | `BuiltIns` | kept, results corrected | Reads its options in the specification's order, each once, and refuses a `collation` that is not a type sequence (row O10); resolves `co`, `kf` and `kn` through the shared ResolveLocale; compares by the shared collator for the locales and collations decision E3 lists, and by the host provider for the rest |
| `JSIntlCollator.Compare(in Arguments)` | `BuiltIns` | kept, results corrected | The shared `UcaCollator`'s -1, 0 or 1, with `numeric` and `caseFirst` applied, or, where the host provider compares, the host's answer over Broiler.Unicode's NFD as before, with `sensitivity` and `ignorePunctuation` mapped onto `CompareOptions` and `numeric` and `caseFirst` not applied; a string whose NFD form is longer than `JSString.MaximumLength` is a RangeError, as before |
| `JSIntlCollator.ResolvedOptionsPrototype(in Arguments)` | `BuiltIns` | kept | The resolved options the Collator compares by; under `usage: "search"` the locale keeps no `co` keyword (row O11a) |

**Compatibility.** Binary-compatible and source-compatible: every public member is kept with its signature.
Behaviour-breaking where the changelog's rows say.

*(Noted 2026-11-16, at the review of SJL-17.5: the corrections of `Compare` hold for the locales and collations the
shared collator compares. The host provider compares every locale decision E3 does not list, a collation the shared data
does not carry for a listed locale (`emoji` and `eor`), and the sort collation CLDR gives a region or variant of a listed
language in a file of its own (`de-AT`'s phonebook and `en-US-posix`'s standard), as before. The `Compare` row's last
cell read "The shared `UcaCollator`'s -1, 0 or 1, with `numeric` and `caseFirst` applied, or the host provider's answer
over Broiler.Unicode's NFD; a string whose NFD form is longer than `JSString.MaximumLength` is a RangeError, as
before".)*

## Public API changes, 2026-11-10 (Intl moves to the shared Intl library, milestone SJL-9.5)

Milestone SJL-9.5 moves Intl onto `Broiler.ECMAScript.Intl`, which `BuiltIns` takes by project reference (Broiler.VM's
JSD-0082, decision D9), over the data home's CLDR 48.2.0 tables, which `BuiltIns` embeds: all five sub-areas, locale
identifiers and negotiation, the Intl mathematical value and plural rules, number and the small formatters, date-time
formatting and duration formatting. It applies decision SJL-D-25 (JSD-0082, decision D24) to each public member the move
changes. **No public member is removed, and none changes its signature**: every member of the area's deletion list is
internal or private, and the public `JSIntl*` types stay as the engine's Intl objects over the library, disposition (a).
The check: every `public` or `protected` declaration of `Broiler.JavaScript.BuiltIns`' sources at the cut-over's base,
main at `b9ae4b5a`, is compared with the cut-over's head `21bed66c`; each that is gone is a member of an internal or
private type (the deleted `JSIntlDateTimeFormatEngine`'s nested types, `JSIntlNumberFormatResolved`, the private
`TemporalMeta`), and each that is new is a member of an internal or private type (`JSIntlData`, `HostCultureLocaleData`,
`JSIntlLocaleProviders`, the Collator's private adapter of its locale data). No other assembly of the engine changes.
The observable corrections, implementation-defined changes and data changes are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md), "Intl moves to the shared Intl library", by row.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSIntl`, `JSIntlCollator`, `JSIntlDateTimeFormat`, `JSIntlDisplayNames`, `JSIntlDurationFormat`, `JSIntlListFormat`, `JSIntlLocale`, `JSIntlNumberFormat`, `JSIntlPluralRules`, `JSIntlRelativeTimeFormat` and `JSIntlSegmenter`, and their exported members | `BuiltIns` | kept, results corrected | Each reads its options in the specification's order and hands them to the shared library; the answers that change are the changelog's rows. `JSIntlCollator`'s data and comparison stay this engine's until milestone SJL-17.5, and `JSIntlSegmenter` is SJL-7's |
| `JSIntlLocale(string tag = "und")` | `BuiltIns` | kept, results corrected | A well-formed tag goes through the library's `LocaleRecord` and is canonicalized with CLDR 48.2.0's aliases, where it was kept as given. A tag that is not well formed, or not ASCII, is kept as given with no keywords, and nothing is thrown: the `RangeError` of rows L2 and L45 is the script-facing `new Intl.Locale(...)`'s, not this constructor's |
| `JSIntlDateTimeFormat.Get(CultureInfo)` | `BuiltIns` | kept, over the library | The format of `new Intl.DateTimeFormat(tag)` for the culture's name, cached by that name, a name that is no well-formed tag read as no locale (the default); it ran this engine's English engine over the culture |
| `JSIntlDateTimeFormat.ToDateTimeOptions` and `JSIntlDateTimeFormat.ApplyAllDefaults` | `BuiltIns` | kept, no caller | Hand-written, as before; nothing in this repository calls them any more, since `Date.prototype`'s `toLocale*` methods pass their required and defaults to the library's CreateDateTimeFormat (row T2), and neither calls the library. JSD-0082's D24 reads "stay, over the library"; they stay, and do not reach it |
| `JSIntlDurationFormat(string locale, JSObject options)` | `BuiltIns` | kept, results corrected | The locale goes through CanonicalizeLocaleList and is matched against the available locales, as the constructor from `Arguments` does; an ill-formed tag is a `RangeError`. It took the locale as already resolved and negotiated only its `-u-nu-` keyword by hand |
| `JSIntlListFormat(string locale = "en-US", string type = "conjunction", string style = "long")` | `BuiltIns` | kept, refuses more | An unknown `type` (outside `conjunction`, `disjunction` and `unit`) or `style` (outside `long`, `short` and `narrow`) throws `ArgumentOutOfRangeException` with `ParamName` `type` or `style`. The base stored and reported the strings as given |

**Removed internal and private members**, with no public surface:

- *Whole files and types:* `Intl/JSIntlDateTimeFormatEngine.cs` (the internal static `JSIntlDateTimeFormatEngine`,
  with its internal nested types `Fields`, `Token`, `Part` and `Pattern`, whose public members were never public API),
  `Intl/JSIntlDefaultNumberingSystems.g.cs` (the internal `JSIntlDefaultNumberingSystems`), `JSIntlDateTimeFormat`'s
  private struct `TemporalMeta`, `JSIntlNumberFormatResolved` and `JSIntlResolvedOptionsExtensions`, both internal; and
  `NumberingSystemDecimalData`,
  an internal adapter the cut-over itself added and then deleted, once the library wrote a numbering system's decimal
  symbol.
- *In the types:* the members the changelog's "Where they were" lists. Bundle `sjl-9-001`'s
  [`cutover/deletion-search.txt`](evidence/sjl-9-001/cutover/deletion-search.txt) is the search for them.

The new internal members are, in `BuiltIns`, `JSIntlData` (the embedded tables as the library's `IIntlDataSet`),
`HostCultureLocaleData` (decision D6's host-culture provider), `JSIntlLocaleProviders` (the default-locale and
available-locale providers, decision D7), and the adapters in `JSIntl` around the library's records.

**Packages.** `BuiltIns` references `Broiler.ECMAScript.Intl` by project reference, so a `Broiler.JavaScript.BuiltIns`
package packed from this tree depends on the package `Broiler.ECMAScript.Intl` at the shared stream's version. No
version of `Broiler.ECMAScript.Intl` is published yet: the shared changelog's entry is "Unreleased", and its publication
is the owner's to approve (JSD-0082, decision D29). `eng/pack.ps1`'s expected-version check reads
`Broiler.ECMAScript.Algorithms`' version alone; the Intl package shares that version, and the check is not widened here.
`Broiler.Unicode.Cldr.LocaleData` stays a dependency of `BuiltIns`, and its version stays in `Directory.Packages.props`:
`Intl.supportedValuesOf`'s currency and unit lists, sub-area (a), still read its `IntlEnumerationData`, and the shared
library's `SupportedValues` is not wired for them. The plan's task 8.7 says to remove the package; it stays until those
two lists move.
*(Noted 2026-11-11, on the owner's ruling of that day on milestone SJL-9's clause 7, "Fix (1); move (2) to SJL-17": the two lists move, to the shared
library's `SupportedValues.Of` over this engine's locale data, and `BuiltIns` no longer references
`Broiler.Unicode.Cldr.LocaleData`, whose version leaves `Directory.Packages.props`, so a `Broiler.JavaScript.BuiltIns`
package packed from that change no longer depends on it. No public member changes. The paragraph above, from
"`Broiler.Unicode.Cldr.LocaleData` stays a dependency of `BuiltIns`", is left as written.)*

**Compatibility.** Binary-compatible: every public member is kept with its signature. Source-compatible.
Behaviour-breaking where the rows say, and for `JSIntlListFormat`'s constructor above.

## Milestone SJL-14.2, window W1: the bridge behind a test-only switch (2026-11-03)

**No public member is added, removed or changed.** The bridge to the shared syntax library
(`Broiler.JavaScript.Parser/Bridge/`), the compiler's switch (`JSCompilationOptions.ParseThroughBridge`,
`ParsesThroughBridge`, `BridgeByDefault`), `JSContext.ParseThroughBridge` and `CompilationStack`'s minimum-stack
overload are internal. Two things a consumer could notice, neither a contract:

- **Package dependencies are unchanged.** `Broiler.JavaScript.Parser` references `Broiler.ECMAScript.Frontend`
  privately (`PrivateAssets="all"`), so its package, and every package that depends on it, the portable compiler's
  closure included, carries no dependency on `Broiler.ECMAScript.Frontend`, which has no published version yet
  (decision D30). No product path loads that assembly while the switch is off. A release whose package depends on it
  waits for a published Frontend: that is W2's. *(Noted 2026-11-19, at window W2: "which has no published version yet" no longer holds.
  The shared stream's `0.1.0-preview.12` is published, from `2f012739` (tag `ecmascript-v0.1.0-preview.12`), and its
  `Broiler.ECMAScript/` equals the default branch's at W2's branch point; W2's `Parser` package depends on that version,
  as "Public API changes, 2026-11-19" above records.)* *(Noted 2026-11-28: the note above ends "W2's `Parser`
  package depends on that version", `0.1.0-preview.12`. From the change that moves the shared stream's suffix to
  `preview.13`, it depends on `0.1.0-preview.13`, published from `cc69a455` (tag `ecmascript-v0.1.0-preview.13`), as
  the note of 2026-11-28 under "Public API changes, 2026-11-19" above records.)*
- **`JSCompilationOptions`, a public record struct, gains an internal property.** Its synthesized `GetHashCode` folds
  in one more `bool`, so hash values differ from the previous release's for every instance; equality, `ToString` and
  the code cache's keys are unchanged while the switch is off.

## Milestone SJL-12.5's public API: the closing record (2026-10-25)

Milestone SJL-12.5's five items (Broiler.VM's JSD-0080, decisions D19 to D29) are merged, the last of them in
Broiler-Platform/Broiler.JS#1068 (`c29d653f`). This section lists what decision D29 asks this file to record and
the disposition each public member the items changed has under decision SJL-D-25, which decisions D20 and D29
apply here; the sections below, one per item, hold the detail. Items 2 and 3, one temporary counter per parse and
an end-of-file token per scanner (Broiler-Platform/Broiler.JS#1064, `48fee2d3`), changed private members only and
have no section. **One public method's signature is replaced in place: `DirectEvalSupport.Execute`'s old
signature is removed, which breaks binary compatibility, with no forwarder and no obsolete overload. Its
disposition is SJL-D-25's (c), removal, with the check of its consumers recorded below. Every other public member
the items changed is kept, forwarded or added.** **Taken 2026-10-25, as recommended**, under the owner's direction
of 2026-10-18 ("Please do all recommended decisions and skip waiting for review."), which changes no rule:
SJL-D-25 option (c), removal, with the consumer check recorded here. The removal fits the programme's risk D6
(Broiler.VM's `docs/javascript-shared-libraries/risks.md`), whose stop is "a public member removed without its
recorded disposition", since its disposition is now recorded. (c) names removal in a major version: this engine's
packages are `0.1.0` previews, and the repository's README calls the public API unstable, with breaking changes
possible without notice. The decision changes no product file, so the after commit stays `c29d653f`.

**What decision D29 asks recorded, and where:**
- the new overloads, `JSCompilationOptions.AllowTopLevelAwait`, the `IJSCompiler` default method as a
  **behavioural** change for a host's own compiler, and `JSCode.Key`'s changed text: "Public API changes,
  2026-10-20", item 1 (Broiler-Platform/Broiler.JS#1065, `2345da11`);
- `UndoMark` obsolete, and the `Parser` package's dependency on `Runtime` dropped, which breaks a transitive user at
  the source level and, where nothing else deploys `Runtime`, at run time: "Public API changes, 2026-10-21 (the
  parser no longer references the runtime)", item 4 (Broiler-Platform/Broiler.JS#1066, `792ff56e`).

[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md) lists corrections J1 and J2 and each of these, in its
entries for items 1, 4 and 5.

**The dispositions.** SJL-D-25's are (a) a forwarder, (b) an obsolete forwarder with a removal version, and (c)
removal in a major version, with a recorded check of the consumers.

| Member | Item | Disposition |
| --- | --- | --- |
| `RegExpUnicodeValidator` and `CancellableDisposableAction`, namespace `Broiler.JavaScript.Runtime` | 4 | (a): moved to `Ast`, and `Runtime` forwards each (`[TypeForwardedTo]`); binary-compatible where `Runtime` is deployed |
| `FastTokenStream.UndoMark()` | 4 | (b): kept unchanged and marked obsolete. Its message names no removal version, which (b) asks for; it says the member is kept until a recorded check of its consumers allows its removal, which is (c) |
| The constructors without options of `FastScanner`, `FastTokenStream`, `FastParser` and `FastCompiler`; `DefaultJSCompiler.Register` and `DefaultJSCompiler.Compile` without options; `CoreScript.Compile` without options, `CoreScript.Evaluate`, `EvaluateAsync` and `EvaluateWithTasks` | 1 | Kept, with their signatures; what each does changed, as the item's section lists |
| `IJSCompiler.Compile(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)` | 1 | Added, a default interface method: a behavioural change for a host's compiler that implements only the existing member |
| `JSCode.Key` | 1 | Kept; its text changed |
| The members item 1's section lists as added | 1 | Added, beside the existing ones |
| `FastParser.ParseProgram`, `FastParser.ParseModule`, and the public field `HeadTdzNames` of `AstForInStatement` and `AstForOfStatement` | 5 | Kept, with their signatures; the parser returns a `for` loop as written, and no longer sets `HeadTdzNames` |
| `DirectEvalSupport.Execute` | 5 | (c): changed in place, `int directEvalDepth = 1` inserted before `tailCall`, and the old signature removed, with no forwarder or obsolete overload; its consumer check is below. A call compiled against the old signature finds no such method, so code built against it must be rebuilt; and a source call that passes `tailCall` by position must also be edited, since a `bool` does not convert to the `int` now in that place. A source call that passes `tailCall` by name, or not at all, compiles unchanged |

**One member is removed under (c): `DirectEvalSupport.Execute`'s old signature.** The check of its consumers,
made 2026-10-25: Broiler-Platform/Broiler.JSeal at `ebb5e6ac0ed8921e224d822e6aa7d26404a3a079` and
Broiler-Platform/Broiler.HtmlBridge at `3baa48c5f2b1ec5a04d6bfc0fb6c5c84edf9f0bc`, the downstream consumers,
contain no reference to `DirectEvalSupport`. Neither keeps compiled code beyond its process: Broiler.HtmlBridge
caches it in memory, in `DictionaryCodeCache` (`Registration.cs:99`, `:310`), and Broiler.JSeal installs no code
cache of its own, passing the context's (`BroilerJsRealm.Modules.cs:113`), which `JSContext` makes in memory
(`JSContext.cs:1961-1963`). No test of this repository calls the method. The old signature's only caller is code
the compiler emitted: `FastCompiler` binds the method by its parameter types
(`FastCompiler.VisitCallExpression.cs:16-18`, the old ones at `792ff56e`), so what can still call the old signature
after this change is code an earlier build compiled and kept.

**What follows: a persistent code cache written before this change must be cleared after updating.**
`AssemblyCodeCache` (`Broiler.JS/Broiler.JavaScript/AssemblyCodeCache.cs`), the persistent code cache of the
console host `BroilerJS`, keys and checks each entry on the `AssemblyName.Version` of the assembly that defines it
(`:55`, `:99`, `:200`). That version is `0.0.0.0` at every build of this repository: Nerdbank.GitVersioning writes
it, and the repository has no `version.json` (read from the `BroilerJS.Version.cs` it generated in a Release build
of this change on 2026-10-25). Keying on the engine's own assemblies would not tell builds apart either: every
`0.1.0` preview carries `0.1.0.0` (`eng/Broiler.Packaging.props`, `VersionPrefix` `0.1.0`). So a cache folder
written before this change can serve code that calls the old signature, which then finds no such method; such a
folder must be cleared after updating. The host is not packaged, and its `Program.cs:36` leaves the cache
commented out, so only a host that constructs the cache itself holds such a folder. A follow-up is suggested: key
the cache on the build. It is a product change, and so comes after the after runs.
*(Noted 2026-11-03, at milestone SJL-14.1, decision D55: the follow-up is done. Broiler-Platform/Broiler.JS#1071,
merged as `8dbef17f`, keys each entry of `AssemblyCodeCache` on the build of the engine's assemblies, their module
version identifiers (`Broiler.JS/Broiler.JavaScript/AssemblyCodeCache.cs:291`, `:320-324` at `33d3093b`), so a folder
written by an earlier build is no longer served, and "such a folder must be cleared after updating" no longer holds for
a build from that merge on. The sentences it replaces read "A follow-up is suggested: key the cache on the build. It is
a product change, and so comes after the after runs.")*

The check of the consumers that (c) requires is not made for `UndoMark`, for the members without options, nor for
the hosts' own `IJSCompiler` implementations, and none of them is removed.

*(Added 2026-10-25, at SJL-12.5's records.)*

## Public API changes, 2026-10-21 (the for-loop desugaring moves to the compiler, milestone SJL-12.5)

Item 5 of milestone SJL-12.5 (Broiler.VM's JSD-0080, decisions D22 and D23) moves the rewrite of a `for`,
`for-in` or `for-of` loop whose head declares `let`, `const`, `using` or `await using` bindings from the parser into
an internal preparation pass of the compiler, `ForLoopPreparation`. **One public member changes**:
`DirectEvalSupport.Execute` (`Compiler`), the method the compiled code calls for a direct eval, gains the parameter
`int directEvalDepth = 1`, inserted before its last parameter, `tailCall`. It is the direct-eval depth the method
validates the eval code at, and compiles it at in a `JSContext`, by which the pass names that code's temporaries
(decision D22): the compiler passes one more than the depth the calling code was compiled at, and the default, 1,
is that of eval called from code compiled outside any direct eval. Where the current engine is not a `JSContext`,
the method evaluates the code with `CoreScript.Evaluate` (`DirectEvalSupport.cs:239`), whose compile, with no
context to read a depth from, is at 0; and eval code that is exactly one call of the intrinsic `eval` with a
constant string is not compiled, its constant being validated and run in its place at the outer eval code's depth
(`DirectEvalSupport.cs:150-157`). Neither is observable, since no script sees a temporary's name. *(Corrected
2026-10-25, at SJL-12.5's records, after review; no code changed. The third sentence began "It is the
direct-eval depth the method validates and compiles the eval code at, by which", which the path without a
`JSContext` does not do, and named neither path. The product's own remarks,
`DirectEvalSupport.cs:92-93` and `ForLoopPreparation.cs:34-37`, still say that the eval code is validated and
compiled at that depth: a change to them would move the after commit, so they are left to the first product change
to those files after the after runs.)* *(Noted 2026-11-03, at SJL-14.1, decision D55: after #1076 and the later changes to the file, the second remark reads at `ForLoopPreparation.cs:47-50` at `33d3093b`; `DirectEvalSupport.cs:92-93` is unchanged. Both remarks are corrected in code at W1, SJL-14's first product change to those files.)* The old signature is gone, so code compiled against it must be
rebuilt; a call that passes its arguments by position up to `catchParameterNames`, and `tailCall` by name, compiles
unchanged. No other public member is added, removed or changed: the public API listings of `Ast`, `Parser`,
`Compiler`, `Engine` and `Runtime`, written by PublicApiGenerator 11.4.6 from `792ff56e` and from this change,
differ in that one member alone. What changes besides is what a public member returns: `FastParser.ParseProgram`
and `FastParser.ParseModule` return such a loop as written, where they returned it rewritten into per-iteration
carriers, and they no longer set the public field `HeadTdzNames` of `AstForInStatement` and `AstForOfStatement`,
nor wrap a C-style `await using` loop in a block; `FastCompiler` does all three before it validates or lowers the
tree, as the parser did, so nothing a script can observe changes. The new members are internal:
`ContainsContinue` on the three loop nodes, which the parser sets and the pass reads, and
`JSContext.DirectEvalCodeDepth` with `JSContext.CompileDirectEvalCodeAt`, the depth `FastCompiler` names a
program's temporaries by and the scope in which `DirectEvalSupport.Execute` sets it for the compile of eval code;
`Ast` grants its internals to `Compiler`.

## Public API changes, 2026-10-21 (the parser no longer references the runtime, milestone SJL-12.5)

Item 4 of milestone SJL-12.5 (Broiler.VM's JSD-0080, decisions D20 and D29) moves the types the parser
reached in `Runtime` down to `Ast`, which `Runtime` and `Parser` both reference, so that `Parser` no longer
references `Runtime`. Of the six `Runtime` types the parser's metadata named, `CoreScript` was already out of its
reach, item 1 having replaced its ambient scopes with options; the other five move, with the Unicode tables they
read. Each type moves with its namespace and its visibility. So the parser's source and metadata still name
`Broiler.JavaScript.Runtime` and `Broiler.JavaScript.Runtime.Unicode`: those names are the five moved types', which
keep their namespaces (a forwarder needs its type's full name), and the types they resolve to are `Ast`'s. The
milestone's clause that the parser references no `Runtime` type is read by assembly, as part B of bundle
sjl-12-001's rule reads it: the parser's metadata has no `AssemblyRef` to `Broiler.JavaScript.Runtime`. It
applies decision SJL-D-25 by its default, forwarders, and its (b), an obsolete mark: **no public member is
removed, and none changes its signature**. The public API listings of `Ast`, `Runtime`, `Parser`, `BuiltIns`,
`Compiler` and `Engine`, written by PublicApiGenerator 11.4.6 from `2345da11` and from this change, differ only by
the two types below, listed under `Ast` where they were listed under `Runtime`, and by the obsolete mark. Nothing
observable changes: the tables are the same bytes, and the moved checks are the same code. The clause is not read
as "nothing the parser references names a `Runtime` type": `Expressions`, which the parser references, looks up
`Runtime`'s `JSValue` by name, `Type.GetType("Broiler.JavaScript.Runtime.JSValue, Broiler.JavaScript.Runtime")` in
`JSClassBuilder.Initialize` (`Broiler.JavaScript.Expressions/Expressions/JSClassBuilder.cs:26`), which only
`BuiltIns`' module initializer calls; the lookup predates SJL-12 (`44a214dc`), makes no `AssemblyRef`, and is
unchanged *(added 2026-10-25, at SJL-12.5's records, after review)*.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `RegExpUnicodeValidator` (`IsValidUnicodePattern(string)`), namespace `Broiler.JavaScript.Runtime` | `Ast`; `Runtime` forwards it | moved, forwarded | Unchanged. The regular-expression literal's check in the parser and the `RegExp` constructor in `BuiltIns` call it, so both still refuse the same patterns. It is compiled outside a nullable context, as it was, so its signature reads as before |
| `CancellableDisposableAction` (its constructor, `Cancel`, `Commit`, `Commit<T>`, `Dispose`), namespace `Broiler.JavaScript.Runtime` | `Ast`; `Runtime` forwards it | moved, forwarded | Unchanged. `FastTokenStream.UndoMark` returns it |
| `FastTokenStream.UndoMark()` | `Parser` | kept, obsolete (SJL-D-25 (b)) | Unchanged; its `[Obsolete]` message names the replacement, `Current` to mark the position and `Reset(FastToken)` to return to it. Nothing in this repository calls it. Removing it is SJL-D-25 (c), which waits for a recorded check of its consumers |
| `FastParserOptions.UnicodeTables` | `Parser` | kept, unchanged | Still null by default, and null is still the engine's own tables, now held by `Ast`; options keep their equality, and a parser still accepts a stream made with equal options. No default throws |

**Moved internal types**, with no public surface, from `Runtime` to `Ast`, each with its namespace:
`JSUnicodeTables` (the `IUnicodeTables` provider), `JSUnicodeTableData` (the generated tables,
`Unicode/JSUnicodeTableData.g.cs`, regenerated byte for byte but for the two header lines that name the test that
regenerates it) and `JSUnicode`, in `Broiler.JavaScript.Runtime.Unicode`, with `JSUnicodePropertyNames`; and
`RegExpGroupNames`, in `Broiler.JavaScript.Runtime`. `Ast` grants its internals to `Parser`, `BuiltIns` and its
tests, which read them; `Runtime` no longer grants its internals to `Parser`. The tests that hold the tables,
`UnicodeTableRegenerationTests` and `JSUnicodeTests`, move from `Runtime`'s tests to `Ast`'s.

**Packages.** The `Parser` package no longer depends on `Runtime`. **This is source-breaking for a transitive
user**: a project that references `Broiler.JavaScript.Parser` and not `Broiler.JavaScript.Runtime`, and names a
`Runtime` type such as `JSValue`, no longer compiles (CS0246) until it references `Runtime` itself. The two moved
public types still compile through `Parser` alone, since `Ast` comes with it. The `Ast` package now depends on
`Broiler.Unicode.Algorithms`, which `Runtime` depended on directly and now reaches through `Ast`; `Parser`, whose
`FastParserOptions` names its `IUnicodeTables`, reaches it through `Ast` too. No package is added.

**Compatibility.** Binary-compatible: an assembly built against `2345da11`'s `Runtime` that calls
`RegExpUnicodeValidator`, `CancellableDisposableAction` and `UndoMark` ran unchanged against this change's
assemblies, the two types loading from `Ast` through `Runtime`'s forwarders. That holds where `Runtime` is
deployed, since the forwarders are `Runtime`'s. A library built against the earlier `Parser` package alone that
names a `Runtime` type, the two forwarded types and `UndoMark`'s return type included, refers to
`Broiler.JavaScript.Runtime` in its metadata, so it needs `Runtime` in the application's package graph, which
`Parser` no longer brings: without it the library fails with a `FileNotFoundException` when it runs, before anyone
recompiles it, and the forwarders cannot help, being in the missing assembly. Source-compatible but for the
transitive user above, and for a call of `UndoMark`, which now warns (CS0618), and fails a build that treats
warnings as errors.

## Public API changes, 2026-10-20 (the parser's and the compiler's explicit options, milestone SJL-12.5)

Item 1 of milestone SJL-12.5, the explicit options (Broiler.VM's JSD-0080, decisions D19 and D29), replaces the
ambient goal and top-level-`await` scopes of `Runtime`'s `CoreScript`, which were internal, with options every
compile site passes: an immutable `FastParserOptions` the scanner, the token stream and the parser are made
with, and `JSCompilationOptions.AllowTopLevelAwait`, which the code cache keys a compilation on. It applies
decision SJL-D-25 by its default, forwarders: **no public member is removed or changes its signature**; every
change is an added member, and existing members that change what they do are listed as such. The public API
listings of `Parser`, `Runtime`, `Engine`, `Compiler`, `Modules` and `Portable.Compiler`, written by
PublicApiGenerator 11.4.6 from `48fee2d3` and from this change, differ only by the members added below. The
observable corrections, J1 and J2, are in [`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastParserGoal` (`Script`, `Module`, and `Eval`, `FormalParameters` and `FunctionBody` reserved) | `Parser` | added | The goal symbol a parse starts from. The parser parses the first two; the options refuse the reserved three with `NotSupportedException` |
| `FastParserOptions` (`Script`, `Module`, `Goal`, `AllowTopLevelAwait`, `UnicodeTables`, value equality) | `Parser` | added | An immutable record: the goal, the permission to await at the top level, and the provider of the scanner's lexical classes, typed by Broiler.Unicode's `IUnicodeTables`, whose default, null, is the engine's own tables. `Script` is a script without top-level `await` and `Module` a module with it |
| `FastScanner(FastPool, in StringSpan, FastKeywordMap, FastParserOptions)`, `FastScanner.Options` | `Parser` | added | The scanner reads its first two tokens under the options: their goal decides whether HTML-like comments are comments, and their provider gives the lexical classes |
| `FastTokenStream(in StringSpan, FastKeywordMap, FastParserOptions)`, `FastTokenStream(FastPool, in StringSpan, FastKeywordMap, FastParserOptions)`, `FastTokenStream.Options` | `Parser` | added | A stream whose scanner has the options. The options follow the keyword map, so a call that passes null for the map binds as before |
| `FastParser(FastTokenStream, FastParserOptions)`, `FastParser.Options` | `Parser` | added | A parser with the options, which refuses a stream made with other options with `ArgumentException` |
| `FastParser.ParseModule(in StringSpan, FastParserOptions)` | `Parser` | added | Parses the Module goal under the options, whose goal must be `Module` |
| `FastScanner(FastPool, in StringSpan, FastKeywordMap)`, `FastTokenStream(in StringSpan, FastKeywordMap)`, `FastTokenStream(FastPool, in StringSpan, FastKeywordMap)`, `FastParser(FastTokenStream)` | `Parser` | kept, behaviour changed | Parse with `FastParserOptions.Script`, a script without top-level `await`, where they read the ambient scopes; `FastParser(FastTokenStream)` takes its stream's options. A public caller met the scopes inside a compile that `CoreScript` ran, such as a host compiler's, and, for the top-level-`await` permission, anywhere while a program `EvalWithTopLevelAwaitAsync` was given ran, its continuations included |
| `FastParser.ParseModule(in StringSpan)` | `Parser` | kept, unchanged | Parses with `FastParserOptions.Module`, the goal and permission the two scopes it entered gave it |
| `JSCompilationOptions.AllowTopLevelAwait` (`get; init;`) | `Runtime` | added | Whether the code compiled may await at its top level. A member of the record's body, so the constructor keeps its signature; as a member of the record it is in the code cache's key (`DictionaryCodeCache` compares and hashes the options) |
| `JSCode.Key` | `Runtime` | kept, text changed | The options' text in the key now ends with `AllowTopLevelAwait = False` or `True`, as the record prints it. A host cache keyed on this text keys on the permission too |
| `CoreScript.Compile(in StringSpan, string, IList<string>, ICodeCache, JSCompilationOptions?, bool)` without options, `CoreScript.Evaluate`, `CoreScript.EvaluateAsync`, `CoreScript.EvaluateWithTasks` | `Runtime` | kept, behaviour changed | Compile a script without top-level `await` (`Compile` a module when `isModule` is set, still without the permission), taking the current context's other options. While a program `EvalWithTopLevelAwaitAsync` was given ran, they took its permission from the ambient scope (correction J1) |
| `IJSCompiler.Compile(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)` | `Runtime` | added, a default interface method; a **behavioural** change for a host's compiler | `CoreScript.Compile` calls it with the options it keys the compilation under. The default forwards a script without top-level `await` to the existing `Compile` and throws `NotSupportedException` naming the compiler's type for a module or a top-level `await`. A host compiler set as `CoreScript.Compiler` that implements only the existing member, and parsed with this engine's parser, compiled modules and top-level `await` before, through the ambient scopes; it is now refused them until it implements this member |
| `DefaultJSCompiler.Register(Func<StringSpan, JSCompilationOptions, string, IList<string>, ICodeCache, BExpression<JSFunctionDelegate>>)` | `Engine` | added | Registers a compilation function of the options; the Compiler assembly's module initializer registers `FastCompiler`'s. The registration made last is the one used |
| `DefaultJSCompiler.Compile(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)` | `Engine` | added | Compiles with the registered function under the options. With a function without options registered, it forwards a script without top-level `await` and refuses anything else, as the interface's default does |
| `DefaultJSCompiler.Register(Func<StringSpan, string, IList<string>, ICodeCache, BExpression<JSFunctionDelegate>>)`, `DefaultJSCompiler.Compile(in StringSpan, string, IList<string>, ICodeCache)` | `Engine` | kept, behaviour changed | A function registered without options compiles a script without top-level `await`, and a module or top-level `await` is refused through it, where the ambient scopes reached its parse. `Compile` without options compiles a script without top-level `await` |
| `FastCompiler(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)` | `Compiler` | added | Compiles a module when the options' `IsModule` is set and a script otherwise, parsing under the options' goal and permission |
| `FastCompiler(in StringSpan, string, IList<string>, ICodeCache)` | `Compiler` | kept, behaviour changed | Compiles a script without top-level `await`, where it read the ambient scopes |

**Removed internal and private members**, with no public surface: `CoreScript.AllowTopLevelAwait`,
`AllowTopLevelAwaitScope`, `IsModuleGoal` and `ModuleGoalScope`, their two `AsyncLocal` depths and their
token types (`Runtime`), which `Parser`, `Compiler`, `Engine` and `Modules` reached through
`InternalsVisibleTo`; those grants stay, since each assembly still reaches other internals of `Runtime`.
`SyntaxValidation.ValidateProgram` (`Compiler`, internal) takes the options the program was parsed under in
place of its `isModule` flag.
*(Corrected 2026-11-03, at milestone SJL-14.1, decision D49: "with no public surface" holds for the compiler, not for
every consumer. Broiler.JSeal's module adapter looks up `CoreScript.AllowTopLevelAwaitScope` and `ModuleGoalScope` by
reflection, whatever their visibility (`Broiler.JSeal.BroilerJs/BroilerJsModuleAnalysis.cs:43-55` at Broiler.JSeal
`ebb5e6ac`, the commit this file's consumer checks name, and unchanged at `97714fda`, its default branch on
2026-11-03), and refuses modules when either is missing, so against an engine built from SJL-12.5's change on it refuses
every module. The consumer checks of SJL-12.5 searched the consumers for references to the members they removed, not for
reflection by name, and so did not find it. It is recorded as a finding of SJL-12.5's, which SJL-14 did not cause and
does not fix: Broiler.JSeal is not changed by this programme, and SJL-14's clause 5, as revised on 2026-11-03 before
any evidence, asks that its candidate-feed runs lose no test to the cut-over, a test that fails against both
candidates being recorded with its cause.)*

**Packages.** No reference changes. `Parser` still references `Runtime`, for the Unicode and
regular-expression types item 4 of SJL-12.5 moves to `Ast`; the provider of `FastParserOptions` is typed by
`Broiler.Unicode.Algorithms`' `IUnicodeTables`, which `Parser` already reached through `Runtime`.

**Compatibility.** Binary-compatible: every public member is kept with its signature, and the interface's
new member has a default. Source-compatible but for one call. The parser's new constructors take their
options after the keyword map, so no call to the existing ones becomes ambiguous. A `null` second argument to
`IJSCompiler.Compile`, `DefaultJSCompiler.Compile` or `FastCompiler`'s constructor binds the member without
options, which alone accepts it, and a `default` one binds it too, since C# prefers its by-value
`string location` to the new member's `in` options. The exception is `DefaultJSCompiler.Register(null)` or
`Register(default)`: it compiled, and could only throw `ArgumentNullException`, and it no longer compiles
(CS0121), since the literal converts to both overloads' delegate types; a lambda binds by its number of
parameters, as before. A compile of each of these shapes against `48fee2d3`'s assemblies and against this
change's showed so. Behaviour changes for a host's own `IJSCompiler` and for the members listed as changed
above.

## Public API changes, 2026-10-19 (the Temporal core moves to the shared library)

Milestone SJL-10.5 moves the Temporal core onto `Broiler.ECMAScript.Algorithms`' `Broiler.ECMAScript.Temporal`, which
`BuiltIns` takes by project reference (Broiler.VM's JSD-0078): records and limits, balancing, durations and rounding,
differences, the grammar, calendars and serialization. It applies decision SJL-D-25 to each public member the move
changes. **No public member is removed, emptied or changed**: every member of the area's deletion list is internal
or private, and the public `JSTemporal*` types stay as shells over the library. The public API listings of
`Broiler.JavaScript.BuiltIns` and `Broiler.JavaScript.Runtime`, written by PublicApiGenerator 11.4.6 from the base's
shell (`1c411b68`) and the cut-over's (`6dbff805`), are byte for byte the same
([`docs/evidence/sjl-10-001/cutover/public-api-check.txt`](evidence/sjl-10-001/cutover/public-api-check.txt)). The
observable corrections and policy changes are in [`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSTemporalDuration`, `JSTemporalInstant`, `JSTemporalPlainDate`, `JSTemporalPlainDateTime`, `JSTemporalPlainMonthDay`, `JSTemporalPlainTime`, `JSTemporalPlainYearMonth` and `JSTemporalZonedDateTime`, and their exported members | `BuiltIns` | kept, results corrected | Each reads its options and fields as before, in specification order, and hands its slots to the shared library for the limits, arithmetic, rounding, differences, parsing, formatting and calendars. The answers that change are the changelog's corrections, by correspondence row (R7, B5, D3, D4, D6 to D8, D11, F4, F7, the G rows, C2, C5, C6, C9, C12, C13, C15 to C17), the changes the correspondence did not find, and decisions D11 and D12 |

**Removed internal and private members**, with no public surface:

- *Whole types and files:* the internal types `TemporalIsoString`, `TemporalNonIso`, `TemporalArithmeticCalendar`,
  `TemporalTableCalendar`, `TemporalCalendarMath` and `TemporalCalendar` (`JSTemporalCalendar.cs`); and the files
  `JSTemporalDuration.Arithmetic.cs` and `JSTemporalZonedDateTime.Rounding.cs`, parts of the public partial classes
  `JSTemporalDuration` and `JSTemporalZonedDateTime` that held no public member, and `JSTemporalStubs.cs`, which held
  only comments.
- *In each type:* the limit, regulation, addition, balancing, difference, parsing and formatting copies and the
  month-code and option-reading copies the changelog lists; and `TemporalRoundingOptions`' unit order, maximum
  increments and their validation. The commits `f42eac6b` to `6dbff805` name every member, and bundle `sjl-10-001`'s
  [`cutover/deletion-search.txt`](evidence/sjl-10-001/cutover/deletion-search.txt) is the search for them.

The new internal members are, in `BuiltIns`, `TemporalAdapter` (`TemporalAdapter.Records.cs`, `.Grammar.cs`,
`.Serialization.cs`, `.Calendars.cs` and `.Durations.cs`: this engine's reads, coercions and error mapping around the
library) and `TemporalTimeZones.Arithmetic`, the library's zone provider over SJL-8's rules.

**Packages.** `BuiltIns` references `Broiler.ECMAScript.Algorithms`, as before. The Temporal core is in
`0.1.0-preview.6`, which nuget.org serves. Decision D12, which the library makes after that version, is in
`0.1.0-preview.7`, which nuget.org serves from 2026-10-19: `BuiltIns` packed against `0.1.0-preview.6` answers a
duration where the changelog's decision D12 entry says this engine answers a `RangeError`, and packed against
`0.1.0-preview.7` it answers that `RangeError`. *(Revised 2026-10-19, when `0.1.0-preview.7` was published; the last
sentence read "Decision D12, which the library makes after that version, is in the stream's next version, which is
not yet published: until it is, `BuiltIns` packed against `0.1.0-preview.6` answers a duration where the changelog's
decision D12 entry says this engine answers a `RangeError`.")*

**Compatibility.** Binary-compatible: every public member is kept with its signature. Source-compatible.

## Public API changes, 2026-10-17 (the time-zone and calendar area moves to the data home's tables)

Milestone SJL-8.6 moves the time-zone and calendar area onto the time data home's tables, which `BuiltIns`
embeds from [`Broiler.ECMAScript/data/time/generated/`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/data/time/README.md), and onto
`Broiler.ECMAScript.Algorithms`' `Broiler.ECMAScript.Time` members over them: `TimeZoneDatabase`,
`OffsetTimeZones`, `ZonedTime`, `CalendarTables` and `CalendarYears` (Broiler.VM's JSD-0076; decisions
SJL-D-20 and SJL-D-21). It applies decision SJL-D-25 to each public member the move changes. **No public
member is removed or emptied**: every member the area's deletion list names is internal. The observable
corrections and policy changes are in [`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSTemporalZonedDateTime` and its exported members, and `JSTemporalInstant`'s, `JSTemporalPlainDate`'s and `JSTemporalPlainDateTime`'s members that take a time zone | `BuiltIns` | kept, results corrected | A zone's offsets, possible instants, disambiguation, start of day and transitions are the shared library's over tzdb 2026e with CLDR's primaries, no backzone, no `Factory` and no 2037 cliff; a name matches by its ASCII case only, and an offset with non-ASCII digits is a `RangeError` (correspondence rows Z1 to Z5, Z7, Z10, A5, A7, A10, A13) |
| The members of `JSTemporalPlainDate`, `JSTemporalPlainDateTime`, `JSTemporalPlainYearMonth`, `JSTemporalPlainMonthDay` and `JSTemporalZonedDateTime` that read a `chinese`, `dangi`, `islamic-umalqura` or `persian` date | `BuiltIns` | kept, results corrected | Each year is the shared calendar tables', ICU4X's, where it was .NET's lunisolar and persian calendars' or the CLDR package's (K2, K4 to K7, K11, K12) |
| `JSIntlLocale.GetTimeZonesPrototype(in Arguments)` | `BuiltIns` | kept, results corrected | The region's zones from `zone.tab`, in code-unit order, and none for a region `zone.tab` does not list, where it answered one zone of a hand table of fourteen regions or `UTC` (Z12) |
| `JSIntlDateTimeFormat`'s constructor and `ResolvedOptionsPrototype(in Arguments)` | `BuiltIns` | kept, results corrected | The `timeZone` option is an offset string without seconds or an available name; an ISO date-time string is a `RangeError` (Z11). The default zone is the host's, resolved through the shared database to its primary identifier, or `UTC` (A16) |
| `JSDate`'s local-time members, through the internal provider `HostLocalTimeProvider` | `BuiltIns` | kept, results corrected | Local time reads the host's zone from the shared database, at full second precision and with the zone's recurring rules after its last listed transition, where it read the host's `TimeZoneInfo` (A15) |
| `JSDate.Value`, `JSDate.DateTime`, `JSDate.ConvertTo(Type, out object)` | `BuiltIns` | kept, unchanged | Still the instant at the host's `TimeZoneInfo.Local` offset: a `DateTimeOffset` holds whole minutes only, so the CLR views keep the host's offset, as their 2026-10-16 entry below records |

**Removed internal and private members**, with no public surface:

- *The tz data:* the internal types `IanaTimeZone`, `IanaTimeZoneDatabase` and `TzifReader` (namespace
  `Broiler.JavaScript.BuiltIns.Temporal.Tz`), and the resource `Broiler.JavaScript.BuiltIns.Temporal.Tz.tzdata.bin`.
- *Zone algorithms:* `JSTemporalZonedDateTime`'s `OffsetNanosecondsForInstant`, `GetOffsetForLocal`,
  `CandidateOffsetsForLocal`, `StartOfDayEpochNs`, `FindTransition`, `TryFixedOffset` with `OffsetIdPattern`,
  `ResolveNamedZone`, `TimeZoneEquals`, `PrimaryTimeZoneIdentifier`, `AvailablePrimaryTimeZoneIdentifiers`,
  `TryCanonicalizeTimeZoneIdentifier`, `TryOffsetTimeZoneIdentifier` with its expression,
  `ValidateTimeZoneIdentifier`, `CanonicalizeTimeZoneId` and `FormatOffsetString`; `JSIntl`'s
  `TryNormalizeOffsetTimeZone` with its expression; `JSIntlLocale`'s `RegionPrimaryTimeZone`; the formatting
  engine's `TryParseOffset`.
- *Calendars:* the internal types `TemporalLunisolarCalendar` and `TemporalSolarHijriCalendar`, and
  `TemporalArithmeticCalendar`'s Umm al-Qura branch, `UmalquraTable`.

The new internal members are, in `BuiltIns`, `TemporalTimeData` (the provider of the embedded tables),
`TemporalTimeZones` (the zone adapter, with the host's zone) and `TemporalTableCalendar` (this engine's
arithmetic over the shared years, until SJL-10).

**Packages.** `BuiltIns` references `Broiler.ECMAScript.Algorithms`, as before; the area's members are in
its next version, `0.1.0-preview.5`, which the shared stream has not published, so `BuiltIns` needs that
version or later. The engine's packages carry the embedded tables in `Broiler.JavaScript.BuiltIns.dll`; no
package carries them separately. `Broiler.Unicode.Cldr.LocaleData` stays a dependency for its locale data;
the engine no longer calls its `CldrChineseCalendar` or `CldrUmmAlQura`.
*(Noted 2026-11-11: the package is no dependency of `BuiltIns` from the change of that day, on the owner's ruling of that day on milestone SJL-9's clause 7;
the section "Public API changes, 2026-11-10" above says so in its dated note.)*

**Compatibility.** Binary-compatible: every public member is kept with its signature. Source-compatible.

## Public API changes, 2026-10-16 (the Unicode area moves to Broiler.Unicode's packages)

Milestone SJL-7.5 moves the Unicode area onto Broiler.Unicode's code packages, `Broiler.Unicode.Algorithms`
and `Broiler.Unicode.Segmentation` `0.1.0-preview.4`, over Unicode 17.0.0 tables this engine embeds in
`Broiler.JavaScript.Runtime`, generated by the owner's generator from this repository's pin (decision
SJL-D-6 (c), as Broiler.VM's JSD-0074 applies it): property lookup, the lexical classes, case mapping,
normalization, the properties of strings and segmentation. It applies decision SJL-D-25 to each public
member the move changes. No public member is removed. The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `StringSpan.Trim()`, `TrimStart()`, `TrimEnd()` | `Ast` | (b) obsolete forwarder, removed in the next major version | `NumberParsing.TrimStrWhiteSpace`: `StrWhiteSpaceChar`, the specification's WhiteSpace and LineTerminator from the pinned Unicode data, where they trimmed .NET's `char.IsWhiteSpace`, so U+0085 is no longer trimmed and U+FEFF now is. Nothing in the engine calls them, as nothing called `JSStringExtensions.JSTrim` at SJL-3.5, which took the same disposition. `Ast` now references `Broiler.ECMAScript.Algorithms` for it |
| `JSRegExp.CreateRegex(string, string, out CaptureGroupMap)` and its overload with `out BroilerRegex` | `BuiltIns` | kept, behaviour corrected | Under `u` or `v`, a property escape whose name ECMA-262's tables do not hold, exactly as written, is a SyntaxError before Broiler.Regex or the translator reads the pattern, where a loose lookup admitted it (correspondence rows P1 to P3 and S2). The translator's sets are Broiler.Unicode's; the returned .NET `Regex` matches nothing for an empty set such as `\p{sc=Hrkt}` |
| `JSRegExp(string pattern, string flags)` | `BuiltIns` | kept, behaviour corrected | Through `CreateRegex`, as above; and a group name admits what an identifier admits (I3) |
| `JSIntlSegmenter`, `JSIntlSegments(string, string)` | `BuiltIns` | kept, results corrected | The segments are UAX #29's grapheme, word and sentence segments over the pinned data, and `isWordLike` the owner's word status (G1 to G4); a granularity other than `word` or `sentence` is read as `grapheme`, as before |
| `JSIntlCollator.Compare(in Arguments)` | `BuiltIns` | kept, behaviour corrected | Both strings are decomposed to NFD by Broiler.Unicode before the host's `CompareInfo` compares them, where the host's normalizer threw on a lone surrogate (N1); a decomposition longer than `JSString.MaximumLength` is a RangeError |
| `CharExtensions` | `Parser` | kept, its type | Public, with no public member, as before: its internal `IsIdentifierStart` and `IsIdentifierPart` (two overloads each), its Unicode 17 tables and `InRanges` are deleted; `FromCodePoint`, `HexValue`, `IsDigitPart` and `IsLineTerminator` stay |
| `RegExpUnicodeValidator.IsValidUnicodePattern(string)` | `Runtime` | kept, unchanged | It still checks structure only; the names are checked by the new internal `JSUnicodePropertyNames`, which the parser and `CreateRegex` call beside it |

**Removed internal and private members**, with no public surface:

- *Lexical classes:* `CharExtensions.IsIdentifierStart` and `IsIdentifierPart` (for `char` and `int`),
  `UnicodeV17IdStart`, `UnicodeV17IdContinueExtra` and `InRanges` (`Parser`); `JSRegExp`'s
  `IsRegExpIdentifierStart` and `IsRegExpIdentifierPart`.
- *Property lookup:* `JSRegExp`'s two copies of `NormalizeKey` (one local to `TranslateUnicodeProperty`, one
  in `JSRegExp.UnicodeSets`), `TranslateGeneralCategory`, `EmojiStringPropertyNames`,
  `EmojiAlternationCache` and `ExpandEmojiStringProperty`; `GeneralCategoryNames` stays, keyed by the exact
  names, to choose .NET's spelling inside a class.
- *Segmentation:* `JSIntlSegments`' `ComputeGraphemes`, `ComputeWords`, `ComputeSentences`, `WordCategory`,
  `WordCat`, `IsNumericInfix`, `Joinable` and `IsWordLike`.

The new internal members are, in `Runtime`, `JSUnicode` (the owner's types over this engine's tables, with
the lexical classes), `JSUnicodeTables` (the provider), `JSUnicodeTableData` (the generated tables) and
`JSUnicodePropertyNames` (the exact name check); in `BuiltIns`, `JSString.NormalizeText`, and the private
helpers that read the owner's sets and properties of strings in `JSRegExp` and the segmenter in
`JSIntlSegments`.

**Packages.** `Runtime` references `Broiler.Unicode.Algorithms` and `BuiltIns`
`Broiler.Unicode.Segmentation`, both `0.1.0-preview.4` from nuget.org; `Ast` references
`Broiler.ECMAScript.Algorithms`. No package of this engine references a package that carries Unicode
tables. `Broiler.Unicode.Properties` and `UnicodeEmoji.StringProperties` stay in the closure through
`Broiler.Regex` until milestone SJL-11, and no code of this engine calls them.

**Compatibility.** Binary-compatible: every public member is kept with its signature. Source-compatible,
with a CS0618 warning where a caller uses `StringSpan`'s trims.

## Public API changes, 2026-10-16 (the Date area moves to `Broiler.ECMAScript.Algorithms`)

Milestone SJL-6.5 moves the Date area into the shared library, the stream's `0.1.0-preview.4`: Date's time
arithmetic, its local time over this engine's provider of the host's zone (decision SJL-D-19), the Date
Time String Format, the renderings, and the civil-day arithmetic of Temporal and Intl. A `Date`'s storage
becomes its time value alone, so the members that exposed the `DateTimeOffset` storage become views of
the time value. It applies decision SJL-D-25 to each public member the move empties or changes. No
public member is removed. The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSDate(DateTimeOffset)` | `BuiltIns` | kept, body replaced | Stores the instant's time value, its milliseconds since the epoch, rounded down; `DateTimeOffset.MinValue` makes an invalid date, as it did. The offset passed in is not kept |
| `JSDate.Value` | `BuiltIns` | kept, a view | Gets the instant at the host's offset in force at it (`TimeZoneInfo.Local`), or at offset zero where that local reading is outside `DateTimeOffset`'s range, in the first and last hours of year 1 and year 9999; `DateTimeOffset.MinValue` for an invalid date **and for a valid date outside the years 1 to 9999**, which `DateTimeOffset` cannot hold. It was the stored `DateTimeOffset`, at whatever offset it had been stored with: the zone's base offset for a date made from local fields, the parsed offset for a parsed one. Setting it stores the time value, as the constructor does |
| `JSDate.DateTime` | `BuiltIns` | kept, a view | `Value.DateTime`, as before, over the new `Value` |
| `JSDate.ConvertTo(Type, out object)` | `BuiltIns` | kept, body replaced | To `DateTime` (its local reading, `Value.LocalDateTime`) and to `DateTimeOffset` (`Value`) for a date in the years 1 to 9999 and for an invalid date, which converts to the `DateTimeOffset.MinValue` sentinel as before; **a valid date outside those years converts to neither, and the conversion fails**, where it answered the sentinel's year-1 date as a success. To `object` and the types `JSDate` derives from, the date itself, as before |
| `JSDate.ToDetailString()` | `BuiltIns` | kept, body replaced | The text of `Date.prototype.toString`, where it was the stored `DateTimeOffset`'s `ToString()` in the current culture |
| `JSDate.epoch` | `BuiltIns` | kept, unchanged | The epoch's ticks; nothing in the engine reads it |
| `JSValue.CreateDate(DateTimeOffset)` | `Runtime` | kept, unchanged | Makes a `JSDate` through the constructor above, so the date holds the instant and not the offset |
| `ClrProxy.Marshal(DateTime)`, `ClrProxy.Marshal(DateTimeOffset)` | `Clr` | kept, unchanged | As `JSValue.CreateDate`; a `DateTime` of an unspecified kind is local time, as before |
| `DateParser` | `Runtime` | kept, its type | Public, with no public member: its `Parse` is internal, and it is now this engine's own fallback, which `Date.parse` calls between the shared library's two dialects *(revised 2027-01-02: `Parse` is `Date.parse`'s order of grammars, the shared library's web dialect before this engine's own fallback)*. Its internal format lists `DefaultFormats` and the `'T'` lists are deleted (JSD-0072) |

**What the views answer outside the years 1 to 9999 is decided here**, as SJL-D-25 asks: the
`DateTimeOffset.MinValue` sentinel from `Value` and `DateTime`, which can no longer be told from an
invalid date there, and a failed conversion from `ConvertTo`. A host that needs such a date reads its time
value from script (`getTime()`), which holds every date.

**Removed internal and private members**, with no public surface:

- *Storage:* `JSDate`'s `value` field, `rawTimeMs`, `InvalidDate`, the shared `invalidDate` instance,
  `Local` (the zone's base offset), `GetTimeMs`, `SetTimeValue`, `IsValidDate`, both `IsValid` overloads,
  the internal constructor from a prototype and a `DateTimeOffset`, the `MinTime` and `MaxTime` statics,
  and `JSDateStatic.ToJSDate`. The internal field `timeValue` is the storage, and the internal constructor
  `JSDate(double)` makes a date from a time value.
- *Arithmetic:* the internal class `JSDateMath` whole, with its `GetLocalOffsetMs`; the setters' private
  `IntegerComponent` and `Months`; the inline `MakeFullYear` of the constructor, `Date.UTC` and `setYear`;
  and the dead `JSDate.ToDateTime(int, …, TimeSpan)`.
- *Parsing:* `TryParseExtendedIso` with its expression `EcmaIsoDateTime` and `JSDate`'s private
  `DaysInMonth`; `DateParser`'s `DefaultFormats`, `StrictIsoTUtcFormats` and `StrictIsoTLocalFormats`.
  `DateParser.Parse` (internal) answers the shared parser's `EcmaParsedDate`, where it answered a
  `DateTimeOffset`.
- *Renderings:* the private `ToIsoString`, `DateString`, `ClockString`, `HumanYearString`, `WeekDayNames`
  and `MonthNames`, and the internal `ToTimeZoneString`.
- *Civil days:* the leap-year, month-length, epoch-day, weekday, ISO-week and ISO-validity copies of the
  Temporal types the changelog names, and Intl's private `DayOfWeek`.

The new internal members are `JSDate.Zone`, the provider, of the new internal class
`HostLocalTimeProvider`; `JSDate.ParseTimeValue`, `Date.parse`'s order of grammars *(since 2027-01-02 in
`DateParser.Parse`)*; and
`JSDate.CurrentTime`.

**Compatibility.** Binary-compatible: every public member is kept with its signature. Source-compatible.
A host that set a `JSDate` from a `DateTimeOffset` and read it back sees the same instant at the host's
offset, where it saw the offset it had passed.

## Public API changes, 2026-10-15 (text algorithms move to `Broiler.ECMAScript.Algorithms`)

Milestone SJL-5.5 moves the text area into the shared library, the stream's `0.1.0-preview.3`: the
UTF-16 readings, padding and relative indices, replacement templates, the URI codecs, the base64 and hex
codecs, and JSON's reading, quoting and gap. It applies decision SJL-D-25 to the one public member the
move empties. No public member is removed. The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSRegExp.Replace(string, string)` | `BuiltIns` | kept, body replaced | The template is `ReplacementTemplate.Parse`'s, and its parts are evaluated per match, as before: a group substitutes, an unmatched one is empty, and `$<` is literal. `String.prototype.replace` no longer calls it (correction S3), so no specification path reaches it. The area verdict, Broiler.VM's JSD-0070, listed it among members it called internal or private; it is public, so this disposition applies |
| `JSRegExp.Replace(string, JSValue)` | `BuiltIns` | kept, unchanged | It calls the member above for a replacement that is not callable |
| `JsonParserReceiver` | `BuiltIns` | kept, unchanged | A public delegate type no member of this engine takes any more: the internal `JSJsonParser.Parse` no longer accepted one |

**Two policies are internal constants, stated in the changelog:** `JSString.MaximumLength`, the
longest String a pad or a repeat builds, and `JSJsonParser.MaximumDepth`, the deepest value
`JSON.parse` reads.

**Removed internal and private members**, with no public surface:

- *UTF-16:* `JSString`'s `IsWellFormedUtf16` and `ToWellFormedUtf16`; `codePointAt`'s arithmetic and the
  String iterator's pair test, which were not members; the initializer's local `AdvanceStringIndex` and
  its six inline copies in `[Symbol.match]`, `[Symbol.replace]` (two), `matchAll`'s iterator,
  `JSRegExp`'s match loop and `JSRegExp.EnumerateMatches`.
- *Padding and indices:* `StringPad`'s builder (`StringPad` itself stays, the adapter); `JSTypedArray`'s
  `ClampRelativeIndex`; and the inline normalisations of the built-ins the changelog lists. `JSString`'s
  `Relative` is one line over `RelativeIndex.Clamped`, and `Clamp`, which has no relative step, stays.
- *Templates:* `JSString.GetSubstitution` and the initializer's local `GetSubstitution`; the internal
  evaluators that replace them are `JSString.Substitute` and the initializer's `EvaluateSubstitution`.
- *URI:* the internal class `UriHelper` whole, and its factory delegate `UriHelper.NewURIError`, which
  `EngineAssemblyInitializer` no longer wires.
- *Base64 and hex:* `JSUInt8Array`'s `Base64DecodeResult`, `DecodeBase64`, `DecodeBase64Chunk`,
  `SkipAsciiWhitespace`, `Base64Value`, `TryParseHexByte` and `HexDigitValue`, and the constants
  `Base64Alphabet` and `Base64UrlAlphabet`.
- *JSON:* `JSJsonParser`'s System.Text.Json converter (`Read`, `ReadArray`, `ReadObject`,
  `ReadWithSource`, `GetSourceText`, the `JsonConverter<JSValue>` base and its unused `Write`);
  `JSJSON.Parse`'s and `JSJSON.RawJSON`'s exception filters over System.Text.Json's exceptions;
  `JSJSON.QuoteString`; and the gap's inline normalisation. `JSJSON.TryGetRawJsonText` reads the new
  private type `JSRawJsonObject`, which is the raw-JSON brand (correction J6).

**Compatibility.** Binary-compatible: every public member is kept. `Broiler.JavaScript.Globals` and
`Broiler.JavaScript.BuiltIns` call `Broiler.ECMAScript.Text`, which they already referenced the package
for.

## Public API changes, 2026-10-13 (numerics move to `Broiler.ECMAScript.Algorithms`)

Milestone SJL-4.5 moves the numerics area into the shared library, version `0.1.0-preview.2` *(corrected
2026-10-14; read "version `0.2.0`")*: the integer
conversions and Float16, the Math kernels, the exact rounding of Temporal and Intl, and the BigInt
kernel. It applies decision SJL-D-25 to each public member the move empties, as the number-conversion
move above did. No public member is removed, so the decision's consumer check is not needed. The
observable corrections are in [`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `JSNumericOperators.ToInt32(double)`, `ToUint32(double)` | `Runtime` | (a) forwarder | `IntegerConversions.ToInt32` and `ToUint32` |
| `JSValue.IntValue`, `JSValue.UIntValue` | `Runtime` | (a) forwarder | `IntegerConversions.ToInt32` and `ToUint32` of `DoubleValue`; still virtual |
| `JSValue.IntegerValue` | `Runtime` | kept | `IntegerConversions.ToIntegerOrInfinity` of `DoubleValue`, saturated to `int` as before. No specification path reads it any more: each calls the library |
| `JSMath.Hypot(double, double)` | `BuiltIns` | (b) obsolete forwarder, removed in the next major version | `MathKernels.Hypot` of the two values, within one unit in the last place |
| `JSBigInt.ToNumber(BigInteger)` | `BuiltIns` | (b) obsolete forwarder, removed in the next major version | `BigIntMath.ToNumber`, the nearest double, ties to even, as before |
| `BigIntegerExtensions.FromDouble(this double)` | `Runtime` | kept, unchanged | It had no caller in the engine before the move. Its contract, the floor of any double, is not the library's `FromIntegralNumber`, which takes an integral, finite Number, so it is no forwarder |
| `JSMath.Round`, `Pow`, `Hypot(in Arguments)`, `Cbrt`, `Expm1`, `Log1p`, `F16round`, `SumPrecise` | `BuiltIns` | kept, bodies replaced | Adapters over `MathKernels`, `Float16.Round` and `PreciseSum` |
| `BExpression.Power(BExpression, BExpression)` | `Expressions` | kept, emission changed | Emits a call to `MathKernels.Power`, where it emitted `Math.Pow`; `LinqConverter.VisitPower` (protected) goes through it |
| The `JSBigInt` constructor function (`Constructor(in Arguments)`), operators and conversions (`Negate`, `Increment`, `Decrement`, `BitwiseNot`, `BitwiseAnd`, `BitwiseOr`, `BitwiseXor`, `LeftShift`, `RightShift`, `Multiply`, `Subtract`, `Power`, `ToString`, `ToDetailString`, `AddValue`, `EqualsLiteral`) | `BuiltIns` | kept, bodies replaced | Adapters over `BigIntMath` and `BigIntText`; a result past the representation is a `RangeError` |
| `JSBigInt.CreateInstance(in Arguments)` override | `BuiltIns` | override removed | The base member answers, so `new (1n)()` is a `TypeError`, where the override returned `0n`. Binary-compatible: a caller binds to the base virtual member |

**Removed internal and private members**, with no public surface:

- *Integer conversions:* the `ToIndex`, `ToLength` and `ToIntegerOrInfinity` helpers of the Array,
  typed-array, `ArrayBuffer`, `DataView`, Atomics, JSON, Proxy, Number, RegExp, String, Date and Intl
  built-ins, now adapters under names that are not the abstract operations' (such as `IntegerOf`,
  `LengthOf` and `IndexArgument`), and their own narrowing in Atomics and the typed arrays' element
  writers.
- *Math kernels:* the bodies of `JSMath.Round` and `Pow`, both `Hypot` overloads' arithmetic,
  `CorrectlyRoundedCbrt`, the bodies of `Expm1` and `Log1p`, `SumPrecise`'s kernel with `TwoSum`,
  `SameNonFinite`, `Two1023`, `Two53` and `MaxUlp`, and `JSValue.Power`'s special cases over
  `Math.Pow`; the compiled `**` (`BExpression.Power`, `LinqConverter.VisitPower`, `LambdaConverter`'s
  power node) calls `MathKernels.Power`.
- *Exact rounding:* `TemporalRoundingOptions`' `NormalizeRoundingMode`, `NegateRoundingMode`,
  `UnsignedRoundingMode`, `ApplyRoundingPicksEnd`, `RoundToIncrement` and
  `RoundToIncrementAsIfPositive`; `JSTemporalDuration`'s second `NormalizeRoundingMode` and
  `RoundToIncrement`, `RatioToDouble` and `NearestDouble`; `JSTemporalZonedDateTime`'s
  `UnsignedRoundingMode`, `ApplyRoundingPicksEnd` and `RoundOffsetToMinute`; and
  `JSIntlNumberFormat`'s `UnsignedRoundingMode`, `GetUnsignedRoundingMode` and `RoundRatio`. The
  internal `JSIntlNumberFormatResolved.RoundingMode` is the library's `RoundingMode`, beside a new
  `RoundingModeName` that `resolvedOptions()` reports.
- *BigInt:* `JSBigInt`'s `NumberToBigInt`, `TryStringToBigInt`, `IsStrWhiteSpaceOnly`,
  `TryParseBigIntString`, `TryParsePrefixedDigits`, `BigIntegerToRadixString`, `Shift` and
  `ToBitsIndex`, and `JSBigIntExtensions.CompareToNumber` (an internal class). `JSBigInt.ToBigInt`
  and `Coerce` are internal and call the library.
- *The copies the search for survivors found:* the hand-written conversions of the String, Iterator,
  JSON, ShadowRealm, Function, Set, typed-array, RegExp, Array, Date, Temporal and Intl built-ins and
  of `JSArguments`; `CreateListFromArrayLike`'s array fast path, whose length wrapped at 2^31 and
  which skipped the prototype for a hole; `JSJSON.MaxArrayLikeLength` and the unused locals of
  `BinaryOperation`, which were dead. Three internal adapters are added: `JSObject.LengthOfArrayLike`,
  `JSRegExp.LengthOf` and `TemporalRoundingOptions.ToIntegerWithTruncation`. The public
  `JSObject.Length` is unchanged: it reads an own `length` and is not `LengthOfArrayLike`, and its
  other callers keep it.

**Compatibility.** Binary-compatible: every public member is kept, as itself or as a forwarder.
`Broiler.JavaScript.Expressions` gains a dependency on `Broiler.ECMAScript.Algorithms`, beside
`Parser`, `Runtime`, `BuiltIns` and `Storage`; that package's own compatibility promise is above.

## Public API changes, 2026-10-12 (number conversion moves to `Broiler.ECMAScript.Algorithms`)

Milestone SJL-3.5 of the shared JavaScript libraries programme moves every number conversion out of
this engine into the shared library, and applies decision SJL-D-25 to each public member it empties:
(a) a forwarder for a member that downstream consumers or tests use, (b) an obsolete forwarder for the
rest, and (c) removal only with a recorded consumer check. The observable corrections are in
[`Broiler.JS/CHANGELOG.md`](../Broiler.JS/CHANGELOG.md).

**The consumer check.** The two downstream consumers the decision names were searched for every
member below at their heads on 2026-10-12: `Broiler.JSeal` at `ebb5e6ac0ed8921e224d822e6aa7d26404a3a079`
and `Broiler.HtmlBridge` at `07dfca062edfcdd3a631700c978329bc231b4e2a`. Neither uses any of them
(JSeal calls `JSGlobalStatic.StructuredClone` and reads `KeyStrings` constants, neither of which
changes). No test of this repository calls them either.

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `NumberParser.CoerceToNumber(in StringSpan)` | `Runtime` | (a) forwarder | `NumberParsing.StringToNumber`; its callers in the engine (`EngineAssemblyInitializer`, `ClrProxy`, `JSString`, `JSNumber`) keep calling it |
| `NumberParser.TryCoerceToUInt32(in StringSpan, out uint)` | `Runtime` | (a) forwarder | Its own logic, unchanged, over `CoerceToNumber` |
| `NumberParser.TryGetArrayIndex(in StringSpan, out uint)` | `Runtime` | (a) forwarder | `NumericKeys.TryParseArrayIndex` |
| `JSNumberPrototype.DecimalToBase(double, int)` (declared on `JSNumber`) | `BuiltIns` | (b) obsolete forwarder, removed in the next major version | `NumberText.ToRadixString`: the shortest digits, no longer up to 1,100 fraction digits; a radix outside 2 to 36 throws `ArgumentOutOfRangeException` |
| `JSNumberPrototype.DecimalToArbitrarySystem(long, int)` (declared on `JSNumber`) | `BuiltIns` | (b) obsolete forwarder, removed in the next major version | `NumberText.ToRadixString` of the value as a double, so a value beyond 2^53 is rounded to the nearest double first; its Stack Overflow-derived body is gone |
| `JSNumber.ParseFloat(in Arguments)`, `JSNumber.ParseInt(in Arguments)` | `BuiltIns` | (c) removed, after the consumer check above | The generated copies of `Number.parseFloat` and `Number.parseInt`, which `BuiltInsAssemblyInitializer.PatchNumberConstructor` already replaced with the global functions; `JSGlobalStatic.ParseFloat` and `ParseInt` (`Globals`) are the one pair left |
| `JSStringExtensions.JSTrim(this string)`, `JSTrim(this JSValue)` | `Extensions` | (b) obsolete forwarder, removed in the next major version | `NumberParsing.TrimStrWhiteSpace`: the specification's white space, where it trimmed .NET's (which holds U+0085 and not U+FEFF). The `parseInt` pair that called it is gone, and nothing in the engine calls it |
| `JSBigInt(string)` constructor | `BuiltIns` | kept, behaviour narrowed | Reads exactly a BigInt literal's source text, its `n` included, after an optional `-`, through `NumericLiterals.Evaluate`; it accepted surrounding white space, a `+` and no suffix before. Its one caller is the compiled BigInt literal |

**Removed internal and private members**, with no public surface: `Parser`'s `NumberCoercion` class;
`NumberParser`'s `ParseFloat`, `ParseInt`, `ParseCore`, `ParseCoreStatus`, `integerPowersOfTen`,
`ParseHex`, `ParseOctal`, `ParseBinary`, `IsWhiteSpaceOrLineTerminator`, `RefineEstimate`,
`AddUlps` and `ScaleToInteger`; the `JSValue.NumberToECMAString` delegate and its installation in
`BuiltInsAssemblyInitializer`; `JSNumber.ToECMAString` and `RoundTrippable`; `JSNumberPrototype`'s
`RoundScaled`, `ToExactFraction`, `ExactSignificantDigits`, `Compare10Pow`,
`ShortestSignificantDigits` and `FormatExponential`; `FastCompiler`'s `FormatNumericPropertyName`,
`BigIntLiteralToValue` and `ParseBigIntRadix`; `JSBigInt.TryParseBigIntLiteral`; `JSString`'s
`trimCharacters`; and `KeyStrings`' own array-index and canonical-numeric tests, which call the shared
`NumericKeys` now.

**Compatibility.** Source-breaking only for a caller of `JSNumber.ParseFloat` or `JSNumber.ParseInt`,
which the check found none of. `Broiler.JavaScript.Parser`, `.Runtime`, `.BuiltIns` and `.Storage`
gain a dependency on `Broiler.ECMAScript.Algorithms`, whose own compatibility promise is above.

## Public API changes, 2026-09-22 (module semantics, intrinsics, async ordering)

**Removed, and source-breaking for a consumer of the published preview packages.** The old
module plumbing was replaced by module records, so `JSModuleExports` (`Broiler.JavaScript.Runtime`),
`ModuleCache` (`Broiler.JavaScript.Modules`) and `JSModuleExportsBuilder`
(`Broiler.JavaScript.LinqExpressions`) are gone. They exposed an exports bag and a cache flag that
the specification's module records replace: a module now owns its environment, its namespace object
and its evaluation state, and nothing outside the engine writes an export.

**Added.** `Broiler.JavaScript.Modules` gains `JSModuleNamespace` (the module namespace exotic
object), `JSModuleImportBinding` (a live, immutable import binding), `IJSModuleEnvironment`, and the
`ModuleKind` and `ModuleStatus` enumerations that a host reads to see where a graph stands.
`Broiler.JavaScript.Runtime` gains `IAsyncDelegateIterator`, which `JSIterator` implements so that
`yield*` in an async generator can await each step of its delegate.

**Changed, and source-breaking for an external implementer.** `IJSDisposableStack`
(`Broiler.JavaScript.Runtime`) gains `DisposeStep`, `TakeAwaitValue`, `RecordDisposeError` and
`CompleteDisposal`, which `await using` needs in order to spend one job per awaited resource;
`JSDisposableStack` implements them. An implementer of that interface outside this repository has to
add them.

**Behaviour a consumer can observe without recompiling.** `Promise.resolve` now adopts thenables,
`await` resumes in the reaction job and so takes one job for a native promise where it used to take
two, and the debugger's V8 projections report 0-based columns (their line numbers stay 1-based; the
protocol's are 0-based, and that half of the convention is recorded in
[known gaps](compliance/known-gaps.md)).

## Diagnostics surface

| Type | Assembly | Consumer | Notes |
| --- | --- | --- | --- |
| `NullishAccess` | `Broiler.JavaScript.Runtime` | Hosts tuning diagnostics | Records the source text of each emitted constant-key property access so a `null`/`undefined` TypeError can name the expression it came from — `Cannot get property enabled of undefined (evaluating 'config.server.tls.enabled')`. `Enabled` (default `true`) stops new accesses being recorded; `Reset()` drops what has been recorded. No effect on evaluation, and no cost on a successful access. Descriptions are spans into source, so they keep that source reachable: a host that evaluates a stream of unrelated programs should `Reset()` between them. |

`NullishAccess` describes only the accesses that take the constant-key read and store
caches: `a.b.c`, `a.b.c = v`, `a.b.c op= v`, `a.b.c++`, and the receiver read of
`a.b.c()`. A computed access (`a[k]`), a parenthesized base, a `super` access, an
optional-chain link, and the "is not a function" raised at a call keep the message they
had. The type's own remarks say why each is excluded.

## Documentation updates for new APIs

When adding or changing a public type, update this file with the owning assembly, the intended consumer, and any compliance impact. If the API implements a specific ECMAScript feature, link the related compliance test area from `docs/compliance/process.md` or record a gap in `docs/compliance/known-gaps.md`.
