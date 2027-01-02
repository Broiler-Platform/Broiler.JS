# Changelog — Broiler.JS

Changes to the engine (the `Broiler.JavaScript.*` packages) a consumer can observe, newest first.
This file starts with the shared JavaScript libraries programme: under its decision SJL-D-16 (a), a
cut-over that moves an area to a shared library lists here, by name, every result that changes
because the shared implementation follows the specification where this engine did not, each with the
vector or test262 path that names it. Earlier changes are recorded in the history and in
[`docs/public-api.md`](../docs/public-api.md). The shared libraries have their own changelog,
[`Broiler.ECMAScript/CHANGELOG.md`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/CHANGELOG.md).

## Unreleased

### `Date.parse` reads what web pages write as V8 does (2027-01-02)

The shared libraries' `0.1.0-preview.19`, which the engine's packages depend on; it was `0.1.0-preview.18`. Its web dialect reads the
texts outside the Date Time String Format before this engine's own code does. In `Europe/Berlin`:

| `Date.parse` of | Was | Is, as in Chromium |
|---|---|---|
| `'Wed Oct 10 20:19:24 +0000 2018'` | 1539195564000, local time | 1539202764000 |
| `'Jan 1, 2027 12:00:00 EST'` | 1798801200000, local time | 1798822800000 |
| `'Fri, 01 Jan 2027 12:00:00 GMT +0100'` | the offset passed over | read |
| `'Jan 5'` | January 5 of this year | January 5 of 2001 |
| `'1/2/2020 1:30 PM'` under a German culture | February 1 | January 2 |
| `'20:19 Oct 10, 2018-0500'`, the clock first and the offset joined to the year | the offset read | local time: the offset counts as a part of the date |
| `'2027-01-01 12:00:00 EST'` and many more | NaN | V8's |
| `'Jan 1, 2027 12:00:00 CET'`, `'Jan 1, 2027 at 12:00'` | the word passed over, local time | NaN |
| `'2021-03-04T10:00:00.1234567890Z'`, a fraction of more than nine digits | NaN | read |

The last step was Broiler.VM's dialect, which passes over every word and offset it does not know. It now reads one shape alone, a
rendering with an unpadded negative year, which the shared corpus holds.

**Kept, as decision SJL-D-17 has them:** the numeric slash dates, in which a day past its month is NaN (`'2021/2/29'`, March 1 in V8);
a date of a year before 100 with a clock, whose year is as written (`'0050-01-01 00:00'`, 1950 in V8); and, for what the web dialect
refuses, this engine's format lists and the culture's parses, such as `'15.01.2027'` under a German culture and `'20:19'`, which V8 refuses.
Of these, `'20:19:24 GMT'` was local time and is GMT. A rendering of a year from -1000 to -9999 reads back, where most lost their sign.

`DateTextZoneTests` covers it, in four zones. In 347,000 texts, compared in three zones and two cultures, none that was read as V8 reads
it is read otherwise now.

### Dates are written with plain spaces (2027-01-01)

The shared libraries' `0.1.0-preview.18`, which the engine's packages depend on; it was `0.1.0-preview.17`.

| | Was | Is |
|---|---|---|
| `new Date(0).toLocaleTimeString('en-US')` | `12:00:00` U+202F `AM` | `12:00:00` U+0020 `AM` |
| `new Intl.DateTimeFormat('en-US', {dateStyle: 'medium'}).formatRange(0, 2592e5)` | `Jan 1` U+2009 `–` U+2009 `4, 1970` | U+0020 on both sides |

So it is in `format`, `formatToParts`, `formatRange` and `formatRangeToParts`, in `Date`'s and Temporal's `toLocaleString`, and in every
locale. CLDR's patterns have the two characters, and browsers replace both, because pages split and match these strings at their spaces.
U+00A0 in a date and every space of a number stay. This takes back row T12 below, and the ruling "Follow CLDR, dated ruling", for the two
characters (Broiler.VM's JSD-0095). `IntlDateTimeFormatLibraryTests` covers it, and corpus revision 50. test262:
`intl402/DateTimeFormat/prototype/format/numbering-system.js`, which that ruling had given up.

### A long chain in a WeakMap does not stall the collector (2027-01-01)

A `WeakMap` in which each value is the key of the next entry made every garbage collection take quadratic time: 4,000 such entries took
two seconds, and 100,000 did not finish. A map with many values that are its own keys now links their entries, so that the collector
follows the chain in one pass. What the map keeps alive is the same, and other maps are not linked. A chain through several maps, or
through a property of the values, still takes that long. `WeakMapEntriesTests` covers it. test262:
`staging/sm/regress/regress-1507322-deep-weakmap.js`, which timed out.

### The shared libraries' `0.1.0-preview.17` (2027-01-01)

The engine's packages depend on it; it was `0.1.0-preview.16`. No result changes. Source with very many statements and blocks compiles
sooner, as the library builds its semantic model faster: a script of two million empty blocks takes 1.7 s where it took 6.0 s. test262:
`staging/sm/regress/regress-610026.js`, which passed or timed out with the load on the machine, takes a third of its time.

### `$262.agent`, atomic Atomics and timers of a script's run (2026-12-31)

| | Was | Is |
|---|---|---|
| the shell's `$262.agent` | absent | agents on their own threads, which share the memory of a SharedArrayBuffer |
| the shell's `Atomics.wait` | ended at once | blocks until `Atomics.notify` or the timeout |
| the shell's `setTimeout` | the shell could exit before the callback ran | the run waits for it, and it runs on the thread of the script |
| `Atomics` operations | a read and a write | one atomic operation on the element's bytes |
| `Atomics.waitAsync` with a timeout | could end a fraction of a millisecond early | never ends early |

`JSModuleContext.RunClassicScript` waits for the script's timers. In an embedder's realm `Atomics.wait` still ends at once, and
nothing public shares memory between agents (`docs/roadmap/Concurrency.md`, MOD-M7B). `SharedMemoryTests` covers it. test262: 112
tests, which the runner had left out.

### Broiler.Regex `0.1.0-preview.7` (2026-12-30)

The engine's packages depend on it; it was `0.1.0-preview.6`. No result changes: the library's compiler and matcher are the same, and the program a
pattern compiles to can now be read from outside, which this engine does not do. Broiler.VM names the same version since the same day (its
JSD-0093), so the two repositories name one version again, as its JSD-0090 asks.

### Promise, `Atomics.waitAsync`, typed array and async disposal fixes (2026-12-30)

| | Was | Is |
|---|---|---|
| a promise resolved with a pending thenable, then rejected, or its executor or `then` throws | rejected | the first call of a resolving function counts |
| a sloppy function as a `then` handler | `this` was `undefined` | the global object |
| a callable proxy as a `then` handler | ignored | called |
| `Promise.all`, `allSettled`, `any` | set elements and properties, so called a prototype's setter | create them |
| `Atomics.waitAsync` with a timeout | "timed-out" at once | "ok" when `Atomics.notify` wakes it, else "timed-out" after the timeout |
| `Atomics.notify` | 0 | the number of waiters it woke |
| `Atomics.load`, `lastIndexOf` and `set` of a typed array whose argument detaches the buffer | read a detached buffer, 0, or `RangeError` | `TypeError`, -1, `TypeError` |
| `set` of a typed array that is detached already | `TypeError` before the offset is converted | after |
| `AsyncDisposableStack.prototype.disposeAsync` of another object | throws | rejects |
| `%AsyncIteratorPrototype%[Symbol.asyncDispose]` | did not wait for what `return()` gave | settles as it does |

`JSModuleContext.RunClassicScript` and a module run wait for the timeouts of `Atomics.waitAsync`. `PromiseAndWaiterTests` covers all of
it. test262: 21 tests.

### `ShadowRealm.prototype.importValue` (2026-12-30)

It threw a `TypeError`, "not implemented". Under a `JSModuleContext` it now imports the module in the ShadowRealm's own realm, with its
own module map, and gives a promise for the export: a primitive, or a function wrapped as `evaluate` wraps one. A module that cannot be
imported, a missing export and an object that is not callable reject with a `TypeError` of the caller's realm. `import()` inside
`evaluate` works too. Modules registered with the outer realm cannot be imported there, since they are its objects. A plain `JSContext`
has no loader for it, so the promise rejects. `ShadowRealmImportValueTests` covers it. test262: 4 tests of `ShadowRealm/prototype/importValue`.

### Source phase imports, and `import()` from a script (2026-12-30)

`import.source(specifier)` was `import(specifier)`: it evaluated the module and gave its namespace. It now loads the module, without what
the module requests, and rejects with a `SyntaxError`, since no kind of module here has a source object. `import source x from` was not
parsed; it is now the same `SyntaxError` when the importer links, and a `TypeError` where the module cannot be found.
`ImportSourceTests` covers both. test262: 31 tests of `dynamic-import/catch` and `staging/source-phase-imports`.

`JSModuleContext.RunClassicScript` runs a classic script, the modules it imports and the jobs of both on the calling thread, and a new
protected constructor makes a realm for it whose global object is a plain `JSContext`'s. The shell's `--script-host` uses them, and
`--import-base` names the directory its script imports from. test262: 273 tests of `dynamic-import` and `module-code`.

### `for await` and async `yield*` step iterators as the specification does (2026-12-29)

Over an iterable without `@@asyncIterator` both use an async-from-sync iterator (ECMA-262 27.1.6), which was approximated.

| | Was | Is |
|---|---|---|
| jobs of a `for await` step over an array | one fewer at the end, and the value awaited after the result | as specified |
| a rejected value | the iterator was left open | `return()` is called |
| `yield*` in an async generator: a promise as a value, `return()` or `throw()` | given as it was, or not passed on | awaited, and passed on |
| `throw()` where the iterator has none | `TypeError` | closes the iterator, then `TypeError` |

An async generator's `next`, `return` and `@@asyncIterator` are looked up where one is iterated, so that a replaced one is called.
`return()` that closes an async iterator is called with no argument, where it was given `undefined`. `AsyncIterationStep.AwaitsValue` is
gone.

`Array.fromAsync` is an async function as specified. It read its input synchronously: an `await` in an async generator resumed with
`undefined`, a pending promise was stored as it was, and the mapper's result was not awaited. Its promise is now settled in a job, never
at once. `AsyncFromSyncIteratorTests` covers all of it. test262: 117 tests of `Array/fromAsync`, `AsyncFromSyncIteratorPrototype`,
`yield*` and `for await`.

### Text and bytes modules (2026-12-29)

`import t from './f' with { type: 'text' }` gives a file's text, and `type: 'bytes'` a `Uint8Array` over an immutable `ArrayBuffer` of its
bytes, as `default` (the import text and import bytes proposals); both were a `TypeError`. The type decides, not the file's name, and a file
imported with each type is a module for each. A text module's source comes from `JSModuleContext.ReadModuleSourceAsync`, and a bytes
module's from the new `ReadModuleBytesAsync`. A host that overrides the first alone refuses `bytes`, so that nothing reads past it.
`ModuleKind` has `Text` and `Bytes`. test262: ten of the eleven `import-text` and `import-bytes` tests; the other is an `import()` in a
script, for which the test host has no loader. `TextAndBytesModuleTests` covers it.

### An immutable `ArrayBuffer` cannot be written through a typed array (2026-12-29)

`sliceToImmutable` and `transferToImmutable` gave a buffer that a typed array over it could still change.

| Over an immutable buffer | Was | Is |
|---|---|---|
| `a[0] = v`, also out of bounds | wrote | `TypeError` in strict code, ignored in sloppy code |
| `fill`, `set`, `copyWithin`, `reverse`, `sort` | wrote | `TypeError` |
| `Atomics` operations that write | wrote | `TypeError` |
| an element's descriptor | writable, configurable | neither |
| `Object.freeze(a)` | `TypeError` | freezes |

A property that cannot be written may be defined again with an equal BigInt: SameValue compared BigInts by identity, so that
`Reflect.defineProperty(Object.freeze({ p: 5n }), 'p', { value: 5n })` was `false`.

test262: ten tests of `TypedArrayConstructors/internals/{GetOwnProperty,Set}` fail at the pinned revision, which runs them over an
immutable buffer and expects a mutable one's results. The runner skips them. Upstream no longer runs them so, and its versions pass
([known gaps](../docs/compliance/known-gaps.md)). `ImmutableBufferWriteTests` covers it.

### Deferred imports (2026-12-29)

`import defer * as ns from` and `import.defer()` are implemented as the import defer proposal has them. The first was a `SyntaxError`, and
the second evaluated the module at once. The module is loaded and linked with the rest, and evaluated when its namespace is first asked
about a string key or for its keys. A module under it that awaits at its top level is evaluated with the importer. A module that cannot be
evaluated at that moment is a `TypeError`. A deferred namespace is an object of its own, whose `@@toStringTag` is `"Deferred Module"` and
which leaves out an export named `then`. test262: all 229 `import-defer` tests, of which 96 failed. `ImportDeferTests` covers it.

A plain script's `import.defer()` goes to `JSContext.HostImportModule`, which is not told the phase.
`JSPromise.MarkHandled` is new.

`import.defer(specifier, options)` takes the options of `import()`. The engine's packages depend on the shared packages at
`0.1.0-preview.16` for it, whose parser accepts the second argument.

### `ShadowRealm.prototype.evaluate` runs its source as eval code (2026-12-28)

Each call has its own `let`, `const` and classes, so a later call may declare a name again; since the entry on redeclared lexical names
below, it was refused with a `TypeError`. A `var` or function is a property of the realm's global object that can be deleted, and strict
source keeps them to itself. test262: `built-ins/ShadowRealm/prototype/evaluate/globalthis-config-only-properties.js`.
`ShadowRealmEvalCodeTests` covers it.

### Objects with an [[IsHTMLDDA]] slot (2026-12-28)

`JSHtmlDdaFunction` is a function object that `typeof`, a condition and `==` treat as `undefined` and everything else as the object it is
(ECMA-262 B.3.6), as a browser's `document.all` is. A host creates it; no script can. `JSValue.IsHTMLDDA` tells one, and
`IsTypeofUndefined` and `IsTypeofFunction` answer for `typeof`. `IsUndefined` and `IsNullOrUndefined` are false for it, and `IsFunction`
is true. The shell defines `$262.IsHTMLDDA`, and the test262 runner runs the 42 tests that need it, which it had left out.

A proxy's `defineProperty` trap is given `writable`, `enumerable` and `configurable` as booleans, not as the caller wrote them (test262
`staging/sm/Reflect/defineProperty.js`). `HtmlDdaTests` covers both.

### Buffers that a call's own arguments detach or resize (2026-12-28)

The conversion of an argument, a species constructor or the new target's `prototype` getter can detach or shrink the buffer in use.

| Call | Was | Is |
|---|---|---|
| `ArrayBuffer.prototype.slice`, buffer detached meanwhile | an internal `Error` | `TypeError` |
| the same, buffer shrunk meanwhile | an internal `Error` | copies the bytes that are left |
| `ArrayBuffer.prototype.sliceToImmutable`, detached or shrunk below the end | an internal `Error` | `TypeError`, `RangeError` |
| `new DataView`, buffer detached meanwhile | a view, or a `RangeError` | `TypeError` |

`new DataView` checks its offset before it converts its length, and it, `new ArrayBuffer` and `new SharedArrayBuffer` read the new target's
`prototype` once. The shell's `$262.detachArrayBuffer` does nothing on a detached buffer. test262: `built-ins/ArrayBuffer/prototype/`'s
`immutable/return-immutable.js`, `sliceToImmutable/this-becomes-detached.js` and `this-shrinks.js`, and
`built-ins/DataView/custom-proto-access-detaches-buffer.js`. `BufferChangedByArgumentsTests` covers them.

### The error of a construction is of the constructing realm, and steps of `Reflect`, species and `JSON.parse` (2026-12-28)

| Source | Was | Is | test262 path |
|---|---|---|---|
| `new C`, `C` another realm's derived class whose constructor returns `1` or never calls `super` | the other realm's error | this realm's | `built-ins/Function/internals/Construct/derived-*-realm.js` |
| `new other.parseInt(0)` | the other realm's `TypeError` | this realm's | `language/expressions/new/non-ctor-err-realm.js` |
| `Reflect.set({}, "x", 0, undefined)`, `Reflect.get(o, "x", undefined)` | the receiver was the target | the receiver is `undefined` | `staging/sm/Reflect/set.js` |
| `Reflect.construct(F, [], undefined)` | an object | `TypeError` | `staging/sm/Reflect/construct.js` |
| `Reflect.set` on a receiver that has the property | defined with its attributes | defined with the value alone | `staging/sm/Reflect/set.js` |
| `slice` of an array with a trailing hole, or a species constructor's object | `length` not set | set | `staging/sm/Array/species.js` |
| `ArrayBuffer.prototype.slice` with a proxy as species constructor | `TypeError` | used | `staging/sm/ArrayBuffer/slice-species.js` |
| `new Int32Array(buffer, offset)` whose arguments detach `buffer` | `RangeError` or an array | `TypeError` | `staging/sm/TypedArray/constructor-buffer-sequence.js` |
| `JSON.parse(' "s" ', reviver)`'s `context.source` | `' "s" '` | `'"s"'`; and an equal value written by the reviver keeps it | `staging/sm/JSON/parse-with-source.js` |

A class without a constructor runs a superclass of another realm in that realm, and a bound function constructs in the realm of the
code that constructs. `ConstructorRealmTests` and `ReflectAndSpeciesArgumentTests` cover these.

### An object's default prototype is of the new target's realm (2026-12-28)

Where the `prototype` of the new target of a construction is no object, the created object's prototype is the built-in constructor's default
in the realm of the new target (ECMA-262 10.1.14); bound functions and proxies count as their targets (7.3.25). It was the called
constructor's own. With `C` a function whose `prototype` is `null`:

| Source | Was | Is |
|---|---|---|
| `Reflect.construct(Map, [], C)`, `C` of another realm | this realm's `Map.prototype` | the other realm's |
| `Reflect.construct(F, [], C)`, `F` a script's function or class | `F.prototype` | `Object.prototype` of `C`'s realm |
| `new Proxy(C, {})` as a constructor | `TypeError` | accepted |

An array whose `constructor` is another realm's `Array` makes arrays of the running method's realm in `map`, `filter`, `slice`, `splice`
and `concat` (10.4.2.2). test262: the `proto-from-ctor-realm` tests, and `get-fn-realm`'s. `ConstructorRealmTests` covers them.

### The error of a tail call to what cannot be called is of the calling function's realm (2026-12-28)

In script host mode, where a strict function's `return f()` is a proper tail call, a call to a revoked proxy, a proxy whose `apply` trap is
no function or a value that is no function threw the `TypeError` of the realm that had called the function, not the function's own, as the
same call outside tail position did. test262: `built-ins/Proxy/revocable/tco-fn-realm.js`. `TailCallRealmTests` covers it.

### A script may not redeclare an earlier script's `let`, `const` or class (2026-12-28)

ECMA-262 16.1.7 refuses a script that declares a name an earlier script of the same realm declared with `let`, `const` or `class`, before
the script declares anything. For `let x;` in an earlier script:

| Later script | Was | Is | test262 path |
|---|---|---|---|
| `var a; let x;`, or `const x` or `class x` | accepted | `SyntaxError`, `a` undeclared | `language/global-code/script-decl-lex-lex.js` |
| `var a; var x;` | `SyntaxError`, `a` declared | `SyntaxError`, `a` undeclared | `language/global-code/script-decl-var-collision.js` |
| `var a; function x() {}` | `SyntaxError`, `a` declared; `TypeError` for an earlier `const` | `SyntaxError`, `a` undeclared | `language/global-code/script-decl-var-collision.js` |

A host that evaluates one script with a top-level `let`, `const` or class twice in one context is refused the second time, the shell's
prompt included. `var` and functions may be redeclared, and eval code's `let`, `const` and classes stay its own.

A sloppy block's function is no such declaration (B.3.2.2 and B.3.2.3): after `let x = 5;`, the script `{ function x() {} } x;`, or eval
code of it at the global level, threw a `SyntaxError`. It gives `5`, and the function is the block's alone.
A direct eval's block function leaves its caller's `let`, `const` or class alone too: `let a = 5; eval('{ function a() {} } a')` gave
the function, or `undefined` in a function's code, and gives `5`; `a = 6` in the eval code was lost.
In eval code the name of the caller's `catch` parameter means the parameter also where the parameter is a pattern's or the clause is
outside any function: `try { throw 5; } catch (a) { eval('{ function a() {} } typeof a'); }` gave `"function"` and gives `"number"`,
and `catch ([a]) { eval('var a = 6'); }` sets the parameter, not the `var` the eval declares (B.3.4).
`GlobalBindingEarlyChecksTests` covers both.

### Restricted global names and strict assignments to unresolvable names (2026-12-28)

Two checks of ECMA-262 were missing:

| Source | Was | Is | test262 path |
|---|---|---|---|
| `let undefined;` in a script | accepted | `SyntaxError` | `language/global-code/decl-lex-restricted-global.js` |
| `var x;` in one script, `let x;` in a later one of the same realm | accepted | `SyntaxError` | `language/global-code/script-decl-lex-var.js` |
| `"use strict"; x = (globalThis.x = 5);`, `x` unresolvable before | `5` | `ReferenceError` | `language/identifier-resolution/assign-to-global-undefined.js` |
| `"use strict"; [x = (globalThis.x = 5)] = [];`, `x` unresolvable before | `5` | `ReferenceError` | none |

A script's `let`, `const` or class may not take the name of a non-configurable property of the global object (16.1.7); the script is
refused before it declares anything. A strict `=` resolves its target before its right side runs (13.15.2), and throws after it; so does a
name in a strict assignment pattern, before its value is read, its iterator stepped or its default run (13.15.5). Eval code, modules
and functions keep their own `undefined`, and sloppy assignment is unchanged. `GlobalBindingEarlyChecksTests` covers both.

### The shared libraries are a submodule (2026-12-28)

`Broiler.ECMAScript/`, the conformance vectors and their generators moved to the repository
[Broiler.ECMAScript](https://github.com/Broiler-Platform/Broiler.ECMAScript), which this one builds as a submodule. No package,
API or result changes. The engine's packages depend on the shared packages at `0.1.0-preview.15`, whose code is
`0.1.0-preview.14`'s. A path under `Broiler.ECMAScript/`, `conformance/` or `scripts/conformance/` in the entries below is a
path in that repository.

### A copy of an object has the properties an embedder supplies (2026-12-24)

A class derived from `JSObject` can supply properties that are not in the object's property storage, by overriding `GetAllKeys`,
`GetOwnPropertyDescriptor` and `GetValue`; Broiler.JSeal's exotic objects do, `localStorage` among them. `Object.keys`, `Object.assign` and
`for-in` saw such properties. Object spread, object rest and `JSON.stringify` read the storage and did not. A class now tells them with
`protected override bool UseObservableSpreadCopy => true`, which only the engine's own assemblies could override. For an object `o` that
supplies `a`:

| Source | Was | Is, with the override |
|---|---|---|
| `JSON.stringify(o)` | `"{}"` | `"{\"a\":\"1\"}"` |
| `({ ...o }).a` | `undefined` | `"1"` |
| `(({ ...rest }) => rest.a)(o)` | `undefined` | `"1"` |

Spread and rest of a String object lost its symbol properties, which CopyDataProperties copies (ECMA-262 7.3.25): with `s = Symbol()`,
`w = new String("ab")` and `w[s] = 1`, `({ ...w })[s]` was `undefined` and is `1`. `EmbedderSuppliedPropertiesTests` covers both.
### A class's superclass expression is strict mode code (2026-12-27)

ECMA-262 11.2.2 makes every part of a class strict. In a sloppy function a store or a `delete` that fails inside the
expression after `extends` was silent; it throws a `TypeError`, as it already did in a computed key.

| Source, in a sloppy function | Was | Is |
| --- | --- | --- |
| `class A extends (Object.freeze({ a: 1 }).a = 2, Object) { }` | no error | `TypeError` |
| `class A extends (delete Object.prototype, Object) { }` | no error | `TypeError` |

The same holds where the expression, or a computed key, itself holds a `yield` or an `await`, which was silent in both places.

## 0.1.0-preview.11 (2026-12-27)

Published by `Publish`, run 52150684309, from `b604d9f1`. It depends on the shared packages `Broiler.ECMAScript.*` at
`0.1.0-preview.14` and on `Broiler.Regex` at `0.1.0-preview.6`.

*(Added 2026-12-27: this and the two older version headings. Until then every entry stood under "Unreleased". The entries are
divided by the file as each version's tag holds it.)*

### A positive currency amount has no minus sign (2026-12-27)

`Intl.NumberFormat` wrote a minus sign before every currency amount without a sign of its own, positive or zero, in the
locales whose CLDR pattern states a minus sign: `ar`, `de-CH`, `he`, `nb`, `nl` and `no`, with the locales that take their
data from them. It has done so since the shared Intl library (SJL-9.5). Negative amounts were right. No published version of the
engine had the defect: `0.1.0-preview.10` is older than that change, and this version has the correction.

| Source | Was | Is |
|---|---|---|
| `new Intl.NumberFormat("nl", {style: "currency", currency: "EUR"}).format(5)` | `€ -5,00` | `€ 5,00` |
| the same with `signDisplay: "always"` | `+€ 5,00` | `€ +5,00` |
| the same, `formatRange(3, 5)` | `€ -3,00-5,00` | `€ 3,00-5,00` |

Each answer is now the reference's (ICU 78.3). The shared vectors asked these locales for negative amounts alone, so no run
showed it.

### Arabic and Hebrew unit words, and currencies in a locale's own digits (2026-12-27)

Two corrections of the shared Intl library. Each answer is now the reference's (ICU 78.3).

| Source | Was | Is |
|---|---|---|
| `new Intl.NumberFormat("ar", {style: "unit", unit: "hour", unitDisplay: "long"}).format(1)` | `"1"` | `"ساعة"` |
| `new Intl.DurationFormat("he", {style: "long"}).format({minutes: 2})` | `"2"` | `"שתי דקות"` |
| `new Intl.NumberFormat("fa", {style: "currency", currency: "EUR"}).format(5)` | `€`, a no-break space, `۵٫۰۰` | `€۵٫۰۰` |

The first two are rows N5d and U15, the third row N3c, which also moves `ar-EG` and a locale with `-u-nu-arab`. Of the
"Answers that still differ from the corpus's expectation" below, the 11 vectors of these rows but `en-150`'s and `en-DK`'s
and row U14's now match.

### The raw text of a tagged template keeps its braces (2026-12-27)

The raw text of a piece is everything between its delimiters (ECMA-262 12.9.6.2, TRV). Where it began with `}`, every leading `}` was lost:

| Source | Was | Is |
|---|---|---|
| `` String.raw`}a` `` | `"a"` | `"}a"` |
| `` String.raw`${1}}}x` `` | `"1x"` | `"1}}x"` |

The cooked text was right, and so are untagged templates. Vectors `syntax/lexical/templates/0015` and `0016`, row T28; no test262 path covers it.

### `split` with a regular expression that has no `Symbol.split` (2026-12-24)

`String.prototype.split` splits at the separator's text where the separator has no `Symbol.split` method (ECMA-262 22.1.3.23). Where a `RegExp`'s was
`undefined` or `null`, it still split at the expression's matches: with `delete RegExp.prototype[Symbol.split]`, `"bab".split(/a/)` was `["b", "b"]`
and is `["bab"]`, and `"x/a/y".split(/a/)` is `["x", "y"]`. The public `JSRegExp.Split` is unchanged. No test262 path covers this. It is the second half of row
M28 of Broiler.VM's correspondence for regular expressions.

### A function declared in an arrow function's body stays in it (2026-12-23)

A function declared at the top of an arrow function's body is a variable of the arrow alone (ECMA-262 10.2.11). In sloppy code it was also stored
outside the arrow, in the function around it or, at a script's top level, in a global:

| Source | Was | Is |
|---|---|---|
| `function f() { return 1 } (() => { function f() { return 2 } })(); f()` | `2` | `1` |
| `(function (x) { (() => { function x() {} })(); return x })(1)` | the function | `1` |
| `(() => { function f() {} })(); "f" in globalThis` | `true` | `false` |
| `(function () { (() => { function arguments() {} })(); return typeof arguments })()` | `"function"` | `"object"` |

An arrow in strict code, a generator or async function declaration, and an ordinary function's body were right.
test262: `test/staging/sm/eval/redeclared-arguments-in-param-expression-eval.js`. `ArrowFunctionDeclarationTests` covers it.

### Early errors and variables from the shared semantic model (merged 2026-12-18 to 2026-12-22; entry written 2026-12-24, milestone SJL-15.5)

The compiler parses through the shared syntax library and takes its early errors and its variables from the library's semantic model. These answers
moved with it, each to the specification's:

| Source | Was | Is |
|---|---|---|
| `for (this in {}) {}`, `for ((this) of []) {}` (row EE0054) | runs | a `SyntaxError` |
| `class C { static { arguments; } }` (row EE0138) | runs | a `SyntaxError` |
| `eval('({ m() { super(); } });')`, `eval('function f() { super.x; }')`, and `super` in any function of eval code that may not hold it | runs | a `SyntaxError` |
| `eval("let x; eval('var x;')")` (row EA0007) | runs | a `SyntaxError` |
| `async function f(a, a) {}`, `function* g(a, a) {}` in sloppy code | a `SyntaxError` | runs |
| `function f() { var x = 1; (() => eval('var x = 2'))(); return x; } f()` (row FF5) | `2` | `1` |
| `function f(a, b = function () { return a; }) { var a = 2; return a + ',' + b(); } f(1)` (row FF4) | `2,2` | `2,1` |
| `export default class { static f = this.name }`, the field's value (row NE1) | `""` | `"default"` |

`super` is also found wherever an object literal's method names it, so `async method() { var x = await super.method(); }` works. The messages of many syntax errors changed.
test262: `test/language/statements/for-in/head-lhs-cover-non-asnmt-trgt.js`, `test/language/statements/for-in/head-lhs-non-asnmt-trgt.js`,
`test/language/statements/for-of/head-lhs-cover-non-asnmt-trgt.js`, `test/language/statements/for-of/head-lhs-non-asnmt-trgt.js`,
`test/language/statements/class/static-init-invalid-arguments.js`, `test/language/expressions/class/elements/class-name-static-initializer-default-export.js`,
`test/language/expressions/object/method-definition/async-super-call-body.js`. The vectors are the 34 that
`docs/evidence/sjl-15-001/comparison-2/part-e/listing.tsv` lists.

### An arrow's own `arguments` in a direct eval (2026-12-23)

`{ function arguments() {} }` in the sloppy body of an arrow gives the arrow a variable of that name once the block runs (ECMA-262
B.3.2.1). A direct eval in an arrow inside it did not see that variable and found the enclosing function's `arguments` object:
`(function () { return (() => { { function arguments() {} } return (() => eval("typeof arguments"))() })() })()` was
`"object"` and is `"function"`. Writes, updates and `delete` in the eval go to it too. The answers were right until the fixes to
names in eval code of 2026-12-20, but for an arrow that had returned. No test262 path covers this.

### A direct eval in a class field or a computed key is strict (2026-12-23)

All parts of a class are strict mode code (ECMA-262 11.2.2). A direct eval in a field's initializer, or in a computed key, ran its code as
sloppy code where the code around the class was sloppy:

| Code | Was | Is |
|---|---|---|
| `class A { v = (eval("var x = 7"), typeof x) }`, `new A().v` | `"number"` | `"undefined"` |
| `class A { v = eval("undeclared = 1") }`, `new A()` | a global is made | a `ReferenceError` |
| `class A { v = eval("with ({}) {}") }`, `new A()` | runs | a `SyntaxError` |

In a method, a static block and an arrow in a field it was strict. The same holds for a name used there without an eval:
`class A { [undeclared = 1] = 1 }` made a global and throws a `ReferenceError` now, and so does a name whose `with` object loses the
property while it is looked up. No test262 path covers these.

### Two threads can call `Eval` on one context (2026-12-23)

`JSContext.Eval` changed the context's record of running code before it took the context's execution lock, so two threads that called
it at one moment could damage the record, and one of them threw an `ArgumentOutOfRangeException`. It now changes it under the lock.
The calls still take turns.

### `FastCompiler` is no visitor of the old syntax tree (2026-12-23)

**Breaking.** `Broiler.JavaScript.Compiler.FastCompiler` no longer derives from `Broiler.JavaScript.Ast.AstMapVisitor<BExpression>`:
the compiler lowers the shared library's tree, and never visits a node of `Broiler.JavaScript.Ast`. Its 46 protected `Visit*`
overrides go, with `VisitArguments`, a protected `VisitCallExpression`, the inherited `Visit` and `Debug`, and the public
`ToNativeExpression(AstExpression)`. A class derived from it to change how a construct is compiled no longer compiles; there is no
replacement. The constructors, `Method`, `LoopScope`, `IsStrictMode` and the `KeyOfName` members stay. What code compiles to is
unchanged.

The compiler no longer builds the old tree at all, so a compile takes less time and memory. `FastParser` still gives that tree to
its callers. `FastFunctionScope` and `FreeNameScan` are obsolete and are removed in version 1.0.0.
`FreeNameScan` answers from the shared library's semantic model: `this` is in none of its sets any more, and a name in a nested
pattern's default or key is.

The environment variable `BROILER_JS_SHARED_JOIN`, which chose between the two trees for a diagnosis, means nothing any more.

### A `with` object is not seen by the functions called inside it (2026-12-23)

A function's names are looked up where it is written, not where it is called (ECMA-262 9.1, 10.2). In a context without
`JSContextOptions.ScriptHostMode`, which is off by default, a function called from inside a `with` found the object's
properties where it named a global: read, written, deleted, called and under `typeof`, in strict functions and class methods too.
A function made inside a `with` also kept the `with` objects of its maker's caller.

| Source | Was | Is |
|---|---|---|
| `var f = () => typeof String; with ({ String: 1 }) f()` | `number` | `function` |
| `var x = 1, o = { x: 2 }, f = () => { x = 3 }; with (o) f(); [x, o.x].join()` | `1,3` | `3,2` |

No test262 path covers it: the shell that runs test262 sets the option. `WithObjectAndCalledFunctionTests` does.

### A logical assignment that does not assign stores nothing (2026-12-23)

`||=`, `&&=` and `??=` on a global, or on a name a `with` object holds, stored the value they had read where they should store
nothing (ECMA-262 13.15.2). A setter ran, and in strict code a read-only global threw a `TypeError`.

| Source | Was | Is |
|---|---|---|
| `Object.defineProperty(globalThis, 'ro', { value: 1 }); (function () { 'use strict'; return ro \|\|= 2 })()` | a `TypeError` | `1` |
| `with ({ get x() { return 1 }, set x(v) { ran = true } }) x \|\|= 2` | ran the setter | does not |

No test262 path covers these; `LogicalAssignmentStoreTests` does.

### A variable of eval code that `delete` removed (2026-12-22)

A variable that sloppy eval code declares in a function can be deleted (ECMA-262 19.2.1.3), and the eval code's own references then
mean the name outside it. They kept to the removed variable: `eval("var f = 1; delete f; typeof f")` threw a `ReferenceError` and
gives `undefined`, a variable of an enclosing function was not found, and a store was lost. No test262 path covers it;
`EvalVariableRemovedByDeleteTests` does.

### `arguments` in a direct eval among a function's parameters (2026-12-22)

A direct eval in a parameter's default, or in a pattern among the parameters, now sees the function's `arguments` object (ECMA-262
10.2.11). `(function (a, b = eval('arguments[0]')) { return b })(3)` threw a `ReferenceError` and gives `3`, and `typeof arguments`
there was `undefined`. No test262 path covers it; `ParameterEvalArgumentsTests` does.

### The name a logical assignment gives a function (2026-12-22)

`??=`, `||=` and `&&=` name the function they store only where the right side is an anonymous function definition and the target
is an unparenthesised name (ECMA-262 13.15.2). They named any unnamed function after the variable: `x ??= (0, () => {})` gave a
function named `x`, and gives one with the empty name. A parenthesised target was right but beside a direct eval. No test262
path covers it; `LogicalAssignmentNameTests` does.

### `import()` in eval code (2026-12-22)

A module that eval code's `import()` is the first to load now loads (ECMA-262 13.3.10). It was compiled as eval code, because
the eval was still running, and the promise was rejected with a `SyntaxError`, "Cannot use import or export outside a module".
Direct, indirect and strict eval code did so, and a `Function` called in it. test262's
`language/expressions/dynamic-import/usage-from-eval.js` has the form, but runs in the script host, which has no module loader;
`ImportFromEvalCodeTests` covers it.

### The name of a function written with an escape (2026-12-22)

A function whose name holds a Unicode escape now has that name (ECMA-262 15.2.4, 12.7.1.2). It had the first characters of the
script, as many as the name has: `function \u0061b() {} ab.name` gave `fu` and gives `ab`. It was so for declarations and
expressions, plain, generator and async, in scripts, modules and eval code. No test262 path covers it; `EscapedFunctionNameTests`
does.
### A direct eval in a loop's test or update sees the running iteration (2026-12-22)

In a `for` loop whose head declares `let` variables, a direct eval in the update now reads and writes the variables of the
running iteration (ECMA-262 14.7.4.3 and 14.7.4.4). It had the loop's first ones, so what it wrote was lost and the loop could
run for ever. Nothing in the test or the update sees what the loop's body declares any more: a direct eval did, and so did a
name in a declarator, a pattern's default or a `switch` case of a function there. With `var a = [], n = 3`:

| Source | Was | Is |
|---|---|---|
| `for (let i = 0; i < 3; eval('i++')) a.push(i)` | never ended | `0,1,2` |
| `for (let i = 0; i < 4; i += eval('i + 1')) a.push(i)` | `0,1,2,3` | `0,1,3` |
| `for (let i = 0; eval('i < n'); i++) { const n = 7; a.push(i) }` | a `ReferenceError` | `0,1,2` |
| `for (let i = 0; (() => { var q = n; return i < q })(); i++) { const n = 7; a.push(i) }` | a `ReferenceError` | `0,1,2` |

No test262 path covers these; `LoopHeadEvalTests` does.

### A number is read before a later operand changes it (2026-12-22)

In a function, an operator whose left side is a variable the compiler keeps as a raw number now uses the value the variable had
when it was read (ECMA-262 13.15.4). It used the value a later operand of the same expression had written since, whether by an
assignment, a call, a getter or a `valueOf`. It is so for every numeric operator. In a function, with `var x = 1` and
`f = () => { x = 5; return 1 }`:

| Source | Was | Is |
|---|---|---|
| `x + (x = 5)` | `10` | `6` |
| `x + x++` | `3` | `2` |
| `x * 10 + f()` | `51` | `11` |
| `x + { get p() { return f() } }.p` | `6` | `2` |

No test262 path covers these; `NumericOperandOrderTests` does.

### The scope of a CommonJS module (2026-12-22)

A CommonJS module is now compiled as the body of a function of `exports`, `require`, `module`, `__filename` and `__dirname`, as
node compiles it, so what it declares at its top level is its own. It was compiled as a script: its `var`s and functions were
properties of the global object and its `let`s, `const`s and classes global names, which every such module shared. With `c.cjs` and
`e.cjs` each `var v = 5; exports.s = () => v;`, the second with `6`:

| Source | Was | Is |
|---|---|---|
| `[c.s(), e.s(), typeof globalThis.v].join()` | `6,6,number` | `5,6,undefined` |
| `eval('var q = 1')` in a module, then `typeof globalThis.q` | `number` | `undefined` |
| `arguments.length` in a module | `6` | `5` |
| `return;` at a module's top level | a `SyntaxError` | ends the module |
| `new.target` at a module's top level | a `SyntaxError` | `undefined` |
| `let require` in a module | declared it | a `SyntaxError` |

A module that relied on another's `var` now has to `require` it, or read a property set on `globalThis`. A module that eval code's
`require` is the first to load is no longer compiled as eval code. In a stack trace the frame of a module's top level is named
`inline`, not `native`; its positions are the same. The specification has no CommonJS; `CommonJsScopeTests` covers these.

### The names in a field initializer beside a written constructor (2026-12-21)

A field initializer of a class with a written constructor now resolves its names in the class's scope (ECMA-262 15.7.10), as
one of a class without a constructor did. It found the constructor's parameters and variables: in a base class, which installs
its fields before it binds its parameters, as `undefined` or in their temporal dead zone; in a derived class, with their values,
and also those of a block or an arrow around the `super()` that installs the fields. An initializer that names a binding of the
constructor, or holds a direct eval, now runs in a function of its own made in the class's scope; every other initializer is
still compiled into the constructor. With `var a = 'outer'` and `class B {}`:

| Source | Was | Is |
|---|---|---|
| `new (class { x = a; constructor(a) {} })('arg').x` | `undefined` | `outer` |
| `new (class { x = a; constructor(a = 1) {} })().x` | a `ReferenceError` | `outer` |
| `new (class extends B { x = a; constructor(a) { super() } })('arg').x` | `arg` | `outer` |
| `new (class extends B { x = a; constructor() { (a => super())('v') } })().x` | `v` | `outer` |
| `[new (class extends B { x = (a = 'w'); constructor(a) { super(); this.c = a } })('arg').c, a].join()` | `w,outer` | `arg,w` |

No test262 path covers these; `ClassFieldInitializerScopeTests` does.

### A derived class's fields installed by the `super()` that binds `this` (2026-12-20)

A derived class's fields and private methods are now installed by the `super(...)` call that binds `this`, right after the
binding and before anything after the call runs (ECMA-262 13.3.7.1, step 11), wherever that call stands: in the constructor,
in an arrow in it, in a direct eval or in an arrow in eval code. A `super()` in an arrow installed none of them; after one in a
direct eval they were installed only once the constructor's body had run; a second `super()` in the constructor's code, in
another branch, installed none; private methods and accessors of a class without fields were installed after the body even
beside a plain `super()`; and an `eval('super()')` after a `super()` threw a `TypeError` instead of the `ReferenceError` of a
second binding. With `class B {}`:

| Source | Was | Is |
|---|---|---|
| `class N extends B { x = 1; constructor() { (() => super())(); } }`, then `JSON.stringify(new N())` | `{}` | `{"x":1}` |
| `class N extends B { x = 1; constructor() { eval('super()'); this.y = this.x } }`, then `new N().y` | `undefined` | `1` |
| `class N extends B { x = 1; constructor(c) { if (c) super(); else super(); } }`, then `JSON.stringify(new N(false))` | `{}` | `{"x":1}` |
| `class N extends B { #m() { return 3 } static g(o) { return o.#m() } constructor() { super(); this.y = N.g(this) } }`, then `new N().y` | `TypeError` | `3` |
| `class N extends B { x = 1; constructor() { super(); eval('super()') } }`, then `new N()` | `TypeError` | `ReferenceError` |

A derived constructor that holds a direct eval gets, once per class evaluation, a function that installs them, which the
eval's `super()` calls. No test262 path covers these; `DerivedClassFieldsAtSuperCallTests` does.

### `new.target` in a field initializer beside a written constructor (2026-12-20)

`new.target` in a field initializer is now `undefined` also where the class has a written constructor, and in a static field
initializer inside a function (ECMA-262 7.3.34, 15.7.10): an initializer is a method of its own, called without one. It read the
`new.target` of the constructor that ran it, or of the function around the class. The same holds for an arrow in the initializer
and for a direct eval there. The constructor's own `new.target`, and the one its `super(...)` passes on, are unchanged. With
`class B { constructor() { this.p = new.target } }`:

| Source | Was | Is |
|---|---|---|
| `new (class { constructor() {} x = new.target })().x` | the class | `undefined` |
| `new (class extends Array { constructor() { super() } x = new.target })().x` | the class | `undefined` |
| `new (class { constructor() {} x = () => new.target })().x()` | the class | `undefined` |
| `new (class { constructor() {} #x = eval('new.target'); get() { return this.#x } })().get()` | the class | `undefined` |
| `new (function F() { this.r = (class { static x = new.target }).x })().r` | `F` | `undefined` |
| `class D extends B { constructor() { super() } x = new.target }`, then `new D().p === D` | `true` | `true` |

No test262 path covers these; `ClassFieldInitializerNewTargetTests` does.

### What code called by a running direct eval sees of the variables around the eval (2026-12-20)

Code that a direct eval calls while the eval code still runs no longer sees the variables around the eval call where it is
written elsewhere (ECMA-262 9.1, 19.2.1.1, 10.2.3). They were put among the global variables, some as properties of the global
object, for as long as the eval ran, so everything that ran then read, wrote and deleted them by name. With `look` a function
outside the one that runs the eval, whose `x` is `1`:

| Source | Was | Is |
|---|---|---|
| `eval('look()')`, `look` being `() => typeof x` | `number` | `undefined` |
| `eval('look()')`, `look` being `() => { x++ }`, with a global `x` of `100` | both are `101` | the global one is `101`, the other `1` |
| `eval('new Function("return typeof x")()')` | `number` | `undefined` |
| `eval('(0, eval)("(function () { return typeof x })")')()` | `number` | `undefined` |
| `eval('"x" in globalThis')` | `true` | `false` |

The same holds for an accessor, a callback, a class or a generator in the place of `look`, for an eval in strict code, in a
`catch` block and in a block of a script, and for code called in the body of a `with` statement, with an eval or without one:
`(function () { var x = 1; with ({}) { return look() } })()` is `undefined`. A `with` statement put the variables around it
among the global variables the same way. A script that a host function evaluates while eval code runs (`$262.evalScript`) is
global code too: it neither sees the variables nor declares into them. `{ let x = 3; eval('(() => delete x)()') }` answers
`false` and keeps the variable; it answered `true`.

A function that sloppy eval code declares in the global environment is the global object's property for the eval code too:
`eval('function f() {} f = 4; eval("f")')` is `4`, not the function. Eval code that runs in that environment and declares a
function under the name of a catch parameter around the call leaves the parameter as it is.

A function that eval code declares under the name of a catch parameter around the call is now the calling function's own
variable also where that function declares the name itself (B.3.4):
`(function () { var x = 9; try { throw 1 } catch (x) { eval('function x() {}'); return typeof x } })()` is `number`, not
`function`. No test262 path covers these; `EvalRunningCalleeTests` does.

### A step of a generator that sends no value (2026-12-20)

A `yield` a generator is resumed at without a value is now `undefined` (ECMA-262 7.4.6, 27.5.1.2, 27.5.3.3). It was the value an
earlier `next(v)` had sent, or the completion value of an earlier `yield*`. This holds for `next()` without an argument and for
everything that iterates a generator: spread, `for`-`of`, array patterns, built-ins such as `Array.from`, and asynchronous code that
iterates a sync generator. Async generators were right already. With
`g = (function* () { yield 1; r = yield 2; })()`, and `g.next(); g.next(7)` called before:

| Program | `r` was | `r` is |
|---|---|---|
| `g.next()`, `[...g]`, `for (var z of g);`, `var [a, b] = g` | `7` | `undefined` |
| `for await (var z of g);`, `await Array.fromAsync(g)` | `7` | `undefined` |

The public field `ClrGeneratorV2.LastValue`, which held the stale value, is removed. No test262 path covers it;
`GeneratorOmittedSentValueTests` does.

### Which functions see the variables of a direct eval's caller (2026-12-20)

The variables of the function that ran a direct eval are in scope for the functions the eval code creates, and only for those
(ECMA-262 9.1, 19.2.1.1, 10.2.3). With `var b = 5` in that function, which has returned, no global `b`, and
`function look() { return typeof b; }` outside it:

| Created by the eval, then run | Was | Is |
|---|---|---|
| `class { x = b }`, `class { constructor() { this.x = b; } }` | a `ReferenceError` from `new` | `x` is `5` |
| `function () { return look(); }`, and a generator or async function that does so | `number` | `undefined` |
| `function () { return (0, eval)('typeof b'); }` | `number` | `undefined` |
| `function () { return Function('return typeof b')(); }` | `number` | `undefined` |
| `Function('return typeof b')`, and the generator and async function constructors | `number` | `undefined` |

The same holds for an accessor, a callback, a class or a generator in the place of `look`. A class now keeps what its written
constructor closes over, the object of a `with` around it included. A function that a `Function` constructor makes in direct
eval code no longer reaches the private names around the eval either.

A `toJSON` method is now run as any call is: a sloppy one on `BigInt.prototype` gets an object as `this`, not the BigInt
(ECMA-262 25.5.2.2, 10.2.1.2).

No test262 path covers these; `EvalCallerVariablesTests` does.

### A generator or async function that direct eval code creates (2026-12-20)

A generator, an async function, an async generator and a method of those kinds that direct eval code creates now close over the
variables of the function that ran the eval, as an ordinary function there does (ECMA-262 19.2.1.1, 27.5.3). They read and
write them at every step, also after that function has returned. With `var b = 5` in the function:

| Created by the eval, then called | Was | Is |
|---|---|---|
| `eval('(function* () { yield b; })')` | a `ReferenceError` from `next()` | yields `5` |
| `eval('(async function () { return b; })')`, `eval('(async () => b)')` | rejected with a `ReferenceError` | fulfilled with `5` |
| `eval('(async function* () { yield b; })')` | `next()` rejected with a `ReferenceError` | yields `5` |
| `eval('({ *m() { yield b++; yield b; } })')` | a `ReferenceError` from `next()` | yields `5`, then `6` |

As for an ordinary function, a property of the global object with the variable's name is still found first. No test262 path
covers it; `EvalGeneratorCaptureTests` does.

### A derived class with fields and no constructor, constructed in a constructor (2026-12-20)

The `super(...)` of a derived class that has fields and no written constructor now passes on the class's own `new.target`
(ECMA-262 15.7.14, step 14). Where the class was constructed by code in another constructor it passed on that constructor's, so
the object got the wrong prototype. With `class B { constructor() { this.p = new.target } }` and
`class D extends B { x = 1 }`:

| Source | Was | Is |
|---|---|---|
| `new (function () { this.r = new D() instanceof D })().r` | `false` | `true` |
| `new (function () { this.r = new D().p === D })().r` | `false` | `true` |

No test262 path covers these; `ClassFieldInitializerNewTargetTests` does.

### `new` in a field initializer of a class without a constructor (2026-12-20)

A field initializer of a class that has no written constructor no longer passes the class's own `new.target` on to the first
thing it constructs or calls (ECMA-262 7.3.34, 13.3.12.1). That object got the outer class's prototype. With
`class L { get t() { return 1 } }`, `class N { constructor() { this.n = new.target === N } }` and
`function f() { return typeof new.target }`:

| Source | Was | Is |
|---|---|---|
| `new (class { x = new L().t })().x` | `undefined` | `1` |
| `new (class { x = new N().n })().x` | `false` | `true` |
| `new (class { x = f() })().x` | `function` | `undefined` |
| `new (function () { this.r = new (class { x = typeof new.target })().x })().r` | `function` | `undefined` |
| `class A { x = new A() }`, then `new A()` | a stack overflow that ended the process | a `RangeError` |

The fourth row read the `new.target` of the constructor that created the object; elsewhere `new.target` in an initializer was
`undefined` already. No test262 path covers these; `ClassFieldInitializerNewTargetTests` does.

### A function expression's own name in generators and async functions (2026-12-20)

A named function expression evaluated in a generator, an async function or an async generator can now refer to itself by its name
(ECMA-262 15.2.5). Any use of the name threw "Object reference not set to an instance of an object.", a `ReferenceError` to the
program, with or without a suspension in the surrounding body. The function was created before the variable that holds its name, and
so closed over nothing. Named generator and async function expressions failed the same way where they are strict code. Expressions in
ordinary functions, and named class expressions, were right already.

| Program | Was | Is |
|---|---|---|
| `(function* () { let f = function me() { return me ? 1 : 0; }; return f(); })().next().value` | ReferenceError | `1` |
| `return [3].map(function me(n) { return n ? n + me(n - 1) : 0; })[0]` in an async function | ReferenceError | `6` |

### `break` and `continue` beside a suspension in generators and async functions (2026-12-20)

A `break` or `continue` that runs a `finally` block, or the engine's own per-iteration work, in a generator or an async function no
longer fails with "Common Language Runtime detected an invalid program". Two shapes failed: a jump under an `if` that leaves two or
more such blocks holding a `yield` or an `await`, which a labelled jump out of an inner `for (let …)` loop is, and in an async
function a jump under an `if`, or a loop test, that itself holds an `await`. Both now run as ECMA-262 14.7.4.3 and 14.15.3 say:

| Program | Was | Is |
|---|---|---|
| `o: for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { yield 0; if (j == 1) continue o; } }` in a generator | invalid program | runs |
| `o: for (var i = 0; i < 3; i++) { try { try { yield 0; if (i == 1) break o; } finally { f(); } } finally { g(); } }` in a generator | invalid program | runs |
| `for (let i = 0; await 5, i < 3; i++) {}` in an async function | invalid program | runs |
| `while (true) { if (await f()) break; }` in an async function | invalid program | runs |

### The iterator of an array spread in an array literal (2026-12-20)

A spread of an array in an array literal now uses the array's iterator (ECMA-262 13.2.4.1), as a spread argument,
destructuring and `for`-`of` did already. It copied the elements whatever the iterator was, and up to the length the array had
at the start. An array whose iterator is the built-in one is still copied directly.

| Source | Was | Is |
|---|---|---|
| `[...a]`, where `a = [5, 6]` and `a[Symbol.iterator]` is a generator that yields `1` | `[5, 6]` | `[1]` |
| `[...a]`, where `a[Symbol.iterator]` is `null`, or `Array.prototype[Symbol.iterator]` is deleted | the elements | a `TypeError` |
| `[...a]`, where `%ArrayIteratorPrototype%.next` is replaced | the elements | what the replacement gives |
| `[...a]`, where a getter among the elements appends to `a` | without the appended element | with it |

`ArrayLiteralSpreadIteratorTests` covers it.

### The order in which a spread is iterated (2026-12-20)

A spread argument is now iterated where it stands (ECMA-262 13.3.8.1), in every call, `new` and `super(...)`. It was iterated
after the last argument had been evaluated. In generators and async functions the same holds for an array literal in which a
later element suspends (ECMA-262 13.2.4.1). With `it` an iterable and `g` a function:

| Source | Was | Is |
|---|---|---|
| `f(...it, g())`, `new C(...it, g())` | runs `g`, then iterates `it` | iterates `it`, then runs `g` |
| `f(...1, g())` | runs `g`, then throws the `TypeError` | throws the `TypeError` |
| `(a => Math.max(...a, a.push(9)))([1, 2])` | `9` | `3` |
| `f(...it, yield)`, `[...it, yield]`, in a generator | yields, then iterates `it` | iterates `it`, then yields |

Two results beside it change as well. The spread value's `length` is no longer read. In a generator or async function, an
object literal's spread is copied, and a template's substitution converted to a string, before a later part of the literal
suspends: `({ ...o, a: yield })` and `` `${o}${yield}` `` ran the getters and the `toString` of `o` after the `yield`.

`SpreadArgumentOrderTests` covers it.

### The value of an array pattern inside a larger expression (2026-12-20)

An array destructuring assignment, also a nested one or one in an object pattern, can now stand anywhere in an expression:
as an argument, a receiver, an element or property of a literal, an operand, a template's substitution, the right side of an
assignment to a property, a parameter's default, and under a `with`. The function that held it did not run at all: the
pattern closes its iterator in a try statement, which .NET does not enter while operands wait on the evaluation stack.

| Source | Was | Is |
|---|---|---|
| `(function () { var x; return String([x] = [5]) })()` | an `Error` with an `InvalidProgramException` | `5` |
| `(function () { var x; return ([x] = [5]).length })()` | the same | `1` |
| `(function (x, a = ([x] = [1])) { return x })()` | the same | `1` |

In generators and async functions two further results change, with or without a pattern in the expression. What stands before
such a pattern, or before a `yield` or an `await`, now runs before it (ECMA-262 13.15.2 to 13.15.5), and keeps the value it
had then:

| Source, in a generator, with `x = 2` | Was | Is |
|---|---|---|
| `f(g(), [x] = [1])` | runs the pattern, then `g` | runs `g`, then the pattern |
| `g() + (yield)` | yields, then runs `g` | runs `g`, then yields |
| `g()[h()] = yield` | yields, then runs `g` and `h` | runs `g` and `h`, then yields |
| `x + (yield (x = 4))`, resumed with `4` | `8` | `6` |

`ArrayPatternValueTests` covers it.

### Assignment as the first use of `arguments` (2026-12-20)

An assignment to `arguments` now writes the function's own binding where no reference to `arguments` stands before it in the
function (ECMA-262 13.15.2 and 13.15.5): in an arrow function, where every assignment missed the binding, and as a
destructuring target or the head of a `for`-`in` or `for`-`of`, which missed it outside an arrow too. The write made or
changed a global of that name, and an assignment that reads the name first threw a `ReferenceError` where there was none:

| Source | Was | Is |
|---|---|---|
| `(function () { (() => arguments = 1)(); return arguments })()` | the arguments object, and a global `arguments` | `1` |
| `(function () { (() => arguments -= 1)(); return arguments })()` | a `ReferenceError` | `NaN` |
| `(function () { [arguments] = [1]; return arguments })()` | the arguments object, and a global `arguments` | `1` |

`ArgumentsFirstUseAssignmentTests` covers it.

### Names in eval code between declared variables and ones an eval introduced (2026-12-20)

A name in sloppy direct eval code now resolves to the innermost variable where both a declared variable and one that a direct
eval introduced in a function around it have the name (ECMA-262 9.1.2.1, 19.2.1.3). Eval code looked names up by name alone and
took one kind before the other, whichever was the inner one:

| Source | Was | Is |
|---|---|---|
| `(function () { var x = 100; return (function () { eval('var x=5'); return () => eval('x') })()() })()` | `100` | `5` |
| `(function () { eval('var x=70'); return (function (x) { return eval('x') })(1) })()` | `70`, in a script host `1` | `1` |
| `(function () { eval('var x=70'); { let x = 1; return eval('x') } })()` | `70` | `1` |
| `(function () { eval('var x=70'); return (function () { eval('var x=5'); return () => eval('(() => x)()') })()() })()` | `70`, in a script host `5` | `5` |

Assignments, updates, `typeof` and `delete` in eval code, nested evals, and the functions eval code creates, also once the
functions around them have returned, follow the same order. No test262 path covers these; `EvalNameOrderTests` does.

### A variable of a direct eval in a closure that outlives the function (2026-12-20)

A closure now keeps a variable that a sloppy direct eval introduced in a function around it after that function has returned,
also where nothing outside declares the name (ECMA-262 9.1.2.1, 10.2.3). Such a name was looked up in the running functions
only, so the closure found it while the function ran and not later. With `g` the result of
`(function () { eval('var x=5'); return ... })()`, and no other `x`:

| Returned | Use | Was | Is |
|---|---|---|---|
| `() => x` | `g()` | a `ReferenceError` | `5` |
| `() => typeof x` | `g()` | `undefined` | `number` |
| `() => { x = 6 }` | `g(); typeof x` | `number`: a global `x` | `undefined` |
| `() => eval('() => x')` | `g()()` | a `ReferenceError` | `5` |
| `class { f = x }` | `new g().f` | a `ReferenceError` | `5` |

`delete x` in a closure deletes the variable also where an enclosing function has an `x` of its own; it answered `false`.
A class keeps what its constructor and field initializers close over, so one created inside a `with` finds the object's
properties after the `with` has ended. No test262 path covers these; `EvalVarBindingTests` and `WithNameResolutionTests` do.

### A direct eval's `var` named like a parameter (2026-12-20)

In a function with parameter expressions, a `var` or function that a sloppy direct eval in the body declares is now a variable
of the body alone (ECMA-262 10.2.11, step 28, and 19.2.1.3). It was the parameter itself, or the variable an eval in the
parameter list had introduced, so closures in the parameter list saw it:

| Source | Was | Is |
|---|---|---|
| `(function (x, q = () => x) { eval('var x=2'); return [x, q()] })(1)` | `2,2` | `2,1` |
| `(function (x, q = () => x) { eval('var x'); return [x, q()] })(1)` | `1,1` | `undefined` and `1` |
| `(function (x, q = () => x) { eval('var x=2'); return [delete x, x] })(1)` | `false` and `2` | `true` and `1` |
| `(function (q = eval('var y=1'), r = () => y) { eval('var y=2'); return [y, r()] })()` | `2,2` | `2,1` |
| `(function (r = () => typeof y) { eval('var y=2'); return r() })()` | `number` | `undefined` |

Without parameter expressions there is one environment, and the parameter is the eval's variable, as the entry on functions
below says. A function that eval code creates no longer sees what the evals of functions that only called it introduced.
No test262 path covers these; `EvalVarBindingTests` does.

### A `var` with a pattern or in a `for` head inside a `with` (2026-12-20)

Inside a `with` statement, a `var` whose names stand in a pattern, or in the head of a `for`-`of`, `for`-`in` or `for await`
loop, now stores into the object where the object has the name (ECMA-262 8.6.2, 14.3.3.3, 14.7.5.6), as a plain `var a = 3`
does. It stored into the variable. The name is resolved once, before its value is read, so a default that deletes the property
does not redirect the store. With `o = { a: 1 }`:

| In `with (o)` | Was | Is |
|---|---|---|
| `var [a] = [3]`, `var { a } = { a: 3 }` | `1` in `o.a`, and `3` in the variable | `3` in `o.a`, and the variable is `undefined` |
| `for (var a of [3]);` | `1` in `o.a`, and `3` in the variable | `3` in `o.a`, and the variable is `undefined` |
| `for (var a in { k: 1 });` | `1` in `o.a`, and `k` in the variable | `k` in `o.a`, and the variable is `undefined` |

`language/destructuring/binding/keyed-destructuring-property-reference-target-evaluation-order-with-bindings.js` covers the
order only; `WithVarPatternTests` covers the rest.

### A generator or async function that suspends inside a `with` (2026-12-20)

A generator or async body now has the objects of the `with` statements around it at every step, and its caller never has them
(ECMA-262 9.1.1.2, 27.5.3). A `yield` or `await` left the statement's object, and the body's own variables, visible to the
caller; in a script host's context the next call then dropped the object, so the body could not read it again. A generator or
async function created inside a `with` did not keep the object at all. With `o = { x: 20 }`, and `g.next()` called before:

| Program | Was | Is |
|---|---|---|
| `g = (function* () { with (o) { yield; yield x; } })()`, then `g.next().value` | a `ReferenceError` in a script host, else `20` | `20` |
| the same, then `typeof x` in the caller | `number` | `undefined` |
| `with (o) { g = (function* () { yield; yield x; })(); }`, then `g.next().value` | a `ReferenceError` | `20` |
| `with (o) { f = async () => x; }`, then `f()` | rejected with a `ReferenceError` | fulfilled with `20` |

No test262 path covers it; `WithResumptionTests` does.

### A variable outside one of the same name in eval code (2026-12-20)

A variable no longer takes the value of another variable of its name when eval code or a `with` statement that sees the inner
one ends (ECMA-262 9.4.2). `(function () { let x = 1; (function () { eval("var x = 4; eval('x')"); })(); return x; })()`
answered `4` and now answers `1`. The same held for a function expression's own name. No test262 path covers it;
`EvalInWithTests` does.

### `arguments` inside a `with` (2026-12-20)

`arguments` in an arrow function that holds a sloppy direct eval is now looked up in a `with` statement around the arrow
(ECMA-262 9.4.2, 10.2.11); only one inside the arrow was asked. An ordinary function's own `arguments` is no longer hidden by a
`with` around that function. With `o = { arguments: 7 }`:

| In `with (o)` | Was | Is |
|---|---|---|
| `(() => { eval(''); return arguments; })()` | the enclosing function's object | `7` |
| `(function () { return typeof arguments; })()` | `number` | `object` |
| `(function () { return delete arguments; })()` | `true`, and `o` lost the property | `false` |

`arguments` that an eval introduced in the arrow hides the `with` object, in eval code too. No test262 path covers these;
`EvalInWithTests` does.

### Variables eval code declares inside a `with` (2026-12-20)

A `var` or a function that sloppy direct eval code declares belongs to the function that calls the eval, so a `with` statement
around the call lies between the name and the variable (ECMA-262 19.2.1.3). Eval code now looks such a name up in the `with`
object first, as its initializer already did; every other use took the variable. In `with (o)`, with `o = { x: 2 }`:

| Eval code | Was | Is |
|---|---|---|
| `var x = 4; x` | `undefined` | `4` |
| `var x; x = 4` | `4` in the variable | `4` in `o.x` |
| `function x() {} typeof x` | `function` | `number` |

Two more results change: a method of the object called by its name in eval code gets the object as `this`, and the object may
supply an `undefined`. No test262 path covers these; `EvalInWithTests` does.

### Functions eval code creates inside a `with` (2026-12-20)

A function that direct eval code creates now closes over the `with` objects around the eval call, with the variables between
them (ECMA-262 10.2.3, 19.2.1.3). It carried the variables alone, so a name that only an object has was a `ReferenceError`
once the function was called, and a variable outside the `with` hid the object's property:

| Program | Was | Is |
|---|---|---|
| `(function () { with ({ x: 7 }) { return eval('(function () { return x; })'); } })()()` | a `ReferenceError` | `7` |
| `(function () { var x = 1; with ({ x: 7 }) { return eval('() => x'); } })()()` | `1` | `7` |

No test262 path covers it; `EvalInWithTests` does.

### Names in eval code called inside a `with` (2026-12-20)

A name in direct eval code now finds the innermost binding around the call: the `with` objects, the variables of the functions
and blocks between them, and the variables direct evals introduced are searched in their order (ECMA-262 9.1.1.2, 9.4.2,
19.2.1.3). Any variable of an enclosing function won over a `with` object the calling function closes over, also a variable
outside that `with`; reads, assignments, updates, `typeof` and `delete` went wrong alike. In
`(function () { var x = 100; with (o) { … } })()`, with `o = { x: 2 }`:

| In the `with` | Was | Is |
|---|---|---|
| `(() => eval('x'))()` | `100` | `2` |
| `(() => eval('x = 5'))()` | `5` in the variable | `5` in `o.x` |

In eval code inside other eval code the same order holds without a `with`. With that, a `with` around the caller of a function is no longer seen by the function's eval code, nor by the initializer of a
`var` in it, in a context that is not a script host's; and an indirect eval's code never sees one. No test262 path covers
these; `EvalInWithTests` does.

### A name a direct eval introduces in a function inside a `with` (2026-12-18)

A variable that a sloppy direct eval introduces in a function now hides a property of that name in the object of a `with`
statement around the function (ECMA-262 9.4.2, 19.2.1.3). The `with` object was asked first, so the eval's own initializer
and every later use of the name read and wrote the object. In `with (o)`, with `o = { x: 7 }`:

| In the function | Was | Is |
|---|---|---|
| `eval('var x=5'); return x` | `5`, and `5` in `o.x` | `5`, and `7` in `o.x` |
| `eval('var x=5'); x++; return x` | `6`, and `6` in `o.x` | `6`, and `7` in `o.x` |
| `eval('var x=5'); return [delete x, x]` | a `ReferenceError` | `true` and `7` |

A `with` inside the function is still asked first. Closures created beside such an eval and a `with` keep the variable after
the function returns; one read the object or the variable outside. Two results change without a `with`: `delete` of a variable
an eval introduced over one of an enclosing function now deletes it and answers `true`, and a `with` in the function no longer
resets the eval's variable to the value outside. No test262 path covers these; `WithNameResolutionTests` does.

### A variable declared between two `with` statements (2026-12-18)

A name inside a `with` statement that a function or block variable declares is now looked up only in the `with` objects
between the two (ECMA-262 9.4.2). It was looked up in every open `with` object, so an object outside the variable's own
function hid the variable, for reads, assignments, updates, `typeof`, `delete`, calls and `var` initializers. In
`with ({ x: 7 })`:

| In the `with` | Was | Is |
|---|---|---|
| `(function () { var x = 1; with ({}) { return x; } })()` | `7` | `1` |
| `(function () { var x = 1; with ({}) { x = 2; } return x; })()` | `1`, and `2` in the object | `2`, and `7` in the object |

With that, `&&=`, `||=` and `??=` on such a name no longer write back a value they do not change. No test262 path covers it;
`WithNameResolutionTests` does.

### A `var` in a `with` whose initializer writes the object (2026-12-18)

A `var` declaration inside a `with` statement now stores its initializer's value in the binding the name resolved to before
the initializer ran (ECMA-262 14.3.2.1), also where the initializer assigns to, steps or calls a name the `with` object has.
It stored it in that object, as a new property, and left the variable `undefined`. With `o = { x: 20 }`:

| In `with (o)` | Was | Is |
|---|---|---|
| `var a = x++` | `a` is `undefined`, and `o.a` is `20` | `a` is `20`, and `o` has no `a` |
| `var a = (x = 5)` | `a` is `undefined`, and `o.a` is `5` | `a` is `5`, and `o` has no `a` |

An assignment `a = x++` was right. No test262 path covers it; `WithNameResolutionTests` does.
### `delete` of a name a direct eval introduces (2026-12-20)

`delete` of a name that a sloppy direct eval has introduced in a function, over a binding outside it, now removes the eval's
binding and answers `true`, and the name is the outer binding again (ECMA-262 13.5.1.2). Where the eval has not introduced it,
`delete` answers for the outer binding. With `var x = 1` outside the function:

| In the function | Was | Is |
|---|---|---|
| `eval('var x=2'); return delete x` | `false` | `true` |
| `eval('var x=2'); delete x; return x` | `2` | `1` |
| `eval(''); x; return delete x` | `true` | `false` |

`EvalNameDeleteTests` covers it.

### The name of a function expression is apart from the function's own bindings (2026-12-20)

The name of a named function expression is now bound in a scope of its own around the function (ECMA-262 15.2.5). It was one
binding with a parameter of that name, and with a `var` or a function that a sloppy direct eval in the function declares.
As the name is read-only, the parameter lost its argument and the eval's declaration its value.

| Source | Was | Is |
|---|---|---|
| `(function f() { eval('function f(){return 1}'); return f() })()` | a call without end | `1` |
| `(function f() { eval('var f=3'); return typeof f })()` | `function` | `number` |
| `(function f(f) { return f })(1)` | the function | `1` |
| `(function f(f) { return arguments[0] })(1)` | an internal exception | `1` |
| `(function arguments() { return typeof arguments })()` | `function` | `object` |
| `var f=10; (function f() { eval('f=3') })(); f` | `3` | `10` |

`FunctionExpressionNameTests` covers it.

### A function declared in a switch case is stored where its declaration is evaluated (2026-12-20)

In sloppy code, a function declared in a `case` or the `default` of a switch now reaches the function or script around the
switch when its declaration is evaluated (ECMA-262 B.3.2.1), as one declared in a block does. It was stored there at the
switch's entry, whichever case the switch went to. Inside the switch it is still callable from the entry.

| Source | Was | Is |
|---|---|---|
| `(function () { switch (1) { case 0: function x(){} } return typeof x })()` | `function` | `undefined` |
| `(function () { var x=1; switch (1) { case 0: function x(){} } return typeof x })()` | `function` | `number` |
| `(function () { switch (1) { case 1: x=3; function x(){} } return typeof x })()` | `function` | `number` |
| `(function () { eval('switch (1) { case 1: function* x(){} }'); return typeof x })()` | `function` | `undefined` |

A function that eval code at the top level of a script declares in a block, an if clause or a switch no longer overwrites a
script's `let`, `const` or class of its name (B.3.2.3): `let x=1; eval('{ function x(){} }'); typeof x` was `function` and is
`number`. From a switch it was a `SyntaxError`.

`SwitchFunctionDeclarationTests` covers it.

### A property of the global object beside a name a direct eval introduces (2026-12-20)

`globalThis.v` in a function where a sloppy direct eval has introduced `v` now reads and writes the global object's own
property. It read and wrote the eval's binding (ECMA-262 19.2.1.3: that binding is the function's). Every other read or write
of that property through the object changes with it: a destructuring of `globalThis`, `Object.assign`, `with (globalThis)`,
and a host's `context["v"]`.

| Source | Was | Is |
|---|---|---|
| `globalThis.v=1; (function () { eval('var v=2'); return globalThis.v })()` | `2` | `1` |
| `globalThis.v=1; (function () { eval('var v=2'); globalThis.v=5 })(); globalThis.v` | `1` | `5` |
| `(function () { eval('var v=2'); (0, eval)('var v=8'); return v })()` | `8` | `2` |
| `globalThis.v=1; (function () { eval('var v=2'); return (0, eval)('v') })()` | `2` | `1` |

The last two are indirect eval's: its code is global code, and no longer sees what a direct eval introduced in the function
that calls it.

A function that eval code in a function declares in an if clause is no longer a property of the global object as well:
after `(function () { eval('if (1) function f(){}') })()`, `typeof globalThis.f` was `function` and is `undefined`.

A write to a property of the global object also no longer reaches a script's `let`, `const` or class of that name:
`let v=1; globalThis.v=5; v` was `5` and is `1`, and with `const` it threw a `TypeError`.

`EvalNameGlobalPropertyTests` covers it.

### A function a direct eval declares stays in the calling function (2026-12-18)

A function that a sloppy direct eval declares inside a function, at the top level of the eval code or in a block of it
(Annex B), is now a binding of that function alone (ECMA-262 19.2.1.3 and B.3.2.3). It was also written, when the eval
returned, to a binding of the same name outside the function: a local, a parameter, a `let`, or a `const`, where the write
threw. With `var x = 1` outside the function that calls the eval:

| In the function | Was | Is |
|---|---|---|
| `eval('function x(){}')` | the function in the outer `x` | `1` in the outer `x` |
| `eval('{ function x(){} }')` | the function in the outer `x` | `1` in the outer `x` |
| `eval('if (0) function x(){}')` | `undefined` in the outer `x` | `1` in the outer `x` |
| the first, with `const x = 1` outside | a `TypeError` | `1` in the outer `x` |

What an eval declares, a `var` as well as a function, now goes to the environment of the function that calls it in these
cases too:

| Source | Was | Is |
|---|---|---|
| `(function (x) { eval('var x=2'); return x })(1)` | `1` | `2` |
| `(function () { var x=1; eval("1; eval('var x=2')"); return x })()` | `1` | `2` |
| `(function () { eval('var x=2'); (function () { eval('var x=3') })(); return x })()` | `3` | `2` |
| `(function () { var x=1; return eval('var b=x; { function x(){} } b') })()` | `undefined` | `1` |
| `(function () { try { throw 2 } catch (x) { eval('function x(){}'); return typeof x } })()` | `undefined` | `number` |

Of test262, `language/eval-code` and `annexB/language/eval-code` passed before and pass now: no path of theirs has a binding
of the name outside the calling function. `EvalFunctionDeclarationTests` covers it.
### Writes to `arguments` beside a direct eval and a block function of that name (2026-12-20)

An assignment, a compound, logical or destructuring assignment, `++` and `--` on `arguments` now compile in a sloppy function
with a parameter expression whose body holds both a direct eval and a block-level `function arguments(){}`, in functions,
methods and generators and in arrow functions and eval code inside them. They write the binding a read of the name takes
(ECMA-262 B.3.2.1 and 13.15.2):

| Source | Was | Is |
|---|---|---|
| `(function(a=1){eval("");arguments=1;{function arguments(){}}return typeof arguments})()` | an `Error` | `function` |
| `(function(a=1){eval("");{function arguments(){}}arguments=1;return typeof arguments})()` | an `Error` | `number` |

Without the parameter expression, the eval or the block function they were right. No test262 path covers it;
`ArgumentsWriteBesideEvalAndBlockFunctionTests` does.

### `++` and `--` as the first use of `arguments` (2026-12-18)

`++` and `--`, prefix and postfix, on `arguments` now step the function's own binding where no reference to `arguments`
stands before them in the function (ECMA-262 13.4.2 to 13.4.5), in functions, methods and generators and in arrow functions
inside them. They looked for a global of that name, and threw a `ReferenceError` where there was none:

| Source | Was | Is |
|---|---|---|
| `(function () { arguments++; return arguments })()` | a `ReferenceError` | `NaN` |
| `(function () { (() => arguments++)(); return arguments })()` | a `ReferenceError` | `NaN` |

After an earlier read of `arguments` in the function they were right. Strict code reports its early error as before. No
test262 path covers it; `ArgumentsFirstUseUpdateTests` does.

### `++` and `--` on a name a direct eval introduces (2026-12-18)

`++` and `--`, prefix and postfix, on a name that a sloppy direct eval may introduce over a binding outside its function now
read and write the binding the name resolves to, as an assignment to it does (ECMA-262 13.4.2 to 13.4.5): the eval's once it
has introduced the name, and the outer one until then. They stepped the outer binding whether or not the eval had introduced
the name, and threw an `Error` where an assignment to the name stood before them in the function. With `var x = 1` outside
the function:

| In the function | Was | Is |
|---|---|---|
| `eval('var x=5'); x++; return x` | `5`, and `2` in the outer `x` | `6`, and `1` in the outer `x` |
| `eval('var x=5'); x += 1; x++; return x` | an `Error` | `7` |

`arguments` in an arrow function that holds a direct eval, or inside one that does, changes with it. No test262 path covers
it; `EvalShadowUpdateTests` does.

### `typeof` compared with a string in a conditional's test (2026-12-18)

A conditional (`?:`) whose test compares `typeof` with the string `"object"`, by `===`, `==`, `!==` or `!=`, now gives what
`typeof` gives (ECMA-262 13.5.3.1) and evaluates the operand once (13.5.3). The test was false for null, and it evaluated
the operand twice:

| Source | Was | Is |
|---|---|---|
| `typeof null === "object" ? "a" : "b"` | `b` | `a` |
| `typeof null !== "object" ? "a" : "b"` | `a` | `b` |
| `var i = 0; typeof i++ === "object" ? 0 : 0; i` | `2` | `1` |

Compared with `"undefined"`, an operand written as an object, array, function, class or number literal, as in
`typeof {} === "undefined" ? "a" : "b"`, failed the compilation with a `NotSupportedException`; it now gives what `typeof`
gives. The other type names were right, and so was the same comparison anywhere else, such as in an `if`. No test262 path
covers it; `TypeofConditionalTests` does.

### Literals substituted in a template (2026-12-18)

A number, a BigInt, a decimal or a regular expression written directly in a template's substitution is now converted to a
string as any other value is (ECMA-262 13.2.8.6). It was joined to the template as it is written in the source, or, for a
regular expression, as its pattern alone:

| Source | Was | Is |
|---|---|---|
| `` `${0x10}` `` | `0x10` | `16` |
| `` `${1.50}` `` | `1.50` | `1.5` |
| `` `${1_000}` `` | `1_000` | `1000` |
| `` `${5n}` `` | `5n` | `5` |
| `` `${/a/g}` `` | `a` | `/a/g` |

A property key written as such a template changes with it. Tagged templates were right. No test262 path covers it;
`TemplateLiteralSubstitutionTests` does.

### A loop's bindings in generators and async functions (2026-12-20)

A closure made in a loop of a generator or an async function now keeps the bindings of its own iteration where the loop's body or
head holds a `yield` or an `await` (ECMA-262 14.7.4.4, 14.7.5.7, 14.2.2). All iterations shared one binding, so every closure saw what
the last iteration left. This holds for the bindings of a `for`, `for`-`of`, `for`-`in` or `for await` head, and for what a block in
any loop declares: `let`, `const`, `using`, classes, functions and `catch` parameters. Ordinary functions, and loops without a
suspension, were right already. Results, with `r.map(f => f()).join()` after the loop:

| Program | Was | Is |
|---|---|---|
| `[...(function* () { for (let i = 0; i < 3; i++) yield () => i; })()].map(f => f()).join()` | `3,3,3` | `0,1,2` |
| `for (const x of [1, 2, 3]) { await 0; r.push(() => x); }` in an async function | `3,3,3` | `1,2,3` |
| `while (i < 3) { let y = i++; r.push(() => y); yield; }` in a generator, from `i = 0` | `2,2,2` | `0,1,2` |

### The cut-over to the shared syntax library (2026-11-19, milestone SJL-14, window W2, on branch `sjl-14-w2`, not merged)

Every parse is the shared syntax library's, `Broiler.ECMAScript.Frontend` (the shared stream's `0.1.0-preview.12`,
whose `Broiler.ECMAScript/` this engine builds): the compiler, direct eval's validation and compile, the `Function`
constructor's two piece parses, the module analysis and the portable compiler all parse through it, the first four
through the bridge, which builds this engine's tree from the library's, and the last two reading the library's tree
directly. The bridge's test-only switch of W1 is gone. `Broiler.JavaScript.Ast` and `Broiler.JavaScript.Parser` are
adapter packages over the library, obsolete with the removal version `1.0.0` under the one diagnostic identifier
`BJS0002`, as [`docs/public-api.md`](../docs/public-api.md) ("Public API changes, 2026-11-19") lists them by type. The
decisions are D40 to D56 and D64 in [`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md), section
"Broiler.JS on the shared syntax library (SJL-14)"; the corrections below are bundle
[`sjl-14-001`](../docs/evidence/sjl-14-001/corrections.md)'s K1 to K10 (decision D45), each by its rows, as
`corrections/k-rows.tsv` states them, and each row by the test262 paths that show it, from `corrections/k-paths.tsv`; a
row with no test262 path is shown by the probes or vectors its evidence names. The bundle's rule classifies every
difference by them before it is judged; this list is the changelog's, as decision SJL-D-16 (a) asks, and judges nothing.

*(Noted 2026-11-28, after the shared stream's `0.1.0-preview.13` was published: the paragraph above reads "the shared
stream's `0.1.0-preview.12`, whose `Broiler.ECMAScript/` this engine builds". From the change that moves the shared
stream's suffix to `preview.13`, the engine's packages depend on the shared packages at `0.1.0-preview.13`,
`Broiler.JavaScript.Parser`'s and `Broiler.JavaScript.Portable.Compiler`'s on `Broiler.ECMAScript.Frontend` among them.
That version was published by `Publish shared libraries` (run 46133866748) from `cc69a455` and tagged
`ecmascript-v0.1.0-preview.13`, whose `Broiler.ECMAScript/` this engine builds but for the suffix, its comment and the
shared changelog. The paragraph is left as written.)*

- **The messages** (decision D46): a refusal's text is rendered by the bridge's message table from the library's
  diagnostic, V8-style, with its position. The texts this engine's tests read are kept but two: the two parser tests
  that read the old parser's backtracking report ("Unexpected token Negate: ! at 1, 1" with "the end of the script" or
  "SemiColon at 1, 2") now read the library's report of the token where the parse stopped ("Unexpected token EOF at 1,
  2", "Unexpected token ; at 1, 2"), a departure from decision D46 the bundle records for the owner. Every other text
  that differs from the old parser's is class M of the bundle's rule, in the side-by-side run's generated message
  table. A
  refusal is still a `FastParseException` at the parse and a `SyntaxError` to a script. An unterminated comment or
  template is reported where it begins, where the old scanner reported where the input ran out.
- **The eval prefix and the re-scans** (decisions D41 and D44): a strict caller's eval code is strict through the
  library's forced strictness, in its validation and its compile, and no longer through a `"use strict";` line put
  before its text, so an empty strict eval completes with `undefined` and an inert one with its own value; the token
  re-scans for a legacy octal literal in strict code and for a strict reserved word in strict eval code are deleted, as
  the library checks those rows at the parse.
- **The implementation limit** (class C3, JSD-0080's decision D27): a source nested past the library's supported depth
  or with a tree deeper than its bound is refused with a `SyntaxError` for its depth, where the old parser accepted it
  on a segmented stack (rows R12 and R13 of K10).
- *(Added 2026-11-23:)* **The bridge's cost of what the tree drops** (bundle `sjl-14-001`'s decision B8, a bridge
  defect fixed inside W2): an empty statement or an empty block that a statement list drops is no longer built (its
  node, its scope frame and its two chained tokens), and the bridge's scope index keeps only the scopes that declare a
  name. Only statements empty as written are passed over: a block whose own statements are all dropped, such as `{;}`
  or `{{}}`, is still built and then dropped, at its former cost. test262's
  `test/staging/sm/regress/regress-610026.js`, which evals millions of empty blocks, ran past the runner's processor
  limit through the bridge; each of its parses now takes about the library's own time and memory, though the shell's
  peak resident set over the test's evals stays above the old parser's, for a cause not measured. The tree and its
  canonical dump are unchanged; the token chain no longer holds the dropped statements' braces and semicolons, which no
  node names, so a node's neighbouring tokens in the chain (`Start.Previous`, `End.Next`) can be other tokens than
  before, though the checks that read them answer the same.
- **The portable compiler** reports the early errors the library checks as a `FormatException`, where it compiled
  them or reached its subset checks. *(Added 2026-11-23:)* The Native AOT sample's generated
  `samples/Broiler.JavaScript.NativeAotSample/FibonacciProgram.g.cs` is regenerated by W2's portable compiler, as
  `scripts/performance/collect_phase5.py` writes it: its constant `1` reads
  `System.BitConverter.UInt64BitsToDouble(0x3FF0000000000000UL)`, the form the emitter has written every non-zero
  constant in since SJL-3.7 (`ef676932`, listed under SJL-3.5 below), where the copy last written at `3a8f3022` read
  `1` *(corrected 2026-11-23; read "since SJL-12.5, where the copy last written at Broiler-Platform/Broiler.JS#1061
  read `1`")*. The sample's answer does not change.

- **K1**: the strict-mode NonOctalDecimalIntegerLiteral, and a legacy octal literal as a strict object key or class element name, refused at the parse.
  - T16 (both engines): Strict refusal of a NonOctalDecimalIntegerLiteral (08, 09, 08.5) and of a legacy octal literal in an object key or class element name; at the base, strict 08 and 08.5 accepted; a strict object key 010 accepted at P and refused at K (stage E).
    test262: `test/language/literals/numeric/7.8.3-1gs.js`, `test/language/literals/numeric/legacy-octal-integer-strict.js`, `test/language/literals/numeric/non-octal-decimal-integer-strict.js`.
- **K2**: the digit lookahead after `?.` and `.` reads an ASCII digit only.
  - T19 (Broiler.JS): The decimal-digit lookahead after ?. and . reads an ASCII digit only; at the base, char.IsDigit admits non-ASCII digits (.U+0663 read as a number the library refuses).
- **K3**: a tagged template's raw segments are not trimmed.
  - T28 (Broiler.JS): The raw strings of a tagged template keep every character; at the base, the tagged-template path trims a raw segment (}}x read as x). *(Corrected 2026-12-27: this held of the parser alone. The compiler went on trimming until the entry of 2026-12-27 above.)*
- **K4**: line terminators in the lexer move to the library, the same in outcome.
  - T2 (Broiler.JS): Line terminators in the lexer (LF, CR, LS, PS; CRLF one); at the base, the same in outcome; the scanner's eight lines and CharExtensions.IsLineTerminator move to the library.
- **K5**: an invalid regular-expression literal is refused, not read as division (JSD-0081's row S9; the division fallback is deleted).
  - T24i (Broiler.JS): An invalid regular-expression literal is refused, not read as division (JSD-0081's row S9); at the base, the scanner's division fallback reads it as division and the parse fails later ("Unexpected token").
    test262: `test/language/literals/regexp/early-err-bad-flag.js`, `test/language/literals/regexp/early-err-dup-flag.js`, `test/language/literals/regexp/early-err-flags-unicode-escape.js`, `test/language/literals/regexp/early-err-pattern.js`, `test/language/literals/regexp/invalid-braced-quantifier-exact.js`.
- **K6**: the braced-escape decoding and the parenthesis-balance patch: not applied, since SJL-11.5 landed first and deleted both (decision D51).
  - T26 (Broiler.JS): The source of a u or v literal keeps a braced escape as written; at the base, DecodeBracedUnicodeEscapes rewrites the pattern text (\u{1F600} read as 😀).
  - T25 (Broiler.JS): A literal's parentheses are balanced by the pattern grammar; at the base, the parenthesis-balance patch refuses an unbalanced pattern before the validator (the same in outcome).
- **K7**: early errors the old parser missed.
  - T23 (Broiler.JS): Escaped reserved words and contextual keywords are refused where they are keywords; at the base, accepted.
    test262: `test/language/expressions/async-arrow-function/await-as-binding-identifier-escaped.js`, `test/language/expressions/async-generator/named-yield-as-binding-identifier-escaped.js`.
  - D33 (Broiler.JS): Escaped reserved words and contextual keywords as names; at the base, accepted.
    test262: `test/language/expressions/async-arrow-function/await-as-binding-identifier-escaped.js`, `test/language/expressions/async-arrow-function/await-as-label-identifier-escaped.js`, `test/language/expressions/async-function/await-as-binding-identifier-escaped.js`, `test/language/expressions/async-function/await-as-label-identifier-escaped.js`, `test/language/expressions/async-function/named-await-as-binding-identifier-escaped.js`, `test/language/expressions/async-function/named-await-as-label-identifier-escaped.js`, `test/language/expressions/async-generator/await-as-binding-identifier-escaped.js`, `test/language/expressions/async-generator/await-as-label-identifier-escaped.js`, `test/language/expressions/async-generator/named-await-as-binding-identifier-escaped.js`, `test/language/expressions/async-generator/named-await-as-label-identifier-escaped.js`, `test/language/expressions/async-generator/named-yield-as-binding-identifier-escaped.js`, `test/language/expressions/async-generator/named-yield-as-identifier-reference-escaped.js`, `test/language/expressions/async-generator/named-yield-as-label-identifier-escaped.js`, `test/language/expressions/async-generator/yield-as-binding-identifier-escaped.js`, `test/language/expressions/async-generator/yield-as-identifier-reference-escaped.js`, `test/language/expressions/async-generator/yield-as-label-identifier-escaped.js`, `test/language/expressions/class/async-gen-method-static/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/async-gen-method-static/await-as-label-identifier-escaped.js`, `test/language/expressions/class/async-gen-method-static/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/async-gen-method/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/async-gen-method/await-as-label-identifier-escaped.js`, `test/language/expressions/class/async-gen-method/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/async-method-static/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/async-method-static/await-as-label-identifier-escaped.js`, `test/language/expressions/class/async-method/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/async-method/await-as-label-identifier-escaped.js`, `test/language/expressions/class/class-name-ident-await-escaped-module.js`, `test/language/expressions/class/elements/async-gen-private-method-static/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/elements/async-gen-private-method-static/await-as-label-identifier-escaped.js`, `test/language/expressions/class/elements/async-gen-private-method-static/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/elements/async-gen-private-method/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/elements/async-gen-private-method/await-as-label-identifier-escaped.js`, `test/language/expressions/class/elements/async-gen-private-method/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/elements/async-private-method-static/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/elements/async-private-method-static/await-as-label-identifier-escaped.js`, `test/language/expressions/class/elements/async-private-method/await-as-binding-identifier-escaped.js`, `test/language/expressions/class/elements/async-private-method/await-as-label-identifier-escaped.js`, `test/language/expressions/class/elements/gen-private-method-static/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/elements/gen-private-method/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/gen-method-static/yield-as-identifier-reference-escaped.js`, `test/language/expressions/class/gen-method/yield-as-identifier-reference-escaped.js`, `test/language/expressions/generators/named-yield-as-binding-identifier-escaped.js`, `test/language/expressions/generators/named-yield-as-identifier-reference-escaped.js`, `test/language/expressions/generators/named-yield-as-label-identifier-escaped.js`, `test/language/expressions/generators/yield-as-binding-identifier-escaped.js`, `test/language/expressions/generators/yield-as-identifier-reference-escaped.js`, `test/language/expressions/generators/yield-as-label-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-await-as-binding-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-await-as-label-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-gen-await-as-binding-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-gen-await-as-label-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-gen-yield-as-binding-identifier-escaped.js`, `test/language/expressions/object/method-definition/async-gen-yield-as-identifier-reference-escaped.js`, `test/language/expressions/object/method-definition/async-gen-yield-as-label-identifier-escaped.js`, `test/language/expressions/object/method-definition/gen-yield-as-binding-identifier-escaped.js`, `test/language/expressions/object/method-definition/gen-yield-as-identifier-reference-escaped.js`, `test/language/expressions/object/method-definition/gen-yield-as-label-identifier-escaped.js`, `test/language/statements/async-function/await-as-binding-identifier-escaped.js`, `test/language/statements/async-function/await-as-label-identifier-escaped.js`, `test/language/statements/async-generator/await-as-binding-identifier-escaped.js`, `test/language/statements/async-generator/await-as-label-identifier-escaped.js`, `test/language/statements/async-generator/yield-as-binding-identifier-escaped.js`, `test/language/statements/async-generator/yield-as-identifier-reference-escaped.js`, `test/language/statements/async-generator/yield-as-label-identifier-escaped.js`, `test/language/statements/class/async-gen-method-static/await-as-binding-identifier-escaped.js`, `test/language/statements/class/async-gen-method-static/await-as-label-identifier-escaped.js`, `test/language/statements/class/async-gen-method-static/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/async-gen-method/await-as-binding-identifier-escaped.js`, `test/language/statements/class/async-gen-method/await-as-label-identifier-escaped.js`, `test/language/statements/class/async-gen-method/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/async-method-static/await-as-binding-identifier-escaped.js`, `test/language/statements/class/async-method-static/await-as-label-identifier-escaped.js`, `test/language/statements/class/async-method/await-as-binding-identifier-escaped.js`, `test/language/statements/class/async-method/await-as-label-identifier-escaped.js`, `test/language/statements/class/class-name-ident-await-escaped-module.js`, `test/language/statements/class/elements/async-gen-private-method-static/await-as-binding-identifier-escaped.js`, `test/language/statements/class/elements/async-gen-private-method-static/await-as-label-identifier-escaped.js`, `test/language/statements/class/elements/async-gen-private-method-static/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/elements/async-gen-private-method/await-as-binding-identifier-escaped.js`, `test/language/statements/class/elements/async-gen-private-method/await-as-label-identifier-escaped.js`, `test/language/statements/class/elements/async-gen-private-method/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/elements/async-private-method-static/await-as-binding-identifier-escaped.js`, `test/language/statements/class/elements/async-private-method-static/await-as-label-identifier-escaped.js`, `test/language/statements/class/elements/async-private-method/await-as-binding-identifier-escaped.js`, `test/language/statements/class/elements/async-private-method/await-as-label-identifier-escaped.js`, `test/language/statements/class/elements/gen-private-method-static/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/elements/gen-private-method/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/gen-method-static/yield-as-identifier-reference-escaped.js`, `test/language/statements/class/gen-method/yield-as-identifier-reference-escaped.js`, `test/language/statements/generators/yield-as-binding-identifier-escaped.js`, `test/language/statements/generators/yield-as-identifier-reference-escaped.js`, `test/language/statements/generators/yield-as-label-identifier-escaped.js`, `test/language/statements/labeled/value-await-module-escaped.js`.
  - D34 (Broiler.JS): delete of a private reference; at the base, accepted.
    test262: `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-call-expression-privatename.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-async.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-gen.js`, `test/language/expressions/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-covered-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/field-delete-twice-covered-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-covered-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-err-delete-member-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-call-expression-privatename.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-async-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-async.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-private-method-gen.js`, `test/language/statements/class/elements/syntax/early-errors/delete/method-delete-twice-covered-err-delete-member-expression-privatename.js`.
  - D35 (Broiler.JS): Lexical redeclarations Broiler.JS misses (async functions and generators in blocks, catch and others); at the base, accepted.
    test262: `test/language/block-scope/syntax/redeclaration/async-function-name-redeclaration-attempt-with-async-function.js`, `test/language/block-scope/syntax/redeclaration/async-function-name-redeclaration-attempt-with-async-generator.js`, `test/language/block-scope/syntax/redeclaration/async-function-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/async-function-name-redeclaration-attempt-with-function.js`, `test/language/block-scope/syntax/redeclaration/async-function-name-redeclaration-attempt-with-generator.js`, `test/language/block-scope/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-async-function.js`, `test/language/block-scope/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-async-generator.js`, `test/language/block-scope/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-function.js`, `test/language/block-scope/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-generator.js`, `test/language/block-scope/syntax/redeclaration/class-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/const-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/function-name-redeclaration-attempt-with-async-function.js`, `test/language/block-scope/syntax/redeclaration/function-name-redeclaration-attempt-with-async-generator.js`, `test/language/block-scope/syntax/redeclaration/function-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/function-name-redeclaration-attempt-with-generator.js`, `test/language/block-scope/syntax/redeclaration/generator-name-redeclaration-attempt-with-async-function.js`, `test/language/block-scope/syntax/redeclaration/generator-name-redeclaration-attempt-with-async-generator.js`, `test/language/block-scope/syntax/redeclaration/generator-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/generator-name-redeclaration-attempt-with-function.js`, `test/language/block-scope/syntax/redeclaration/generator-name-redeclaration-attempt-with-generator.js`, `test/language/block-scope/syntax/redeclaration/inner-block-var-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/let-name-redeclaration-attempt-with-class.js`, `test/language/block-scope/syntax/redeclaration/var-name-redeclaration-attempt-with-class.js`, `test/language/statements/class/syntax/early-errors/class-definition-evaluation-block-duplicate-binding.js`, `test/language/statements/class/syntax/early-errors/class-definition-evaluation-scriptbody-duplicate-binding.js`, `test/language/statements/for-of/head-using-bound-names-in-stmt.js`, `test/language/statements/switch/syntax/redeclaration/async-function-name-redeclaration-attempt-with-async-function.js`, `test/language/statements/switch/syntax/redeclaration/async-function-name-redeclaration-attempt-with-async-generator.js`, `test/language/statements/switch/syntax/redeclaration/async-function-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/async-function-name-redeclaration-attempt-with-function.js`, `test/language/statements/switch/syntax/redeclaration/async-function-name-redeclaration-attempt-with-generator.js`, `test/language/statements/switch/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-async-function.js`, `test/language/statements/switch/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-async-generator.js`, `test/language/statements/switch/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-function.js`, `test/language/statements/switch/syntax/redeclaration/async-generator-name-redeclaration-attempt-with-generator.js`, `test/language/statements/switch/syntax/redeclaration/class-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/const-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/function-name-redeclaration-attempt-with-async-function.js`, `test/language/statements/switch/syntax/redeclaration/function-name-redeclaration-attempt-with-async-generator.js`, `test/language/statements/switch/syntax/redeclaration/function-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/function-name-redeclaration-attempt-with-generator.js`, `test/language/statements/switch/syntax/redeclaration/generator-name-redeclaration-attempt-with-async-function.js`, `test/language/statements/switch/syntax/redeclaration/generator-name-redeclaration-attempt-with-async-generator.js`, `test/language/statements/switch/syntax/redeclaration/generator-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/generator-name-redeclaration-attempt-with-function.js`, `test/language/statements/switch/syntax/redeclaration/generator-name-redeclaration-attempt-with-generator.js`, `test/language/statements/switch/syntax/redeclaration/let-name-redeclaration-attempt-with-class.js`, `test/language/statements/switch/syntax/redeclaration/var-name-redeclaration-attempt-with-class.js`, `test/language/statements/try/early-catch-function.js`, `test/language/statements/try/early-catch-lex.js`.
  - D36 (Broiler.JS): Declarations and labelled functions where a single statement stands (the early-error half; P11 holds the grammar); at the base, accepted.
    test262: `test/language/statements/const/syntax/with-initializer-do-statement-while-expression.js`, `test/language/statements/const/syntax/with-initializer-for-statement.js`, `test/language/statements/const/syntax/with-initializer-if-expression-statement-else-statement.js`, `test/language/statements/const/syntax/with-initializer-if-expression-statement.js`, `test/language/statements/const/syntax/with-initializer-while-expression-statement.js`, `test/language/statements/if/if-async-fun-else-async-fun.js`, `test/language/statements/if/if-async-fun-else-stmt.js`, `test/language/statements/if/if-async-fun-no-else.js`, `test/language/statements/if/if-async-gen-else-async-gen.js`, `test/language/statements/if/if-async-gen-else-stmt.js`, `test/language/statements/if/if-async-gen-no-else.js`, `test/language/statements/if/if-cls-else-cls.js`, `test/language/statements/if/if-cls-else-stmt.js`, `test/language/statements/if/if-cls-no-else.js`, `test/language/statements/if/if-const-else-const.js`, `test/language/statements/if/if-const-else-stmt.js`, `test/language/statements/if/if-const-no-else.js`, `test/language/statements/if/if-gen-else-gen.js`, `test/language/statements/if/if-gen-else-stmt.js`, `test/language/statements/if/if-gen-no-else.js`, `test/language/statements/if/if-stmt-else-async-fun.js`, `test/language/statements/if/if-stmt-else-async-gen.js`, `test/language/statements/if/if-stmt-else-cls.js`, `test/language/statements/if/if-stmt-else-const.js`, `test/language/statements/if/if-stmt-else-gen.js`, `test/language/statements/with/labelled-fn-stmt.js`.
  - D37 (Broiler.JS): yield and await as names, strict reserved words, a static block's await; at the base, accepted.
    test262: `test/language/expressions/arrow-function/param-dflt-yield-id-strict.js`, `test/language/expressions/arrow-function/static-init-await-binding.js`, `test/language/expressions/arrow-function/static-init-await-reference.js`, `test/language/expressions/async-generator/early-errors-expression-await-as-function-binding-identifier.js`, `test/language/expressions/await/await-BindingIdentifier-nested.js`, `test/language/expressions/class/method-param-dflt-yield.js`, `test/language/expressions/class/static-init-await-binding.js`, `test/language/expressions/class/static-method-param-dflt-yield.js`, `test/language/expressions/function/param-dflt-yield-strict.js`, `test/language/expressions/in/private-field-rhs-yield-absent.js`, `test/language/expressions/in/rhs-yield-absent-strict.js`, `test/language/expressions/object/identifier-shorthand-implements-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-interface-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-let-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-package-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-private-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-protected-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-public-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-static-init-await-invalid.js`, `test/language/expressions/object/identifier-shorthand-static-invalid-strict-mode.js`, `test/language/expressions/object/identifier-shorthand-yield-invalid-strict-mode.js`, `test/language/expressions/object/method-definition/early-errors-object-method-await-in-formals.js`, `test/language/global-code/yield-strict.js`, `test/language/identifier-resolution/static-init-invalid-await.js`, `test/language/module-code/parse-err-yield.js`, `test/language/statements/class/definition/early-errors-class-method-await-in-formals.js`, `test/language/statements/class/method-param-yield.js`, `test/language/statements/class/static-init-await-binding-invalid.js`, `test/language/statements/class/static-init-invalid-await.js`, `test/language/statements/class/static-init-invalid-yield.js`, `test/language/statements/class/static-method-param-yield.js`, `test/language/statements/const/static-init-await-binding-invalid.js`, `test/language/statements/for-await-of/async-func-decl-dstr-array-elem-init-yield-ident-invalid.js`, `test/language/statements/for-await-of/async-func-decl-dstr-array-elem-nested-array-yield-ident-invalid.js`, `test/language/statements/for-await-of/async-func-decl-dstr-array-elem-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-await-of/async-func-decl-dstr-array-elem-target-yield-invalid.js`, `test/language/statements/function/param-dflt-yield-strict.js`, `test/language/statements/function/static-init-await-binding-invalid.js`, `test/language/statements/labeled/static-init-invalid-await.js`, `test/language/statements/let/static-init-await-binding-invalid.js`, `test/language/statements/let/syntax/identifier-let-allowed-as-lefthandside-expression-strict.js`, `test/language/statements/let/syntax/let-newline-yield-in-normal-function.js`, `test/language/statements/try/static-init-await-binding-invalid.js`, `test/language/statements/variable/static-init-await-binding-invalid.js`.
  - D38 (Broiler.JS): yield and await expressions in parameters; at the base, accepted.
    test262: `test/language/expressions/class/gen-method-param-dflt-yield.js`, `test/language/expressions/class/static-gen-method-param-dflt-yield.js`, `test/language/expressions/object/method-definition/early-errors-object-method-await-in-formals-default.js`, `test/language/expressions/object/method-definition/generator-param-init-yield.js`, `test/language/statements/class/definition/early-errors-class-method-await-in-formals-default.js`, `test/language/statements/class/gen-method-param-dflt-yield.js`, `test/language/statements/class/static-gen-method-param-dflt-yield.js`.
  - D39 (Broiler.JS): #constructor; a parameter and lexical name collision; let bound by a using head; assignment and update targets; at the base, accepted.
    test262: `test/annexB/language/statements/for-in/bare-initializer.js`, `test/language/expressions/async-arrow-function/early-errors-arrow-formals-body-duplicate.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-constructor.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-static-private-async-gen-meth-constructor.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-static-private-async-meth-constructor.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-static-private-gen-meth-constructor.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-static-private-meth-constructor.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-static-privatename-constructor.js`, `test/language/expressions/logical-assignment/lgcl-and-assignment-operator-non-simple-lhs.js`, `test/language/expressions/logical-assignment/lgcl-nullish-assignment-operator-non-simple-lhs.js`, `test/language/expressions/logical-assignment/lgcl-or-assignment-operator-non-simple-lhs.js`, `test/language/expressions/postfix-decrement/this.js`, `test/language/expressions/postfix-increment/this.js`, `test/language/expressions/prefix-decrement/this.js`, `test/language/expressions/prefix-increment/this.js`, `test/language/identifiers/unicode-escape-nls-err.js`, `test/language/literals/numeric/non-octal-decimal-integer-strict.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-constructor.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-static-private-async-gen-meth-constructor.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-static-private-async-meth-constructor.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-static-private-gen-meth-constructor.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-static-private-meth-constructor.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-static-privatename-constructor.js`, `test/language/statements/for-await-of/async-func-decl-dstr-array-elem-target-simple-strict.js`, `test/language/statements/for-in/head-lhs-cover-non-asnmt-trgt.js`, `test/language/statements/for-in/head-lhs-non-asnmt-trgt.js`, `test/language/statements/for-of/head-await-using-bound-names-let.js`, `test/language/statements/for-of/head-lhs-cover-non-asnmt-trgt.js`, `test/language/statements/for-of/head-lhs-non-asnmt-trgt.js`, `test/language/statements/for-of/head-using-bound-names-let.js`.
  - D41 (Broiler.JS): A super property in a function-valued property that is not a method; at the base, accepted.
  - D46 (Broiler.JS): A declared name conflict Broiler.JS misses (PD21); at the base, accepted on PD21's input; the same in outcome elsewhere.
  - D55 (Broiler.JS): A rule Broiler.JS checks only outside a case clause (PD29); at the base, accepted on PD29's input; the same in outcome elsewhere.
  - B06 (Broiler.JS): The private half of a delete check (binder check B06, 2205); at the base, accepted.
  - P31 (both engines): An AssignmentRestProperty whose target is an object or array literal (EE0037); at the base, accepted at P; the compile throws NotImplementedException.
- **K8**: the grammar failures this engine admitted.
  - P07 (Broiler.JS): Dynamic import grammar: no new import(x), no spread argument, no bare import, yield as an identifier argument in strict code; at the base, accepted at P; import(...a) throws NotImplementedException at K.
    test262: `test/language/expressions/dynamic-import/import-attributes/2nd-param-yield-ident-invalid.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-typeof-import.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-typeof-import.js`.
  - P09 (Broiler.JS): [no LineTerminator here] after async and after let before await; at the base, accepted.
    test262: `test/language/expressions/object/method-definition/early-errors-object-method-async-lineterminator.js`, `test/language/statements/let/syntax/let-newline-await-in-normal-function.js`.
  - P10 (Broiler.JS): do Statement while (...) needs its ; or a line break; at the base, accepted.
    test262: `test/language/asi/S7.9_A9_T8.js`.
  - P11 (Broiler.JS): A declaration where a single Statement stands; L: async function f() {}; at the base, accepted.
    test262: `test/language/statements/do-while/decl-const.js`, `test/language/statements/for-in/decl-const.js`, `test/language/statements/for-of/decl-const.js`, `test/language/statements/for/decl-const.js`, `test/language/statements/labeled/decl-async-function.js`, `test/language/statements/while/decl-const.js`, `test/language/statements/with/decl-const.js`.
  - P12 (Broiler.JS): One default clause at most; nothing before the first clause; at the base, accepted.
    test262: `test/language/statements/switch/S12.11_A2_T1.js`, `test/language/statements/switch/S12.11_A3_T5.js`.
  - P13 (Broiler.JS): ~ is unary only; at the base, accepted.
  - P14 (Broiler.JS): A reserved word is no ArrowParameters; at the base, accepted.
    test262: `test/language/expressions/arrow-function/syntax/early-errors/arrowparameters-bindingidentifier-identifier.js`.
  - P15a (Broiler.JS): Cover grammars to patterns: a rest element not last, with an initialiser or before an elision; an object rest not last; strict yield; ...import.meta; at the base, accepted at P; several throw at K.
    test262: `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-init-ary.js`, `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-init-id.js`, `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-init-obj.js`, `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-not-final-ary.js`, `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-not-final-id.js`, `test/language/expressions/arrow-function/dstr/ary-ptrn-rest-not-final-obj.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-init-ary.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-init-id.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-init-obj.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-not-final-ary.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-not-final-id.js`, `test/language/expressions/arrow-function/dstr/dflt-ary-ptrn-rest-not-final-obj.js`, `test/language/expressions/assignment/dstr/array-elem-init-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/array-elem-nested-array-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/array-elem-nested-obj-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/array-elem-target-yield-invalid.js`, `test/language/expressions/assignment/dstr/array-rest-before-element.js`, `test/language/expressions/assignment/dstr/array-rest-before-elision.js`, `test/language/expressions/assignment/dstr/array-rest-before-rest.js`, `test/language/expressions/assignment/dstr/array-rest-elision-invalid.js`, `test/language/expressions/assignment/dstr/array-rest-init.js`, `test/language/expressions/assignment/dstr/array-rest-nested-array-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/array-rest-nested-obj-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/array-rest-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-id-init-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-prop-elem-init-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-prop-elem-target-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-prop-nested-array-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-prop-nested-obj-yield-ident-invalid.js`, `test/language/expressions/assignment/dstr/obj-rest-not-last-element-invalid.js`, `test/language/expressions/assignmenttargettype/direct-callexpression-as-for-in-lhs.js`, `test/language/expressions/assignmenttargettype/direct-callexpression-as-for-of-lhs.js`, `test/language/expressions/assignmenttargettype/direct-callexpression-in-compound-assignment.js`, `test/language/expressions/assignmenttargettype/direct-callexpression-in-logical-assignment.js`, `test/language/expressions/assignmenttargettype/direct-callexpression.js`, `test/language/expressions/assignmenttargettype/parenthesized-callexpression-in-compound-assignment.js`, `test/language/expressions/assignmenttargettype/parenthesized-callexpression-in-logical-assignment.js`, `test/language/expressions/assignmenttargettype/parenthesized-callexpression.js`, `test/language/expressions/import.meta/syntax/invalid-assignment-target-object-rest-destructuring-expr.js`, `test/language/statements/for-in/dstr/array-elem-init-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/array-elem-nested-array-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/array-elem-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/array-elem-target-simple-strict.js`, `test/language/statements/for-in/dstr/array-elem-target-yield-invalid.js`, `test/language/statements/for-in/dstr/array-rest-before-element.js`, `test/language/statements/for-in/dstr/array-rest-before-elision.js`, `test/language/statements/for-in/dstr/array-rest-before-rest.js`, `test/language/statements/for-in/dstr/array-rest-elision-invalid.js`, `test/language/statements/for-in/dstr/array-rest-init.js`, `test/language/statements/for-in/dstr/array-rest-nested-array-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/array-rest-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/array-rest-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-id-identifier-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-id-init-simple-strict.js`, `test/language/statements/for-in/dstr/obj-id-init-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-id-simple-strict.js`, `test/language/statements/for-in/dstr/obj-prop-elem-init-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-prop-elem-target-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-prop-nested-array-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-prop-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-in/dstr/obj-rest-not-last-element-invalid.js`, `test/language/statements/for-of/dstr/array-elem-init-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/array-elem-nested-array-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/array-elem-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/array-elem-target-simple-strict.js`, `test/language/statements/for-of/dstr/array-elem-target-yield-invalid.js`, `test/language/statements/for-of/dstr/array-rest-before-element.js`, `test/language/statements/for-of/dstr/array-rest-before-elision.js`, `test/language/statements/for-of/dstr/array-rest-before-rest.js`, `test/language/statements/for-of/dstr/array-rest-elision-invalid.js`, `test/language/statements/for-of/dstr/array-rest-init.js`, `test/language/statements/for-of/dstr/array-rest-nested-array-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/array-rest-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/array-rest-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-id-identifier-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-id-init-simple-strict.js`, `test/language/statements/for-of/dstr/obj-id-init-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-id-simple-strict.js`, `test/language/statements/for-of/dstr/obj-prop-elem-init-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-prop-elem-target-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-prop-nested-array-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-prop-nested-obj-yield-ident-invalid.js`, `test/language/statements/for-of/dstr/obj-rest-not-last-element-invalid.js`, `test/language/statements/variable/dstr/ary-ptrn-elem-id-static-init-await-invalid.js`, `test/language/statements/variable/dstr/obj-ptrn-elem-id-static-init-await-invalid.js`.
  - D49 (both engines): EE0032, EE0038: a literal on the left must cover an AssignmentPattern (Broiler.JS's rest positions); at the base, accepted at P and K; T029711 throws at K.
    test262: `test/language/expressions/assignment/dstr/array-rest-init.js`.
  - P18 (Broiler.JS): # x, super.#x, for (#x in ...), ClassHeritage a LeftHandSideExpression; at the base, accepted.
    test262: `test/language/expressions/class/elements/syntax/early-errors/class-heritage-array-literal-arrow-heritage.js`, `test/language/expressions/class/elements/syntax/early-errors/class-heritage-array-literal-async-arrow-heritage.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-private-field-super-access.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-error.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-get-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-set-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-call-expr.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field-init.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-member-expr.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-get-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-set-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field-init.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/super-private-access-invalid.js`, `test/language/expressions/in/private-field-invalid-assignment-reference.js`, `test/language/statements/class/elements/syntax/early-errors/class-heritage-array-literal-arrow-heritage.js`, `test/language/statements/class/elements/syntax/early-errors/class-heritage-array-literal-async-arrow-heritage.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-private-field-super-access.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-error.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-get-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-set-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-call-expr.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field-init.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-member-expr.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-get-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-set-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field-init.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-meth.js`, `test/language/statements/class/elements/syntax/early-errors/super-private-access-invalid.js`.
  - P21 (Broiler.JS): using declarations: a pattern after the first binding; in a case clause; as a single-statement body; await using binding await in a static block; at the base, accepted.
    test262: `test/language/statements/await-using/syntax/await-using-invalid-arraybindingpattern-after-bindingidentifier.js`, `test/language/statements/await-using/syntax/await-using-invalid-objectbindingpattern-after-bindingidentifier.js`, `test/language/statements/await-using/syntax/await-using-invalid-switchstatement-caseclause.js`, `test/language/statements/await-using/syntax/await-using-invalid-switchstatement-defaultclause.js`, `test/language/statements/await-using/syntax/with-initializer-case-expression-statement-list.js`, `test/language/statements/await-using/syntax/with-initializer-default-statement-list.js`, `test/language/statements/await-using/syntax/with-initializer-do-statement-while-expression.js`, `test/language/statements/await-using/syntax/with-initializer-for-statement.js`, `test/language/statements/await-using/syntax/with-initializer-if-expression-statement-else-statement.js`, `test/language/statements/await-using/syntax/with-initializer-if-expression-statement.js`, `test/language/statements/await-using/syntax/with-initializer-label-statement.js`, `test/language/statements/await-using/syntax/with-initializer-while-expression-statement.js`, `test/language/statements/using/static-init-await-binding-invalid.js`, `test/language/statements/using/syntax/using-invalid-arraybindingpattern-after-bindingidentifier.js`, `test/language/statements/using/syntax/using-invalid-objectbindingpattern-after-bindingidentifier.js`.
  - P22 (Broiler.JS): Reserved words where an IdentifierReference or a LabelIdentifier stands; at the base, accepted.
    test262: `test/language/expressions/async-arrow-function/await-as-label-identifier.js`, `test/language/expressions/async-function/await-as-label-identifier.js`, `test/language/expressions/async-function/named-await-as-label-identifier.js`, `test/language/expressions/async-generator/await-as-label-identifier.js`, `test/language/expressions/async-generator/early-errors-expression-label-name-await.js`, `test/language/expressions/async-generator/named-await-as-label-identifier.js`, `test/language/expressions/class/async-gen-method-static/await-as-label-identifier.js`, `test/language/expressions/class/async-gen-method/await-as-label-identifier.js`, `test/language/expressions/class/async-method-static/await-as-label-identifier.js`, `test/language/expressions/class/async-method/await-as-label-identifier.js`, `test/language/expressions/class/elements/async-gen-private-method-static/await-as-label-identifier.js`, `test/language/expressions/class/elements/async-gen-private-method/await-as-label-identifier.js`, `test/language/expressions/class/elements/async-private-method-static/await-as-label-identifier.js`, `test/language/expressions/class/elements/async-private-method/await-as-label-identifier.js`, `test/language/expressions/object/method-definition/async-await-as-label-identifier.js`, `test/language/expressions/object/method-definition/async-gen-await-as-label-identifier.js`, `test/language/keywords/ident-ref-case.js`, `test/language/keywords/ident-ref-catch.js`, `test/language/keywords/ident-ref-default.js`, `test/language/keywords/ident-ref-finally.js`, `test/language/reserved-words/ident-reference-false.js`, `test/language/reserved-words/ident-reference-null.js`, `test/language/reserved-words/ident-reference-true.js`, `test/language/statements/async-function/await-as-label-identifier.js`, `test/language/statements/async-generator/await-as-label-identifier.js`, `test/language/statements/class/async-gen-method-static/await-as-label-identifier.js`, `test/language/statements/class/async-gen-method/await-as-label-identifier.js`, `test/language/statements/class/async-method-static/await-as-label-identifier.js`, `test/language/statements/class/async-method/await-as-label-identifier.js`, `test/language/statements/class/elements/async-gen-private-method-static/await-as-label-identifier.js`, `test/language/statements/class/elements/async-gen-private-method/await-as-label-identifier.js`, `test/language/statements/class/elements/async-private-method-static/await-as-label-identifier.js`, `test/language/statements/class/elements/async-private-method/await-as-label-identifier.js`, `test/language/statements/debugger/expression.js`, `test/language/statements/try/S12.14_A16_T2.js`, `test/language/statements/try/S12.14_A16_T3.js`.
  - P23 (Broiler.JS): A rest parameter is last, with no trailing comma; at the base, accepted.
    test262: `test/language/expressions/async-function/named-rest-params-trailing-comma-early-error.js`, `test/language/expressions/async-function/nameless-rest-params-trailing-comma-early-error.js`, `test/language/expressions/async-generator/named-rest-params-trailing-comma-early-error.js`, `test/language/expressions/async-generator/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/async-gen-method-static/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/async-gen-method/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/async-method-static/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/async-method/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/gen-method-static/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/gen-method/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/method-static/rest-params-trailing-comma-early-error.js`, `test/language/expressions/class/method/rest-params-trailing-comma-early-error.js`, `test/language/expressions/function/rest-params-trailing-comma-early-error.js`, `test/language/expressions/generators/rest-params-trailing-comma-early-error.js`, `test/language/expressions/object/method-definition/async-gen-meth-rest-params-trailing-comma-early-error.js`, `test/language/expressions/object/method-definition/async-meth-rest-params-trailing-comma-early-error.js`, `test/language/expressions/object/method-definition/gen-meth-rest-params-trailing-comma-early-error.js`, `test/language/expressions/object/method-definition/meth-rest-params-trailing-comma-early-error.js`, `test/language/statements/async-function/rest-params-trailing-comma-early-error.js`, `test/language/statements/async-generator/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/async-gen-method-static/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/async-gen-method/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/async-method-static/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/async-method/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/gen-method-static/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/gen-method/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/method-static/rest-params-trailing-comma-early-error.js`, `test/language/statements/class/method/rest-params-trailing-comma-early-error.js`, `test/language/statements/function/rest-params-trailing-comma-early-error.js`, `test/language/statements/generators/rest-params-trailing-comma-early-error.js`.
  - P24 (Broiler.JS): return in a class static block inside a function (EX0033); at the base, accepted.
    test262: `test/language/statements/class/static-init-invalid-return.js`.
  - T21 (Broiler.JS): A private name #x is one token; at the base, # x accepted.
    test262: `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-get-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-set-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-call-expr.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field-init.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-member-expr.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-get-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-set-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field-init.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-gen-meth.js`, `test/language/expressions/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-get-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-accessor-set-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-async-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-call-expr.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field-init.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-field.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-member-expr.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-get-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-accessor-set-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-async-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field-init.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-field.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-gen-meth.js`, `test/language/statements/class/elements/syntax/early-errors/grammar-privatename-whitespace-error-static-meth.js`.
  - T12 (Broiler.JS): _ among an escape's hexadecimal digits; at the base, accepted (\u{0_41} is A).
    test262: `test/language/identifiers/unicode-escape-nls-err.js`.
- **K9**: the regular-expression rows EE0186 to EE0190 and EE0208, refused through the provider, which wraps Broiler.Regex's validate entry (decision D51's order).
  - R20 (Broiler.JS): The validator's missed early errors (EE0186 to EE0190, EE0208); at the base, accepted.
    test262: `test/language/literals/regexp/early-err-arithmetic-modifiers-add-remove-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-add-remove-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-add-remove-multi-duplicate.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-add-remove-s-escape.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-add-remove-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-both-empty.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-code-point-repeat-i-1.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-code-point-repeat-i-2.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-no-colon-1.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-no-colon-2.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-no-colon-3.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-arbitrary.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-combining-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-combining-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-combining-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-d.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-g.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-non-display-1.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-non-display-2.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-non-flag.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-u.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-uppercase-I.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-y.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-zwj.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-zwnbsp.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-other-code-point-zwnj.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-add-remove-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-add-remove-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-add-remove-multi-duplicate.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-add-remove-s-escape.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-add-remove-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-code-point-repeat-i-1.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-code-point-repeat-i-2.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-arbitrary.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-combining-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-combining-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-combining-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-d.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-g.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-non-display-1.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-non-display-2.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-non-flag.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-u.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-uppercase-I.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-y.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-zwj.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-zwnbsp.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-other-code-point-zwnj.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-should-not-case-fold-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-should-not-case-fold-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-should-not-case-fold-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-should-not-unicode-case-fold-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-reverse-should-not-unicode-case-fold-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-should-not-case-fold-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-should-not-case-fold-m.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-should-not-case-fold-s.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-should-not-unicode-case-fold-i.js`, `test/language/literals/regexp/early-err-arithmetic-modifiers-should-not-unicode-case-fold-s.js`, `test/language/literals/regexp/early-err-bad-flag.js`, `test/language/literals/regexp/early-err-dup-flag.js`, `test/language/literals/regexp/early-err-flags-unicode-escape.js`, `test/language/literals/regexp/early-err-modifiers-code-point-repeat-i-1.js`, `test/language/literals/regexp/early-err-modifiers-code-point-repeat-i-2.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-arbitrary.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-combining-i.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-combining-m.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-combining-s.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-d.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-g.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-non-display-1.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-non-display-2.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-non-flag.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-u.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-uppercase-I.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-y.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-zwj.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-zwnbsp.js`, `test/language/literals/regexp/early-err-modifiers-other-code-point-zwnj.js`, `test/language/literals/regexp/early-err-modifiers-should-not-case-fold-i.js`, `test/language/literals/regexp/early-err-modifiers-should-not-case-fold-m.js`, `test/language/literals/regexp/early-err-modifiers-should-not-case-fold-s.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-01.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-02.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-03.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-04.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-05.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-06.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-07.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-08.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-09.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-10.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-11.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-12.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-13.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-14.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-15.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-16.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-17.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-18.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-19.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-20.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-21.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-22.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-23.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-24.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-25.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-26.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-27.js`, `test/built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-28.js`, `test/language/literals/regexp/invalid-optional-lookbehind.js`, `test/language/literals/regexp/invalid-optional-negative-lookbehind.js`, `test/language/literals/regexp/invalid-range-lookbehind.js`, `test/language/literals/regexp/invalid-range-negative-lookbehind.js`.
- **K10**: the rows SJL-14's correspondence adds, the inherited-context probes' rows IC1 to IC7 and the side-by-side run's W1a to W1c.
  - N11 (Broiler.JS): A refusal at the end of input is anchored at the end; at the base, anchored at 0, 0.
    test262: `test/language/asi/S7.9_A9_T6.js`.
  - N25 (Broiler.JS): A strict caller's eval text is positioned in its own text; at the base, one line below (the "use strict"; prefix).
  - N26 (Broiler.JS): A hashbang may begin a strict caller's eval text; at the base, refused ("Unexpected token Negate").
  - R24 (Broiler.JS): A super call in a base-class constructor's eval is an early SyntaxError; at the base, admitted at the parse; TypeError at run time.
    test262: `test/language/expressions/async-arrow-function/early-errors-arrow-body-contains-super-call.js`.
  - R36 (Broiler.JS): A strict caller's eval admits a class element named by a strict reserved word; at the base, refused by the reserved-word re-scan.
  - T24a (Broiler.JS): A regular expression or a division after a line terminator or a line comment; at the base, a/b/g across a line break read as a; /b/g.
  - T24b (Broiler.JS): A regular expression after a } that closes an expression; at the base, P accepts; K refuses "Undefined binary operation RegExLiteral" (stage E), or completes with the left operand before ; or the end (decision D-t24).
  - T24c (Broiler.JS): A regular expression after of in a for-of head, after extends, after export default; at the base, read as division and refused.
  - T24d (both engines): A regular expression after a for await (...) head; at the base, refused.
  - T24e (both engines): A regular expression after a prefix ++ or --; at the base, refused.
  - T24f (both engines): A regular expression after await used as an identifier (Script); at the base, P accepts; K refuses (stage E), or completes with the left operand (decision D-t24).
  - D40 (both engines): A reserved word as an import specifier without as; at the base, accepted at P and K.
  - D42 (Broiler.JS): Duplicate parameters in a sloppy async function or generator; at the base, refused, where only some lists are early errors (completeness.md section 7).
  - D63 (Broiler.JS): The rows Broiler.JS checks in StrictModeValidator, which never enters a case or default clause; at the base, accepted at P and K inside a case clause (class F on this side, not E).
  - P02 (Broiler.JS): using and await using at a module's top level are allowed; at the base, refused ("'using' is not allowed at the top level of a script").
    test262: `test/language/statements/await-using/syntax/await-using-allowed-at-top-level-of-module.js`, `test/language/statements/await-using/syntax/await-using.js`, `test/language/statements/using/syntax/using-allowed-at-top-level-of-module.js`, `test/language/statements/using/syntax/using.js`, `test/staging/explicit-resource-management/await-using-in-top-level-module.js`.
  - P05c (Broiler.JS): A line break before an import attribute's string key; at the base, refused.
  - P06a (Broiler.JS): The import phases' call forms under their flag: the negatives; at the base, new import.defer(x) accepted; import.defer(...a) throws NotImplementedException at K.
    test262: `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-assignment-expression-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-arrow-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-await-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-arrow-function-return-await-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-await-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-function-return-await-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-async-gen-await-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-block-labeled-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-do-while-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-braceless-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-else-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-function-return-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-braceless-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-if-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-while-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-expression-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/nested-with-import-source-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-import-defer-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-import-defer-no-rest-param.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-import-source-no-new-call-expression.js`, `test/language/expressions/dynamic-import/syntax/invalid/top-level-import-source-no-rest-param.js`.
  - P16b (Broiler.JS): No semicolon is inserted for either of a for statement's head semicolons; at the base, a line break after a var, let or const declaration accepted at P and K.
  - P26 (both engines): The dynamic function's parameters and body parsed alone; at the base, Function('/*', '*/){') and Function('a', '}); (function(){') accepted.
  - D61 (both engines): EA0010 to EA0012: the dynamic function's parameters, body and assembled source; at the base, SyntaxError at run time only.
    test262: `test/annexB/built-ins/Function/createdynfn-no-line-terminator-html-close-comment-params.js`, `test/built-ins/Function/StrictFunction_reservedwords_with.js`, `test/built-ins/Function/15.3.2.1-11-1-s.js`.
  - R12 (Broiler.JS): Tests that assert acceptance past the nesting bound; at the base, accepted (stack segmentation).
    test262: `test/language/statements/function/S13.2.1_A1_T1.js`.
  - R13 (Broiler.JS): Tests that assert acceptance past the tree-depth bound; at the base, accepted.
  - D11 (Broiler.JS): The scope-close timing of a declared-name conflict (JSD-0083 decision D11); at the base, refused when the scope closes, after later tokens.
  - IC1 (Broiler.JS): Eval in a function that is itself eval code keeps the function's context; at the base, every direct eval of new.target inside a function compiled by eval refused; Function's super checks skipped inside eval code.
  - IC2 (Broiler.JS): Eval in a class field initialiser (instance, static, or an arrow in one) is strict (class code is strict); at the base, sloppy: var public admitted.
  - IC3 (Broiler.JS): new.target in an arrow in a field initialiser is undefined; at the base, the constructor.
  - IC4 (Broiler.JS): A static field initialiser's and a computed key's eval sees the class's private names; at the base, refused "Private name is not declared".
  - IC5 (Broiler.JS): A computed key's eval sees the enclosing function's arguments; at the base, typeof arguments is "undefined".
  - IC6 (Broiler.JS): A super call in a derived constructor's eval, after super(), in a class with fields, is admitted at the parse (and throws ReferenceError); at the base, refused at the parse ("Unexpected super call in eval code").
  - IC7 (both engines): Eval in a class element's computed key is strict (class code is strict); at the base, sloppy: var public admitted (Broiler.VM answers the same).
  - W1a (Broiler.JS): A destructuring pattern's property without an initializer has none (found at W1, SJL-14.2, review of 2026-11-03); at the base, the initializer of the property before it is carried onto it (AstExpression init declared outside the loop, FastParser.AssignmentLeftPattern.cs:66): var {a: r = 0, b: s} = {} binds s to 0, in declarations, parameters and rest parameters.
    test262: `test/language/rest-parameters/object-pattern.js`.
  - W1b (Broiler.JS): new new X(a)() is new (new X(a))() (found at W1, SJL-14.2, review of 2026-11-03); at the base, read as new ((new X(a))()): the outer new takes the call's arguments, so the inner result is called ("undefined is not a constructor").
    test262: `test/staging/sm/class/superCallBadNewTargetPrototype.js`.
  - W1c (Broiler.JS): A var in a class static block is scoped to the block, not hoisted out of it (found at W1, SJL-14.2, review of 2026-11-03); at the base, the name joins the enclosing program's HoistingScope; no run-time difference found.
    test262: `test/language/statements/class/static-init-scope-var-close.js`, `test/language/statements/class/static-init-scope-var-open.js`, `test/language/expressions/class/decorator/syntax/class-valid/decorator-member-expr-private-identifier.js`.

### Regular expressions move to Broiler.Regex (2026-11-17, milestone SJL-11.5, on branch `sjl-11-5`, not merged)

*(Noted 2026-12-27.)* **Broiler.VM names the same Broiler.Regex, `0.1.0-preview.6`, since 2026-12-24, and the two repositories move to another version together**
(Broiler.VM's JSD-0090). *(Both name `0.1.0-preview.7` since 2026-12-30.)* A process that holds both engines loads one copy of the library, and a `0.1` preview does not say when its surface breaks.

Every regular expression, with or without `u` or `v`, is compiled and matched by Broiler.Regex, `0.1.0-preview.6`,
the version `Directory.Packages.props` pins since Broiler-Platform/Broiler.JS#1119. The `RegExp` constructor and
`RegExp.prototype.compile` compile through Broiler.Regex's `Compile`, its flags through `RegexFlagsText`, and every
match, `exec`, `test`, `@@match`, `@@matchAll`, `@@replace`, `@@search`, `@@split` and the public `JSRegExp.Match`,
`Split` and `Replace`, runs through its offset entry. A regular-expression literal is checked by its validate entry in
the scanner, and `RegExp.escape` and `source` are its text helpers' (requirement R9). The area verdict is "Regular
expressions (SJL-11.1)" in [`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md); the rows below are
Broiler.VM's `docs/evidence/sjl-11-001/correspondence.md`, and its JSD-0081's decisions D7, D10 and D20 to D23.
*(Noted 2026-11-19: the heading reads "on branch `sjl-11-5`, not merged". The change merged to the default branch on
2026-11-19 in Broiler-Platform/Broiler.JS#1126, as `b2b226cd3158f0b7d990a3f4fecbe75b259b4fa1`, the after commit of
bundle [`sjl-11-001`](../docs/evidence/sjl-11-001/README.md), whose README records its after runs; the heading and the
entry are left as written.)*

**The policy** (decisions D7 and D10), as Broiler.VM passes it: no meter and no step ceiling; a frame ceiling of
`1 << 20` and a trail ceiling of `1 << 21`, a ceiling reached being a catchable `RangeError` ("Maximum regular
expression backtracking frames exceeded", or "trail"), never a no-match; and a nesting limit of 512, the pattern's own
disjunction depth 1 and each group adding 1, so 511 nested groups compile and 512 are a `SyntaxError`. Patterns this
engine accepted at every depth that did not end its process (rows S3 and S3b), and matches that ran on .NET past those
ceilings, are listed refusals, the rule's class C3 (L): `/^(?:a|b)*$/.test("a".repeat(2000000))` is a `RangeError`, where
it answered `true`.

**What stays this engine's:** its `RegExp` objects, `lastIndex`, the `Symbol` protocols, species, `GetSubstitution`'s
evaluation, the legacy statics (`LegacyRegExpState`), argument conversion and its errors. The scanner's reading of an
invalid literal as a division stays, SJL-14's (row S9).

**Where they were**, each deleted (decision D20):
- in `JSRegExp` (`Broiler.JavaScript.BuiltIns`): the translator, every member from `ClampLargeQuantifiers` to
  `HexValue` that is not object-model code, with the Unicode-sets translator `JSRegExp.UnicodeSets.cs`; the routing
  (`GapScan`, `TryRouteToBroiler`, `FromNet`), the overflow fallback to .NET and the .NET `value` field; both
  `CreateRegex` overloads; `ParseFlags` and `BuildFlagsString`, onto `RegexFlagsText.Parse` and `Format`; and the escape
  helpers `TryAppendEscape` and `EscapePatternSource` with theirs, onto `RegexEscaper.EscapeString` and
  `EscapePattern`;
- in `Broiler.JavaScript.Parser`: `RegExpValidator`, which validated with .NET; and in `FastScanner`, the rewrite of a
  literal's braced `\u{…}` escapes (`DecodeBracedUnicodeEscapes`, `TryDecodeBracedUnicodeEscapes`) and the
  parenthesis-balance patch (decision D22); the scanner's check calls Broiler.Regex's validate entry instead, and the
  bridge's provider (`BridgeRegularExpressions`) wraps the same entry (SJL-14's decision D51);
- in `Broiler.JavaScript.Ast`: the regular-expression prechecks, `RegExpGroupNames` (`FirstError`, `FirstDuplicate`
  and the rest) and `JSUnicodePropertyNames` (`FirstRefused`);
- in `String.prototype.search`: the direct `value.Match` call; a `RegExp` whose `@@search` is undefined or null now
  reaches a regular expression only through RegExpCreate and an Invoke of `@@search` (row M6);
- the tiering of a .NET `Regex` (decisions D20 and D21), whose only input was the .NET matcher deleted above:
  `RegexTiering` (`RegExp/RegexTiering.cs`), with its environment switch `BROILER_JS_REGEX_TIERING`, and
  `RegexTieringDiagnostics` (`RegExp/RegexTieringDiagnostics.cs`); with them their own tests, `RegexTieringTests`, and
  the benchmark that measured only them, `RegexTieringMetrics`, with its `--regex-tiering` emitter.
  `--specializing-tier`'s counters drop the `regexPatternsBuilt`, `regexRaces`, `regexRacesPromoted`,
  `regexVerdictsReused`, `regexVerdictsReusedPromoted`, `regexRaceRounds` and `regexRaceDetail` fields they read from
  `RegexTieringDiagnostics`. Setting `BROILER_JS_REGEX_TIERING` changes nothing, as it already did not once the .NET
  matcher was gone.

**Kept:** `RegExpUnicodeValidator`, namespace `Broiler.JavaScript.Runtime`, held by `Ast` and forwarded by `Runtime`:
an SJL-D-25 (a) forwarder whose body is a call of `BroilerRegex.Validate` under `u` (decision D21). `JSRegExp.Match`,
`Split` and `Replace`, and `JSRegExp.CaptureGroupMap`, built from Broiler.Regex's group names. `Ast` and `Parser`
reference Broiler.Regex with its compile assets private, so that its namespace does not hide .NET's `Regex` in the
projects that reference them.

**Removed public members** (SJL-D-25 (c), decision D21): both `JSRegExp.CreateRegex` overloads, after the consumer
check the records ask for, an organisation-wide code search of 2026-11-17 (`gh search code "CreateRegex" --owner
Broiler-Platform`), which finds them only in this repository and in Broiler's `docs/broiler-js-gaps-closed.md`, a
document. `RegexTiering` (`EnvironmentVariable`, `PromotionThreshold`, `Enabled`, `ResetForTests`) and
`RegexTieringDiagnostics` (`Enabled`, `RacesRun`, `RacesPromoted`, `VerdictsReused`, `VerdictsReusedPromoted`,
`RaceRounds`, `PatternsRebuilt`, `Races`, `Reset` and the `RaceRecord` struct), after the same check of 2026-11-17
(`gh search code "RegexTiering"`, `"RegexTieringDiagnostics"` and `"BROILER_JS_REGEX_TIERING"`, each `--owner
Broiler-Platform`), which finds them in this repository only, in its code, its tests, its benchmarks and its records.
None of the searches of 2026-11-17 finds the Broiler.Unicode test-only copies that the search of 2026-10-19 found.

**Corrections** (decision SJL-D-16 (a)), by row of the correspondence, each where Broiler.Regex follows the
specification where this engine did not. The rule of bundle [`sjl-11-001`](../docs/evidence/sjl-11-001/README.md) names
them in [`decision-rule.md`](../docs/evidence/sjl-11-001/decision-rule.md) and its revision of 2026-11-17,
[`decision-rule-revised-2026-11-17.md`](../docs/evidence/sjl-11-001/decision-rule-revised-2026-11-17.md):
- **The literal check** (decision D22), closed by the scanner's call of the validate entry:
  - **S2b**, a reference spelled with an escape, `/(?<A>x)\k<\u0041>/`, is admitted, as the constructor admitted it;
  - **S7**, a quantified look-behind without `u`, `/(?<=a)?/`, is refused: test262's
    `language/literals/regexp/invalid-optional-lookbehind.js`, `invalid-optional-negative-lookbehind.js`,
    `invalid-range-lookbehind.js` and `invalid-range-negative-lookbehind.js` pass, where they failed;
  - **S8**, the `v` flag's reserved syntax and syntax characters, `/[(]/v` and `/[\q{/}]/v` among them, is refused:
    `built-ins/RegExp/prototype/unicodeSets/breaking-change-from-u-to-v-01.js` to `-28.js` but `-03.js` pass, where they
    failed;
  - **S11**, a literal's errors reported early, not when it is evaluated: the invalid modifiers, `/(?ii:a)/` and the
    row's others, and the `v`-mode classes; the 30 `language/literals/regexp/early-err-modifiers-*` and
    `early-err-arithmetic-modifiers-*` files the rule names pass, where they failed;
- **S2a**, a name spelled once with an escape and once without in one alternative, `(?<\u0061>x)(?<a>y)`, is refused;
- **S5's class case** (decision D-s5), `\k` in a class beside a named group without `u`, `/(?<a>.)[\k]/`, is admitted as
  the letter, as B.1.2 reads it;
- **S10's class case**, `[\uD83D\u{DC38}]` under `u`, is two lone surrogates, not one astral code point; a `u`
  pattern went to Broiler.Regex at this branch's first parent already, so it answers so there too;
- **F3's** `(?x:a)` (decision D-widen) is refused;
- **case-insensitive matching through .NET**: **M2**, Kelvin U+212A against `[a-z]` or `k` without `u` (bundle
  `sjl-7-001`'s F2), and the Ohm sign U+2126 against `[\u03C9]`: `/[a-z]/i.test("\u212A")` is `false`, where it was
  `true`; **M2a**, U+0130 and U+0131 under `tr-TR` and `lt-LT`, and **M15**, `i` and `I` under them, are corrected
  already at this branch's first parent, and do not move here: since SJL-9's clause 8 (`0705e80b`, 2026-11-12) the
  translator built every .NET `Regex` with `RegexOptions.CultureInvariant`, so no host culture moved its case folding,
  and Broiler.Regex reads none. This branch ran their inputs under the default culture only; part D's runs under
  `tr-TR` and `lt-LT` are the rule's; **M2b**, U+1F80 against U+1F88, `false` where it was `true`; and **U3**, U+A7CE
  against U+A7CF, `true` where it was `false`, under Unicode 17.0.0's data through the Unicode owner's provider (class C5,
  decision SJL-D-6 (c));
- **M3**, .NET's line terminators (bundle `sjl-7-001`'s W5): `^` and `$` under `m` at U+2028 and U+2029,
  `/^b/m.test("a\u2028b")` being `true` where it was `false`, and `$` without `m` no longer matching before a final
  LF, `/a$/.test("a\n")` being `false` where it was `true`;
- **M4**, the matches of half a surrogate pair from a `lastIndex` inside it under `u` or `v`: the matcher starts from the
  pair, and the step moves only its start, never the reported `index` or substring (decision D23); the empty match there,
  decision D41's implementation-defined case, is reported at the pair's first unit, the corpus's `per-engine.broiler-js`
  answer;
- **M6**, `String.prototype.search`'s direct call (above): `"abc".search(r)` for `r = /b/` with an own `@@search` of
  `undefined` is `-1`, the search for `"/b/"`, where it was `1`;
- **T1**, a literal's `source`: `/\u{1F600}/u.source` is `\u{1F600}`, the text the literal holds, as its constructor
  twin's is, where it was `\ud83d\ude00`;
- **with Broiler.Regex `0.1.0-preview.4`**: B1 (a shortened match and the no-match of a long greedy run, widened to
  `/^[a]*$/u`), B2 (a wrong index), B3 (a flipped look-around), B5 (the stack guard's fallback, to .NET and to no
  match), B8 (the process abort of a flat sequence), S3b's process abort at the deepest nesting and M7's look-behind
  back-reference inside a pair. Since #1119 this branch's first parent already routes those patterns to
  `0.1.0-preview.6`, so each may already follow the specification there and not move here, as B1's `/^[a]*$/u` over
  10,000,001 `a` and M7's `foo(.+)bar\1` under `u` do not on this branch's probes; S3b's 200,000 nested groups are now
  the nesting limit's `SyntaxError` (class C3), where they compiled;
- **the reference arms' rows** (decisions D-jsrows, D-jsexec and D-jsrest), each a construct the translator or its
  routing answered otherwise and Broiler.Regex answers as the text does: **S12**, patterns the grammar refuses that the
  constructor accepted (a quantified assertion, a lone quantifier, an invalid escape under `u` or `v`, a lone syntax
  character, a trailing backslash, an unterminated class, a range as an operand of `&&`, an escaped modifier); **S13**,
  patterns an early error refuses that it accepted (a decimal escape past the group count, a class range out of order,
  an undefined group name, a braced quantifier after an assertion, a negated class with strings); **S14**, patterns
  without `u` or `v` that B.1.2 admits and it refused (`\p{…}`, `\P{…}` and `\u{…}` among them, and those refused only
  under `s`); **S15**, a quantifier bound past 2^31 − 1 refused under `i`; **M8**, `\b` and `\B` beside a non-ASCII
  letter by .NET's word set, case pairs no row records, an empty `\q{}`; **M9**, an `exec` .NET threw on; **M10**, a
  group name the translator rewrote; **M11**, the empty iteration of a `?` that .NET kept; **M12**, `\p{…}`, `\P{…}`
  and `\a` in a class without `u` or `v`; **M13**, `-[…]` in a class read as a subtraction; **M14**, `\-` in a class
  read as starting no range; **M15**, `i` and `I` under `tr-TR` and `lt-LT` (corrected already at the first parent,
  above); **M16**, `\c` with no control letter;
  **M17**, a group name written with `\u{…}`; **M18**, `\k<…>` written with `\u{…}`; **M19**, a legacy octal escape
  in a nullable loop; **M20**, a legacy octal escape before `\d` in a class; **M21**, `\S` in a class; **M22**, an empty
  group under a lazy quantifier with a minimum of 1; **M23**, `^` or `$` as a member of a class under `m`; **M24**, a
  back-reference to a group that has not participated, without .NET's ECMAScript option; **M25**, a letter expanded
  inside a modifier group that removes `i`; **M26**, a class with `\W`, `\p{…}` or `\P{…}` under `i`; and **M27**, a
  loop over `\D` or a negated class of ASCII word characters before `\b`, which .NET made atomic: `new RegExp("^*")`
  is a `SyntaxError` (S12), where it was built. No test262 file the rule names its corrections from is explained by
  these rows. Several of their constructs already reached Broiler.Regex `0.1.0-preview.6` at this branch's first
  parent, through the routing, and answer alike there.

**A change no row names: the `y` flag on the members that do not go through `exec`.** `IJSRegExp.IsMatch`, which
`assert.match` calls, and the public `JSRegExp.Replace` now try a sticky pattern at the start of each step alone, as
`exec` from `lastIndex` 0 and `RegExp.prototype[@@replace]` do, and the public `JSRegExp.Split`, which
`String.prototype.split` calls when a `RegExp`'s `@@split` is `undefined` or `null`, ignores the flag, as
`RegExp.prototype[@@split]` does in effect, its splitter being sticky whatever the flags and tried at every position.
At this branch's first parent the three honoured `y` only for a pattern routed to Broiler.Regex (a `u` or `v`
pattern or a gap shape) and ignored it for one the translator answered: `assert.match("ba", /a/y)` now throws, where
it passed, and `"bab".split(/a/uy)` with `@@split` removed is `["b", "b"]`, where it was `["bab"]`. That `split`
fallback is not the specification's either, which converts the separator with ToString when no `@@split` applies (as
row M6 reads `search`); it is not on the deletion list (decision D20), and is left as it is, for a later change.
*(Noted 2026-11-19: "A change no row names" held until Broiler.VM's correspondence gained row M28, "The `y` flag on
the members of Broiler.JS that answer without `RegExpBuiltinExec`", merged in Broiler-Platform/Broiler.VM#220 as
`79d72805`, a correction of Broiler.JS in two halves: `IsMatch` and the public `Replace`, which this change corrects,
and the `split` fallback, a correction it does not make. The rule's revision of 2026-11-18,
[`decision-rule-revised-2026-11-18.md`](../docs/evidence/sjl-11-001/decision-rule-revised-2026-11-18.md), lists row
M28 in part A's list of this engine's corrections in those two halves, so the change is now listed by row M28; the
heading and the paragraph are left as written.)*

`\0` before a non-ASCII digit is Broiler.Regex's alone and not observable here (row S4); B4, uncharged alternation, is
not observable here, since this engine passes no meter; and an invalid literal read as a division stays SJL-14's (row
S9).

**test262** (`ccaac100`, original variant, negative tests included, `TZ=UTC`, locally through the shell, not the
rule's runs): over `built-ins/RegExp`, `language/literals/regexp`, `annexB/built-ins/RegExp`,
`annexB/language/literals/regexp`, staging's `built-ins/RegExp` and the String methods that take a regular expression,
the 61 files of rows S7, S8 and S11 that failed at this branch's first parent pass, no file that passed fails, and
`built-ins/RegExp/proto-from-ctor-realm.js`, a realm's, still fails. Every file whose front matter lists
`regexp-duplicate-named-groups` passes, as before, the four Broiler.RegEx's task 2.10 leaves to its host job among them.

**The corpus** (revision 41, `TZ=UTC`, no `LANG`): every vector's difference is classified, and each of the 169
`divergence.broiler-js` fields of `conformance/vectors/regexp/` reports that it no longer holds, by row: B8 1, F3 1,
M2 4, M2b 3, M3 15, M6 4, S2a 5, S2b 3, S3 14, S3b 3, S5 4, S7 11, S8 65, S11 29, T1 4 and U3 3. Row S3's and S3b's
fields classified the nesting this engine accepted, which the limit now refuses (class C3). A corpus revision that
retires them follows the merge, as for the earlier areas; none is made here.

**Tests.** The tests of behaviour that stays run unchanged through Broiler.Regex. Three expectations move with the
rows that name them, each test keeping its input: `BuiltInsTests.RegExp_Unicode_CodePoint_Literal_Source_RoundTrips_For_ScriptHost_Test262_Cases`
reads `\u{1d306}` as `source` (row T1); `RegExpConstructorEarlyErrorTests` and the parser's
`RegExpLiteralEarlyErrorTests` read `(?<a>.)[\k]` as valid (row S5's class case, decision D-s5); and the parser's
`/[\q{/}--[a]]/v` moves from a theory that admits it to one that refuses it (row S8). `SharedUnicodeTests`' two tests
of the translator's path (decision D21, "`SharedUnicodeTests.cs:204-235` is rewritten") run their inputs through the
constructor, with the same answers, and the second also tries `LC` and `Cased_Letter`, the two General_Category names
the translator's table had no .NET form for, so it holds all 80 of ECMA-262's. `RegExpEngineConsistencyTests` adds
three tests of the `y` flag above. `RegexTieringTests` is deleted with the types it tests, as decisions D20 and D21
list it ("Their own tests are deleted with them"); its test of a hot pattern had failed on this branch since no
`RegExp` reached the tiering of a .NET `Regex`. No library under `Broiler.ECMAScript/` changes.

### `Intl.Collator` and `String.prototype.localeCompare` move to the shared collator (2026-11-15, milestone SJL-17.5)

`JSIntlCollator` compares through `Broiler.ECMAScript.Intl`'s `UcaCollator` (the Unicode Collation Algorithm over CLDR
48.2.0's root collation with UCA 17's implicit weights), over the collation tables `BuiltIns` has embedded since SJL-9.5
(`collation-root.bin`, `collation-tailorings.bin` and `collation-settings.txt`, the data home's for this engine's list),
for the locales and collations Broiler.VM's JSD-0084, decision E3, lists: the root, and CLDR 48.2.0's tailorings for `de`
(phonebook and search), root search, `en`, `es` and `sv` (standard, search and traditional) and `th`. `localeCompare`
goes through the same Collator. The constructor reads its options in the specification's order, and the Collator's
`co`, `kf` and `kn` keys resolve through the shared library's ResolveLocale over the Collator's data. The area verdict
is "Collation (SJL-17.1)" in [`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md); the rows below
are Broiler.VM's `docs/evidence/sjl-17-001/correspondence.md`.

**What stays this engine's:** an optional host provider, `HostCollationProvider`, the host's `CompareInfo` after
Broiler.Unicode's NFD, for every locale decision E3 does not list (CJK among them) and for a collation the shared data
does not carry for a listed locale (`emoji` and `eor`, which the host resolves for every locale and applies for none, as
before), and for the sort collation CLDR 48.2.0 gives a region or variant of a listed language in a file of its own that
the data home does not pin (`de-AT`'s phonebook and `en-US-posix`'s standard), which the host compared before and still
does; where the host has no collation data, under invariant globalization, the shared collator compares instead. The host
provider compares as before: it maps `sensitivity` and `ignorePunctuation` onto `CompareOptions` (so it ignores symbols
too), and `numeric` and `caseFirst` are resolved and reported but not applied, so none of the corrections O5a, O5b, O7
and O8 below holds for the locales and collations it compares, `en-u-co-emoji` and `de-u-co-eor` among them, when the
host has collation data. *(Revised 2026-11-16, at the review of SJL-17.5: the regional collations, and the host
provider's options.)* The default-locale provider (row O15), this engine's `Intl.Collator` objects, their errors and `localeCompare`'s coercion
(row O13), and its meter, which is none (decision E7, row O17), stay.

**Where they were**, each deleted (decision E11, with the owner's ruling of 2026-11-11 on SJL-9's clause 7, "Fix (1);
move (2) to SJL-17"):
- in `JSIntlCollator`: `ResolveCompareInfo` for the covered locales, `StripIgnorablePunctuation` and its tie-break (row
  O19), the `CompareOptions` mapping for the covered locales, the hard-coded Thai default
  (`LocaleDefaultIgnorePunctuation`, decision E5), `StripUnicodeExtension`, `TryGetUnicodeExtension`,
  `IsCollationAvailableForLocale` and `TryGetOwnOption`;
- in `JSIntl`: `GetUnicodeExtensionType`, `RemoveUnicodeExtensionKeyword`, `ReflectExtensionKeyword`,
  `CanonicalizeCollation`, `CollatorRelevantKeys` and `NoRelevantKeys`, and `ResolveLocaleFromCanonical`'s keyword
  filter (the Segmenter, its last reader, has no relevant key);
- moved, into `HostCollationProvider`: `NetCollationSuffix`, and, for the locales and collations the provider serves
  and only for them, the host's comparison that was `ResolveCompareInfo` with its `CompareOptions` mapping.

**The public types stay** with every public member (decision SJL-D-25 (a);
[`docs/public-api.md`](../docs/public-api.md), "Public API changes, 2026-11-15").

**Corrections** (decision SJL-D-16 (a)): the correspondence's column "Correction of Broiler.JS", row by row, each where the
shared collator follows the pinned text where this engine did not; O5a, O5b, O7 and O8 for the locales and collations the
shared collator compares, the others for every locale. Each classified `divergence.broiler-js` field the list
names reports that it no longer holds in this engine's run of the corpus on this change, and the corpus revision that
retires them follows the merge, as revision 38 followed SJL-9.5's:

- **`ignorePunctuation` ignores spaces and punctuation, and not symbols** (O5a), CLDR's root's variable range:
  `new Intl.Collator("en", { ignorePunctuation: true }).compare("a+b", "ab")` is `-1`, where it was `0`; `"a-b"` and
  `"ab"` still compare `0`. Vectors (reason `js-o5a`): `intl/collation/options/ignore-punctuation/0045`, `0053` to
  `0057`, `0067`, `0075` to `0079`, and 26 pairs of `intl/collation/root/collationtest-shifted/`, `0021` to `0121`.
- **`sensitivity` below the tertiary strength folds width** (O5b, decision E-o5b): `"a b"` and `"a b"` compare `0`
  at `base`, and `"a"` and fullwidth `"ａ"` at `accent`, where they compared unequal. Vectors (reason `js-o5b`):
  `intl/collation/options/sensitivity/0010`, `0026`, `0041`, `0057`, `0073`, `0089`,
  `intl/collation/options/ignore-punctuation/0023`, `0029`, and `intl/collation/root/compatibility/0011`, `0012`, `0026`,
  `0027`.
- **`numeric` and `caseFirst` are applied** (O7, O8), where they were resolved and reported but not applied:
  `new Intl.Collator("en", { numeric: true }).compare("a2", "a10")` and `"a2".localeCompare("a10", "en-u-kn")` are `-1`,
  where they were `1`; `new Intl.Collator("en", { caseFirst: "upper" }).compare("a", "A")` is `1`, where it was `-1`.
  Vectors: reason `js-o7`, 85 of `intl/collation/options/numeric/`, `0001` to `0198`; reason `js-o8`, 59 of
  `intl/collation/options/case-first/`, `0001` to `0159`. The `orderings` reference dataset's lines that ask for
  `numeric` or `caseFirst`, lines 7, 8, 10, 16, 17, 20, 26 and 27 (O18), are the ones these corrections move; bundle
  [`sjl-17-001`](../docs/evidence/sjl-17-001/README.md)'s part B reads them at the after commit, in SJL-17.6. *(Revised
  2026-11-16, at the review of SJL-17.5: this sentence stated part B's outcome before the rule's run.)*
- **The constructor reads its options in the specification's order, each once, and refuses a malformed `collation`**
  (O10): `usage`, `localeMatcher`, `collation`, `numeric`, `caseFirst`, then the locale is resolved, then `sensitivity`
  and `ignorePunctuation`, where the locale was resolved first, `localeMatcher` read before `usage`, `caseFirst` read
  twice and `collation` last; `new Intl.Collator("en", { collation: "a" })` is a `RangeError`, where it resolved
  `default`. No test262 verdict moves with it (`constructor-options-throwing-getters.js` does not see the order).
- **The bound `compare` is made once and kept** (O12, decision E8): `c.compare === c.compare` is `true`, where every get
  made a new function. No test262 verdict moves with it (`bound-to-collator-instance.js` does not test identity).
- **Under invariant globalization no comparison falls back to code-unit order** (O14, decision E4): every request
  resolves as the available-locale policy says (`en-US` and `en`, JSD-0082's decision D7) and collates by the root,
  where every comparison was ordinal: `"a".localeCompare("B")` is `-1`, where it was `1`, and `"ä"` sorts after
  `"a"` and before `"b"`. Bundle `sjl-17-001`'s [`invariant-probe.js`](../docs/evidence/sjl-17-001/invariant-probe.js)
  and its expected file hold it; part C reads them at the after commit, in SJL-17.6. *(Revised 2026-11-16, at the review
  of SJL-17.5: this sentence stated part C's outcome before the rule's run.)*

**Data changes** (class C5), each with its decision:
- **CLDR 48.2.0's root and the tailorings of decision E3's list replace the host's ICU for the listed locales** (O1, O2,
  O3, O16):
  - the root's order across scripts is unchanged on the correspondence's inputs (O1);
  - UCA 17's weights replace the host's ICU's (UCA 15.1 on ICU 74.2) (O2): reason `js-o2`'s pairs,
    `intl/collation/root/collationtest-non-ignorable/0009` and `intl/collation/root/collationtest-shifted/0136`, `0137`,
    `0140`, `0141`, `0143`, `0373`, are in order;
  - Han across blocks takes UCA 17's implicit weights by block, the owner's decision E-o3h of 2026-11-02 (O3):
    `"中".localeCompare("𠀀")` is `-1`, where the host's radical-and-stroke order gave `1`; corpus revision
    40 restates this engine's expectation on the 34 `impl-defined` Han vectors of `intl/collation/root/han/` and
    `intl/collation/root/scripts/` to Broiler.VM's, the implicit weights', and reason `js-o3`'s four vectors of CJK
    Extension J (`han/0001`, `0010`, `0058`, `0059`) report that they no longer hold;
  - German phonebook and search, root search, `es`, `sv` and `th` are the shared tailorings (O16): `es` and `sv` resolve
    `collation: "trad"`, where it resolved `default`, so `new Intl.Locale("es-419").getCollations()` is
    `["emoji", "eor", "trad"]`, where it was `["emoji", "eor"]` (corpus revision 40 restates
    `intl/locales/collations/0007`); a host whose ICU applies none of German phonebook, German search and root search,
    as CI's `windows-latest` host did, no longer moves them (reasons `js-o16-ci-windows` and `js-o6-ci-windows`, 35
    vectors of `intl/collation/tailorings/` and `intl/collation/options/sensitivity/0131`).
- **Thai's default `ignorePunctuation` comes from the tailoring data** (O5c, decision E5): `new Intl.Collator("th")`
  reports `true`, as before; with `usage: "search"` the root's search collation applies and it reports `false`, where the
  language check gave `true`. Row O5c, which says no answer moves, does not name this move; the records put it to the
  owner (*added 2026-11-16, at the review of SJL-17.5*).

**An implementation-defined change** (O11a): under `usage: "search"` the Collator's `co` data holds only the default, as
Broiler.VM's does, so `new Intl.Collator("de-u-co-phonebk", { usage: "search" }).resolvedOptions()` reports the locale
`de` and the collation `default`, which it compares by; it reported `de-u-co-phonebk` and `phonebk` while comparing by
German search.

**What does not move:** `Locale/prototype/getCollations/output-array-values.js` keeps its verdict (JSD-0082's decision
D33 (c)): `en`'s collations stay `["emoji", "eor"]`. `de` keeps `eor` (`resolved-collation-unicode-extensions-and-options.js`),
and `Collator/usage-de.js` and `compare/non-normative-phonebook.js` are answered by the shared tailorings.
`Intl.supportedValuesOf("collation")` lists the same nine collations.

Tests: `SharedCollatorTests` in `Broiler.JavaScript.BuiltIns.Tests`, each case naming its row (O3, O5a, O5b, O5c, O7,
O8, O10, O11b, O12, O16 and O19); `Broiler.JavaScript.Vectors.Tests` over corpus revision 40, which restates this
engine's expectations under rows O3 and O16; and the generators' tests of the two plan tables that revision restates
(`scripts/conformance/tests/test_collation_vectors.py` and `test_intl_vectors.py`), with
`Broiler.ECMAScript.Conformance.Tests`' library-level check of the collation vectors, whose 34 Han vectors match once both
engines' expectations agree. No test is removed or weakened, and no library under `Broiler.ECMAScript/` changes.
*(Revised 2026-11-16: the library-level check and the last sentence's second half were added on that date; and, at the
review of SJL-17.5, the case for O11a, which the correspondence classes implementation-defined, is dropped, since only
rows of the rule's classes C1 and C5 admit a new test, and the O5c case holds Thai under `usage: "search"` too. The list
of rows read "(O3, O5a, O5b, O5c, O7, O8, O10, O11a, O11b, O12, O16 and O19)".)*

### The engine's architecture tests hold the host-culture readers no build rule sees, and the host-culture rules' scope (2026-11-12, milestone SJL-9's clause 8)

On the owner's ruling of 2026-11-12 on the readers the globalization rules do not see and on the rules' scope, "Follow-up
arch test" (the alternative not taken being "Leave as recorded"):

- **`HostCultureTests`**, in `Broiler.JavaScript.Architecture.Tests`, fails on any of three readers of the host's culture
  in the engine's product projects, which CA1304, CA1305, CA1309, CA1310, CA1311 and RS0030 do not see: a numeric or
  date `Parse` or `TryParse` that names no format provider, a .NET `Regex` that folds case without
  `RegexOptions.CultureInvariant`, and an interpolated string, `string.Format` or `StringBuilder.AppendFormat` that
  makes a number, a date or another formattable value text with no provider, culture or invariant format. It reads
  each project's own sources by Roslyn's semantic model, compiled as the project's build compiles them, and names each
  reader by file and line, a parse named as a method group (`Select(int.Parse)`) among them. A source whose code
  differs under the other configuration's preprocessor symbols (Debug when the test is built in Release) is read under
  those too. A path the owner keeps on the host's culture is exempt only inside its
  `#pragma warning disable RS0030 // Kept: …` region, and no product source may silence RS0030 another way (a
  `#pragma warning disable` that names no code, a `SuppressMessage`). It fails too on a product project that
  `Broiler.JS/Directory.Build.props` leaves outside the rules, or whose own configuration silences one of them
  (`NoWarn`, analyzers turned off, a severity in another analyzer config), and on a test, benchmark, sample or tool
  project it puts inside them, by MSBuild's own evaluation of every project of `Broiler.JS.slnx` and below
  `Broiler.JS/`. It adds about 16 seconds to the engine Architecture tests on a four-core machine: one
  `dotnet msbuild` process per project, four at a time, and an in-memory compilation of every product project with
  its source generator.
- **The readers it found** now name the invariant culture: interpolations of a signed integer in source positions,
  error messages, generated names, ids and logs (a Debug build's log of a thrown value's line among them), and of a
  NuGet version in the shell's package path (`string.Create(CultureInfo.InvariantCulture, …)`), and the compiled arm of a RegExp's .NET `Regex`, whose options
  name `RegexOptions.CultureInvariant` as the interpreted arm's already did. **No script's answer moves** under any host
  culture: a culture changes an integer's text only by its minus sign, and every integer fixed is one a script sees only
  when it is not negative. Outside a script, a negative number in the IL writer's log, in `SparseList<T>`'s message
  for a negative index and in the debugger's "context not found" error for a `Runtime.evaluate` whose `contextId`,
  which the DevTools client sends, is negative, is written with `-` under a host culture whose minus sign is another
  character, such as `sv-SE`'s U+2212, where it was written with that culture's.

### Every host-culture reader outside the providers, SJL-D-17's paths and the Collator's comparison names the invariant culture or an ordinal comparison, and the build holds the globalization rules (2026-11-12, milestone SJL-9's clause 8)

On the owner's ruling of 2026-11-11 on clause 8's remaining host-culture readers, "Fix all + enforce" (the alternatives
not taken being "Fix all, no enforcement" and "Scope clause 8 to Intl"):

- **Every site that formatted or parsed a value, mapped case or compared strings without naming a culture or a
  comparison** now names the invariant culture or an ordinal comparison, in the engine's product projects: every site
  the .NET globalization analyzers find (CA1304, CA1305, CA1309, CA1310 and CA1311), the numeric parses they do not
  flag (`TryParse` with no format provider), a case-insensitive RegExp, and the error messages and printers that
  interpolated a double, a date or a possibly negative offset. Until this change each read the host's current culture,
  so the answers below move under a host culture other than the invariant one, to the invariant culture's; with no
  `LANG`, whose culture is the invariant one, and under invariant globalization, **no answer moves**:
  - a RegExp with the `i` flag outside Unicode mode, a .NET `Regex` with `RegexOptions.IgnoreCase`, folds case by the
    invariant culture's equivalences, as ECMAScript's Canonicalize does: under `tr-TR` `/I/i.test("i")` and
    `/(?i:I)b/.test("ib")` are `true`, where they were `false`, and under `de-DE`, `sv-SE` and `tr-TR`
    `/i/i.test("İ")` is `false`, where it was `true`;
  - the CLR bridge reads a String it turns into a .NET `long` with the invariant culture's signs (`JSString`'s
    `BigIntValue`): under `sv-SE`, whose minus sign in .NET is U+2212, `"−5"` is 0, as under the invariant culture,
    where it was -5;
  - the CLR bridge reads a String it turns into a .NET `DateTime` or `DateTimeOffset` with the invariant culture's
    format (`JSValueToClrConverter`'s four date conversions): under `de-DE` and `tr-TR` `"11/12/2026 13:45:00"` is
    12 November 2026, where it was 11 December. The engine's records say only that this conversion parses a string "by
    the platform for a host method", and name no format;
  - a number in a value's detail text (`JSValue.ToDetailString`) and in the debugger's description of it is the
    invariant culture's: under `de-DE` an object `{ a: 1.5 }` reads `{a: 1.5}`, where it read `{a: 1,5}`, and under
    `sv-SE` -2 is written `-2`, where it was `−2`;
  - an error message that writes a number is the invariant culture's: `String.fromCodePoint(1.5)` throws "Invalid code
    point 1.5" and a Number called as a function "1.5 is not a function", where under `de-DE`, `sv-SE` and `tr-TR` they
    wrote `1,5`;
  - the shell lowers a `#r "nuget: Name, Version"` reference's version by the invariant culture's casing: under
    `tr-TR` `1.0.0-PREVIEW` is `1.0.0-preview`, where it was `1.0.0-prevıew`.

  The other fixed sites write array and property indexes, JSON's keys and source text, RegExp's escapes and its own
  group names, template delimiters, private names, module specifiers, stack trace lines, ids and IL dumps, whose text no
  culture decided (an index, a line or a hexadecimal digit is written alike under every culture, and an ordinal test of
  an ASCII prefix answers as the linguistic one did); they are fixed so that no call reads the host's culture. The
  cases are `Broiler.JavaScript.Integration.Tests`' `ClrBridgeHostCultureTests`, `Broiler.JavaScript.Debugger.Tests`'
  `DebuggerHostCultureTests`, `Broiler.JavaScript.Compiler.Tests`' `ShellPackageVersionCultureTests` and
  `Broiler.JavaScript.BuiltIns.Tests`' `HostCultureScriptPathTests`, each under the invariant culture and under
  `de-DE`, `sv-SE` and `tr-TR`.
- **The build holds the rules.** CA1304, CA1305, CA1309, CA1310 and CA1311 are errors in the engine's product projects
  (`Broiler.JS/host-culture.globalconfig`, which `Broiler.JS/Directory.Build.props` hands to every project below
  `Broiler.JS/` but the test projects, the benchmarks, the samples, the perf tools and the source generator), so a call
  that formats, parses, maps case or compares strings without naming a culture or a comparison no longer builds there.
  Those rules accept a call that names the host's culture, so the same projects also hold the banned-API rule RS0030
  as an error, over `Broiler.JS/BannedSymbols.HostCulture.txt`: a direct read of the host's culture
  (`CultureInfo.CurrentCulture`, `DateTimeFormatInfo.CurrentInfo`, `StringComparison.CurrentCulture`,
  `StringComparer.CurrentCulture` and the like) or a .NET culture built from the host's data
  (`CultureInfo.GetCultureInfo` and the like) builds only on the paths below, each of which suppresses the rule in
  place with its reason. An environment variable `BroilerHostCultureRules` does not turn the rules off; the build says
  it is ignored. What the rules do not see is a numeric `TryParse` with no format provider, a .NET `Regex` that ignores
  case without `RegexOptions.CultureInvariant`, and a value made text by interpolation, concatenation or a writer.
- **What keeps the host's culture**, each naming the culture it reads and suppressing RS0030 in place: the default-locale
  provider (decision D7), the host-culture provider (decision D6), `Intl.Collator`'s comparison until milestone SJL-17,
  and the .NET format-string extension of `Number.prototype.toLocaleString` and `Date.prototype.toLocaleString` and the
  culture-dependent legacy `Date.parse`, which decision SJL-D-17 keeps. Under `tr-TR`, `String.prototype.toLocaleLowerCase`
  with no locale lowers by the default locale, Turkish, as before.

Bundle [`sjl-9-001`](../docs/evidence/sjl-9-001/README.md), "Clause 8 read again after every host-culture reader is
fixed and the rules are enforced, 2026-11-12", reads clause 8 again at this change.

### The `m` literal's `Decimal` reads and writes its digits with the invariant culture (2026-11-11, milestone SJL-9's clause 8)

On the owner's ruling of 2026-11-11 on the `m` literal's host-culture parse and text, "Fix in this PR" (the alternatives
not taken being "Fix in a follow-up PR" and "Record as SJL-D-17 path"):

- **The `m` literal's `Decimal`** (a non-standard extension that decision SJL-D-17 keeps here) parses and writes its
  digits with the invariant culture under every host: the literal's own parse, the `Decimal` function's parse of a
  String, `toString`, `toFixed`, string concatenation and the equality with a string literal. Until this change each
  read the host's current culture, through .NET calls that named none, so the answers under a host culture other than
  the invariant one move to the invariant culture's; with no `LANG`, whose culture is the invariant one, **no answer
  moves**:
  - under `de-DE`, whose group separator is `.`, `1234567.891m` is the value 1234567.891, where it was 1234567891, so
    `(1234567.891m).toString()` gives `"1234567.891"` and `(1234567.891m).toLocaleString()` `"1.234.567,891"`, where
    they gave `"1234567891"` and `"1.234.567.891"`; `(1.5m).toFixed(1)` gives `"1.5"`, where it gave `"15,0"`; and
    `1.5m == "1.5"` is `true`, where it was `false`; `tr-TR` answers as `de-DE` did and now does;
  - under `sv-SE`, whose decimal point is `,`, an `m` literal with a fraction is its value, where it was a `TypeError`
    (`1.5m` threw "1.5m is not a valid big integer"), and `Decimal("\u22125")`, that culture's minus sign in .NET, is a
    `TypeError`, as under the invariant culture, where it was -5;
  - a `Decimal`'s text under such a host is the invariant culture's: `(Decimal("1234567891") / 1000m).toString()` gives
    `"1234567.891"`, where it gave `"1234567,891"`;
  - a String in the host's own number format, which the `Decimal` function read under that host, is a `TypeError`, as
    under the invariant culture: `Decimal("1.234,5")` under `de-DE` or `tr-TR`, which was 1234.5, and `Decimal("1 5")`
    under `sv-SE`, which was 15; and under `sv-SE` a `Decimal`'s own constructor given U+2212, `new (1m)("\u22125")`,
    throws an `Error` carrying .NET's `FormatException`, as under the invariant culture, where it was -5. *(Added
    2026-11-11, at review; the bullet before it ended "where it gave `"1234567,891"`." with a full stop.)*

  The cases are `Broiler.JavaScript.BuiltIns.Tests`' `DecimalCultureTests`, each under the invariant culture and under
  `de-DE`, `sv-SE` and `tr-TR`; test262 at `ccaac100` holds no `Decimal` path. Bundle
  [`sjl-9-001`](../docs/evidence/sjl-9-001/README.md), "Clauses 7 and 8 read again, 2026-11-11 (after the owner's
  rulings)", reads clause 8 again at this change.

### `Intl.supportedValuesOf`'s currencies and units, and `Decimal.prototype.toLocaleString`, on the shared Intl library (2026-11-11, milestone SJL-9's clauses 7 and 8)

On the owner's rulings of 2026-11-11 on milestone SJL-9's exit clauses 7 ("Fix (1); move (2) to SJL-17") and 8 ("Fix in
code"):

- **`Intl.supportedValuesOf("currency")` and `Intl.supportedValuesOf("unit")`** are the shared library's
  `SupportedValues.Of` (Broiler.VM's JSD-0082, sub-area (a), rows L39 to L41): every currency code of the embedded CLDR
  48.2.0 currency table, and ECMA-402's sanctioned single units, each sorted by code unit and each once. Until this change
  both read the `Broiler.Unicode.Cldr.LocaleData` package's `IntlEnumerationData`. **No answer moves**: the table's list is
  the package's, code for code, and the units are the same 45. `Broiler.JavaScript.BuiltIns` no longer references the
  package, and `Directory.Packages.props` no longer names its version, so a `BuiltIns` package packed from this change
  does not depend on it. This removes the last of "this engine's uses of `Broiler.Unicode.Cldr.LocaleData` for Intl
  data" (the entry "Intl moves to the shared Intl library" below, "Where they were", last item, and its "What stays this
  engine's").
- **`Decimal.prototype.toLocaleString(locales, options)`** (the `m` literal's `Decimal`, a non-standard extension that
  decision SJL-D-17 keeps here) reads its two arguments as ECMA-402's `Number.prototype.toLocaleString` does: a new
  `Intl.NumberFormat` over `locales` and `options` formats the value's exact decimal digits through the shared number
  formatting. With no `locales` the locale is the default-locale provider's (decision D7, row L35), as every Intl
  service's is. Until this change it answered `value.ToString(CultureInfo.CurrentCulture)` and ignored both arguments,
  reading the host's culture behind no provider. Its answers move:
  - every locale's answer is that locale's CLDR 48.2.0 number format, with grouping: `(1234567.891m).toLocaleString("en")`
    is `"1,234,567.891"`, and `"de"` gives `"1.234.567,891"`, where both answered `"1234567.891"`, the host culture's
    .NET general format (the invariant culture's, with no `LANG`);
  - the options apply (`style`, `currency`, `notation`, the digit options and the others), and they are refused as
    `Intl.NumberFormat` refuses them: `{ style: "currency" }` with no currency is a `TypeError`, and a malformed tag a
    `RangeError`, where both were ignored;
  - the digits are formatted exactly, as a String's are by `Intl.NumberFormat`, and the default digit options round them
    to three fraction digits, as for a Number, where every digit was written:
    `(Decimal("12345678901234567890123456789") / 1000000000m).toLocaleString("en")` gives
    `"12,345,678,901,234,567,890.123"`, where it gave `"12345678901234567890.123456789"`;
  - a negative zero keeps its sign, as a Number's does: `(-0m).toLocaleString("en")` and `(0m * -1m).toLocaleString("en")`
    give `"-0"`, as `(-0).toLocaleString("en")` does, where both gave `"0"`;
  - with no `locales`, under a host culture such as `de-DE`, the answer is that locale's CLDR format through the
    default-locale provider: `(Decimal("1234567891") / 1000m).toLocaleString()` gives `"1.234.567,891"`, where it gave
    the culture's .NET general format (`"1234567,891"`); under invariant globalization it is `en-US`'s. An `m` literal's
    own digits are still read and written with the host's culture, which this change leaves as it was (bundle
    `sjl-9-001`'s clause 8 reading, below, leaves it open for the owner): under `de-DE` the literal `1234567.891m` is the
    value 1234567891, `.` being that culture's group separator, so `(1234567.891m).toLocaleString()` gives
    `"1.234.567.891"`, where it gave `"1234567891"`. *(Noted 2026-11-11, on the owner's ruling of that day on the `m`
    literal, "Fix in this PR": the sentences from "An `m` literal's own digits are still read and written with the host's
    culture, which this change leaves as it was" held until the entry above, "The `m` literal's `Decimal` reads and
    writes its digits with the invariant culture"; from it `(1234567.891m).toLocaleString()` under `de-DE` gives
    `"1.234.567,891"`.)*

  The cases are `Broiler.JavaScript.BuiltIns.Tests`' `DecimalToLocaleStringTests`; test262 at `ccaac100` holds no
  `Decimal` path. Bundle [`sjl-9-001`](../docs/evidence/sjl-9-001/README.md), "Clauses 7 and 8 read again, 2026-11-11
  (after the owner's rulings)", reads both clauses at this change.
- **The Collator's hand resolution of its `co`, `kf` and `kn` keys** (`GetUnicodeExtensionType`,
  `RemoveUnicodeExtensionKeyword`, `ReflectExtensionKeyword`, `ResolveLocaleFromCanonical`'s keyword filter over
  `CollatorRelevantKeys`, and `JSIntlCollator`'s `StripUnicodeExtension`) moves from SJL-9's deletion list to SJL-17's,
  at SJL-17.5 ([`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md), the dated notes on both lists).
  No code changes for it, and nothing moves.

### Intl moves to the shared Intl library (2026-11-10, milestone SJL-9.5)

`Broiler.JavaScript.BuiltIns` takes `Broiler.ECMAScript.Intl` by project reference and embeds the data home's tables,
every file of `Broiler.ECMAScript/data/intl/generated/`, CLDR 48.2.0 generated for this engine's locale list (Broiler.VM's
JSD-0082, decision D5), as its resources `Broiler.JavaScript.BuiltIns.IntlData.*`, read once each through an internal
data set. All five sub-areas of the area verdict ("Locale data and the Intl algorithms (SJL-9.1)" in
[`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md)) move onto the library:

- **(a)** locale identifiers, likely subtags, aliases, negotiation, `Intl.Locale` and its information methods;
- **(b)** the Intl mathematical value, the digit options, FormatNumericToString, and plural rules and ranges;
- **(c)** number formatting, and the list, relative-time and display-name formats;
- **(d)** date-time formatting: patterns, names, day periods, hour cycles, calendars, intervals, zone names and Intl
  over Temporal, and `Date.prototype`'s `toLocale*` methods;
- **(e)** duration formatting.

**What stays this engine's** (the engine policies the library's parameters keep): the default locale, one provider
read by Intl and by casing alike (row L35, an engine policy whose answer moves under a host culture), and the available
locales, the host's cultures (decision D7); the host zone (decision SJL-D-19); a host-culture provider that answers
only what .NET exposes exactly, for a locale the shared data lacks (decision D6); `Intl.Collator`, whose data and
comparison are SJL-17's (milestone SJL-17.5); and `Intl.supportedValuesOf`, whose currency and unit lists still come from
the `Broiler.Unicode.Cldr.LocaleData` package's `IntlEnumerationData`, which this engine keeps for them alone: the
shared library's `SupportedValues` is not wired for those two keys, so `BuiltIns` and `Directory.Packages.props` keep
the package. *(Noted 2026-11-11: from "and `Intl.supportedValuesOf`" this held until the entry of that day above, which
wires both lists to the shared library and removes the package; the sentence is left as written.)*

**Where they were**, each deleted (the commits of branch `sjl-9-5-cutover` name every member; the search for them is
bundle `sjl-9-001`'s [`cutover/deletion-search.txt`](../docs/evidence/sjl-9-001/cutover/deletion-search.txt)):
- whole files: `Intl/JSIntlDateTimeFormatEngine.cs`, the English-only pattern resolver, field writer, interval patterns,
  day periods and zone helpers; `Intl/JSIntlDefaultNumberingSystems.g.cs` and its generator
  `scripts/intl/generate_default_numbering_systems.py`, the CLDR 47.0.0 table of default numbering systems (decision
  D13); and the internal `JSIntlNumberFormatResolved` and `JSIntlResolvedOptionsExtensions`;
- in `JSIntl`: the hand-written tag pattern and grandfathered tags, every alias table, the keyword and type tables,
  canonicalization, lookup and ResolveLocale, the twelve-hour region and `h11` language tables, the calendar and
  numbering-system resolvers, the number engine (`ExactRational` and its rounding, compact, scientific and range code),
  and the option readers each service had of its own;
- in the services: `JSIntlLocale`'s parse helpers and its direction, week and hour tables; PluralRules', RelativeTimeFormat's,
  ListFormat's, DisplayNames' and DurationFormat's internals; and DateTimeFormat's option snapshot, Temporal machinery,
  numbering map with its hand `"٫"` separator, and the members no caller reached (row T42);
- `NumberingSystemDecimalData`, the engine's interim adapter of a numbering system's decimal symbol, and its
  per-system data, once the library wrote that symbol itself (below);
- this engine's uses of `Broiler.Unicode.Cldr.LocaleData` for Intl data, but `supportedValuesOf`'s. *(Noted 2026-11-11:
  `supportedValuesOf`'s went too, with the package reference, in the entry of that day above.)*

**The public types stay** with every public member (decision SJL-D-25; [`docs/public-api.md`](../docs/public-api.md),
"Public API changes, 2026-11-10"): three constructors and one static member behave differently, as that section says.

**Corrections** (decision SJL-D-16 (a)): the correspondence's column "Correction of Broiler.JS" (Broiler.VM's
`docs/evidence/sjl-9-001/correspondence.md`), row by row, each where the library follows the pinned text where this
engine did not:

- *Sub-area (a):*
  - **Tags and option values are ASCII** (L2, L14, L45): `Intl.getCanonicalLocales("en-KE")` (U+212A KELVIN SIGN),
    `"ſr"` (U+017F), `"en\n"` and `"de-١٢٣"` are `RangeError`s, where they were accepted and lowered; and so is an
    option value with such a letter.
  - **A `-t-` language whose alias adds a subtag** (L10): `Intl.getCanonicalLocales("en-t-sh")` is `["en-t-sr-latn"]`,
    where an internal `IndexOutOfRangeException` reached the script.
  - **`Zzzz` and `ZZ` in likely subtags** (L12): `new Intl.Locale("und-Zzzz-ZZ").maximize()` is `en-Latn-US`, where the
    unknown script and region were kept.
  - **A Locale's information methods with the keyword** (L15): `new Intl.Locale("en-u-ca-japanese").getCalendars()` is
    `["japanese"]`, where the engine's default followed.
  - **`getCollations` of a language the Collator supports** (L17): the collations this engine's `Intl.Collator`
    resolves for the locale (decision D33 (c)), `["emoji", "eor"]` for `en` and `["emoji", "eor", "phonebk"]` for `de`
    here, where every locale answered `["default"]`.
  - **The hour cycles after the preferred one** (L20): `new Intl.Locale("en").getHourCycles()` is `["h12", "h23"]`,
    where it was one value.
  - **Region preference** (L21): a locale with no region reads its likely region, and `-u-rg-` and `-u-sd-` are read:
    `en`'s week starts on Sunday, where it started on Monday.
  - **`getTextInfo` with no known direction** (L25): `{ direction: undefined }` for `xyz` or `und-Zzzz`, where it was
    `"ltr"`.
  - **The resolved locale is an available locale** (L29), **with each service's relevant extension keys** (L30):
    `new Intl.NumberFormat("de-CH-1996").resolvedOptions().locale` is `"de-CH"`, where the request was returned;
    ListFormat, DisplayNames, PluralRules, Segmenter, DurationFormat and RelativeTimeFormat keep only their own keys.
  - **`Intl.DisplayNames.supportedLocalesOf`** (L37) exists, where it was absent.
  - **The default locale is an available locale** (L44): under invariant globalization each service's
    `supportedLocalesOf` keeps `en-US`, where it answered `[]`; test262 `intl402/default-locale-is-supported.js`.
  - Two more the correspondence's row L13 does not name: the `Intl.Locale` constructor coerces its options before it
    reads the tag, so `new Intl.Locale("$$", null)` is a `TypeError` where it was a `RangeError`; and an `Intl.Locale`
    argument is read from its [[Locale]], not through `toString`.
- *Sub-area (b):*
  - **The Intl mathematical value from `Number::toString`'s digits** (M1a): `new Intl.NumberFormat("en",
    { maximumFractionDigits: 1 }).format(1.15)` is `"1.2"`, where the binary value gave `"1.1"`; and so for an object
    whose primitive is a String (M1b), `{ valueOf: () => "9007199254740993" }` keeping its digits.
  - **RoundMVResult's zero edge** (M2b): `format("1e-400")` with `{ maximumSignificantDigits: 2 }` is `"0"`, where the
    exact tiny value was written out in full.
  - **A BigInt** (M3): scientific and engineering notation are exact, `"123.456789012345678901E18"`, where they went
    through the double; `10n ** 309n` writes its digits, where it was `"∞"`; and `Object(5n)` formats `"5"`, where it
    was a `TypeError`.
  - **The digit options' reads and refusals** (M4): `{ minimumFractionDigits: 3, maximumFractionDigits: 2 }` is a
    `RangeError`, where it was accepted, and no option is coerced again after construction; **their defaults** (M5):
    percent's fraction digits are 0, `"13%"`, where `"12.5%"`, and compact's significant digits are reported.
  - **`trailingZeroDisplay: "stripIfInteger"`** (M7) is applied: `"5"`, where it was `"5.00"`.
  - **PluralRules' digit options** (P1): `select` reads FormatNumericToString's string, so `en`
    `{ minimumFractionDigits: 1 }` selects `"other"` for 1; **`select` and `selectRange` of a BigInt** (P2) answer, where
    each was a `TypeError`; **`selectRange` when both ends format alike** (P5a) answers the start's category; its
    **`resolvedOptions`** (P6) reports every property in the table's order; and the **constructor** (P7) reads
    `compactDisplay` and refuses min > max and an increment with significant digits.
- *Sub-area (c):*
  - **`currencyDisplay: "name"`** (N4) writes the CLDR name with its plural form: `"1.00 euros"`, where it wrote the
    symbol. From the library's currency fix (Broiler-Platform/Broiler.JS#1107, the owner's decision of 2026-11-08 "Keep +
    fix library first" and ruling of 2026-11-09 "Additive: extend D8") the zero, two, few and many forms are CLDR's too:
    `cs` `2` is `"2,00 amerického dolaru"`, `lt` `"2,00 JAV doleriai"` and `sl` `"2,00 ameriški dolarji"`.
  - **Compact notation** (N6a, N6b, N6c, N6e, N6f): the exponent is taken after rounding, `999999` is `"1M"` where it
    was `"1000K"`; the significant-digit options apply, `"12.3K"`; a currency is compact, `"$1.2M"`; a String beyond a
    double keeps its digits; and the magnitude is exact.
  - **A range collapse that made two ranges alike** (N9b): (-5, -1) and (-5, 1) are `"-5 – -1"` and `"-5 – 1"`, where
    both were `"-5–1"`.
  - **Options read again after construction** (N10): no read; **the bound `format`** (N11) is one function,
    `nf.format === nf.format`.
  - **`numberingSystem` in relative time** (S5): `{ numberingSystem: "arab" }` writes `"in ١٢ days"`.
  - **DisplayNames' code** (S9): case regularized, `"US"`, `"Latn"`, `"gregory"`, and an ill-formed code a `RangeError`.
- *Sub-area (d):*
  - **Date's `toLocale*` reads** (T2): each option once, in CreateDateTimeFormat's order, with the method's required and
    defaults; `null` options are a `TypeError` for `toLocaleString`, `toLocaleDateString`, `toLocaleTimeString` and
    `Temporal.ZonedDateTime.prototype.toLocaleString`, and a primitive such as `5` is boxed and formats (T2 and T38's
    ToObject).
  - **The bound `format`** (T4): `dtf.format === dtf.format`.
  - **`resolvedOptions` reports the selected format's widths** (T7): `{ hour: "numeric", minute: "numeric" }` reports
    `minute: "2-digit"`.
  - **Names outside English** (T14) and **other calendars' month, era and year names** (T35): `de` writes `"Januar"`,
    `"Freitag"` and `"n. Chr."`, where every locale wrote English; `persian` writes `"Dey"` and `roc` `"B.R.O.C."`.
  - **`dayPeriod` with other fields** (T19): `{ dayPeriod, year, month, day }` keeps every field, `"Jan 5, 2024, in the
    afternoon"`.
  - **The default zone's names** (T27): with no `timeZone` option under `TZ=America/New_York`, `timeZoneName: "short"`
    writes `"EST"`/`"EDT"`, where it wrote a GMT offset.
  - **A range that differs only in fields the format does not show** (T29): `{ weekday: "short" }` Friday to Sunday is
    `"Fri – Sun"` (U+2009 on each side of the dash), where it was `"Fri"`.
  - **A non-Gregorian date's weekday** (T34): Friday 2024-01-05 is Friday in every calendar.
  - **The order of a Temporal value's checks** (T39): the calendar's `RangeError` comes before the `TypeError` of no
    common field.
- *Sub-area (e):*
  - **The display default after a numeric unit** (U1): `{ style: "long", hours: "numeric" }` writes `"1:00:00"` for one
    hour, where it wrote `"1"`: the units after a numeric one are displayed.
  - **A sub-second unit given `"numeric"`** (U2) is `"fractional"`, its display `"auto"`; `resolvedOptions` writes its
    style `"numeric"`.
  - **A fractional unit displayed `"always"`** (U3) is a `RangeError`.
  - **A property bag** (U7): each field read once, in alphabetical order, converted as read; **a String** (U9) is parsed
    by the Temporal grammar, and `Temporal.Duration.prototype`'s getters are not called.
  - Two the correspondence does not name: DurationFormat reads a unit's display option before it refuses the unit's
    style, so a getter on `minutesDisplay` runs before the `RangeError` (row U4's order); and
    `JSIntlDurationFormat(string, JSObject)` matches its locale against the available locales.

**Implementation-defined changes** (C3), where the library keeps Broiler.VM's answer: every other `selectRange` (P5b);
`unit: "percent"`'s long form, which keeps the percent pattern (N2c, decision D35), `"50%"` where it was `"50 percent"`;
a compound unit with no CLDR pattern (N5b), `"2 L/km"` where it was `"2 liter-per-kilometer"`; a unit name's plural from
the formatted digits (N5c), `"1.0 liters"` where it was `"1.0 liter"`; range spacing and the collapse of shared affixes
(N9a, N17c), `"-1 – 1"`; ranges written with names (N9d), `"3–5 kilometers"`; pattern selection (T13), `{ minute:
"2-digit" }` `"7"`; noon and midnight (T18); `dayPeriod` with a 24-hour cycle (T20), `de` `"15 Uhr"`; generic zone names
(T23), `"Central European Time"` for `Europe/Berlin`; the names of `UTC`, `Etc/GMT` and `+00:00` (T26, decision D15);
interval patterns (T30), `"Jan 5 – 7, 2024"` (U+2009 on each side of the dash), whose fields keep the skeleton's widths,
so that `{ year: "numeric", month: "2-digit", day: "2-digit" }` writes `"1/2/2020 – 1/5/2020"` as ICU 78.3 and 77.1 do
(the library's merge of 2026-11-09, item 5), and the range test that stage 3 skipped asserts it again; and `islamic` and
`islamic-rgsa`, which fall back to `islamic-tbla` (T33), where they fell back to `gregory`.

**Data changes** (C5), each by its row and decision: the generated CLDR 48.2.0 tables replace the hand tables, the CLDR
package, the host's ICU and the CLDR 47.0.0 table.
- Locale data: language, script, region and BCP 47 aliases (L5 to L8), `und-Qaai` to `und-Zinh` and `-u-tz-usnavajo` to
  `usden`, and the subdivision aliases whose replacement is a region, written as the region followed by `zzzz` (rows L8
  and L9): `-u-sd-fi01` is `-u-sd-axzzzz`, `-u-rg-cn71` `-u-rg-twzzzz` and `zh-u-sd-cn91` `zh-u-sd-hkzzzz`, where the
  hand table lacked them and kept the value as given (`intl/locales/subdivision/`); `getHourCycles`' preferred cycle
  (L19); `getNumberingSystems`' default (L22, decision D13); `getTextInfo`'s direction (L24); `getWeekInfo` (L26),
  `ar-EG` `{ firstDay: 6, weekend: [5, 6] }` where it was `{ 1, [6, 7] }`.
- Plural rules (P3): every language's rules are CLDR 48.2.0's, where they were the CLDR package's; no answer of the
  corpus moves.
- Numbers and the small formatters: decimal symbols and grouping (N1b); other locales' percent patterns (N2b), `sv`
  `"−50 %"` with U+2212 and U+00A0; currency code spacing (N3b) and currency patterns (N3c), with the currency fix's
  `currencyGroup`, so `de-AT` is `"-€ 1.234,50"` (U+00A0); other locales' unit patterns (N5d); compact patterns and
  plurals per locale (N6d), `de` `"1 Million"` where it was `"1 Millionen"`; other locales' exponent symbols (N7b), `sv`
  `"−1,5×10^−7"` where it was `"-1,5E-7"`; a locale's own default or native numbering system (N8b), with each system's
  own symbols (N8a, decision D21); the approximately sign (N9c), `de` `"≈1"` where it was `"~1"`; other locales' range
  patterns (N9e), `es` `"3,00-5,00 €"` (U+00A0); the separators under a host culture (N14), now the data's, `de-CH`
  `"1'234.5"` where the host wrote `"1’234.5"`; list patterns (S1b); other locales' relative-time patterns (S4b); and
  display names (S8), `"British English"` where the code was written. Under corpus revision 36 (the owner's decision of
  2026-11-08, "Revision 36: follow CLDR"), `en-150` writes `"-1,234.50 €"` and `en-DK` `"-1.234,50 €"`, each with U+00A0
  before the euro sign, and `gv` and `ln` write `"A, B, C"`, CLDR 48.2.0's patterns; `en-FR` writes CLDR's pattern only
  on a host that lists `en-FR` (row L28), and on this host, which does not, it resolves to `en`, `"-€1,234.50"`.
- Date-time formatting: hour cycles (T10); U+202F before the day period and the `atTime` joins (T12, decision D25);
  layouts and locales outside English (T15, T16); `en`'s flexible day periods (T17); specific zone names (T22); the metazone
  at the date (T24); the range separator (T31); calendar patterns (T36); numbering systems (T37).
- Durations: the clock's separators (U13), `da` `"1.02.03"`; two-digit hours (U14), `af` and `lt` `"01:02:03"`; unit
  and list patterns (U15); and a numbering system's own symbols (U16, decision D21), `en` `{ numberingSystem: "arab" }`
  writes U+066C and U+061C.
- Each locale's default numbering system is CLDR 48.2.0's for a locale of decision D5's list, where it was the CLDR
  47.0.0 table (decision D13). Of that table's locales only `ar-EG`, `fa` and `sa` are on the list. For the others,
  `bn`, `mr`, `ne`, `my`, `ks`, `ar-SA` and the other regional `ar-*` among them, the default is the host culture's
  native digits, through decision D6's host-culture provider: `latn` where they are ASCII's, and otherwise the
  numbering system whose ten digits they are, so `bn` is `beng` and `ar-SA` `arab` on this host. Those defaults
  depend on the host's cultures (decisions D6 and D7).

**The library's merge of 2026-11-09** (Broiler-Platform/Broiler.JS#1108, on the owner's decision of 2026-11-09, "Keep +
fix library first", and the rulings "Add file, same tarball", "Fix both consumers" and "Follow CLDR, dated ruling") moves
these answers, each data policy (C5):
- **Hour cycles from the locale's own time data** (T10): CLDR's time data is read for the language and region before
  the region's, so `ar-001` is `h12` (`"3:07 م"`, `"3 بعد الظهر"`) and `fr-CA` `h23` (`"15 h 07"`), where the region alone
  gave `h23` and `h12`.
- **The locale-keyed time data and the whole locale's likely region** (T10, T16): `en-001` is `h12` (001 gives `h23`),
  `zh-Hant` reads Taiwan's time data, `h12` (`"下午3時"`), and `yue-Hans` China's, `h23` (`yue`'s Hong Kong gives `h12`).
  Two answers depend on the host's locales (row L28): `ku-SY` and `en-Shaw` resolve to `ku` and `en` on a host that
  lists neither, so their date-time formats answer `ku`'s `h23` and `en`'s `h12`, while
  `new Intl.Locale("ku-SY").getHourCycles()` and `new Intl.Locale("en-Shaw").getHourCycles()` read the whole tag's
  region, Syria's and Great Britain's, `["h23", "h12"]` (row L19).
- **The region's calendar preference** (T16, from CLDR's `calendarPreferenceData.json`, archived from the pinned
  `cldr-core` tarball): every locale whose own or likely region is AF, IR or TH defaults to that region's first calendar,
  `persian` or `buddhist`: `fa` and `fa-IR` (`"۱۴۰۲ دی ۱۵, جمعه"`), `fa-AF`, `ps`, `uz-Arab`, `lrc`, `mzn` and `ckb-IR` to
  `persian`, and `th` and `th-TH` to `buddhist` (`"5–7 ม.ค. 2567"`), among the locales of a host that has them (row L28).
  With no `-u-ca-` keyword or `calendar` option in those locales, a `Temporal.PlainDate`, `PlainDateTime`,
  `PlainYearMonth`, `PlainMonthDay` or `ZonedDateTime` in the `gregory` calendar is a `RangeError` and a `persian` or
  `buddhist` one formats; an ISO `PlainDate`, `PlainDateTime` or `ZonedDateTime` is written in the default calendar
  (`new Temporal.PlainDate(2024, 1, 5).toLocaleString("th")` is `"5/1/2567"`), while an ISO `PlainYearMonth` or
  `PlainMonthDay` stays a `RangeError` unless the format's calendar is `iso8601`, as in every locale.
- **fa's minute and second** (T16 and T13), on the owner's ruling of 2026-11-10, "Accept, follows CLDR" (the alternative
  not taken was "Revert the test change"): fa's `persian` calendar has CLDR's `ms` `"m:ss"` and no `mmss`, so
  `new Intl.DateTimeFormat("fa", { minute: "2-digit", second: "2-digit" })` writes `"۳:۰۵"` and reports minute
  `"numeric"`, as ICU 77.1 does, where it wrote `"۰۳:۰۵"` with the `gregory` calendar; `fa-u-ca-gregory` still writes
  `"۰۳:۰۵"`. `DateTimeFormatMinuteSecondPartsTests` asks `fa-u-ca-gregory` for the two-digit row, and
  `IntlDateTimeFormatLibraryTests` pins both answers.
- **`getCalendars` and the date-time format disagree for `fa` and `th`** (rows L16 and T16):
  `new Intl.Locale("th").getCalendars()` and `new Intl.Locale("fa").getCalendars()` stay `["gregory"]`, which row L16
  keeps, while the date-time format's default calendar is `buddhist` and `persian`.
- **Intl.Locale's hour cycles** (L19): `getHourCycles()` of `ar-001` and `en-001` is `["h12", "h23"]` and of `fr-CA`
  `["h23", "h12"]`. Bundle `sjl-9-001`'s part C expects `fr-CA`'s `hourCycles` line of the locales program,
  `locales:128`, to answer `[h12,h23]`, Broiler.VM's answer when its rule was committed; on the owner's ruling of
  2026-11-10, "Dated part C revision" (the alternative not taken was "Keep old answer"), a dated revision of that rule,
  filed on the default branch in its own merge, admits the line's `[h23,h12]`.

At this merge the library also writes a numbering system's own decimal symbol (T37, decision D21): `en-u-nu-arab`
writes a fractional second with U+066B, and so do `fa`, `fa-IR` (`arabext`) and `ar-EG` (`arab`) with no keyword;
`deva`'s is `"."`. No answer moved with it: the engine's interim adapter `NumberingSystemDecimalData`, which the
branch then deleted, gave the same.

**One test262 file is lost under row T12**, by the owner's ruling of 2026-11-09, "Follow CLDR, dated ruling":
`intl402/DateTimeFormat/prototype/format/numbering-system.js` passed and now fails, in UTC and in `America/New_York`, on
its assertion "en-US-u-nu-hanidec: display all time units in 2-digit". It asks for `"〇二:三五:〇六 AM"` with a plain space,
V8's substitution, and this engine writes CLDR's U+202F before the day period, which part C's dates program requires;
the alternative not taken was "Plain space like V8". Bundle `sjl-9-001`'s rule is revised before its judged runs to
admit that one path as class L
([`decision-rule-revised-2026-11-09.md`](../docs/evidence/sjl-9-001/decision-rule-revised-2026-11-09.md)), and the
probe its class L asks for is retained beside each judged run.

**A public constructor that refuses more**: `JSIntlListFormat(string locale = "en-US", string type = "conjunction",
string style = "long")` throws `ArgumentOutOfRangeException` (`ParamName` `type` or `style`) for a type outside
`conjunction`, `disjunction` and `unit` or a style outside `long`, `short` and `narrow`, where it stored the strings as
given.

**Answers that still differ from the corpus's expectation** are each a classified divergence there, under its row. Some
depend on the host (row L28): this host's ICU lists no `en-FR`, `jbo` or `pap`, so each resolves to `en`, and its
vectors answer for `en`: `intl/numbers-and-text/families/0149`, `0152`, `0153`, `0154` and `0156` (rows N1b, N4, N6d,
N5d and S1b), `intl/date-times/families/0090` to `0094` (rows T10, T12, T16, T20, T30 and T31), and
`intl/values-and-plurals/families/0166` to `0168` and `0203` (row P3). The others are classified under these rows:
currency patterns (N3c) of `ar-EG`, `en-150`, `en-DK`, `fa` and `fa-IR` (`intl/numbers-and-text/families/0051`, `0121`,
`0141`, `0237`, `0247`); list patterns (S1b) of `gv`, `ln`, `he` and `he-IL` (`families/0309`, `0454`, `0319`, `0329`,
and `list/0027`); `ar`'s long `hour` (N5d, `unit/0076`, `0077`); `sa`'s plural categories (P3,
`intl/values-and-plurals/families/0234` to `0236`); `ja`'s hour cycle with `hour12: true` (T10,
`intl/date-times/resolved/0012`); and duration unit and list patterns (U15) of `af`, `ar`, `ar-001`, `ar-EG`, `he`,
`he-IL` and `lt` (`intl/durations/data/0004` and `families/0003` to `0006`, `0033`, `0034` and `0048`). The Collator's
vectors are not among these: its data and comparison stay this engine's until milestone SJL-17.5. The `{0}, {1}` lists
of `aa` and `pap` (`intl/numbers-and-text/families/0008`, `0514`, row S1b) are normative and match here, where the
host's ICU lacks those locales; the windows-latest engine vectors job lists them, which corpus revision 36 leaves open.

Tests: `SharedIntlDataTests`, `HostCultureLocaleDataTests`, `SharedIntlLocaleTests`, `IntlDataLocalePluralRulesTests`,
`IntlDateTimeFormatLibraryTests`, and the tests that pinned this engine's host-ICU or hand-table answers, each revised
with a dated note naming its row.

## 0.1.0-preview.10 (2026-11-03)

### The bridge to the shared syntax library, behind a test-only switch (2026-11-03)

Milestone SJL-14.2, window W1 (Broiler.VM's JSD-0083, decisions D41 to D47, D51 and D52). No public member or
behaviour changes: the product path parses with the old parser exactly as before, and no public member moves
(`docs/public-api.md`, section "Milestone SJL-14.2, window W1"). The packages' dependencies are unchanged: the parser
references `Broiler.ECMAScript.Frontend` privately, so no package depends on it until a version of it is published
(decision D30). `JSCompilationOptions`'s synthesized hash code folds in its new internal property, so its values
differ from the previous release's; equality and the code cache's keys do not change.

- **The bridge.** `Broiler.JavaScript.Parser/Bridge/` parses with the shared syntax library
  (`Broiler.ECMAScript.Frontend`) and builds this engine's `AstProgram` from the library's tree, its declaration
  tables and the source: every node kind, the token facts the compiler reads (type, span, cooked text, flags,
  number, keyword, line and column), the hoisting scopes and Annex B function names, the B.3.4 synthetic block, the
  loops' `continue` facts, `WasParenthesized`, the `m` suffix's decimal literal and top-level `await`. The request
  carries the goal, the top-level-await permission, eval code's inherited context (strictness, function, method,
  derived-constructor and field-initialiser flags, visible private names), the dynamic function's goals and kind,
  this engine's proposals, its Unicode tables, its regular-expression validator and the library's limits; the parse
  runs on a thread with the library's documented stack, whatever compile stack is configured (a minimum-stack form of
  `CompilationStack.RunOnFreshStack`, internal). A refusal is today's `FastParseException`, with texts from the
  bridge's message table; a script's top-level `await` is refused with the library's diagnostic, so the shell's
  top-level-`await` retry, which reads "Unexpected await", fires with the switch on exactly where it fires with it off.
  Each node's span is its text (a block from its `{`, a program from offset 0), where the old parser's spans differ.
- **The switch.** The internal `JSCompilationOptions.ParseThroughBridge`, off by default, sends the compiler, direct
  eval's validation and `Function`'s two piece parses through the bridge. The shell's hidden flag
  `--parse-through-bridge` (in every mode) and the build property `BroilerParseThroughBridge=true` turn it on for tests;
  an environment variable of that name is ignored, and `BridgeSwitchTests` (Architecture.Tests) fails a build with the
  switch on. With it off no product path reaches the bridge. `scripts/compliance/run_test262.py` gains `--shell-arg`,
  which passes the flag to the shell for every test.
- `FastScanner`'s decoding of `\u{…}` escapes in a regular expression's body gains a non-throwing form the bridge's
  validator shares; its behaviour is unchanged.
- The remarks in `ForLoopPreparation.cs` and `DirectEvalSupport.cs` on the depth eval code is validated and compiled
  at now name the two paths that differ (decision D55).
- `SharedSyntaxBridgeTests` (Parser.Tests) hold each fact against the old parser's, and the context, goals, regular
  expressions, messages and limits by name. Bundle sjl-14-001's side-by-side tool
  (`docs/evidence/sjl-14-001/tools/side-by-side`) compares the two parsers and the two compiles over the parse corpus,
  writes class M's message table and checks class S's spans against the text.
- The side-by-side run found three defects of the old parser, recorded as corrections W1a to W1c under K10 (bundle
  sjl-14-001's `corrections.md`); with the switch off they are unchanged, and with it on: `var {a: r = 0, b: s} = {}`
  leaves `s` undefined (the old parser carried `r`'s initializer onto `s`); `new new X(a)()` constructs the result of
  `new X(a)` (the old parser called it); and a class static block's `var` stays in the block.

### `Execute` runs every job a script queued on its own thread before it returns (2026-11-03)

- **A promise chain the script does not return now runs to its end under `JSContext.Execute`.** `Execute`,
  `ExecuteAsync`, `CoreScript.EvaluateWithTasks` and `AsyncPump.Run` itself run the script's jobs on
  `AsyncPump`. The pump stopped as soon as a thread-pool continuation saw the script's completion value
  settle: it marked its queue complete there and then, and a job still running on the pump that queued the
  next one had it refused with an `InvalidOperationException`. The promise reaction that posted it usually
  swallowed the refusal, so the rest of the chain silently never ran; when the reaction had a derived promise
  to reject, that rejection's own post was refused too and the exception escaped `Execute`, and a job that
  threw after the queue was marked complete could surface as that `InvalidOperationException` instead of its
  own exception. How far the chain got depended on how far the pump thread had got when the pool thread
  arrived. For
  `Promise.resolve(1).then(a => { Promise.resolve(2).then(x => x).then(x => x).then(b => { … }); })` the
  inner chain's tail was lost in every run; for an async generator whose second `next()` is not returned
  (`AsyncGeneratorAwaitTests.YieldStarOverAsyncIterable`) it was lost in about 1% of runs under parallel
  load, which is how it failed once on a loaded CI runner.
- The pump now ends when the script's task has completed and its queue is empty: the completion queues a
  check behind the work already queued, and the check ends the loop when nothing is left, or queues itself
  again behind what is. A script that queues nothing returns as before; a chain that never stops queueing
  keeps `Execute` running, as it keeps a browser's or Node's event loop running.
- The guarantee covers work queued from the pump's own thread. Work posted from another thread after the loop
  has ended is still refused, as before: a promise a host task settles (a Task-backed promise or a dynamic
  import) when the script did not return it, or a timer of a context constructed on the pump thread.
  `Execute` does not wait for host work the script does not return.
- The module context's `RunAsync` and `RunScriptAsync` pump on `AsyncPump` too, but already drained their
  jobs with a quiet turn of the pump before completing; for them only work queued after that last quiet turn,
  and the nested pump a synchronous `require` runs inside a job, are affected.
- No test262 verdict changes at `ccaac100`: the 821 `flags: [module]` tests, run through `--module-host`
  (the only test262 path that uses the pump), give the same 679 passed and 142 failed, with the same status
  and stdout for every test, before and after, and the same stderr apart from the `AsyncPump.cs` line numbers
  in 13 stack traces; script tests run through `Eval`, not the pump.
- `AsyncPumpTests` (Runtime.Tests) and `ExecuteDrainsJobQueueTests` (Integration.Tests) hold the cases. No
  public member's signature changes; what `AsyncPump.Run`, `JSContext.Execute`, `ExecuteAsync` and
  `CoreScript.EvaluateWithTasks` wait for does, as their documentation now says.

## 0.1.0-preview.9 (2026-10-29)

### A label of a C-style `for (await using …)` loop labels the loop (2026-10-26)

- **`continue M` continues a labelled `for (await using …; …; …)` loop.** The for-loop pass
  (`ForLoopPreparation.cs`) wraps such a loop in a block, whose scope disposes the head's resources when the loop
  ends, and it left the loop's labels outside that block. A label then labelled the block, not the loop, so in an
  async function `M: for (await using x = null; n < 3; n++) { if (n === 1) continue M; … }` was refused with the
  early SyntaxError "No label found for M", where Node runs it. The pass now puts the labels inside the block, in
  front of the loop, each label of a chain (`N: O: for (await using …)`) in its order. So `continue M`, and
  `continue N` through the chain ("`continue` names any label of a loop's label set", below), target the loop,
  and `break` is unchanged. The resource is still disposed once, when the loop ends.
- A block written around such a loop (`M: { for (await using …) { continue M; } }`) still labels the block, and the
  `continue` is still an early SyntaxError.
- `CompilerTests.Labeled_Continue_Targets_An_Await_Using_Loop` and
  `ForLoopPreparationTests.The_pass_puts_a_using_loops_labels_inside_its_block` (Compiler.Tests) hold the cases, and
  `Labeled_Continue_To_A_Label_That_Does_Not_Prefix_A_Loop_Is_SyntaxError` the block. Rows added to
  `Labeled_Continue_Targets_Every_Label_Of_A_Label_Set` check `break` through a chain on `while`, `do`-`while`,
  `for`-`in`, `for`-`of` and in a generator, which that entry already gets right.
  No test262 path at `ccaac100` labels such a loop: every verdict in `language/statements`, negative tests
  included, is the same before and after. No public member changes.

### A statement whose body ends in a declaration completes with the body's last value (2026-10-26)

In script and eval code, a loop, an `if`, a `switch`, a `with` or a labeled statement whose body ended in a
declaration completed with the value the declaration compiles to, where the specification gives the value of the
last value-bearing statement before it, or the statement's own `undefined` when there is none. Checked against
Node 22's `eval`:

| source | before | now, and the spec's |
|---|---|---|
| `for (var i = 0; i < 2; i++) { 1; var x = 2; }` | 2 | 1 |
| `for (var i = 0; i < 2; i++) { 1; function f() {} }` | the function | 1 |
| `for (var i = 0; i < 2; i++) { 1; class C {} }` | the class | 1 |
| `1; for (const x of [1, 2]) { let y = x; }` | 2 | undefined |
| `1; if (true) { 2; var y = 3; }` | 3 | 2 |
| `1; if (true) function f() {}` | the function | undefined |
| `1; switch (1) { case 1: 2; var y = 3; }` | 3 | 2 |
| `1; with ({}) { var y = 3; }` | 3 | undefined |
| `1; L: var x = 2;` | 2 | 1 |
| `1; L: {}` | undefined | 1 |

- **Only a value-bearing statement records a completion value.** The compiler keeps the completion value in
  completion variables: an expression statement assigns its value to them (`TrackCompletion`), and `if`, the loops,
  `switch`, `try` and `with` each own one that starts as `undefined` and is copied outwards when the statement
  ends (`PropagateCompletion`). The loops, `if`, `switch`, `with` and the labeled statement also assigned their
  body's *compiled* value, which is the value of the body's last compiled expression. A trailing `var`, `let` or
  `const` declaration compiles to a value, and so does a function or class declaration, which
  `VisitExpressionStatement` deliberately leaves untracked; that value then reached the enclosing statement. The
  compound statements no longer track their body's compiled value. Their bodies' statements already track
  themselves, which is all a program and a block have always relied on, so the same statements at a program's top
  level or in a plain block were right before (`eval('1; var x = 2')` is 1).
- **A labeled statement passes its item's completion through, an empty one included.** It applies no
  UpdateEmpty(…, undefined) of its own, unlike `if`, the loops, `switch`, `try` and `with`. It had its own completion
  variable, reset to `undefined` and copied outwards, so `1; L: {}` and `1; L: { break L; }` completed with
  undefined, and `1; L: var x = 2;` would have too once the declaration's value stopped counting. A labeled
  statement that is not a loop is now emitted as its body and its break label, the form a generator already used,
  with no completion variable and no try/finally around the body. Its scope keeps the marks the two entries below
  give it, so an unlabeled `break` or `continue` inside it still reaches the enclosing loop or `switch`, and
  `continue L` on an outer label of a loop's label set still continues that loop.
- **An `if` whose branch is an Annex B function declaration** (`if (x) function f() {}`) completes with undefined,
  as a branch that completes empty does, not with the function.
- **What does not change.** `try` already relied on its statements alone. Function bodies, generator and async ones
  among them, track no completion values, and their control flow is the same: `break` out of a labeled block or a
  labeled `try` in a generator or across an `await` behaves as before. The statements `ForLoopPreparation` adds to a
  loop with a `let` head stay out of the completion value as the entry below keeps them out; typing them void is no
  longer needed for that, since no statement tracks its body's compiled value, and they still are. The declarations
  that entry lists under what it does not change are the ones this entry fixes. The persistent code cache keys its
  entries on the compiler's build, so it compiles cached scripts again.
- **Tests.** `CompilerTests` (Compiler.Tests) gains
  `Compile_Statement_Completion_Skips_Declarations_Ending_A_Loop_Body`,
  `Compile_Statement_Completion_Skips_Declarations_Ending_A_Branch_Case_Or_With_Body`,
  `Compile_Labeled_Statement_Completes_With_Its_Items_Completion`,
  `Compile_Statement_Completion_Skips_Declarations_Ending_A_Body_In_Eval_Code` and
  `Compile_Labeled_Block_Break_Leaves_The_Block_In_Generators_And_Async_Functions`. Test262 at the pinned ref
  (`ccaac100`), `language/statements`, `language/eval-code` and `annexB/language` with the negative tests (10,529
  paths), passes 10,200 paths before and after this change, and `compare_test262_paths.py` finds no changed
  verdict; the 97 `cptn` tests among them pass on both sides.

### A loop with a `let` head completes with its body's last value (2026-10-26)

A `for`, `for-in` or `for-of` loop whose head declares `let` bindings now completes, in a script's or an eval's
code, with the value ForBodyEvaluation gives it, as one whose head declares `const` or `using` bindings already did:
the last value other than empty that an iteration of its body completed with, or the value a `break` or `continue`
carries, by UpdateEmpty. The statements the compiler's for-loop pass, `ForLoopPreparation`, adds to such a loop's
body took part in that value. No public member is added, removed or changed.

- **A C-style `let` loop that its test ended was undefined.** The pass moves the test into the body as
  `if (!test) break;`, which completed as an `if` without an `else` does, with undefined, so
  `for (let i = 0; i < 3; i++) { i; }` and `for (let i = 0; i < 3; i++) { (() => i)(); }` were undefined for 2. A
  `const` head's test stays in the head, and a C-style `using` head is kept as written.
- **A `let` `for-in` or `for-of` loop whose body completed empty took the value of the per-iteration
  declaration** the pass puts first in the body: `1; for (let x of [1, 2]) { }` was 2 for undefined. A `const`
  one's declaration gave none.
- **The parser's rewrite did the same.** It emitted these shapes until milestone SJL-12.5 moved the rewrite into the
  pass; the test has been moved into the body since `367a8ae1`. 18 of the new test's 44 rows fail before this
  change, alike at the commit it is based on and at `792ff56e`, the last commit before the move.
- **The pass marks the statements it adds** with the internal `AstStatement.IsLoopBookkeeping`: the per-iteration
  declaration, the moved test, the guarded update, the copy back into the carriers, and the `try` that runs the copy
  on a `continue`. Where a completion value is tracked, `FastCompiler` compiles a marked statement so that it neither
  sets that value nor yields one, and builds the marked `try` without a completion variable of its own, so that the
  body inside it sets the value as it would without it. In a function's body, where no completion value is tracked,
  the compiled code is unchanged. `ForLoopPreparationTests` (Compiler.Tests) holds the cases:
  `A_lexical_loop_completes_with_its_last_body_value`, whose values are those Node 22 gives but for its `using`
  rows (Node 22 has no `using`), and `The_pass_marks_the_statements_it_adds_and_no_other`.
- **No test262 path changes.** The pinned suite has no test of a lexical head's completion value (the `cptn-*` tests
  of `language/statements/for` have `var` and expression heads), so `scripts/compliance/test262-failures.txt` keeps
  its entries, none of which is about loops. Over the suite's `language/statements`, `language/eval-code`,
  `annexB/language`, `staging/sm/lexical-environment` and `staging/sm/statements` (10,584 files, the original
  variant, negative tests included), every path that fails with this change fails without it.
- **What does not change.** A body whose last statement is a declaration of the source still gives that
  declaration's value, in every kind of loop and in an `if` or a `switch`:
  `for (var i = 0; i < 2; i++) { 1; var x = 2; }` is 2 and `1; if (true) { 2; var y = 3; }` is 3, where both are 2
  by the specification. Each of those statements also takes its body's compiled value as a completion value, which a
  declaration has but should not give.
- **A persisted entry of `AssemblyCodeCache` written before this change is not read.** It holds the old code, and
  the cache keys every entry on the module version ids of the engine's assemblies, which this change alters.

### `continue` names any label of a loop's label set (2026-10-26)

- **`continue L` now continues the loop when `L` is an outer label of a label set**, several labels stacked
  directly on one loop. By ECMA-262 (ContainsUndefinedContinueTarget, and LabelledEvaluation's labelSet) every label
  that directly prefixes an IterationStatement is a continue target of it. So in
  `L: M: while (n < 3) { n++; if (n < 3) continue L; inner++; }` both `L` and `M` continue the loop, and the program
  ends with `n=3 inner=1`. Broiler.JS took only the innermost label. It refused the program with the early
  SyntaxError "No label found for L". This is the defect bundle `sjl-12-001` records against EE0082
  ([`docs/evidence/sjl-12-001/catalogue/completeness.md`](../docs/evidence/sjl-12-001/catalogue/completeness.md),
  "Refusals the edition does not make").
  - **The early check.** `ControlFlowValidator` (`SyntaxValidation.cs`) now looks through the nested labels to the
    statement they all label. `L: { while (1) { continue L; } }`, where `L` labels a block that holds the loop, is
    still an early SyntaxError, and so is `L: { M: while (1) { continue L; } }`.
  - **The compiler.** An outer label keeps its own label-only `LoopScope`, so `break L` still leaves the whole
    statement with the loop's completion value. That scope, marked `IsLabelOnly` (the entry below), is now also
    marked `PrefixesLoop`. The new `LoopScope.GetContinue` resolves `continue L` through it to the continue target
    of the loop its label chain wraps. The generator path of `FastCompiler.VisitLabeledStatement` marks its scope
    the same way.
- `CompilerTests.Labeled_Continue_Targets_Every_Label_Of_A_Label_Set` and
  `Labeled_Continue_To_A_Label_That_Does_Not_Prefix_A_Loop_Is_SyntaxError` (Compiler.Tests) hold the cases: `while`,
  `do`-`while`, `for`, `for`-`in`, `for`-`of` with a `let` head, three stacked labels, `break L`, a generator and the
  completion value.

### An unlabeled `break` or `continue` skips an enclosing labelled block (2026-10-26)

- **An unlabeled `break` leaves the innermost loop or `switch`.** ECMA-262 makes the innermost
  IterationStatement or SwitchStatement the target of an unlabeled `break`; only `break L` targets a
  LabelledStatement. The compiler kept a labelled block's break target on the stack it takes a loop's or a
  `switch`'s from, so an unlabeled `break` inside `L: { … }` left only that block.
  - `var n = 0; while (true) L: { n++; break; }` ran forever. It now ends after one pass, with `n` at 1.
  - `switch (1) { case 1: L: { break; } x = 1; }` ran `x = 1`. It now leaves the `switch`.
- **An unlabeled `continue` inside a labelled block continues the loop.** `while (c) L: { continue; }`, and a
  `continue` in a `switch` inside such a block, failed to compile with a `NullReferenceException`.
- A labelled block in a generator body, which the compiler lowers on a path of its own, is corrected the same
  way, and `break L` is unchanged. `CompilerTests.Unlabeled_Break_And_Continue_Skip_Labeled_Non_Loop_Statements`
  (Compiler.Tests) holds the cases. No test262 path at `ccaac100` covers them: every verdict in
  `language/statements`, negative tests included, is the same before and after. No public member changes.

### The persistent code cache runs code that reaches the engine's internals (2026-10-26)

- **A script persisted by `AssemblyCodeCache`, the console host's persistent code cache, now runs when its code
  touches an internal engine member.** The compiler emits accesses to internal members (`JSVariable.IsReadOnly`,
  `JSValue.BooleanTrue`, `JSObjectStatic.RequireObjectCoercible`, among others), which the in-memory path reaches
  from dynamic methods that skip visibility checks. The cache reloads an entry as an ordinary assembly, so a private
  class field, an object rest pattern, a destructuring `catch` parameter, a closure over a `let` loop variable or a
  `using` declaration compiled, persisted, and then failed with a `FieldAccessException` or `MethodAccessException`.
  Each entry now defines its own `System.Runtime.CompilerServices.IgnoresAccessChecksToAttribute` and names in it
  every assembly its code references. This gives the persisted code the same reach as the in-memory path.
  `Phase3CompilerSpecializationTests.PersistentCache_RunsCodeThatReachesEngineInternals_FromAColdEntry`
  (Compiler.Tests) holds the cases.
- **An entry written before this change is not read.** Its code carries no such attribute and would fail again.
  This change alters `BroilerJS`, and with it the module version id the cache keys every entry on (the entry
  below), so this build looks for each script under a key no earlier build wrote. No public member changes.

### The console host's persistent code cache keys its entries on the engine's build (2026-10-26)

`AssemblyCodeCache` (`Broiler.JS/Broiler.JavaScript/AssemblyCodeCache.cs`), the persistent code cache of the
console host `BroilerJS`, keyed and checked each entry on the `AssemblyName.Version` of its own assembly, which
Nerdbank.GitVersioning sets to `0.0.0.0` at every build of this repository, since it has no `version.json`. Every
build therefore read the entries an earlier build wrote, and an entry whose code calls an engine member that has
since changed, such as `DirectEvalSupport.Execute` before SJL-12.5 gave it `directEvalDepth` (below), failed with a
`MissingMethodException` when it ran, instead of being treated as stale. This is the follow-up the SJL-12.5 records
suggest ([`docs/public-api.md`](../docs/public-api.md), "What follows"). The host is not packaged, and no public
member of a package is added, removed or changed.

- **The cache names the engine by its build.** It walks the references of `BroilerJS` and of
  `Broiler.JavaScript.Compiler` to every assembly whose name starts with `Broiler.`, and hashes each one's name and
  module version id (MVID) into the engine's identity, once per process. The walk starts at the compiler too
  because the engine loads it by name (`DefaultJSCompiler`), so no reference leads to it. The engine is built
  deterministically, so an assembly's MVID changes when its contents change, and only then: an entry written before
  a change to any engine assembly is not read after it (checked by adding an internal type to the compiler alone),
  and a rebuild of the same sources still reads its entries. Informational versions were not used: they carry the
  commit (`0.1.0-preview.1+<commit>` for the engine's assemblies, `0.0.0+<short commit>` for the host's), but two
  builds of one commit with different uncommitted changes, or builds from a tree without git, share them.
- **The identity is in the key and in the manifest.** `ComputeCacheKey` hashes it where it hashed the version, and
  `TryLoad` loads an entry only if its manifest names the same identity (the manifest's `EngineVersion` is now
  `Engine`). `ManifestSchema` goes from 3 to 4.
- **A folder an earlier build wrote is not read.** The schema and the identity are both in the key, so this build
  looks for every script under a key no earlier build wrote, and compiles the script again. It never opens the
  earlier entries, so it does not quarantine them either: they stay on disk, unused, until the folder is cleared.
  An entry found under this build's key whose manifest names another engine is quarantined (`*.bad-*`), as any
  stale entry is. A host that updates to this change or later need not clear its folder, as the SJL-12.5 entry
  below asks, for the cache to be correct; clearing it only reclaims the space.
- **The first cache a process makes loads the engine's assemblies** to read their MVIDs, those of the walk that
  the engine had not loaded yet included.
- **Two tests** (`Phase3CompilerSpecializationTests`, `Compiler.Tests`).
  `PersistentCache_DoesNotLoadAnEntryWrittenUnderAnotherEngine` writes an entry as one engine and reads the folder
  as another, which compiles the script again, then puts the first engine's entry where the second looks for the
  script, which quarantines it. `PersistentCache_EngineCoversEveryEngineAssemblyAnEntryCalls` asserts that every
  `Broiler.` assembly the code of an entry references, the compiler, the runtime and `LinqExpressions` among them,
  is in the identity with the MVID it was loaded with; it fails when the walk does not start at the compiler. For
  them the cache gains an internal constructor that takes the identity and the internal `EngineModules`, and
  `BroilerJS` grants its internals to `Broiler.JavaScript.Compiler.Tests`. The source check of the cache
  (`scripts/performance/tests/test_phase3_architecture.py`) now expects schema 4, the module version ids, and no
  assembly version.

### The for-loop desugaring moves from the parser to a preparation pass of the compiler (2026-10-21, milestone SJL-12.5)

The parser returns every `for`, `for-in` and `for-of` loop as written: the head's declaration, test and update,
and the body. Until this change `FastParser.ParseProgram` and `FastParser.ParseModule` rewrote a loop whose head
declares `let`, `const`, `using` or `await using` bindings into per-iteration carriers, set `HeadTdzNames` on a
lexical `for-in` or `for-of` loop, and wrapped a C-style `await using` loop in the block that disposes it. The
compiler now does all three in a preparation pass of its own, `ForLoopPreparation` (internal), which runs right
after it parses a program, in `FastCompiler` and in `DirectEvalSupport`, before any validation reads the tree, and
emits the trees the parser emitted. This is item 5 of milestone SJL-12.5 (Broiler.VM's JSD-0080, decisions D22 and
D23). Nothing a script can observe changes. One public member changes: `DirectEvalSupport.Execute`, the method the
compiled code calls for a direct eval, gains a parameter (below). No other public member is added, removed or
changed: the public API listings of `Ast`, `Parser`, `Compiler`, `Engine` and `Runtime`, written by
PublicApiGenerator 11.4.6 from `792ff56e` and from this change, differ in that one member alone.
[`docs/public-api.md`](../docs/public-api.md) records it.

- **A program that reads the parser's tree sees the loops as written.** `HeadTdzNames` is null on the parser's
  loops, and a lexical head is the declaration as written, with no temporaries. A host that compiles the parser's
  tree itself, rather than through `FastCompiler`, gets the loops unprepared.
- **The temporaries are named `<d>:<n>`** (decision D22): `d` is the direct-eval nesting depth the compilation
  inherits and `n` counts the temporaries of one pass, from 1. They were per-parse numbers from 2. A name with a
  colon is never an identifier, and the names depend on nothing but the tree and the depth. `d` is a compile-time
  depth: direct eval code is at one more than the depth the code that calls `eval` was compiled at, which the
  compiler passes as a constant of the call it emits, and every other compilation (a script, a module, an indirect
  eval, a `Function` constructor's body, even one compiled while a direct eval runs) is at 0. Along a chain of
  direct evals, then, each eval code's carriers are named apart from those of every compilation enclosing it,
  however late the calling code runs: a function compiled in eval code and called after that eval returned names
  its own direct evals' carriers one level deeper than its own. Two direct evals from the same code are both one
  level deeper than it and may name alike; neither encloses the other. Eval code that is exactly one call of the
  intrinsic `eval` with a constant string is not compiled: `DirectEvalSupport` validates and runs the constant as
  the eval's code in its place (`TryGetNestedDirectEvalText`, `DirectEvalSupport.cs:150-157`), at the outer eval
  code's depth, not one deeper; the outer code, never compiled, has no carriers for the inner code's to meet.
  *(Added 2026-10-25, at SJL-12.5's records, after review.)*
- **`DirectEvalSupport.Execute` takes the depth of the eval code**, `int directEvalDepth = 1`, a new parameter
  before its last, `tailCall`: the depth it validates the eval code at, and compiles it at in a `JSContext`. Where
  the current engine is not a `JSContext`, `Execute` evaluates the code with `CoreScript.Evaluate`
  (`DirectEvalSupport.cs:239`), whose compile reads its depth from the context and, with none, compiles at 0,
  though the code was validated at `directEvalDepth`; the temporaries' names are not observable from scripts, so
  no result differs. The compiler passes its own depth + 1; the default, 1, is that of eval called from code
  compiled outside any direct eval. A call that passes its arguments by position up to `catchParameterNames` and
  `tailCall` by name compiles unchanged; code compiled against the old signature must be rebuilt. *(Corrected
  2026-10-25, at SJL-12.5's records, after review; no code changed. The first sentence ended "the depth it
  validates and compiles the eval code at.", which the path without a `JSContext` does not do. The product's own
  remarks, `DirectEvalSupport.cs:92-93` and `ForLoopPreparation.cs:34-37`, still say so: a change to them would
  move the after commit, so they are left to the first product change to those files after the after runs.)*
  A folder of `AssemblyCodeCache`, the console host's persistent code cache, written before this change must be
  cleared after updating: the cache keys its entries on a version that is the same at every build, so it can
  serve code that calls the old signature, which then finds no such method. *(Added 2026-10-25, at SJL-12.5's
  records, with the old signature's disposition, SJL-D-25's (c), removal, which
  [`docs/public-api.md`](../docs/public-api.md) records with its consumer check.)*
- **A loop records whether its body holds a `continue`** (`ContainsContinue`, internal), as the parser counts them,
  and the pass reads it to decide whether a `let` loop copies its bindings back in a `finally`. `Ast` grants its
  internals to `Compiler` for it. It is internal rather than a public init-only property because the tree's
  public members are the frontend's contract, and which raw facts a shared tree publishes is SJL-14's to decide
  (JSD-0080, decision D23); the grant is wider than the one field, since `Compiler` could now reach every internal
  of `Ast`, the Unicode tables, their adapter and the regular-expression checks among them, though it reads only
  `ContainsContinue`. `JSContext` gains the internal `DirectEvalCodeDepth`, the depth `FastCompiler`
  names a program's temporaries by, which `DirectEvalSupport` sets around the compile of eval code alone
  (`CompileDirectEvalCodeAt`).
- **The rewrite's refusal moves with it.** A binding the rename cannot handle, which the parser refused with
  "Unknown token", is refused by the compile, at the same token with the same message, when nothing later in the
  source fails first; the parser alone now accepts it. The parser's rewrite refused it while the loop was parsed,
  before any later token was read, but the parser now parses the whole program before the pass runs, so a parse
  error later in the source, or an early error the parser raises after the loop, is now the one reported. No input
  of the parse corpus is refused with "Unknown token" at `792ff56e`.
- **The pass costs a walk.** It walks every program the compiler compiles once more, whether or not the program
  holds a lexical `for` head, and the code of an eval, direct or indirect, up to twice (for `DirectEvalSupport`'s
  validation and for its compile); the parser's rewrite took no walk of its own. The cost is not measured, and no
  speed is claimed.
- **The parser's architecture test** (`Architecture.Tests`) asserts that the parser has no violation: the three
  desugaring walkers, `AstIdentifierReplacer`, `IdentifierNameCollector` and `ClosureDetector`, leave the parser
  (`Ast` still declares them, and only the pass uses them), and a `for (let …)` loop parses to one for-statement
  whose initialiser is the declaration as written. The test's list of violations, empty now, goes.

### The parser no longer references the runtime; the Unicode tables and the regular-expression checks move to `Ast` (2026-10-21, milestone SJL-12.5)

The parser reached five types in `Runtime`: the Unicode adapter `JSUnicode`, over the tables the runtime embedded,
and the regular-expression literal's checks `RegExpUnicodeValidator`, `RegExpGroupNames` and
`JSUnicodePropertyNames`, and `CancellableDisposableAction`, which `FastTokenStream.UndoMark` returns. They move to
`Broiler.JavaScript.Ast`, which the runtime and the parser both reference, each with its namespace and its
visibility, and `Parser` no longer references `Runtime`. The parser's source and metadata still name the
namespaces `Broiler.JavaScript.Runtime` and `Broiler.JavaScript.Runtime.Unicode`: those names are the five moved
types', which keep their namespaces (a forwarder needs its type's full name), and the types they resolve to are
`Ast`'s. The milestone's clause that the parser references no `Runtime` type is read by assembly, as part B of
bundle sjl-12-001's rule reads it: the parser's metadata has no `AssemblyRef` to `Broiler.JavaScript.Runtime`.
This is item 4 of milestone SJL-12.5 (Broiler.VM's JSD-0080, decisions D20 and D29). Nothing a script can
observe changes: the tables are the same bytes, the checks the same code, and the literal and the `RegExp`
constructor still refuse the same patterns. The clause is not read as "nothing the parser references names a
`Runtime` type": `Expressions`, which the parser references, looks up `Runtime`'s `JSValue` by name,
`Type.GetType("Broiler.JavaScript.Runtime.JSValue, Broiler.JavaScript.Runtime")` in `JSClassBuilder.Initialize`
(`Broiler.JavaScript.Expressions/Expressions/JSClassBuilder.cs:26`), which `BuiltIns`' module initializer alone
calls. The lookup predates SJL-12 (`44a214dc`), makes no `AssemblyRef`, and is unchanged. *(Added 2026-10-25, at
SJL-12.5's records, after review.)*
[`docs/public-api.md`](../docs/public-api.md) lists each member with its disposition.

- **The moved public types keep a forwarder** in `Runtime`: `RegExpUnicodeValidator` and
  `CancellableDisposableAction`, namespace `Broiler.JavaScript.Runtime`, now in `Ast`. An assembly built against
  the earlier `Runtime` binds to them unchanged where `Runtime` is deployed, since the forwarders are `Runtime`'s.
- **`FastTokenStream.UndoMark` is obsolete** (decision SJL-D-25 (b)). Its message names the replacement: read
  `Current` to mark the position and call `Reset(FastToken)` to return to it. It is kept, unchanged, until a
  recorded check of its consumers allows its removal (SJL-D-25 (c)); a call to it now warns (CS0618).
- **The `Parser` package no longer depends on `Runtime`. This is source-breaking for a transitive user**: a
  project that references `Broiler.JavaScript.Parser` but not `Broiler.JavaScript.Runtime`, and names a `Runtime`
  type such as `JSValue`, must now reference `Runtime` itself. The two forwarded types still compile through
  `Parser` alone. It breaks such a library at run time too, before anyone recompiles it: a library built against
  the earlier `Parser` package alone that names a `Runtime` type, the two forwarded types and `UndoMark`'s return
  type included, refers to `Broiler.JavaScript.Runtime` in its metadata, so it needs `Runtime` in the
  application's package graph, which `Parser` no longer brings; without it the library fails with a
  `FileNotFoundException` when it runs, and the forwarders cannot help, being in the missing assembly. The `Ast`
  package now depends on `Broiler.Unicode.Algorithms`, which `Runtime` and `Parser` reach through it, and the
  engine set's pristine consumer check (`scripts/packaging/test_pristine_consumer.py`) now expects that
  dependency in `Ast`'s package, where it expected it in `Runtime`'s, and `Ast` in `Runtime`'s.
- **The internal types moved with them**: the tables `JSUnicodeTableData` (`Unicode/JSUnicodeTableData.g.cs`),
  their `IUnicodeTables` provider `JSUnicodeTables`, and `JSUnicode`, `JSUnicodePropertyNames` and
  `RegExpGroupNames`. `Ast` grants its internals to `Parser` and `BuiltIns`, which read them, and `Runtime` no
  longer grants its internals to `Parser`.
- **`FastParserOptions.UnicodeTables` stays null by default**, and null is the engine's own tables, which `Ast`
  now holds; options keep their equality. No default throws.
- **The tests move with the tables**: `UnicodeTableRegenerationTests` and `JSUnicodeTests`, from
  `Runtime.Tests` to `Ast.Tests`. The regeneration writes the same tables; the generated file's header names the
  test project that regenerates it, so two of its comment lines changed. `Runtime`'s metadata no longer
  references `Broiler.Unicode.Algorithms`, and `Ast`'s does, so `UnicodeDependencyTests` (`BuiltIns.Tests`) now
  asserts the owner's algorithms of `Ast`, and holds `Ast`, as it holds the others, free of the retired Unicode
  packages and of the segmenter.
- **The parser's architecture test** (`Architecture.Tests`) no longer lists "references the assembly
  Broiler.JavaScript.Runtime" among the parser's violations; the parser's metadata has no `AssemblyRef` to it.

### The parser and the compiler take explicit options; corrections J1 and J2 (2026-10-20, milestone SJL-12.5)

The goal (script or module) and the permission to await at the top level reached the parser through two
ambient scopes of `Runtime`'s `CoreScript`, which `EvalWithTopLevelAwaitAsync` and the module loader entered
around a compile, and which flowed into everything the compile and the program then ran. They are options
now: an immutable `FastParserOptions`, which the scanner, the token stream and the parser are made with, and
`JSCompilationOptions.AllowTopLevelAwait`, which reaches the compiler through `IJSCompiler` and the code
cache's key. Every compile site passes its own, and the scopes are deleted. This is item 1 of milestone
SJL-12.5 (Broiler.VM's JSD-0080, decision D19); the two results that change are corrections J1 and J2 of
bundle `sjl-12-001`'s rule (decision D21), listed here under decision SJL-D-16 (a). These names are SJL-12's,
not the text area's correspondence rows of the same names.

- **J1: code compiled while `EvalWithTopLevelAwaitAsync` runs, but not as its own program, is compiled as the
  specification's goal without top-level `await`, as under `Eval`.** This covers direct and indirect `eval`,
  `ShadowRealm.prototype.evaluate`, the `Function` constructor and the debugger's `Runtime.evaluate`,
  `Runtime.compileScript` and `Runtime.callFunctionOn`. It reaches as well a CommonJS module the program
  loads, and a host's compile from a function the program calls, through the context's own `Eval` (as a
  shell's `$262.evalScript` does), `CoreScript.Compile` without options or `CoreScript.Evaluate`: each is
  compiled as under `Eval`. Under `EvalWithTopLevelAwaitAsync`, before and after:
  - `eval('await 1')`, `(0, eval)('await 1')`, `eval("eval('await 1')")` and
    `eval('for await (const v of []) {}')`, also after the program's own `await`: compiled with the
    permission, each answered a Promise (as the program's result, which the method awaits, the survey's
    probe at `24510b0e` saw `eval('await 1')` answer 1); now a `SyntaxError`, as under `Eval`;
  - `new ShadowRealm().evaluate('await 1')`: a `TypeError` ("ShadowRealm cannot wrap non-callable objects",
    the realm's code having compiled to a Promise); now the `SyntaxError` "ShadowRealm.prototype.evaluate:
    the provided source text could not be parsed", as under `Eval`;
  - `Function('}); await 1; ({')`, a body that closes the function: compiled, and answered a Promise; now a
    `SyntaxError`, as under `Eval`;
  - `await 1` compiled by a host function the program calls, with the context's `Eval` (which answered a
    Promise) or with `CoreScript.Compile` (which compiled it): now a `SyntaxError`, as under `Eval`;
  - the debugger's `Runtime.evaluate` and `Runtime.compileScript` of `await 1`, called while the program
    runs: compiled with the permission (`Runtime.evaluate` answered a Promise), and `Runtime.callFunctionOn`
    threw a `TypeError` calling the Promise its compile answered; now each reports a `SyntaxError`, as when
    no such program runs;
  - a CommonJS module that awaits at its top level, imported by the program: loaded; now the import is
    rejected with a `SyntaxError`, as under `ExecuteAsync`, which compiles its program as `Eval` does.

  A program's own top-level `await` is unchanged, and so is code it compiles that does not await.
  `TopLevelAwaitEvalCodeTests` (Integration.Tests), `DebuggerTests` (Debugger.Tests) and
  `TopLevelAwaitCommonJsTests` (Modules.Tests) hold these cases. Run over `48fee2d3`, nine of
  `TopLevelAwaitEvalCodeTests`' ten fail, the one that passes being the program keeping its permission; the
  debugger's test fails; and `TopLevelAwaitCommonJsTests` fails its refusal under
  `EvalWithTopLevelAwaitAsync` and passes its module that does not await.
- **J2: the code cache keys a compilation on its top-level-`await` permission**, so one context no longer
  answers a compilation from the other mode's entry. In a script `await (21)` calls a function named
  `await`, and with the permission it awaits 21: with `globalThis.await = x => x * 2`, the same text
  answered 42 against 21, or a Promise, by which of `Eval` and `EvalWithTopLevelAwaitAsync` compiled it first
  in the context (the critic's probe at `24510b0e`). Each now answers per call: 42 under `Eval`, 21 under
  `EvalWithTopLevelAwaitAsync`. `TopLevelAwaitCodeCacheTests` (Integration.Tests) holds the probe's cases;
  run over `48fee2d3`, its two cases in one context fail, and the case in fresh contexts passes.
- **The message "Unexpected await" is kept.** It is the refusal of a top-level `await` without the
  permission, which the shell's retry reads (`Broiler.JavaScript/Program.cs`) to run a script again with it.
- **New public members** (decisions D19 and D29; [`docs/public-api.md`](../docs/public-api.md) lists each with
  its disposition), all added beside the existing ones, none removed:
  - `Parser`: `FastParserGoal` (`Script`, `Module`, and `Eval`, `FormalParameters` and `FunctionBody`
    reserved and refused); `FastParserOptions`, a sealed record with `Script`, `Module`, `Goal`,
    `AllowTopLevelAwait` and `UnicodeTables` (a Broiler.Unicode `IUnicodeTables`, null for the engine's own
    tables); the constructors `FastScanner(FastPool, in StringSpan, FastKeywordMap, FastParserOptions)`,
    `FastTokenStream(in StringSpan, FastKeywordMap, FastParserOptions)`,
    `FastTokenStream(FastPool, in StringSpan, FastKeywordMap, FastParserOptions)` and
    `FastParser(FastTokenStream, FastParserOptions)`, which refuses a stream made with other options;
    `FastParser.ParseModule(in StringSpan, FastParserOptions)`; and `Options` on the scanner, the stream and
    the parser;
  - `Runtime`: `JSCompilationOptions.AllowTopLevelAwait` (`get; init;`), and the default interface method
    `IJSCompiler.Compile(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)`;
  - `Engine`: `DefaultJSCompiler.Register` with a function of the options, and
    `DefaultJSCompiler.Compile(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)`;
    with the new `Register`, a call `DefaultJSCompiler.Register(null)` or `Register(default)`, which could
    only throw, no longer compiles, since both overloads accept the literal;
  - `Compiler`: `FastCompiler(in StringSpan, in JSCompilationOptions, string, IList<string>, ICodeCache)`.
- **A host's own `IJSCompiler`: a behavioural change.** `CoreScript.Compile` now calls the new `Compile` with
  the options. Its default forwards a script without top-level `await` to the existing member and throws
  `NotSupportedException`, naming the compiler's type, for a module or a top-level `await`. A host compiler
  set as `CoreScript.Compiler` that implements only the existing member, and parsed with this engine's
  parser, compiled modules and top-level `await` through the ambient scopes before; it now implements the
  new member to compile them. A function registered with `DefaultJSCompiler.Register` without options is
  refused them in the same way.
- **The members without options compile a script without top-level `await`**: `FastScanner`'s and
  `FastTokenStream`'s constructors without options (and `FastParser` over such a stream), `FastCompiler`'s
  constructor without options, and `DefaultJSCompiler.Compile` without options. They read the ambient scopes
  before, which a public caller met inside a compile that `CoreScript` ran, such as a host compiler's, and,
  for the top-level-`await` permission, anywhere while a program `EvalWithTopLevelAwaitAsync` was given ran,
  its continuations included. `CoreScript.Compile` without options or `isModule`, and `CoreScript.Evaluate`,
  `EvaluateAsync` and `EvaluateWithTasks`, compile a script without top-level `await`, taking the current
  context's other options. `FastParser.ParseModule` without options parses a module with the permission, as
  before.
- **The debugger compiles under the options of the context it runs the code in.** `Runtime.evaluate` and
  `Runtime.callFunctionOn` take that context's options, and `Runtime.compileScript` those of the context the
  call names, or else the first; they took the options of whichever context was current on the calling
  thread, which differ in host inputs (`ScriptHostMode`, the feature flags, the backend) when it is another
  context or none.
- **`JSCode.Key`'s text changed**: the options in it now end with `AllowTopLevelAwait = False` or `True`. A
  module the module loader compiles carries `True`, since the loader passes the permission as an option;
  `CoreScript.Compile` called with `isModule: true` and no options carries `False`, and compiles the module
  without the permission, as it did before unless the loader's scope or `EvalWithTopLevelAwaitAsync`'s was
  open.

### The for-loop's temporaries are numbered per parse (2026-10-20, milestone SJL-12.5)

- **Two parses of one source give the same tree.** The parser names the temporaries of its
  `for (let …)` and `for (const …)` desugaring by number, and the counter was one static for the
  process: the names, and so the tree `FastParser` returns, depended on everything the process had
  parsed before, on any thread. The counter is now the parser's own. Each parse numbers its
  temporaries from 2, as the first parse in a process did.
  - A temporary's name is never an identifier, so no source text names one. Code a direct or
    indirect `eval` compiles is parsed on its own, so its temporaries are numbered from 2 as well and
    take the same names as the calling code's, which under the one counter they never did. The names
    meet but the bindings do not: an eval's temporary is its own, never the caller's of the same
    name. `ForLoopTemporaryEvalTests` holds the shapes in which the calling code reads its temporary
    again after an eval ran (a `for (const …;;)` loop with no test and no update, a `let` loop's
    update, in a function, a script, a generator, an async function and a `with` body); each gives
    what it gave under the one counter.
  - This is item 2 of milestone SJL-12.5 (Broiler.VM's JSD-0080). The parser's architecture test,
    `Broiler.JavaScript.Architecture.Tests`, holds the case: two parses of a source with every loop shape
    the parser rewrites give equal tree dumps.

### Each scanner has its own end-of-file token (2026-10-20, milestone SJL-12.5)

- **A parse no longer shares its end-of-file token with every other parse.** `FastScanner`'s end-of-file
  and empty placeholder tokens were static: one `FastToken` of each for the process. The scanner writes
  the end-of-file token's `Previous` link as it reads, and a statement that ends at the end of its input
  reads that link back, so while another thread parsed, a statement could end on the other parse's
  token: its `End` was a token of another source, and its `Code` was measured against it. Each scanner
  now has its own two tokens, with the same type and empty text as before, and `AstNode.Code` still
  answers a node that ends at the end-of-file token with its first token's span.
  - A parse that runs alone is unchanged.
  - This is item 3 of milestone SJL-12.5 (Broiler.VM's JSD-0080). The parser's architecture test,
    `Broiler.JavaScript.Architecture.Tests` (part B of bundle `sjl-12-001`'s rule), holds the case: four
    threads parse one source 20,000 times each, and no parse holds another parse's token.

### The Temporal core moves to the shared library (2026-10-19, milestone SJL-10.5)

The Temporal core is `Broiler.ECMAScript.Algorithms`' `Broiler.ECMAScript.Temporal`, which `BuiltIns` takes by
project reference: the shared stream's `0.1.0-preview.6`, and decision D12, below, which the stream's
`0.1.0-preview.7` carries, published to nuget.org on 2026-10-19. *(Revised 2026-10-19, when `0.1.0-preview.7` was
published; read "which the stream's unreleased entry records.")* All seven sub-areas of the area verdict (Broiler.VM's
JSD-0078) move:

- **records and limits**: SJL-8's `IsoDate`, `IsoTime` and `IsoDateTime` with no parallel type (decision D8), and
  every limit check (`TemporalLimits`);
- **balancing**: regulation under both overflows, ISO addition, balancing and the rounding of points
  (`IsoArithmetic`);
- **durations and rounding**: sign, the default largest unit, addition, `compare`, `round` and `total`, with and
  without `relativeTo`, through the pinned text's nudges and bubbling over exact rationals (`DurationMath`,
  `RelativeTo`);
- **differences**: `until` and `since` of every type (`TemporalDifferences`);
- **the grammar**: every Temporal string, by a linear parser of the proposal's grammar (`TemporalGrammar`);
- **calendars**: identifiers, the formula calendars, the arithmetic over the table calendars' shared years, month
  codes, eras and the reference dates of the proposal's Table 6 (`TemporalCalendars`, over the calendar tables this
  engine embeds);
- **serialization**: every string form and the rules of its options (`TemporalFormat`, `TemporalOptionRules`).

A zone's day lengths and the zoned addition reach SJL-8's rules through the library's zone provider, one
`TemporalTimeZone` per canonical identifier.

**Where they were**, each deleted (the commits `f42eac6b` to `6dbff805` name every member):
- whole files: `TemporalIsoString`, the lenient ISO string reader; `TemporalNonIso`, the non-ISO calendars' fields,
  conversions, reference-date search and arithmetic; `TemporalArithmeticCalendar`, the formula calendars;
  `TemporalTableCalendar`, the arithmetic over the shared years; `TemporalCalendarMath`, their dispatch;
  `JSTemporalCalendar.cs`, the Gregorian family's identifiers, years and era tables; `JSTemporalDuration.Arithmetic.cs`,
  `add` and `subtract` with their "not yet implemented" `Error`, the arithmetic of `round` and `total` and the
  plain-date relative machinery; `JSTemporalZonedDateTime.Rounding.cs`, the zoned relative machinery; and
  `JSTemporalStubs.cs`, which held only comments;
- in each type: the limit, regulation, addition and balancing copies, `CompareISODate` and `FloorDiv`; the eight
  regular-expression parsers and `CanonicalizeTimeZone`'s string fallback; the formatters, the `toString` bodies'
  precision arithmetic and the five `ReadCalendarName` copies; the five month-code copies; the difference copies and
  the settings' rules; `compare`'s arithmetic; and the six copies of `GetTemporalOverflowOption` and two of
  `GetTemporalDisambiguationOption`;
- `JSTemporalRoundingOptions`' arithmetic: the unit order, the maximum increments and their validation.

**The built-ins keep** their `JSTemporal*` objects and slots, whose public members do not change (decision
SJL-D-25; [`docs/public-api.md`](../docs/public-api.md)), the reads of options and fields in specification order,
coercion, `relativeTo` resolution, their errors (each library status a `RangeError` or `TypeError` with this engine's
own message), `Temporal.Now`'s clock and host zone (decision SJL-D-19), and Intl's formatting of Temporal objects,
which is milestone SJL-9's. `Intl.DateTimeFormat`'s projection of a date into a calendar with its own months and eras
is the library's `CalendarISOToDate` too, and no formatted answer changed in any calendar (`format`,
`formatToParts`, `formatRange` and the Temporal types' `toLocaleString`, compared before and after). The reads are
one adapter, `TemporalAdapter` (`Broiler.JavaScript.BuiltIns/Temporal/`), by concern: records, grammar,
serialization, calendars and durations.

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/temporal`, revision 25), under its reason in `scripts/conformance/temporal-divergences.txt`,
with the row of bundle `sjl-10-001`'s correspondence from code (Broiler.VM's
`docs/evidence/sjl-10-001/correspondence.md`). They are corrections under decision SJL-D-16 (a). Each of the 473
reports that it no longer holds in the engine-level runs on revision 25 after the cut-over, in UTC and in
`America/New_York`. Corpus revision 26 retires them, and
[`docs/evidence/sjl-10-001/engine/retired-divergences-revision-26.tsv`](../docs/evidence/sjl-10-001/engine/retired-divergences-revision-26.tsv)
lists every retired vector under its reason.

- *Records and limits, 19 vectors:*
  - **Integer narrowing inside addition is a `RangeError`** (R7, 14 vectors of `temporal/balancing`, reason
    `js-r7`): `Temporal.PlainDateTime.from("2020-06-15T12:00").add({ years: 4294967295 })` is a `RangeError`, where
    the year sum wrapped as a 32-bit integer to `2019-06-15T12:00:00`, and so in `PlainYearMonth` and in Hebrew and
    Coptic dates; and a time added to a date no longer saturates, where 2020-01-01 plus 9 × 10^24 nanoseconds was
    2312-04-11.
  - **A year-month's subtraction at the lower limit** (B5, 5 vectors of `temporal/balancing`, `js-b5`):
    `Temporal.PlainYearMonth.from("-271821-05").subtract({ months: 1 })` is a `RangeError`, where it was
    `-271821-04`: the addition starts from the first of the month, and -271821-04-01 is not a date.
- *Durations and rounding, 64 vectors:*
  - **`Duration.prototype.add` and `subtract` with calendar units** (D3, 9 vectors of `temporal/durations`,
    `js-d3`): `Temporal.Duration.from({ years: 1 }).add({ months: 1 }, { relativeTo: "2020-01-01" })` is a
    `RangeError`, where it was a plain `Error`, "not yet implemented". Neither reads a second argument:
    `Temporal.Duration.from({ hours: 1 }).add({ hours: 1 }, 5)` is `PT2H`, where it was a `TypeError`, and a
    `relativeTo` getter on it is not run.
  - **`compare`'s range** (D4, 3 vectors of `temporal/durations`, `js-d4`):
    `Temporal.Duration.compare({ years: 1, seconds: 9e15 }, { years: 1 }, { relativeTo: new Temporal.PlainDate(2020, 1, 1) })`
    is 1, where it was a `RangeError`: relative to a plain date only the years, months and weeks are added.
  - **Rounding to months keeps the nudge's end** (D6, 7 vectors of `temporal/rounding`, `js-d6`):
    `Temporal.Duration.from("P1Y2M3W4DT5H6M7.008009010S").round({ smallestUnit: "month", roundingMode: "ceil", relativeTo: new Temporal.PlainDate(2020, 1, 31) })`
    is `P1Y3M`, where a difference re-derived through the clamped 2021-04-30 gave `P1Y2M30D`.
  - **The same past the first window** (D7, 23 vectors of `temporal/rounding`, `js-d7`):
    `Temporal.Duration.from({ months: 10, days: 29 }).round({ smallestUnit: "month", largestUnit: "year", roundingMode: "ceil", relativeTo: new Temporal.PlainDate(2019, 3, 31) })`
    is `P11M`, where it was `P10M29D`.
  - **The nudge after a shifted window keeps the window's start** (D8, 7 vectors of `temporal/rounding`, `js-d8`):
    `{ months: 10, days: 29, hours: 12 }` rounded to months with largest unit year, `trunc`, relative to
    `Temporal.ZonedDateTime.from("2019-03-31T00:00[UTC]")`, is `P11M`, where it was `P1Y` (decision D7, below).
  - **A `relativeTo` in any calendar** (D11, 15 vectors of `temporal/rounding`, `temporal/durations` and
    `temporal/grammar`, `js-d11`): `Temporal.Duration.from("P1M").round({ smallestUnit: "day", relativeTo: "2020-01-01[u-ca=hebrew]" })`
    is `P1M` and `Temporal.Duration.compare({ years: 1 }, { days: 365 }, { relativeTo: "2020-01-01[u-ca=hebrew]" })`
    is -1, where `round`, `total` and `compare` threw a plain `Error`, "not yet implemented"; and 45 days balanced
    with a largest unit of `month`, relative to a Coptic `ZonedDateTime`, is `P1M15D` in Coptic months, where it was
    `P1M14D` in ISO months.
- *Differences, 31 vectors:*
  - **Rounding options apply in every calendar** (F4, 20 vectors of `temporal/differences`, `js-f4`):
    `Temporal.PlainDate.from("2020-01-01[u-ca=hebrew]").until(Temporal.PlainDate.from("2020-07-20[u-ca=hebrew]"), { smallestUnit: "month", roundingMode: "halfExpand" })`
    is `P7M`, where the options were ignored and it was `P6M24D`; so for `PlainYearMonth` and `ZonedDateTime`, and
    a `PlainDateTime` rounds in its calendar's months, where it rounded in ISO months.
  - **A `ZonedDateTime` difference rounded to days measures the zone's days** (F7, 11 vectors of
    `temporal/differences`, `js-f7`): in `America/New_York`, 2026-03-07T12:00 until 23:45 the same day, to days
    with `halfExpand`, is `P1D` (the day to 2026-03-08T12:00 has 23 hours), where it was `PT0S`; and 2026-10-31T12:00
    until 2026-11-01T00:15 is `PT0S` (the day to 2026-11-01T12:00 has 25), where it was `P1D`. `round` and `hoursInDay` already measured the
    zone's days.
- *The grammar, 213 vectors of `temporal/grammar`, each a string this engine read otherwise than the grammar does.
  205 are now a `RangeError`: 164 of them it accepted, and in 41 (G9) a .NET `FormatException` escaped. The other 8
  (G17) now take the first of several `u-ca` annotations; 2 of these were a `RangeError` before:*
  - **a year-month's day must be a date** (G3, 7, `js-g3`): `Temporal.PlainYearMonth.from("2020-02-30")`, where it
    was `2020-02`;
  - **a time string's date must be a date** (G4, 6, `js-g4`): `Temporal.PlainTime.from("2021-13-45T12:00")`, where
    it was `12:00:00`;
  - **one separator style per time** (G6, 2, `js-g6`): `Temporal.Instant.from("2020-01-01T12:3045Z")`, where it was
    12:30:45;
  - **offsets in range in the plain types** (G8, 12, `js-g8`): `Temporal.PlainDate.from("2020-01-01T12:00+24:00")`,
    and `+23:60` and `+23:59:60`, where the offset was not checked;
  - **ASCII digits only** (G9, 45, `js-g9`): `Temporal.PlainDate.from("２０２０-01-01")` (U+FF12, U+FF10), where a .NET
    `FormatException` escaped the evaluation in 41 of the 45, and in the four plain types' offsets such digits were
    accepted and the offset ignored;
  - **no empty annotation** (G11, 13, `js-g11`): `Temporal.PlainDate.from("2020-01-01[]")`, and `[!]`;
  - **time zone annotations as the grammar has them** (G12, 48, `js-g12`): `[Mars Olympus]`, `[ UTC]`, `[UTC ]`,
    `[/a]`, `[a/]`, `[a//b]`, `[9a]` and `[+24:00]` after a date-time;
  - **the time zone annotation first** (G13, 15, `js-g13`): `Temporal.PlainDate.from("2020-01-01T12:00[u-ca=iso8601][UTC]")`;
  - **no time on a year-month** (G16, 4, `js-g16`): `Temporal.PlainYearMonth.from("2020-01T12:00")`, where it was
    `2020-01`;
  - **calendar strings** (G17, 32, `js-g17`): `new Temporal.PlainDate(2020, 1, 1).withCalendar("T10:00Z")`, a
    year-month or month-day with a calendar, an empty, unknown critical or misplaced annotation, or an offset out of
    range, where each read as a calendar; and of several `u-ca` annotations the first rules, where the last did;
  - **time zone strings** (G18, 16, `js-g18`): `Temporal.Instant.from("2020-01-01T00:00Z").toZonedDateTimeISO("T10:00Z")`,
    and `10:00Z` and `1214Z`, where each was `UTC`;
  - **`Z` is not an offset string** (G19, 4, `js-g19`):
    `Temporal.ZonedDateTime.from("2020-01-01T00:00[UTC]").with({ offset: "Z" }, { offset: "ignore" })`, and `z`, and
    in a property bag;
  - **`relativeTo` strings** (G20, 6, `js-g20`): `"2020-01-01[u-ca=iso8601][UTC]"` and an offset of `+25:00` as
    `round`'s or `total`'s `relativeTo`, where they answered `P1M` and 31;
  - **a time designator needs a time part** (G22, 3, `js-g22`): `Temporal.Duration.from("P1YT")`, `"P1DT"` and
    `"P1Dt"`, where they were `P1Y` and `P1D`.
- *Calendars, 146 vectors:*
  - **The aliases `gregorian` and `minguo` are refused** (C2, 12 vectors of `temporal/calendars` and
    `temporal/grammar`, `js-c2`; decision D5): `Temporal.PlainDate.from("2020-01-01[u-ca=gregorian]")`,
    `[u-ca=minguo]` and `new Temporal.PlainDate(2020, 1, 1, "GREGORIAN")` are `RangeError`s, where they read
    `gregory` and `roc`. Table 1's aliases are `ethiopic-amete-alem` and `islamicc`.
  - **An invalid month code is not constrained** (C5, 29 vectors of `temporal/calendars`, `js-c5`):
    `Temporal.PlainDate.from({ calendar: "coptic", year: 1739, monthCode: "M00", day: 1 }, { overflow: "constrain" })`
    is a `RangeError`, where it was the first month; `M13` where the calendar has no thirteenth month, `M14` and `M99`
    likewise, where they were the last, in `coptic`, the Ethiopian, `indian`, the Islamic and `persian` calendars.
  - **A month code's digits are ASCII** (C6, 23 vectors of `temporal/calendars`, `js-c6`):
    `Temporal.PlainDate.from({ calendar: "hebrew", year: 5784, monthCode: "M٠١", day: 1 })` (U+0660, U+0661)
    is a `RangeError`, where a .NET `FormatException` escaped the evaluation.
  - **Era codes are the pinned revision's** (C9, 24 vectors of `temporal/calendars`, `js-c9`; decision D4):
    `Temporal.PlainDate.from({ calendar: "coptic", era: "coptic", eraYear: 5, monthCode: "M01", day: 1 })` and the
    era `"AM"` are `RangeError`s, where both read `am` 5; so for the codes of earlier drafts and the aliases the era
    proposal removed (`gregory`, `gregory-inverse`, `hebrew`, `ethiopic`, `ethioaa`, `saka`, `persian`, `mundi`,
    `minguo`, `before-roc`), `incarnation`, and a code's ASCII case variants. Table 2's codes and aliases stand: the
    `indian` calendar's era is `shaka`.
  - **An ISO month-day's year past 2^31 keeps its leap year** (C12, 11 vectors of `temporal/calendars`, `js-c12`):
    `Temporal.PlainMonthDay.from({ year: 2147483652, month: 2, day: 29 }, { overflow: "reject" })` is `02-29`, where
    the year saturated to 2147483647 and it was a `RangeError` (and `02-28` under `constrain`).
  - **A `PlainMonthDay` lends its own calendar** (C13, 3 vectors of `temporal/calendars`, `js-c13`): a Hebrew
    month-day as a `calendar` value gives `hebrew`, where it gave `iso8601`.
  - **`toPlainYearMonth`'s reference day is the calendar month's first** (C15, 30 vectors of `temporal/calendars`,
    `js-c15`): `Temporal.PlainDate.from("2023-03-15").withCalendar("buddhist").toPlainYearMonth()` is
    `2023-03-01[u-ca=buddhist]`, and in `chinese` `2023-02-20`, where each kept 2023-03-15.
  - **`toPlainMonthDay` keeps a Gregorian-family calendar** (C16, 12 vectors of `temporal/calendars`, `js-c16`):
    in `gregory`, `buddhist`, `roc` and `japanese`, where the month-day and its `with` were `iso8601`.
  - **`PlainMonthDay.prototype.toPlainDate` reads a `buddhist` or `roc` year as the calendar's** (C17, 2 vectors of
    `temporal/calendars`, `js-c17`): Buddhist 2544's 10 February is 2001-02-10, where it was 2544-02-10, and ROC 90's
    likewise, where it was 0090-02-10.

**Corrections the reference datasets name.** Broiler.VM's `temporal.js` and `temporal-calendars.js`, run in this
engine against Broiler.VM's answers by bundle `sjl-10-001`'s rule, part C
([`conformance/datasets/time/`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/conformance/datasets/time/README.md)): at the base 7 and 103 of their lines
differed, and after the cut-over every line of both equals the expected answer. No line moved the other way.
- `temporal.js`, 7 lines, row D6: `P1Y2M3W4DT5H6M7.008009010S` rounded to months relative to 2020-01-31, in
  `ceil`, `expand`, `halfCeil`, `halfFloor`, `halfExpand`, `halfTrunc` and `halfEven`, is `P1Y3M`, where it was
  `P1Y2M30D`.
- `temporal-calendars.js`, 103 lines: `M13` in `indian`, `islamic-civil`, `islamic-tbla`, `islamic-umalqura` and
  `persian` is a `RangeError`, where it was constrained (C5, 5); `toPlainYearMonth`'s reference day (C15, 15);
  `toPlainMonthDay` in the Gregorian family (C16, 4); `toPlainDate`'s year in `buddhist` and `roc` (C17, 2); `until`
  rounded to months, which honours the rounding in eleven calendars (F4, 55); and `Duration` `round` and `total`
  relative to a date in those calendars, which answer where they threw a plain `Error` (D11, 22).

**Corrections the correspondence did not find.** Each follows the pinned text, and is the shared library's answer and
so Broiler.VM's; undoing one would need engine code around the library. They are kept under the owner's direction of
2026-10-18, as corrections under decision SJL-D-16 (a). The cut-over's parts, its review and these records found
them, and no vector, dataset line or test262 path names any.
[`docs/evidence/sjl-10-001/cutover/kept-changes.js`](../docs/evidence/sjl-10-001/cutover/kept-changes.js) probes
each one, with the base's answer (`1c411b68`) and this change's (`6dbff805`). On every line that changed, this
change's answer is Broiler.VM's and the polyfill's at `e8cc03fc`.
- *Property bags and options, read as Table 19 and the specification read them:*
  - **A `relativeTo` property bag is read in one pass, each field converted at its read** (part C). An unknown
    calendar is refused before any field is read: `{ calendar: "gregorian", year: 2020, month: 1, day: 1 }` as
    `round`'s `relativeTo` is a `RangeError` after `calendar` alone, where every field was read and the answer was
    `P1M`. `era` and `eraYear` are read only in a calendar with eras. The offset is parsed at its read:
    `{ year: 2020, month: 1, day: 1, offset: "garbage" }` with no `timeZone` is a `RangeError` in `round`, `total`
    and `compare`, where it was ignored (`P1M`, 31, 0), and `offset: "+25:00"` beside `timeZone: 5` is that
    `RangeError`, where the zone's `TypeError` came first (part A). The time zone is converted before `year`:
    `{ year: Infinity, month: 1, day: 1, timeZone: 5 }` is a `TypeError`, where it was a `RangeError`. `monthCode:
    "X1"` and `day: 0` beside `timeZone: 5` are `RangeError`s at their reads, where the zone's `TypeError` came first.
  - **A property bag in a calendar other than ISO 8601 and the Gregorian family is read in the specification's
    order** (part B): `Temporal.PlainDate.from({ calendar: "hebrew", year: 5780, month: 5, day: 1 }, options)` reads
    `calendar`, `day`, `month`, `year`, then the options' `overflow`, where it read `calendar`, then `overflow`, then
    `day`, `year`, `month` and `day` again. `ZonedDateTime.prototype.with` of a Hebrew receiver, given
    `{ day, hour, offset }` and options, reads the bag's `day`, `hour` and `offset`, then the options'
    `disambiguation`, `offset` and `overflow`, where it read the bag's `offset`, the options' `disambiguation` and
    `offset`, then `day`, `overflow`, `hour` and `day` twice more. The Gregorian family's `with` and
    `PlainMonthDay.prototype.toPlainDate` read `era` and `eraYear` before `year`, where they read `year` first.
  - **A missing field's `TypeError` follows the `overflow` option's read** (part B):
    `Temporal.PlainDate.from({ year: 2020, month: 1 }, { overflow: "bad" })` is the option's `RangeError`, where the
    missing day's `TypeError` came first.
  - **A field is converted at its read** (part B): `Temporal.PlainYearMonth.from("2020-01").toPlainDate({ day: 0 })`
    is a `RangeError`, where the day was clamped to 1; and `PlainMonthDay.from`'s ISO month 0 is a `RangeError`
    before `monthCode`, `year` and the options are read.
  - **An `era` is converted by ToString at its read** (the review's U4): an era object whose `toString` answers
    `String("ce")` is `"ce"` in `PlainMonthDay.from`, `PlainMonthDay.prototype.toPlainDate` and a `relativeTo` bag,
    where its text was taken as `"[object Object]"`, a `RangeError` in `gregory` and `japanese`, and in `coptic`'s
    `toPlainDate` and `relativeTo` bag, where such an era `"am"` with era year 1740 now gives
    `2023-09-12[u-ca=coptic]` and a `total` of 30 days; and
    `Temporal.PlainMonthDay.from({ calendar: "gregory", monthCode: "M02", day: 29 }).toPlainDate({ era: "ce", eraYear: 2021 })`
    is `2021-02-28`, where every era of `gregory` and `japanese` was a `RangeError` there.
  - **`PlainMonthDay.prototype.with` reads `era` and `eraYear` in a calendar with eras** (U6):
    `.with({ era: "ce", eraYear: 5 })` of a Gregorian month-day is `1972-02-01[u-ca=gregory]`, where it was the
    `TypeError` for a bag with no field. `PlainMonthDay.from` in the Gregorian family reads its options before it
    validates the era: `PlainMonthDay.from({ calendar: "gregory", era: "xx", eraYear: 1, monthCode: "M01", day: 1 }, 5)`
    is the options' `TypeError`, where it was the era's `RangeError`.
  - **`ZonedDateTime.prototype.toString` converts its `offset` option once** (part A): an option whose `toString`
    answers `"bad"` is converted once before the `RangeError`, where it was converted twice.
- *Calendars:*
  - **A month-day's `with` regulates against 1972** (part B): `new Temporal.PlainMonthDay(2, 1, "iso8601", 1900).with({ day: 30 })`
    is `02-29`, where it was `02-28`.
  - **`PlainMonthDay.from` in `buddhist` and `roc` reads a year as the calendar's** (part B, as C17 does):
    `Temporal.PlainMonthDay.from({ calendar: "roc", year: 109, month: 2, day: 29 }, { overflow: "reject" })` is
    `1972-02-29[u-ca=roc]`, where it was a `RangeError`, ISO 109 not being a leap year; Buddhist 2563 likewise.
  - **A non-ISO year-month whose month begins before -271821-04-19 is out of range** (part B, row B5's rule):
    `new Temporal.PlainDate(-271821, 4, 19, "coptic").toPlainYearMonth()` is a `RangeError`, where it was
    `-271821-04-19[u-ca=coptic]`; and so are `add`, `subtract`, `until` and `since` of the year-month the constructor
    gives with that reference day, where `add("P1M")` was `-271821-04-27[u-ca=coptic]` and `until` a later month
    `P2M`, as ISO 8601's already were.
  - **An era and a year that disagree are a `RangeError`** (part B, the review's U7):
    `Temporal.PlainDate.from({ calendar: "gregory", year: 2020, month: 1, day: 1 }).with({ year: 2021, era: "ce", eraYear: 2019 })`
    is a `RangeError`, where the year was taken; and in `PlainYearMonth.prototype.with` and
    `PlainMonthDay.prototype.with` of `hebrew`, `coptic`, the Ethiopian, the Islamic, `indian` and `persian`
    calendars an unknown era too: `PlainYearMonth.from({ calendar: "hebrew", year: 5780, monthCode: "M03" }).with({ year: 5781, era: "xx", eraYear: 1 })`
    is a `RangeError`, where it was `2020-11-17[u-ca=hebrew]`.
  - **A non-ISO month-day given a month needs a year** (U5):
    `Temporal.PlainMonthDay.from({ calendar: "gregory", monthCode: "M05", month: 5, day: 1 })` is a `TypeError`,
    where it was `1972-05-01[u-ca=gregory]`; and `with({ monthCode, month })` in every non-ISO calendar, where a
    Hebrew `M05`-01 `.with({ monthCode: "M06", month: 6 })` was `1972-02-16[u-ca=hebrew]`.
  - **`PlainYearMonth.prototype.with` constrains a leap month the year lacks** (U8): a `chinese` 2021 `M03`
    `.with({ monthCode: "M02L" })` is `M02`, `2021-03-13[u-ca=chinese]`, and a `hebrew` 5783 `M04` with `M05L` is
    `M06`, where both were `RangeError`s under `constrain`, as `from` and `PlainDate.prototype.with` already
    constrained. Under `reject` both are still `RangeError`s.
  - **A Temporal object read as a property bag lends its own calendar** (the review's code-1, a defect at the
    base): `Temporal.PlainDateTime.from(Temporal.ZonedDateTime.from("2020-01-15T10:00+00:00[UTC][u-ca=hebrew]"))` is
    `2020-01-15T10:00:00[u-ca=hebrew]`, where its getters were read as ISO fields and it was `5780-04-18T10:00:00`;
    `PlainYearMonth.from` and `PlainMonthDay.from` of a Hebrew `PlainDate` are `2019-12-29[u-ca=hebrew]` and
    `1972-12-23[u-ca=hebrew]`, where they were `5780-04` and `04-18`; a Hebrew `PlainDateTime` equals the Hebrew
    `ZonedDateTime` of its wall clock, where it did not; and `PlainDateTime.from` of a `ZonedDateTime` reads its
    slots and calls no getter.
  - **`ZonedDateTime` reads a `PlainDate` or `PlainDateTime` as a property bag** (the review's code-2, a defect at
    the base): `Temporal.ZonedDateTime.from(Temporal.PlainDate.from("2020-01-01"))` is the `TypeError` for the
    missing `timeZone`, at its read, where a .NET `ArgumentNullException` reached script as a plain `Error`; so for
    `ZonedDateTime.compare`, `until`, `since` and `equals` with one, and one that carries its own `timeZone` property
    converts (`2020-01-01T00:00:00+00:00[UTC]`).
- *Durations, differences and points:*
  - **A year-month difference is zero only between equal dates** (part C):
    `new Temporal.PlainYearMonth(-271821, 4, "iso8601", 19).until(new Temporal.PlainYearMonth(-271821, 4, "iso8601", 20))`
    is a `RangeError`, where it was `PT0S`: the month's first day, -271821-04-01, is not a date. At the upper limit,
    `+275760-09` with reference days 1 and 13 rounded to years, likewise.
  - **A nudge or bubble window past the date limits is a `RangeError`** (the review's U1 to U3), where this engine's
    own arithmetic never formed the window's end:
    `Temporal.Duration.from("P1W").round({ smallestUnit: "day", relativeTo: "+275760-09-01" })`, where it was `P1W`;
    `Temporal.Duration.from("PT100H").round({ smallestUnit: "week", roundingIncrement: 1e9, relativeTo: "2020-01-01" })`,
    where it was `PT0S`; `P1W.total({ unit: "week", relativeTo: "+275760-09-01" })`, where it was 1;
    `Temporal.PlainDateTime.from("-271821-04-19T00:00:00.000000001").until("+275760-09-13T00:00", { largestUnit: "year", smallestUnit: "hour", roundingMode: "ceil" })`,
    where it was `P547581Y4M25D`; and a `ZonedDateTime` difference to days within a day of either instant limit,
    `+275760-09-12T00:00[UTC]` until `+275760-09-13T00:00[UTC]`, where it was `P1D`.
  - **A rounded difference's days bubble into months** (U2), away from the limits too:
    `Temporal.PlainDateTime.from("2020-01-31T00:00:00.000000001").until("2020-02-29T00:00", { largestUnit: "month", smallestUnit: "hour", roundingMode: "ceil" })`
    is `P1M`, where it was `P29D`.
  - **A wall clock on -271821-04-19 with an offset is a `RangeError` under `reject` and `prefer`**
    (InterpretISODateTimeOffset's range check, step 7; the review's fixes and part C):
    `Temporal.ZonedDateTime.from({ year: -271821, month: 4, day: 19, hour: 12, offset: "-12:00", timeZone: "-12:00" })`
    is a `RangeError`, where it was `-271821-04-19T12:00:00-12:00[-12:00]`; so for `with({ minute: 1 })` and
    `round("hour")` of the earliest instant in `-12:00`, and for a `relativeTo` bag there, whose `total` in hours was
    24. Without an offset, each answers as before.
  - **The rounding of points rounds within the next larger unit** (found by these records): RoundTime rounds a
    minute within its hour and a second within its minute, where this engine rounded the nanoseconds since midnight.
    Only a tie under `halfEven` can differ:
    `Temporal.PlainTime.from("01:10").round({ smallestUnit: "minute", roundingIncrement: 20, roundingMode: "halfEven" })`
    is `01:00:00`, where it was `01:20:00`; so in `PlainDateTime` and `ZonedDateTime`, and 00:01:10 rounded to 20
    seconds is `00:01:00`, where it was `00:01:20`. Milestone SJL-4.5's "Not corrected here", below, named it for
    SJL-10.

  Part C's fifth, that `add` and `subtract` read no second argument, is row D3's, above.

**Code no input reaches, deleted** (rows G10, C3, C10, S8 and D12): the handling of U+2212 after a
match (G10); the `islamic` entry (C3) and the reference-date search's upper year (C10), the reference years now being
Table 6's, with no answer changed; the offset getter's dropped fraction of a second (S8); the zoned machinery's shift
of years and months and its fourth day correction (D12); and `RejectIncompatibleStyle`, `NotImplementedArithmetic`,
`ReadLargestUnit` and the unused `AddYearsMonths`. Its "inconsistent Instants" branch, which the correspondence also
read as unreached, is reached by a zone's skipped day (decision D12, below).

**Policy, by decision.** Each is the owner's, taken under the direction of 2026-10-18, "Please do all recommended
decisions and skip waiting for review." (Broiler.VM's JSD-0078).
- **The proposal revision is `tc39/proposal-temporal@e8cc03fc`** (decision D1), the Stage 4 state of 2026-07-27,
  which Broiler.VM follows; until now this engine pinned none. No answer moves to it but the corrections above.
- **Where the pinned text and its polyfill disagree, the text rules** (decision D7): row D8's nudge is `P11M`, where
  the polyfill answers `P1Y` (rows D7 and D8, above). The 45 vectors where the polyfill's own parser and era table
  read the texts otherwise take the texts' answer too, and this engine matches each.
- **The era codes of the pinned revision** (decision D4), row C9 above, **and the calendar aliases** (decision D5),
  row C2 above.
- **A week or day nudge window with no length is a `RangeError`** (decision D11). Pacific/Apia skipped 2011-12-30.
  With `a` 2011-12-31T16:15+14:00[Pacific/Apia] and `b` 2011-12-31T00:00+14:00[Pacific/Apia], the day window back
  from `a` ends on the skipped day and has no length. These moved to a `RangeError` (message "result is outside the
  representable range"):
  - `a.since(b)` and `a.until(b)` with `{ largestUnit: "day", smallestUnit: "day" }`, in each of the nine rounding
    modes: they were `PT0S` or one day by mode, `since` `PT0S` under `trunc` and `floor` and `P1D` in the other seven,
    and `until` `PT0S` under `trunc` and `ceil` and `-P1D` in the other seven;
  - `a.since(b)` with `{ largestUnit: "month", smallestUnit: "day" }`, in each mode, where it was `PT0S` under
    `trunc` and `floor` and `P1D` in the other seven;
  - `Temporal.Duration.from("-PT16H15M").round({ smallestUnit: "day", relativeTo: a })`, in each mode, and
    `.total({ unit: "day", relativeTo: a })`, which threw a plain `Error` carrying a .NET
    `ArgumentOutOfRangeException`.

  [`docs/evidence/sjl-10-001/cutover/d12-ext.js`](../docs/evidence/sjl-10-001/cutover/d12-ext.js) probes `trunc`,
  `floor`, `ceil`, `expand` and `halfExpand`, and
  [`d12-half-modes.js`](../docs/evidence/sjl-10-001/cutover/d12-half-modes.js) the other four. Nothing else in them
  moved to a `RangeError`: `b.until(a)` and `b.since(a)` in days, `a.since(b)` and rounding to weeks, `a.since(b)`
  in hours, anything relative to `b`, `compare`, `a.round("day")`, `hoursInDay` and `a.subtract("P1D")` answer as
  before. The lines of decision D12, below, were a `RangeError` before and change only its message.
- **NudgeToZonedTime's day span is a `RangeError` where its sign is not the duration's** (decision D12, the owner's
  of 2026-10-19, under the same direction): rounding to a time unit with a date largest unit back from `a`, as in
  `a.since(b, { largestUnit: "day", smallestUnit: "hour" })` in each of the nine modes, with a largest month, to 30
  minutes or to 2 nanoseconds, and `-PT16H15M` rounded so relative to `a`. This engine answered a `RangeError` there
  before the cut-over, so only its message moves, from "time zone returned inconsistent Instants" to "result is
  outside the representable range". `0.1.0-preview.6` of the shared stream, which Broiler.VM takes, answers durations
  from outside the text's domain there (`P1DT16H` and the like), and this engine's packages need the stream's
  `0.1.0-preview.7`, published to nuget.org on 2026-10-19, to answer as this engine does. *(Revised 2026-10-19, when
  `0.1.0-preview.7` was published; read "need the stream's next version to answer as this engine does.")*

**test262.** No path of the selection this change was checked against changed its verdict, in UTC or in
`America/New_York`: `built-ins/Temporal`, `intl402/Temporal`, `staging/Temporal`, `staging/Intl402/Temporal`,
`intl402/DateTimeFormat`, `intl402/DurationFormat` and `built-ins/Date` at `ccaac100`, negative tests included,
against the base at `1c411b68`. So no test262 path pins any correction above.

**Messages.** Each engine keeps its own messages (JSD-0078's decision, item 3), and many of this area's change with
the shared code: a non-object options argument reads "Temporal: options must be an object or undefined", where it
read "Temporal options must be …", and a `relativeTo` bag's missing field names `Temporal.Duration`, among others.
The correspondence's probes and the review's found no other change of an error's type.

**Not corrected here.** A string whose date is outside the limits is refused before the `overflow` option is read:
`Temporal.PlainDate.from("-271821-04-18", options)` and `Temporal.PlainYearMonth.from("-271821-03", options)` throw
the `RangeError` without reading `options.overflow`, where the specification reads it first, as Broiler.VM and the
polyfill do. The cut-over keeps each type's reads as they were.

Tests: `SharedTemporalDurationsTests` (D3, D4, D6, D7, D8, D11, F4, F7 and decision D11) and
`SharedTemporalAdapterTests` (code-1, code-2 and the offset's range check) in `Broiler.JavaScript.Integration.Tests`;
`Issue781Tests.IndianEraRefusesSakaSpelling` and `IndianEraAcceptsShaka`, which replace `IndianEraAcceptsSakaAlias`,
and `Issue777Tests.IndianFromEra`, which now expects `saka`'s `RangeError` (row C9); the library's
`DurationApiTests` hold decision D12.

### An offset's GMT name keeps its seconds (2026-10-18, milestone SJL-8.6)

`Intl.DateTimeFormat`'s `timeZoneName` `longOffset` and `shortOffset`, and the GMT name a zone with no CLDR name
is written with, keep an offset's seconds after its minutes, as CLDR's localized GMT format does in ICU and as
Broiler.VM's formatter writes it (correspondence row Z16). A local mean time is the offset that has them: in
`Africa/Abidjan` before 1912 the `longOffset` name is `GMT-00:16:08` and the `shortOffset` name `GMT-0:16:08`,
where they were `GMT-00:16` and `GMT-0:16`; in `America/New_York` before 1883 they are `GMT-04:56:02` and
`GMT-4:56:02`, where they were `GMT-04:56` and `GMT-4:56`. An offset of whole minutes is written as before.

**Brought into SJL-8.6 by the owner's direction of 2026-10-18.** The correspondence and the area verdict left
row Z16 to milestone SJL-9, zone display. Part C of bundle `sjl-8-001`'s rule admits a line whose difference is
only Z16 (D2) or only the resolved identifier (Z8, D1). At `5f96cd40`, 128 lines of `timezones.js` differed by
both, so part C was not met as written there. The owner chose to make the correction here rather than revise
the rule: with it, those 128 lines differ by Z8 alone.

Tests: `Issue786Tests.DateTimeFormat_RendersTimeZoneName` gains both offset styles for both zones' local mean
time, and an offset of whole minutes that is not whole hours.

### The time-zone and calendar area moves to the data home's tables (2026-10-17, milestone SJL-8.6)

`Temporal`, `Intl` and `Date`'s local time read one time zone dataset and one set of calendar tables: the
time data home's, [`Broiler.ECMAScript/data/time/`](https://github.com/Broiler-Platform/Broiler.ECMAScript/blob/main/Broiler.ECMAScript/data/time/README.md), which
`Broiler.ECMAScript.Generation` writes from IANA tzdb 2026e, CLDR 48.2.0's `bcp47/timezone.json` and ICU4X's
`icu_calendar` 2.3.0 and `calendrical_calculations` 0.2.4. `Broiler.JavaScript.BuiltIns` embeds the generated
tables, linked from the home and never copied, and hands them to `Broiler.ECMAScript.Algorithms`' members under
`Broiler.ECMAScript.Time` (Broiler.VM's JSD-0076; decisions SJL-D-6 (c), SJL-D-20 and SJL-D-21):

- identifier lookup, primary identifiers and a region's zones (`TimeZoneDatabase`);
- offset zones (`OffsetTimeZones`);
- a zone's offset at an instant, the possible instants of a wall-clock time, their disambiguation, the start
  of a day and the next and previous transitions (`ZonedTime`);
- the years of `chinese`, `dangi`, `islamic-umalqura` and `persian` (`CalendarTables`, `CalendarYears`).

**Where they were**, each deleted: the embedded `tzdata.bin`, a DEFLATE pack of a build host's compiled
zoneinfo (tzdb 2025b), with its `EmbeddedResource` item and its generator `scripts/tzdata/generate_tzdata.py`;
`IanaTimeZone`, `IanaTimeZoneDatabase` and `TzifReader`; `JSTemporalZonedDateTime`'s offset, candidate,
disambiguation, start-of-day and transition helpers; `JSIntl`'s offset-zone normalisation and its region
table; the formatting engine's offset parser and zone fallback; `TemporalLunisolarCalendar` and
`TemporalSolarHijriCalendar`, over .NET's `ChineseLunisolarCalendar`, `KoreanLunisolarCalendar` and
`PersianCalendar`; the Umm al-Qura and .NET dispatch of `TemporalArithmeticCalendar` and
`TemporalCalendarMath`; and this engine's uses of the CLDR package's `CldrChineseCalendar` and `CldrUmmAlQura`.
**This is Broiler.JS's record of the `tzdata.bin` retirement** (milestone SJL-8's records).

The built-ins keep their argument reading and its order, the parsing of ISO strings and their annotations,
their errors, the formatter's resolved `timeZone`, zone display names, and the arithmetic over calendars with
the formula calendars (`coptic`, `ethiopic`, `ethioaa`, `islamic`, `islamic-civil`, `islamic-tbla`, `hebrew`,
`indian`), which are milestone SJL-10's.

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/time-zones`, revision 22), under its reason in
`scripts/conformance/time-zone-divergences.txt`, with the row of bundle `sjl-8-001`'s correspondence from code
(Broiler.VM's `docs/evidence/sjl-8-001/correspondence.md`). They are corrections under decision SJL-D-16 (a).
Every one of the area's 1,161 fields, these and the policy changes' below, reports that it no longer holds in the
engine-level run on revision 22 after the cut-over. Corpus revision 23 retires the 1,161 fields, and
[`docs/evidence/sjl-8-001/engine/retired-divergences-revision-23.tsv`](../docs/evidence/sjl-8-001/engine/retired-divergences-revision-23.tsv)
lists every retired vector under its reason.

- **A name matches by its ASCII case only** (Z10, 13 vectors of `time-zones/fold` and `time-zones/iso-string`,
  reason `js-z10-lookup`): `America/Loſ_Angeles` (U+017F) is a `RangeError` in the `ZonedDateTime` constructor,
  `Intl.DateTimeFormat` and `toZonedDateTimeISO`, where .NET's invariant upper-casing read it as
  `America/Los_Angeles`. `eUrOpE/bErLiN` still matches.
- **An ISO date-time string is not the formatter's `timeZone`** (Z11, 4 vectors of `time-zones/iso-string`,
  `js-z11-formatter-iso`): `new Intl.DateTimeFormat('en', { timeZone: '2020-01-01T00:00[Europe/Berlin]' })`
  and `{ timeZone: '2020-01-01T00:00Z' }` are `RangeError`s, where they read `Europe/Berlin` and `UTC`.
  Temporal's `ToTemporalTimeZoneIdentifier` still reads a zone out of an ISO string.
- **`Intl.Locale.prototype.getTimeZones` answers the region's zones** (Z12, 10 vectors of `time-zones/region`,
  `js-z12-regions`): `zone.tab`'s zones in code-unit order, 29 for `US`, `Europe/Berlin,Europe/Busingen` for
  `DE`, `Europe/Kyiv,Europe/Simferopol` for `UA`, and none for `ZZ`, where a hand table of fourteen regions
  answered one zone each and `UTC` for every other region.
- **An offset with non-ASCII digits is a `RangeError`** (A13, 21 vectors of `time-zones/offset-digits`,
  `js-a13-digits`): `+٠٥:٣٠` (U+0660 to U+0669) as the `ZonedDateTime` constructor's zone or the formatter's
  `timeZone`, where .NET's `\d` matched it and `int.Parse` threw a `FormatException` that surfaced as an
  `Error`. The `offset` of a `ZonedDateTime` property bag, of `with` and of a `relativeTo` bag is read by the
  same grammar, ECMA-262's `UTCOffset`, so it too is a `RangeError` there, as is an hour above 23.

**Corrections with no vector**, under the same decision, held by `SharedTimeZoneTests`,
`SharedTimeZoneHostTests` and `SharedCalendarTableTests`:

- **The host's zone is validated** (A16): `Temporal.Now.timeZoneId()`, the default formatter's `timeZone` and
  `Date`'s local time read the host's IANA name resolved through the shared database to its primary
  identifier, and **`UTC` where the database does not hold it**. Under `TZ=posixrules`, `Temporal.Now`
  answered `posixrules` while `Intl.DateTimeFormat().resolvedOptions()` and `Temporal.Now.zonedDateTimeISO()`
  threw a `RangeError`; under `TZ=Factory` it answered `Factory`. Both now read `UTC`, and so does `Date`, which
  read the host's data for that name. A host name reads as its CLDR primary: `TZ=Europe/Bratislava` reads
  `Europe/Bratislava`, where it read tzdb's link target `Europe/Prague` (Z7). The specification's
  SystemTimeZoneIdentifier returns an offset or a primary identifier; this engine's choice of `UTC` for a
  zone it cannot name is recorded here.
- **`chinese` 2057** (K2): its ninth month begins on 2057-09-28, as the Hong Kong Observatory's table and
  ICU4X have it, where .NET's table began it a day later; `{ year: 2057, monthCode: 'M09', day: 1 }` is
  2057-09-28. It is the one year inside Table 1's published range in which the sources differed.
- **Far lunisolar dates are valid dates** (K7): `chinese` and `dangi` dates out to the limits are dates of 29-
  and 30-day months, `-271821-04-19` being `M03` 17, where the CLDR package's computation threw a .NET
  `IndexOutOfRangeException` at ±50000, −150000, −250000 and +100000 to +250000, an exception that ended the
  shell's process when nothing caught it, and gave months of 22 to 42 days elsewhere.
- **Each ISO date is one `persian` date** (K12): 0622-03-21 is 1/`M01`/1 and 0622-03-22 is 1/`M01`/2, and
  +010000-01-01 is 9378/`M10`/11, where 0622-03-21 and 0622-03-22 were both 1/`M01`/1 and the first three days
  of +010000 repeated the last three of 9999, at the seams between .NET's calendar and the 33-year rule.

**Code no input reached, deleted** (A6, A11): the zero offset an unknown zone name read, the formatter's
fallback to the host's zone for an unknown name, and start of day's fallback to local midnight when no
transition follows a skipped midnight. Every entry point validates a name before reading it, and no gap in
the data lacks a following transition; a day with no start is now a `RangeError`, never midnight.

**Data policy by decision.** The shared dataset replaces this engine's, under decisions SJL-D-20 and SJL-D-21;
the bundle's rule counts each as class C5.

- **The release is tzdb 2026e** (Z1, Z2, Z15, 309 vectors of `time-zones/release`, `js-z1-z2-release`), where
  `tzdata.bin` was 2025b, copied from a build host and not reproducible: Baja California 1953 and 1961 to 1975
  (2025c), Moldova (2026a), British Columbia's permanent −07:00 (2026b), Alberta's permanent −06:00 and
  Morocco's permanent +00:00 (2026c), the Northwest Territories, Colombia 1992 and Iran 1979 (2026d), and
  Manitoba and Ireland 1925 (2026e). America/Vancouver at 2027-01-15 is −07:00, where it was −08:00.
- **No backzone** (Z3, 463 vectors of `time-zones/backzone`, `js-z3-backzone`): the names that are Links in
  the default build read their target's history before 1970, Europe/Amsterdam in 1937 being +01:00 where it was
  +01:20, and `Arctic/Longyearbyen` reading Berlin's history, not Oslo's.
- **No 2037 cliff** (Z4, A5, A7, A10, 310 vectors of `time-zones/extrapolation-offset`, `-format`, `-wall`,
  `-day` and `-transition` and one of `time-zones/offset`, reasons `js-z4-extrapolation`,
  `js-a5-extrapolation-wall`, `js-a7-extrapolation-day` and `js-a10-extrapolation-transitions`): each zone's
  recurring rules continue it after its last listed transition, without limit, where the offset after 2037 was
  frozen, on standard time in the north and on daylight time in the south. America/New_York in July 2040 is
  −04:00, where it was −05:00, and America/Santiago −04:00, where it was −03:00; 2040-03-11T02:30 in New York is
  skipped, and `reject` refuses it; New York's next transition after 2037-12-01 is 2038-03-14, where there was
  none.
- **No `Factory`** (Z5, 10 vectors of `time-zones/factory` and 2 of `time-zones/supported`, `js-z5-factory` and
  `js-z5-z7-listed`): `Factory` is a `RangeError` in Temporal and the formatter, and
  `Intl.supportedValuesOf('timeZone')` no longer lists it.
- **CLDR's primary identifiers** (Z7, 19 vectors of `time-zones/primary` and `time-zones/supported`,
  `js-z7-primaries`): `Intl.supportedValuesOf('timeZone')` lists 445 names, where it listed 435 and `Factory`,
  and twelve names that CLDR keeps as keys and tzdb links away are their own primaries, so
  `Europe/Bratislava` no longer equals `Europe/Prague` (`America/Kralendijk`, `Lower_Princes`, `Marigot`,
  `St_Barthelemy`, `Arctic/Longyearbyen`, `Atlantic/Jan_Mayen`, `Europe/Bratislava`, `Busingen`,
  `Mariehamn`, `Podgorica`, `San_Marino`, `Vatican`). `Asia/Calcutta` still equals `Asia/Kolkata`.
- **The calendar years that change source** (K4, K5, K6, K11, K14; no vector): every year of the four
  calendars is ICU4X's, where it was the installed .NET runtime's or the CLDR package's. Table 1 of the Intl era
  and month code proposal leaves each of these years to an implementation-defined approximation.
  - `dangi` after 2050 is ICU4X's Korean year, reckoned at UTC+9, where it was the Chinese computation at
    Beijing's meridian; 25 of the 52 years differ, 2061 beginning on 2061-01-22 where it began on 01-21, and
    2099's leap month being `M03L` where it was `M02L` (K4).
  - `dangi` 918 to 1899 is ICU4X's approximation, where it was .NET's Korean table: 918 has 354 days, where
    it had 355 (K5).
  - `chinese` and `dangi` outside the tables, 1880 to 1899 and after 2102, are ICU4X's approximation, where they
    were the CLDR computation: `chinese` 2104 begins on 2104-01-27 with the leap month `M06L`, where it began on
    01-28 with `M05L` (K6).
  - `persian` outside Table 1's range follows the 33-year rule with `calendrical_calculations`' corrections,
    where it was .NET's astronomy: 1535 is a leap year, its Esfand 30 being 2157-03-20, and 1536 begins on
    2157-03-21, where it began a day earlier; 2,582 of the years 1 to 9378 change, 12 of them in 1178 to 3000
    (K11).
  - No calendar answer depends on the installed runtime's patch any more (K14).
  - A `chinese` or `dangi` `PlainMonthDay`'s reference date reads the years 1900 to 2035 only, as Table 6 of
    the proposal does, where it read 1898 to 2101; so ICU4X's years outside that span, such as 1898's `M01L`
    and `dangi` 2052's 30-day `M08L`, do not give a month-day a reference date Table 6 does not give it.

`islamic-umalqura` reads the same KACST data from the shared table that it read from the CLDR package's, and the
same civil arithmetic outside it, so no answer changes (K8, K9); `persian` keeps every year of 1178 to 1534
AP, Table 1's 1206 to 1498 among them (K10).

**The host's zone has one dataset** (A15, decision SJL-D-19). `Date`'s local-time provider reads the host's
zone from the shared database, as `Temporal` and the default formatter do, where it read the host's
`TimeZoneInfo`, whose release and rules could differ from `Temporal`'s for the same zone. Its offsets are the
database's to the second, so a local mean time keeps its seconds: in America/New_York,
`new Date(1850, 0, 1).getTimezoneOffset()` is 296.03333333333336 (−4:56:02), where it was 296. Its names, which
`toString` writes in parentheses, stay the host's display names, the standard or the daylight one as the
shared database's daylight flag reads it. The CLR views `JSDate.Value` and `JSDate.DateTime` keep the host's
offset ([`docs/public-api.md`](../docs/public-api.md)).

**Not this milestone's.** The formatter's resolved `timeZone` keeps the name it was given, as `canonical-tz`
asks, until the specification edition both engines pin settles it (Z8). *(Revised 2026-10-18, when row Z16 was
brought into SJL-8.6, entry above; the paragraph ended "; and a `longOffset` name still drops an offset's
seconds, which is zone display and milestone SJL-9's.")*

Tests: `SharedTimeZoneTests` (the embedded tables, held to the home's files and to the manifest's digests, and
every time-zone row above), `SharedTimeZoneHostTests` (A15, A16) and `SharedCalendarTableTests` (the calendar
rows) in `Broiler.JavaScript.BuiltIns.Tests`; `Issue783Tests` compares `persian` with .NET's calendar over
1178 to 1534 AP, where the two agree.

### A regular-expression literal's group names and classes are checked at parse time (2026-10-17)

The parser's early check of a regular-expression literal now makes the constructor's group-name checks. Both
call one implementation (`RegExpGroupNames`). The parser also gains two class checks that neither made
before. Each fix corrects test262 rows at `ccaac100` that failed both before and after milestone SJL-7's
cut-over, as section 6 of bundle `sjl-7-001` records.

- **A group name that is not a RegExpIdentifierName is an early SyntaxError.** Its code points are
  classified by `JSUnicode` (Broiler.Unicode's `EcmaScriptLexical`), as an identifier's are.
  - These no longer parse: `/(?<42a>a)/`, `/(?<a:>a)/u`, `/(?<❤>a)/`, `/(?<𐒤>a)/u` (ID_Continue but not
    ID_Start), `/(?<a\uD801>.)/u` and `/(?<a\>.)/`.
  - test262: `language/literals/regexp/named-groups/invalid-non-id-start-*`, `invalid-non-id-continue-*`,
    `invalid-numeric-*` and `invalid-punctuator-*` (20 paths).
- **A name declared twice in one alternative is an early SyntaxError**, as it already was in the
  constructor: `/(?<a>a)(?<a>a)/`. `/(?<a>a)|(?<a>b)/` still parses (`invalid-duplicate-groupspecifier*`,
  4 paths).
- **Where group names are parsed, every `\k` must be a complete `\k<GroupName>`.** That is the case under
  `u` or `v`, or when the pattern declares a group name.
  - `/(?<a>.)\k/`, `/\k(?<a>.)/` and `/(?<a>.)[\k]/` are now SyntaxErrors both as literals and through the
    constructor, which used to build them (`invalid-incomplete-groupname.js` and
    `invalid-incomplete-groupname-6.js`).
  - Otherwise `/\k/` is still Annex B's letter `k`.
- **Under `v`, a negated class that may contain strings is an early SyntaxError**, by ECMA-262's
  MayContainStrings.
  - `/[^\p{RGI_Emoji}]/v` and `/[^\q{ab}]/v` no longer parse.
  - `/[^\p{RGI_Emoji}&&a]/v`, an intersection with a single character, still does.
  - test262: `built-ins/RegExp/property-escapes/generated/strings/*-negative-CharacterClass.js` (7 paths).
- **Under `u`, a property escape at either end of a class range is a SyntaxError**, as `\d` or `\w`
  already was.
  - `/[--\p{Hex}]/u` and `/[\p{Hex}-￿]/u` are refused as literals and through the constructor, which
    used to build the second (`property-escapes/character-class-range-end.js` and
    `character-class-range-no-dash-start.js`).
  - The class is now read range by range. So `/[a\-\d]/u`, where an escaped `-` stands beside a class
    escape and forms no range, is now admitted; it used to be refused.

`RegExpLiteralEarlyErrorTests` (parser) and `RegExpConstructorEarlyErrorTests` (built-ins) hold the cases.

### The CLR binding's names do not read the host's culture (2026-10-17)

- **.NET member names and the keys matched to them are now lower-cased with invariant casing.** This
  covers a .NET member's script name and a script object's key matched to a .NET property.
  - **Before:** `char.ToLower` and `string.ToLower()` read the current culture. Under `tr-TR` or `az`, a
    member named `ID` became `ıd` (dotless i), and converting `({ id: 7 })` to a type with a property `ID`
    left that property unset.
  - **The sites:**
    - `ToCamelCase` in `Broiler.JavaScript.Runtime`'s `StringExtensions`, in `StringSpan` and in the class
      generator's `ListExtensions`;
    - `StringSpan.ToLower` and `StringSpanExtensions`' snake-case names;
    - the unmarshalling of a script object into a .NET object (`CoreInternalHelpers`, `MarshalExtensions`);
    - `KeyValueStore`'s header names.
  - `ClrType.getMethod` needed no change: reflection's `IgnoreCase` does not read the culture.
- The duplicate search of bundle `sjl-7-001` (section 9) found these sites. `ClrBindingCultureTests`
  holds the cases, run under `tr-TR`.

### The Unicode area moves to Broiler.Unicode's packages (2026-10-16, milestone SJL-7.5)

The Unicode area is Broiler.Unicode's: its code packages `Broiler.Unicode.Algorithms` and
`Broiler.Unicode.Segmentation` `0.1.0-preview.4`, over the Unicode 17.0.0 tables this engine embeds in
`Broiler.JavaScript.Runtime`, which the owner's generator writes from this repository's own pin,
[`data/unicode/pins/`](../data/unicode/pins/README.md), a byte-for-byte copy of the owner's (decision SJL-D-6
(c), as Broiler.VM's JSD-0074 applies it; a test regenerates the tables and compares them byte for byte):

- property lookup for `\p{…}` and `\P{…}`, exact as ECMA-262's tables write the names (`UnicodeProperties`);
- the lexical classes: identifiers, group names, the scanner's white space and `RegExp.escape`'s
  (`EcmaScriptLexical`);
- `toUpperCase`, `toLowerCase`, `toLocaleUpperCase` and `toLocaleLowerCase` (`UnicodeCaseMapping`);
- `normalize`, and the canonical decomposition `Intl.Collator` and `localeCompare` compare after
  (`UnicodeNormalization`);
- the properties of strings under the `v` flag (`UnicodeStringProperties`);
- `Intl.Segmenter`'s grapheme, word and sentence boundaries and its word status (`UnicodeSegmenter`).

**Where they were**, each deleted: the host's `string.Normalize` and `IsNormalized`; the special-casing
class of `Broiler.Unicode.Properties` over the runtime's data and the host's `CultureInfo`; `CharExtensions`'
identifier classes over the runtime's categories with hand lists and two Unicode 17 patch tables; the group
names' copy of them; `char.IsWhiteSpace` in the scanner and `RegExp.escape`; the loose `\p{…}` lookups of
`Broiler.Unicode.Properties` and of the .NET translator, and its loose name map of the emoji package; and
`Intl.Segmenter`'s grapheme enumeration over the runtime's `StringInfo`, its word heuristic and its
one-sentence answer. The built-ins keep their receiver and argument conversion, their errors, this engine's
locale canonicalisation and the mapping of a locale to the owner's language, the string ceiling, and
`Intl.Segmenter`'s objects and iterators.

**Policies decided here.**

- **A result longer than this engine's strings hold is a `RangeError`** ("Invalid string length"):
  `normalize`, the collator's decomposition and the four casing methods pass `JSString.MaximumLength` as the
  owner's maximum result length, checked on the whole result, where an over-long result was the runtime's
  exception.
- **The default locale of `toLocaleUpperCase` and `toLocaleLowerCase` is this engine's, `en-US`**, when no
  locale is requested, never the host's culture. Intl's other services still default to the host's culture,
  which milestone SJL-9 moves.
- **A property escape's name is checked twice by the same lookup**: by the parser for a regular-expression
  literal, an early error, and by the `RegExp` constructor before Broiler.Regex or the translator reads the
  pattern.

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/unicode`, revision 19), under its reason in `scripts/conformance/unicode-divergences.txt`,
with the row of bundle `sjl-7-001`'s correspondence from code it confirmed (Broiler.VM's
`docs/evidence/sjl-7-001/correspondence.md`). Every one of the 3,678 reports that it no longer holds in the
engine-level run after the cut-over.

- **`\p{…}` names are matched exactly** (P1, 1,346 vectors of `unicode/property-refused` and
  `unicode/property-cells`, reason `js-p1-loose-names`): `/\p{letter}/u`, `/\p{Script_Extensions=greek}/u`,
  `/\p{GC=Lu}/u` and `/\p{lu}/u` are SyntaxErrors, where the lookup ignored case, underscores, spaces and
  hyphens. A literal's is an early error (test262's `built-ins/RegExp/property-escapes/` negative tests).
- **`Katakana_Or_Hiragana` is a Script value** (P2, 20 vectors of `unicode/property-accepted`,
  `unicode/property-cells` and `unicode/property-membership`, `js-p2-hrkt`): `/\p{sc=Hrkt}/u` is valid and
  matches nothing, where it was a SyntaxError.
- **A name no table holds never reaches .NET's `\p`** (P3; no vector): a lone name or a `Name=Value` that
  Broiler.Regex refused was left verbatim for the translator, whose .NET pattern might admit it; the lookup
  now refuses it before either engine reads the pattern.
- **General_Category is an operand of a `v`-mode set operation on the translator's path too** (P4; no
  vector): where Broiler.Regex declines a pattern, `[\p{gc=Lu}--\p{Script=Latin}]` resolves its operands,
  where the translator took only Script, Script_Extensions and binary properties and threw a SyntaxError.
- **The names of the properties of strings are exact** (S2, 1 vector of `unicode/property-cells`,
  `js-s2-string-properties`): `/\p{rgiemoji}/v` is a SyntaxError.
- **An identifier subtracts Pattern_Syntax** (I1, 2 vectors of `unicode/identifier-special`,
  `js-i1-pattern-syntax`): `var ⸯ` (U+2E2F, Lm and Pattern_Syntax), literal or escaped, is a SyntaxError.
- **A group name admits what an identifier admits** (I3, 6 vectors of `unicode/identifier-group-name`,
  `js-i3-group-names`): `/(?<ⸯx>.)/` is a SyntaxError and a group name with U+11B60, which Unicode 17 adds,
  is valid, where the group names' copy of the identifier tests had neither the subtraction nor Unicode 17's
  data.
- **U+0085 is not white space** (W1, 3 vectors of `unicode/white-space` and `unicode/white-space-cells`,
  `js-w1-u0085`): `1` U+0085 `+1` is a SyntaxError, and `RegExp.escape` leaves U+0085 unescaped, where both
  read .NET's `char.IsWhiteSpace`. The segmenter's word boundaries no longer read it either (G2).
- **U+00AA and U+00BA are Cased** (C1, 18 vectors of `unicode/casing-final-sigma` and `unicode/casing-cells`,
  `js-c1-other-lowercase`): `'ªΣ'.toLowerCase()` ends in ς.
- **The Turkic lower case reads Unicode 17's data** (C4, 4 vectors of `unicode/casing-cells`,
  `js-c4-turkic-table`): U+A7CB's `toLocaleLowerCase('tr')` is U+0264, where the runtime's older data showed.
- **Soft_Dotted is `PropList.txt`'s** (C5, 5 vectors of `unicode/casing-special` and `unicode/casing-cells`,
  `js-c5-soft-dotted`): U+1DF1A, U+1E04C, U+1E04D and U+1E068 are soft-dotted, so a following U+0307 is
  removed by `toLocaleUpperCase('lt')`.
- **A casing context admits no intervening character of class 0 or 230** (C6, 2 vectors of
  `unicode/casing-special` and `unicode/casing-cells`, `js-c6-context-marks`): `'I'` U+0903 U+0300
  `.toLocaleLowerCase('lt')` is `i` U+0903 U+0300, where a mark of class 0 was passed over.
- **A list of locales is read as a list** (C7, 2 vectors of `unicode/casing-locale`, `js-c7-locale-list`):
  `'i'.toLocaleUpperCase(['tr', 'en'])` is `İ`, where the joined list reached `CultureInfo` and threw a
  RangeError.
- **`null` is not a locale** (C8, 1 vector of `unicode/casing-locale`, `js-c8-locale-null`):
  `'i'.toLocaleUpperCase(null)` is a TypeError, where it read the host's culture.
- **A lone surrogate passes through normalization** (N1, 50 vectors of `unicode/normalize-lone-surrogate`,
  `unicode/normalize-cells` and `unicode/normalize-collator`, `js-n1-lone-surrogate`): `'\uD800'.normalize()`
  is the string itself, and `localeCompare` and `Intl.Collator.prototype.compare` compare such a string,
  where the host's normalizer threw an Error.
- **Sentence boundaries are UAX #29's** (G1, 138 vectors of `unicode/segmenter-sentence` and
  `unicode/segmenter-cells`, `js-g1-sentences`): `One. Two? Three! Mr. Smith` is five sentences, where every
  text was one.
- **Word boundaries are UAX #29's** (G2, 684 vectors of `unicode/segmenter-word` and
  `unicode/segmenter-cells`, `js-g2-words`), with no dictionary: `can't`, `a_b`, `c.d`, `3,000` and a Katakana
  run are one word each, and each ideograph is its own.

**Data policy by decision.** Pinned data at Unicode 17.0.0 replaces the host's, under decision SJL-D-6 (c);
JSD-0074 counts each of these as a correction under SJL-D-16 of class C5.

- **Normalization at Unicode 16 and 17** (N2, 582 vectors of `unicode/normalize-part1` to `part5` and
  `unicode/normalize-cells`, `js-n2-host-data`): `'\u{105C9}'.normalize('NFD')` decomposes, where the host's
  ICU 74.2 (Unicode 15.1) left it.
- **Normalization under invariant globalization** (N3; no vector): it normalizes, where the runtime's
  `Normalize` returned its input unchanged.
- **The default case mappings at Unicode 17** (C3, 50 vectors of `unicode/casing-lower` and
  `unicode/casing-upper`, `js-c3-beria-erfe`): Beria Erfe's case pairs map, which the hand patches lacked.
- **Cased and Case_Ignorable at Unicode 17** (C2; no vector): Final_Sigma beside the code points Unicode 16
  and 17 add is decided by `DerivedCoreProperties.txt`, where it read the runtime's categories.
- **Identifier classes** (I2; no vector of its own): the pinned ID_Start and ID_Continue, where the runtime's
  categories, hand lists and patches gave the same answers at Unicode 17.0 only through the patches.
- **Grapheme clusters** (G3, 17 vectors of `unicode/segmenter-grapheme`, `js-g3-graphemes`), where they were
  the runtime's `StringInfo`'s.

**Implementation-defined.** A word segment's `isWordLike` is the owner's word status, a letter, a number,
kana or an ideograph (G4, 747 vectors of `unicode/segmenter-word-like` and `unicode/segmenter-cells`, with
G2's boundaries, `js-g2-g4-word-status`), where it was "contains a letter or a digit". A native function's
name in its source text is checked by code point with the identifier classes, where it read
`char.IsLetter` and `char.IsLetterOrDigit`; every native name is ASCII, so nothing changes (I4).

**Not this milestone's.** Case folding under `/i` without `u` (`/[a-z]/i` matching U+212A, row F2) and the
translator's multiline line terminators (W5) are the .NET translator's, which milestone SJL-11 retires;
their code is untouched. `Broiler.Unicode.Properties` and `UnicodeEmoji.StringProperties` still arrive in
the package closure through `Broiler.Regex`'s dependencies until SJL-11, and no code of this engine calls
them. `StringSpan.Trim`, `TrimStart` and `TrimEnd` are obsolete forwarders to the shared white-space set
([`docs/public-api.md`](../docs/public-api.md)).

Tests: `SharedUnicodeTests` and `UnicodeDependencyTests` (BuiltIns), `UnicodeLexicalClassTests` (Parser),
`JSUnicodeTests` and `UnicodeTableRegenerationTests` (Runtime), `StringSpanTrimTests` (Ast).

### The `era` option is written beside a format with no year (2026-10-16)

- **`Intl.DateTimeFormat` writes the `era` option's era beside a format that shows no year**, where the
  pattern appended its era field only to a date with a year, so the option was dropped from `format`
  and `formatToParts` alike. It follows a date, `{ era: "short", month: "short", day: "numeric" }`
  formats as `"Oct 16 AD"` where it was `"Oct 16"`, and leads a time alone, joined as a date is:
  `{ era: "short", minute: "2-digit", second: "2-digit" }` is `"AD, 03:05"`, where it was `"03:05"`.
  These are CLDR's en layouts, and V8's (ICU 77.1, CLDR 47) for the same options.
- **A lone day, month or weekday beside the era is laid out as ICU's pattern generator lays it out**,
  V8's layouts for all 30 pairs of an era width and a day, month or weekday style. CLDR's en has no
  skeleton with an era and such a field, so ICU starts from the nearer, by its width distance, of the
  era alone and the field's own skeleton (`d`; `M` or `MMM`; `E`), the era on a tie, and appends the
  other with en's appendItems. From the era, a day or month is `"{0} ({2}: {1})"` and a weekday
  `"{0} {1}"`: `{ era: "short", day: "numeric" }` is `"AD (day: 16)"`, `{ era: "short", weekday: "short" }`
  `"AD Fri"` and `{ era: "long", day: "2-digit" }` `"Anno Domini (day: 16)"`. From the field, the era
  follows it, as after a date: `{ era: "long", day: "numeric" }` is `"16 Anno Domini"` and
  `{ era: "narrow", month: "long" }` `"October A"`. Beside a time the result joins as a date does
  (`"AD (day: 16), 12:03 PM"`). The field names are en's in every locale, as this engine's month,
  weekday and era names are. V8 joins a long month to a time with `" at "` (`"AD (month: October) at
  12:03 PM"`), as it does any long date, which this engine's patterns do not model.

An era-using calendar's era written without the option, such as `buddhist`'s `BE`, still needs a year,
as in CLDR; a Temporal type with no era, `PlainTime` or `PlainMonthDay`, still drops the option.
`DateTimeFormatEraWithoutYearTests` holds the cases.

### `formatToParts` writes a minute-and-second format through the pattern `format` writes (2026-10-16)

`Intl.DateTimeFormat.prototype.formatToParts` wrote a format with `minute` and `second` but no `hour` as
`mm:ss[.fff]` by hand, where `format` writes the format's resolved pattern. The hand-written branch is
gone, and such a format's parts join to what `format` writes. In the Latin-digit locales, for the formats
that had no other field, the parts are unchanged.

- **The digits follow the numbering system**, a locale's default one or a `-u-nu-` extension's, as
  `format`'s do: `new Intl.DateTimeFormat("ar-EG", { minute: "2-digit", second: "2-digit" })` writes the
  minute `"٠٣"`, where it was `"03"`, and with `fractionalSecondDigits` `arab` writes the fraction after
  its decimal separator U+066B, where it was `"."`.
- **The other fields the format asks for are written**: a date field, `weekday` or `timeZoneName` beside
  the minute and second was dropped from the parts, so
  `{ day: "numeric", minute: "2-digit", second: "2-digit" }` gave `minute`, `literal` and `second` alone.

`DateTimeFormatMinuteSecondPartsTests` holds the cases. The time-zone correction below holds on the
pattern's path, which reads the same zoned fields, and its tests still pass.

### `formatToParts` writes a minute and second in the format's time zone (2026-10-16)

- **`Intl.DateTimeFormat.prototype.formatToParts` writes a format with `minute` and `second` but no
  `hour` in its resolved `timeZone`**, from the zoned fields `format` writes, where it used the host's
  zone through `DateTimeOffset.ToLocalTime()`, bypassing this engine's provider of the host's zone
  (decision SJL-D-19) that `format` goes through. A zone whose offset is not a whole hour had the host's
  minute: `new Intl.DateTimeFormat("en", { minute: "2-digit", second: "2-digit", timeZone: "Asia/Kolkata" })`
  formats 12:00:05Z as parts that join to `"30:05"`, like `format`, where on a UTC host the minute was
  `"00"`. The fractional seconds come from the same fields.
- **That format writes a time value outside the years 0001 to 9999**: `formatToParts(8.64e15)` is
  `"00:00"` in UTC, where .NET's `ArgumentOutOfRangeException` reached the caller.

`DateTimeFormatMinuteSecondTimeZoneTests` holds the cases. Milestone SJL-6.6's duplicate search
(`simplification/duplicate-search.log` of bundle `sjl-6-001`) found it and named it for milestone SJL-9.

### The Date area moves to `Broiler.ECMAScript.Algorithms` (2026-10-16, milestone SJL-6.5)

The Date area is the shared library's, the stream's `0.1.0-preview.4` in this repository's
`Broiler.ECMAScript`:

- the time arithmetic of every getter and setter, the constructor, `Date.UTC`, `getYear` and `setYear`
  (`EcmaTime`);
- local time, `LocalTime` and `UTC` with the specification's disambiguation of skipped and repeated local
  times, over this engine's provider of the host's zone: `TimeZoneInfo.Local`, read at each instant with
  its daylight-saving time (decision SJL-D-19, `EcmaLocalTime`);
- `Date.parse`'s Date Time String Format, through the library's strict dialect, and Broiler.VM's dialect
  after this engine's own fallback (`EcmaDateParser`);
- `toString`, `toDateString`, `toTimeString`, `toUTCString` and `toISOString` (`EcmaDateFormatter`);
- the civil-day arithmetic of `Temporal.Instant`, `PlainDate`, `PlainDateTime`, `PlainMonthDay`,
  `PlainYearMonth` and `ZonedDateTime`, of the ISO string reader and the non-ISO calendars, and Intl's
  date fields (`IsoCalendarMath`, `EcmaTime`).

**A `Date`'s storage is its time value alone**, where it was a `DateTimeOffset` with a raw time value
beside it for the dates the type cannot hold; the CLR views of it are in
[`docs/public-api.md`](../docs/public-api.md). The built-ins keep their argument conversion and its
order, their errors, the fallback of `Date.parse` and the .NET format string of `toLocaleString` (decision
SJL-D-17). **Two of this engine's own readings are decided** (correspondence rows P4 to P6 and R5):

- **`Date.parse` keeps the format's leniencies its own grammars read**, now in every form of the format
  and every year, where the .NET format lists read them in the years 0001 to 9999 only and the expanded
  years' expression read only some: a fraction of none to nine digits, cut to milliseconds
  (`"2021-03-04T10:00:00.1Z"` is 1614852000100), and an offset without its colon
  (`"0001-01-01T00:00-0530"`). A lower-case `t` keeps the culture parse's reading, and a `'T'`-joined
  string the format does not hold is still not read leniently (test262 `staging/sm/Date/non-iso.js`).
- **A .NET format string formats a date from the year 1 to the year 9999 only**:
  `new Date(Date.UTC(-1, 0, 1)).toLocaleString(undefined, "yyyy-MM-dd")` is a `RangeError`, where it
  answered `"0001-01-01"`, the invalid-date sentinel's fields. Within those years it formats the instant
  at the offset in force at it, where it used the offset the date was stored with (L2).

**`Date.parse` reads what both its grammars refuse in Broiler.VM's dialect** (JSD-0072's order: the
format, this engine's fallback, then Broiler.VM's). Every string this engine read keeps its reading,
except where a correction below says otherwise; among the strings it now reads are its own renderings of
the years outside 0001 to 9999 (P9, below), a day past its month's length, carried into the next month
(`"2021-02-30"` is March 2, where it was NaN, P5), and the dialect's textual forms, a weekday that does not
match its date and an offset of 60 minutes among them (P7).

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/date`, revision 16), with the row of bundle `sjl-6-001`'s correspondence it
confirmed (Broiler.VM's `docs/evidence/sjl-6-001/correspondence.md`). Corpus revision 17 retires the 1,016
fields, and [`docs/evidence/sjl-6-001/engine/retired-divergences-revision-17.tsv`](../docs/evidence/sjl-6-001/engine/retired-divergences-revision-17.tsv)
lists every retired vector under its reason.

- **One offset per instant, the one in force at it** (L2, 892 vectors of `date/offset`, `date/to-string`,
  `date/local-string`, `date/local` and `date/date-time`, in a zone with daylight-saving time): in
  New York, `new Date(2021, 6, 1)` is 04:00Z, midnight EDT, where storage and the components constructor
  took the zone's base offset, so it was 05:00Z with `getHours()` 0 and `toString()` 01:00 EDT; a local
  setter kept whichever offset the date was stored with.
- **A date-only form is UTC** (P1, 59 vectors of `date/date-only` and `date/utc`, in a zone whose offset is
  not zero): `Date.parse("2021-03-04")` is UTC midnight, where it was local midnight for the years 0001 to
  9999.
- **The ISO week of a date in a negative year** (G2, 22 vectors of `date/iso-week`):
  `Temporal.PlainDate.from("-000002-12-28").weekOfYear` is 53 of -2, where `WeeksInIsoYear` divided with
  truncation and answered week 1 of -1.
- **`Date.parse` reads back this engine's renderings of the years outside 0001 to 9999** (P9, 16 vectors of
  `date/round-trip`): `Date.parse(new Date(Date.UTC(-1, 0, 1)).toUTCString())` is that date, where the
  .NET formats could not hold the year and answered NaN.
- **A setter converts every argument before it writes the date** (T3, 14 vectors of `date/setter-order`):
  `setUTCMinutes`, `setUTCSeconds`, `setUTCMonth`, `setHours`, `setMinutes`, `setSeconds` and `setMonth`
  made the date invalid as soon as their first argument was `undefined` or NaN, so a later argument's
  `valueOf` read `getTime()` as NaN. `setYear` likewise reads the time value before it converts its
  argument, where it read it after, so a `valueOf` that moved the date set the year of the moved date.
- **A setter answers a valid date outside the years 0001 to 9999** (D1, 5 vectors of `date/utc-setter` and
  `date/local-setter`): `new Date(9999, 11, 31).setDate(32)` is January 1 of 10000, where the
  `DateTimeOffset` arithmetic threw and the date became invalid.
- **A setter sets a date outside those years** (D2, 5 vectors of the same files): `new Date(-1e15).setHours(1)`
  answers the new date, where it answered NaN and left the date unchanged.
- **The instant 0001-01-01T00:00:00.000Z is a date** (D3, 2 vectors of `date/utc-setter` and
  `date/round-trip`), -62135596800000, where it was the invalid-date sentinel.
- **A month at or past 2^53 is taken exactly** (T4, `date/make-day/0863`):
  `Date.UTC(-833333333333333333, 1e19, 1)` is May 1 of year 0, -62156764800000, where the month saturated
  as a 64-bit integer and the date fell in August.

**Corrections the corpus does not hold.** Their outcome depends on the zone, the culture or the host;
`SharedDateAlgorithmTests` holds each, the zone's in a collection that runs under `America/New_York`.

- **A skipped local time is read at the offset before its transition, a repeated one at its earlier
  instant, and a local time just after a transition at the offset after it** (L3): in New York,
  `new Date(2021, 2, 14, 2, 30)` is 07:30Z, 03:30 EDT, where `getHours()` answered 2;
  `new Date(2021, 10, 7, 1, 30)` is 05:30Z, where it was 06:30Z; and
  `Date.parse("2021-03-14T03:30:00.0000")` is 07:30Z, where it was 08:30Z.
- **A date outside `DateTimeOffset`'s range takes the offset the zone's rules give at its instant** (L4),
  where it took the offset in force at the moment of the call: in New York, `new Date(10000, 0, 1)` is
  05:00Z in any season, and a date before the zone's standard time takes its local mean time.
- **`getTimezoneOffset` reads a date outside the years 0001 to 9999** (D4), where it answered NaN.
- **A structured clone keeps a date outside those years** (D5): `structuredClone(new Date(-1e15))` is
  that date, where the clone copied only the `DateTimeOffset` storage and was invalid.
- **`toString`'s and `toTimeString`'s offset is written with U+002D** (R3), where `GMT-0500` was written
  with the culture's negative sign, U+2212 under `sv-SE`, and did not read back (P8).
- **`toUTCString` reads back under any culture** (P8): `Date.parse` reads its form before the culture's
  parse, which read the year in the culture's calendar under `fa-IR` and `ar-SA`.
- **A Gregorian-family `PlainMonthDay` with a year and a month past 12 is bound-checked in December**, as
  `constrain` regulates the month, where the civil copy the check called carried the month past the year:
  `Temporal.PlainMonthDay.from({ calendar: "gregory", year: 275759, month: 21, day: 13 })` is `12-13`, where
  it was a `RangeError`. The shared `EpochDays` takes a month from 1 to 12 only; `reject` refuses such a
  month either way.

**Messages and names.** The zone's name in parentheses is the host's daylight or standard name at the
instant (R4), where a date outside `DateTimeOffset`'s range took the name in force at the moment of the
call.

### Each locale's default numbering system is CLDR's (2026-10-15, milestone SJL-5.6)

A locale's default numbering system is CLDR's, release 47.0.0, where every locale defaulted to `latn`.
The 52 locales CLDR gives another default write its digits: `ar-EG`, `ar-SA` and the other Arabic regions
CLDR gives Arabic-Indic digits (`new Intl.NumberFormat("ar-EG").format(1234)` is `"١٬٢٣٤"`, where it was
`"1٬234"`), `fa`, `ps` and `ur-IN` Extended Arabic-Indic digits, `bn` Bengali, `mr` and `ne` Devanagari,
`my` Myanmar, and so on. `ar`, `en` and every other locale keep `latn`. NumberFormat, DateTimeFormat,
RelativeTimeFormat and DurationFormat resolve it, their `resolvedOptions().numberingSystem` reports it, and
`Intl.Locale.prototype.getNumberingSystems()` puts it first; a `-u-nu-` extension or a `numberingSystem`
option still chooses another. The table is generated by `scripts/intl/generate_default_numbering_systems.py`
from CLDR's `cldr-numbers-full` 47.0.0, which [`THIRD_PARTY_NOTICES.md`](../THIRD_PARTY_NOTICES.md) names,
under the owner's data decision of 2026-10-15 recorded in
[`docs/roadmap/SharedLibraries.md`](../docs/roadmap/SharedLibraries.md); milestone SJL-9 moves it into the
shared locale data. *(Noted 2026-11-10, at SJL-9.5: it has. The table and its script are deleted, and each locale's
default numbering system is CLDR 48.2.0's, from the data home's tables (Broiler.VM's JSD-0082, decision D13), for a
locale of decision D5's list. Of this entry's locales only `ar-EG` and `fa` are on it; `ar-SA`, `bn`, `mr`, `ne`, `my`
and the rest take the host culture's native digits through decision D6's host-culture provider, so their default
depends on the host. "Intl moves to the shared Intl library", above, lists the move as a data change.)*

- **A Temporal value's digits follow the numbering system.** `Intl.DateTimeFormat.prototype.format` and
  `formatToParts`, and the Temporal types' `toLocaleString`, wrote a Temporal value's digits in ASCII
  whatever the numbering system, where a `Date`'s followed it (`formatRange` already did). test262:
  `intl402/DateTimeFormat/prototype/format/temporal-objects-no-time-clip-non-latin-numerals.js`, which
  passed before only because `String.prototype.includes` compared by culture, so that Latin `13` matched
  Arabic-Indic `١٣`: correction X2 below made the search ordinal, and the digits showed. Tests:
  `DefaultNumberingSystemTests`.

### Text algorithms move to `Broiler.ECMAScript.Algorithms` (2026-10-15, milestone SJL-5.5)

The text area is the shared library's, the stream's `0.1.0-preview.3` in this repository's
`Broiler.ECMAScript`:

- UTF-16: `isWellFormed`, `toWellFormed`, `codePointAt`, the String iterator's step, and
  `AdvanceStringIndex` wherever a RegExp method moves past an empty match (`[Symbol.split]`,
  `[Symbol.match]`, `[Symbol.replace]`, `matchAll`'s iterator and the engine's own enumerations);
- `padStart` and `padEnd`'s StringPad, and the relative-index normalisation of String `at`, `slice` and
  `substr`; Array `at`, `includes`, `indexOf`, `lastIndexOf`, `slice`, `toSpliced`, `with`, `copyWithin`,
  `fill` and `splice`; the typed arrays' `at`, `copyWithin`, `fill`, `includes`, `indexOf`, `lastIndexOf`,
  `slice` and `subarray`; and `ArrayBuffer`'s `slice` and `sliceToImmutable` and `SharedArrayBuffer`'s
  `slice`;
- the replacement templates of `replace`, `replaceAll` and `RegExp.prototype[Symbol.replace]`, which the
  library parses and this engine evaluates part by part;
- `encodeURI`, `encodeURIComponent`, `decodeURI`, `decodeURIComponent`, `escape` and `unescape`;
- `Uint8Array`'s base64 and hex codecs;
- `JSON.parse`'s and `JSON.rawJSON`'s reading, which no longer goes through System.Text.Json, and
  `JSON.stringify`'s quoting and gap.

The built-ins keep their coercions, their option reading, their errors and their drivers. **Two
policies are this engine's, and stated:** the longest String a pad or a repeat builds is
`JSString.MaximumLength`, 1,073,741,791 code units, the longest a .NET string can be, and past it the
call is a `RangeError`; and `JSON.parse` and `JSON.rawJSON` read a value at most 512 levels deep
(`JSJsonParser.MaximumDepth`), the document being level 0, and past it the parse is a `RangeError`. A
typed array's `with` keeps its normalisation inline: its relative step uses the length before the
value's conversion and its range test the length after it, which the shared one-length rule cannot
say. The API dispositions are in [`docs/public-api.md`](../docs/public-api.md).

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/text`, revision 12), with its reason in `scripts/conformance/text-divergences.txt`
and the row of bundle `sjl-5-001`'s correspondence it confirmed. Corpus revision 13 retires the 42 fields,
and [`docs/evidence/sjl-5-001/engine/retired-divergences-revision-13.tsv`](../docs/evidence/sjl-5-001/engine/retired-divergences-revision-13.tsv)
lists every retired vector under its reason.

- **`setFromHex` stops at the destination** (B1, `js-set-from-hex-whole-input`,
  `text/set-from-hex/0001`, `0002`, `0011` to `0013` and `0021`): `new Uint8Array(1).setFromHex("aaZZ")`
  is `{ read: 2, written: 1 }`, where the whole text was parsed first and the `ZZ` the method never
  reads raised `SyntaxError`.
- **An options argument that is not an object is a `TypeError`** (B2, `js-options-not-object`,
  `text/options/0001`, `0002` and `0006`): `Uint8Array.fromBase64("", 1)` and `toBase64(null)` were
  read as no options.
- **A `null` `alphabet` or `lastChunkHandling` is a `TypeError`** (B3, `js-options-null-name`,
  `text/options/0003` and `0004`), where it was read as the default.
- **A detached or out-of-bounds array is a `TypeError` to the codecs** (B4, `js-detached-codec`,
  `text/options/0009` to `0012`): `toBase64` and `toHex` answered `""`, and `setFromBase64` and
  `setFromHex` answered `{ read: 0, written: 0 }`.
- **`JSON.parse` reads past 64 levels** (J1, `js-json-depth`, `text/parse-depth/0011` to `0022`):
  System.Text.Json's default depth, which nobody chose, refused a document nested 65 deep with
  `SyntaxError`; the depth is now the policy above.
- **A lone surrogate in a JSON string is that code unit** (J2 and J3, `js-json-escaped-surrogate` and
  `js-json-raw-surrogate`, `text/parse/2364`, `2365`, `2367` and `2368` and `text/parse-surrogate/0001`
  to `0004`): `JSON.parse('"\\ud800"')` raised `SyntaxError`, and a raw lone surrogate let the .NET
  `ArgumentException` of the text's transcoding to UTF-8 reach the script as a plain `Error`.
- **Only `JSON.rawJSON` makes a raw JSON object** (J6, `js-raw-json-brand`, `text/raw-json/0005` and
  `0006`): the brand is an internal slot of the object `JSON.rawJSON` returns, where any frozen object
  with an own string `rawJSON` passed for one, and `JSON.stringify(Object.freeze({ rawJSON: "}{" }))`
  wrote `}{` into its output unchecked.
- **The raw JSON object's `rawJSON` is enumerable** (J7, `js-raw-json-enumerable`, `text/raw-json/0003`):
  `Object.keys(JSON.rawJSON("1"))` is `["rawJSON"]`, where it was `[]`.
- **`%TypedArray%.prototype.lastIndexOf` reads `fromIndex` whenever a second argument is passed** (P5,
  `js-last-index-of-from-index`, `text/last-index-of/0002`), where a third argument made it ignored.
- **A named group's value is converted with ToString** (S2, `js-named-group-to-string`,
  `text/named-to-string/0001`): its `Symbol.toPrimitive` is called first, where the CLR's `ToString`
  called its `toString` directly.
- **`replace` with a RegExp whose `Symbol.replace` is `undefined` or `null` searches for its text** (S3,
  `js-absent-replace`, `text/absent-replace/0001` and `0002`): `"a/a/".replace(re, "x")` searches for
  `"/a/"`, where the pattern was matched as a regular expression by `JSRegExp.Replace`, whose templates
  never substituted `$<name>`.

**Corrections the corpus does not hold.** `SharedTextAlgorithmTests` holds each, beside control cases
that pass on both sides of the cut-over.

- **A pad or a repeat past the length policy is a `RangeError`** (P4): `"x".padEnd(2 ** 30 + 1)` and
  `"x".repeat(2 ** 30 + 1)` let .NET's `OutOfMemoryException` reach the script as a plain `Error`.
- **`split` with an empty separator honours its limit** (X1): `"abc".split("", 2)` is `["a", "b"]`,
  where it was `["a", "b", "c"]`.
- **`indexOf`, `includes`, `startsWith`, `endsWith` and the non-standard `contains` compare code units**
  (X2), where they used the current culture's comparison, which under ICU reads `"\r\n"` as one unit
  and ignores ignorable characters: `"a\r\nb".indexOf("\n")` is 2.

**Messages.** A JSON text `JSON.parse` refuses is a `SyntaxError` naming where the reader stopped, such
as "Unexpected token 'x' in JSON at position 3" or "Unexpected end of JSON input at position 1", where
the message was System.Text.Json's. A URI function's `URIError` and the codecs' `SyntaxError`s keep
their messages. `JSON.stringify`'s line terminator, the correspondence's J5, was corrected on
2026-10-14 (below).

### `JSON.stringify` breaks lines with LINE FEED on every platform (2026-10-14)

- **An indented `JSON.stringify` ends each line with LINE FEED (U+000A) alone**, as
  SerializeJSONObject and SerializeJSONArray specify: `JSON.stringify({ a: 1 }, null, 2)` is
  `"{\n  \"a\": 1\n}"` on every platform, where on Windows each line ended in CR LF, the platform's line
  terminator. Compact output, without a `space` argument, had no line breaks and is unchanged.
  `JsonStringifyLineTerminatorTests` holds the cases; test262's JSON tests run on Linux, where the two
  terminators agree, and the Windows Release job of #1025 found it.

### Numerics move to `Broiler.ECMAScript.Algorithms` (2026-10-13, milestone SJL-4.5)

The numerics area is the shared library's, version `0.1.0-preview.2` *(corrected 2026-10-14; read
"version `0.2.0`")*:

- the integer conversions (`ToInt32` to `ToUint8Clamp`, `ToIntegerOrInfinity`, `ToLength`, `ToIndex`'s
  range rule, `ToBigInt64` and `ToBigUint64`) and Float16;
- `Math.round`, `Math.pow` and `**` (`Number::exponentiate`, on every path the compiler has),
  `Math.hypot`, `cbrt`, `expm1`, `log1p` and `f16round`, and `Math.sumPrecise`'s sum;
- the exact rounding of Temporal and Intl: the rounding modes, `RoundNumberToIncrement` and the
  rounding of a ratio to the nearest Number;
- the BigInt kernel: every `BigInt::` operation, `BigInt.asIntN` and `asUintN`, a BigInt's Number and
  its comparison with a Number, its text at every radix, and `StringToBigInt`.

`Broiler.JavaScript.Expressions` references the shared library beside `Parser`, `Runtime`,
`BuiltIns` and `Storage`, for the compiled `**`. The built-ins keep their coercions, their errors, their
option reading and their value wrapping. The BigInt kernel runs under decision SJL-D-15 (a): no width
but the representation's (2^31 - 128 bits), no meter, and a result past it a `RangeError`. The API
dispositions are in [`docs/public-api.md`](../docs/public-api.md).

**Corrections the corpus names.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/numerics`, revision 8), with its reason in
`scripts/conformance/numerics-divergences.txt`. Corpus revision 9 retires the 54 fields, and
[`docs/evidence/sjl-4-001/engine/retired-divergences-revision-9.tsv`](../docs/evidence/sjl-4-001/engine/retired-divergences-revision-9.tsv)
lists every retired vector under its reason.

- **`1 ** NaN` is NaN, and so are 1 and -1 to an infinity, on every path** (`js-pow-one-nan`,
  `numerics/exponentiate/0128`, `exponentiate-numeric/0128` and `exponentiate-literal/0098` to
  `0100`). The generic `JSValue.Power` lacked the NaN exponent's case, and the literal and compiled
  paths called `Math.Pow`, which gives 1.
- **`Math.cbrt` is correctly rounded** (`js-cbrt-rounding`, 9 vectors, such as `numerics/cbrt/0012`):
  `Math.cbrt(Number.MIN_VALUE)` is 2^-358, an exact cube root, where it was the double below it.
- **`Math.hypot` is within one unit in the last place** (`js-hypot-pairwise`, 5 vectors, such as
  `numerics/hypot/0051`): `Math.hypot(2, 10, 11)` is 15, where it was 15.000000000000002, because the
  arguments were combined in pairs, rounding at each step.
- **`Math.expm1` and `Math.log1p` are within one unit in the last place** (`js-expm1-log1p`,
  `numerics/expm1/0025`, `0042`, `0044` and `0059`, and `numerics/log1p/0057`): `Math.expm1(-745)` is
  -1, where it was -1.00075, and `Math.expm1(709.78)` is finite, where it was Infinity.
- **A BigInt exponent of 2^31 or more is exact** (`js-bigint-power-exponent`,
  `numerics/exponentiate/0349` to `0352` and `numerics/policy/0022`): `1n ** 2n ** 31n` is `1n`,
  `0n ** 2n ** 31n` is `0n` and `(-1n) ** (2n ** 31n)` is `1n`, where each raised a .NET
  `OverflowException`; a result past the representation, `2n ** 2147483648n`, is a `RangeError`.
- **`BigInt.asUintN` of a negative value at a width of 2^32 or more is a `RangeError`**
  (`js-asuintn-wide`, 18 vectors, such as `numerics/asuintn/0211`): the width was cut to 32 bits, so
  `BigInt.asUintN(2 ** 32, -1n)` was `0n`, `BigInt.asUintN(2 ** 32 + 3, -1n)` was `7n`, and other widths
  raised a .NET exception.
- **A BigInt property key beyond 2^32 - 1 or below 0 is the BigInt's decimal text**
  (`js-bigint-key`, `numerics/property-key/0001`, `0002`, `0003`, `0005` and `0007`): `({})[2n ** 40n]`
  and `o[-1n] = 2` raised a .NET `OverflowException`, and `o["4294967295"] = 3; o[4294967295n]` was
  `undefined`.
- **`StringToBigInt` of a `0x`, `0o` or `0b` text is linear in its length** (`js-bigint-hex-parse`,
  `numerics/policy/0018` and `0019`): each digit multiplied the whole value, and a hexadecimal text of
  262,144 digits did not complete within the runner's limit.

**Corrections the corpus does not hold.** Each is a case of the tests named, run against this
repository's `01209c4`, before the cut-over, and after it.

- *The integer conversions* (`SharedIntegerConversionTests`):
  - **Atomics work on the element's bytes**: an operand is converted as the element type converts it,
    so `Atomics.add(new Int32Array([1]), 0, 2 ** 53)` leaves 1, where it left 0, and so do `or` and
    `compareExchange`'s expected value (`2 ** 63` matches 0). The operand was saturated to a 64-bit
    integer and summed through a double. `Atomics.wait` reads its value with `ToInt32`.
  - **`%TypedArray%.prototype.fill` reads its range with `ToIntegerOrInfinity`**:
    `new Uint8Array(3).fill(1, 0, Infinity)` fills every element, where it filled none, and
    `fill(1, 2 ** 32)` fills none, where it filled every one.
  - **A typed array's misaligned offset is a `RangeError` before its length is converted**
    (`InitializeTypedArrayFromArrayBuffer`): the length's `valueOf` ran, and threw, first.
  - **`%TypedArray%.from` passes its constructor `ToLength` of the source's length**: a length of 2^32
    reached the constructor as 2147483647.
  - **A `Date` setter's component is not wrapped modulo 2^32**: `setUTCSeconds(2 ** 32 + 1)` moves the
    date by 4294967297 seconds, where it moved it by 1, and `setUTCMinutes(0, 0, -(2 ** 32))` by
    -2^32 milliseconds, where it did not move it. Dates beyond what the engine's `DateTimeOffset` holds
    (the year 9999) remain invalid; that is the engine's limit, not the conversion's.
  - **`String.prototype.endsWith` takes an undefined position as the length**:
    `'abc'.endsWith('c', undefined)` is `true`, where it was `false`; and `endsWith`, `startsWith` and
    `includes` convert the search string before the position.
- *The Math kernels* (`SharedMathTests`):
  - **`Math.sumPrecise`'s `TypeError` for a value that is not a Number wins over whatever the
    iterator's `return()` throws**, where `return()`'s error escaped; and a count reaching 2^53 is the
    `RangeError` the proposal specifies.
- *The BigInt kernel* (`SharedBigIntTests`, each case at the top level and compiled in a function):
  - **A BigInt's text ignores the culture**: `String(-1n)`, concatenation, template literals,
    `toString()`, `join` and property keys write `"-1"`, where a culture whose negative sign is U+2212
    wrote `"−1"`.
  - **A result past the representation is a `RangeError`**: `1n << 2147483647n`, `1n << 2147483600n`,
    `(-1n) << 2147483646n`, `2n ** (2n ** 64n)`, `BigInt.asUintN(2 ** 31, -1n)` and
    `BigInt.asUintN(2 ** 53 - 1, -5n)` raised an `Error` wrapping a .NET exception, and
    `1n ** 0x10000000000000000n` a .NET `OverflowException`.
  - **`==` between a BigInt and a Number is exact on the compiled path too**:
    `2n ** 53n + 1n == 2 ** 53 + 1` and `2n ** 1024n == 1e400` are `false`, where the compiled
    comparison with a literal went through a double and gave `true`.
  - **`ToBigInt` and `BigInt(value)` convert with the number hint**, where they took the default one:
    `BigInt.asUintN(8, obj)` and `BigInt(obj)`, for an `obj` whose `Symbol.toPrimitive` answers `1n` for
    the number hint and `2n` otherwise, are `1n`, where they were `2n`.
  - **A BigInt element converts with the number hint as well**: a `BigInt64Array` or `BigUint64Array`
    element, `fill`, `DataView`'s `setBigInt64` and `setBigUint64`, and Atomics on a BigInt array convert
    with `ToBigInt`, so `new BigInt64Array([obj])`, for the `obj` above, holds `1n`, where it held `2n`.
    They refused a Number before, and still do.
  - **`new (1n)()` is a `TypeError`**, where it was `0n`.
- *The exact rounding* (`SharedRoundingTests`):
  - **`Intl.NumberFormat`'s scientific and engineering notations round with the rounding mode, and
    decide the exponent from the rounded digits**: with `maximumFractionDigits: 1` and
    `roundingMode: "floor"`, 9.99 in scientific notation is `9.9E0`, where it was `0.9E1`, and 999.99 in
    engineering notation is `999.9E0`, where it was `0.9E3`; with `maximumSignificantDigits: 2`, 9.99 is
    `1E1`, where it was `10E0`. They rounded half away from zero, whatever the mode.
  - **Its compact notation rounds with the rounding mode, and rounds the Number's exact value**, as the
    standard notation already did: 1990 with `"floor"` is `1.9K`, where it was `2K`; 1250 with
    `"halfEven"` is `1.2K`, where it was `1.3K`; -1910 with `"floor"` is `-2K`, and -1990 with `"trunc"`
    is `-1.9K`, where they were `-1.9K` and `-2K`; and 1.15, whose exact value is below 1.15, is `1.1`,
    where it was `1.2`.
  - **`Temporal.Duration.prototype.round` rounds a calendar unit within its increment's window**
    (`NudgeToCalendarUnit`): `Temporal.Duration.from("P1M").round({ smallestUnit: "months",
    largestUnit: "months", roundingIncrement: 2, roundingMode: "halfTrunc", relativeTo: "2023-01-01" })`
    is `P2M`, where it was `PT0S`.
  - **`Temporal.Duration.prototype.total` rounds once**: five years and 26368.123456789 seconds,
    relative to a `ZonedDateTime` in UTC, total 5.000836127709817 years, where a sum of doubles gave
    5.0008361277098174.
  - `Duration.prototype.round`'s `RangeError` for an unknown rounding mode reads "Temporal: invalid
    roundingMode", as the other types' do.

- *The copies the search for survivors found* (2026-10-14; `SharedNumericsSurvivorsTests`, run
  against `728e958`, the cut-over before the search, and after it). Built-ins outside the correspondence's list converted
  their arguments by hand; each now calls the library, and these results change:
  - **`Function.prototype.apply`, `Reflect.apply` and `Reflect.construct` build their list with
    `CreateListFromArrayLike`**: `LengthOfArrayLike`, then `Get` of each index. A length of 2^31 or
    more is a `RangeError`, where the call got no arguments, or a .NET `OverflowException` escaped for
    an array; an array-like whose `length` is inherited, a `Proxy`, and a `String` object give their
    elements, where the call got none (a `Proxy` of an array raised a .NET `OverflowException`); and a
    hole is read through the prototype, so with `Array.prototype[1] = "p"` the hole at 1 is `"p"`,
    where it was `undefined`.
  - **`String.raw` reads its `raw` object with `LengthOfArrayLike`**: `String.raw({ raw: "abc" }, 1, 2)`
    is `"a1b2c"`, where it was `""`, and a `raw` of length 2^32 is a `RangeError`.
  - **`RegExp.prototype[Symbol.match]` advances an empty match from `ToLength(lastIndex)`**: a
    `lastIndex` of -5 becomes 1, where it became -4, and one of 2^31 becomes 2147483649, where it
    became -2147483648; with the `u` flag, a negative `lastIndex` raised a .NET
    `IndexOutOfRangeException`.
  - **`String.prototype.padStart` and `padEnd` convert their length with `ToLength`**, and a result
    too long for the engine is a `RangeError`: `"a".padStart(2 ** 32 + 3, "-")` raised an `Error`
    wrapping a .NET `OutOfMemoryException`.
  - **`%TypedArray%.prototype.set` reads an array-like source's length with `ToLength`**:
    `new Uint8Array(2).set({ length: -5 }, 3)` is a `RangeError`, an offset past the end, where the
    negative length let it through.
  - **The Set methods' `GetSetRecord` truncates `size` before its sign test**: a set-like object of
    size -0.5 is of size 0, where it was a `RangeError`.
  - **`TimeClip` is `ToIntegerOrInfinity`**: `new Date(0).setTime(-0.5)` is +0, where it was -0.
  - **`MakeTime` and `MakeDay` apply `ToIntegerOrInfinity` to each component**: `setUTCHours(1.5)`
    sets one hour, where it set an hour and a half; `setUTCDate(1.5)` and `setDate(1.5)` keep the
    first day, where they added twelve hours; and `new Date(1000).setUTCMilliseconds(-0.5)` is 1000,
    where it was 999.
  - **`Intl.NumberFormat`'s scientific and engineering notations take the mantissa and exponent from
    the Number's exact value**, where they divided by a power of ten in doubles: with 20 fraction
    digits, `1e-30` is `1.00000000000000008334E-30`, where it was `1E-30`, `9.999999999999999e22` is
    `9.99999999999999916114E22`, where it was `0.99999999999999977796E23`, and `5e-324` is
    `4.94065645841246544177E-324`, where it was `0.5E-323`. The default precision's results are
    unchanged.
  - **A subnormal Number's exact value is right in every notation**: it was scaled by 2^-1075 rather
    than 2^-1074, so its digits were those of half the value (`5e-324` to three significant digits
    ended in 247, where it ends in 494).
  - **A String's Intl mathematical value trims the specification's white space**: with 20 fraction
    digits, `format("\uFEFF0.1")` is `0.1`, where U+FEFF stopped the decimal reading and the text was
    read as the Number 0.1 (`0.10000000000000000555`).
- *The typed arrays' copies of the same element type* (2026-10-14; `SharedIntegerConversionTests`, run
  against `b598028`, SJL-4's base, and after `bc2d663`):
  - **`slice`, `copyWithin` and the constructor given a typed array keep a `Float32Array`'s signalling
    NaN**: `0x7F800001` stays `0x7F800001`, where it was quieted to `0x7FC00001`, because each element
    went through a double. They move bytes, as the specification asks, and `set` already did. test262's
    `staging/sm/TypedArray/slice-bitwise-same.js`, which failed at the base, passes.

**Implementation-defined, and changed.** `Math.f16round(NaN)` and a NaN read from a `Float16Array` or
with `DataView.prototype.getFloat16` are the platform's quiet NaN, where they kept the binary16 value's
sign and payload in the double; no result but the bits written to another buffer shows it. A NaN
written to a binary16 element still keeps its sign and the high bits of its payload, as this plan
committed this engine to. A copy between typed arrays of the same element type moves the bytes, as the
specification asks, so it keeps each element's encoding: `slice`, `copyWithin`, `set`, and the
constructor given a typed array. *(Added 2026-10-14. The cut-over had made `slice`, `copyWithin` and
that constructor copy through the value, so a binary16 NaN came out as the platform's, its sign set
and its payload dropped; test262's `TypedArray/prototype/slice/bit-precision.js` found it in bundle
sjl-4-001's first after run. `SharedIntegerConversionTests` holds the cases.)*

**Not corrected here.** `Temporal.PlainTime`, `PlainDateTime` and `ZonedDateTime`'s `round` round the
nanoseconds since midnight rather than the unit the specification names (`01:10` rounded to 20 minutes
with `"halfEven"` is `01:20`, where the specification gives `01:00`); that is the Temporal consumer's
quantity, which item SJL-10 answers, as it answers Temporal's other quantities. `Intl.NumberFormat`'s
mathematical value is item SJL-9's. *(2026-10-19: corrected at milestone SJL-10.5, whose entry above lists it under
"Corrections the correspondence did not find". This paragraph is unchanged.)*

### Number conversion moves to `Broiler.ECMAScript.Algorithms` (2026-10-12, milestone SJL-3.5)

`Broiler.JavaScript.Parser`, `.Runtime`, `.BuiltIns` and `.Storage` reference the shared library,
and every number conversion is its: `Number::toString` at every radix, `toFixed`, `toExponential`
and `toPrecision`, `StringToNumber`, `parseInt` and `parseFloat`, the values of numeric literals,
array-index and canonical numeric keys, and the white-space set of `String.prototype.trim` and the
parsers. The built-ins keep their coercions, their RangeErrors and their string creation. The API
dispositions are in [`docs/public-api.md`](../docs/public-api.md).

**Corrections.** Each was a `divergence.broiler-js` field of the shared corpus
(`conformance/vectors/numbers`, revision 4), with its reason in
`scripts/conformance/number-divergences.txt`; corpus revision 5 retires the fields, and
[`docs/evidence/sjl-3-001/engine/retired-divergences.tsv`](../docs/evidence/sjl-3-001/engine/retired-divergences.tsv)
lists every retired vector under its reason. The argument handling the corpus does not hold is
covered by `Broiler.JavaScript.BuiltIns.Tests/SharedNumberConversionTests.cs`.

- **`Number.prototype.toString(radix)` at a radix other than 10 gives the shortest digits that read
  back as the value** (reason `radix-longer`, 233 vectors of `numbers/to-string-radix`, such as
  `0051`). The fraction was expanded digit by digit, up to 1,100 digits; the digit cap is gone with
  it.
- **Its digits denote the value** (`radix-inexact`, 124 vectors, such as `numbers/to-string-radix/0065`).
  The fraction was expanded in double arithmetic, whose rounding error entered the digits.
- **Its integer part is exact at 2^63 and beyond** (`radix-64-bit`, 238 vectors, such as
  `numbers/to-string-radix/0015`). It was converted through a 64-bit integer.
- **A radix whose `ToIntegerOrInfinity` is 0 is a RangeError: `0`, `-0`, `null` and `NaN`**
  (`radix-argument`, `numbers/to-string-radix-arguments/0002`, `0005`, `0006` and `0010`). The first
  three were read as radix 10, and `NaN` escaped as a host `ArgumentException`.
- **`toPrecision` coerces its argument before it looks at the value, and checks the truncated
  precision** (`precision-argument`, `numbers/to-precision-arguments/0003`): `(1.5).toPrecision(100.5)`
  is 100 digits instead of a RangeError, and `Infinity.toPrecision(x)` now calls `x`'s `valueOf`, as
  step 3 does before step 4.
- **`parseInt(null, radix)` and `parseInt(undefined, radix)` parse `"null"` and `"undefined"`**:
  `parseInt(null, 36)` is 1112745 instead of NaN (ECMA-262 §19.2.5 step 1;
  `SharedNumberConversionTests`). The radix is converted once, where it was converted twice.
- **The white-space set is the specification's**, generated from the pinned Unicode 17.0.0 data:
  `parseInt` no longer trims U+0085 NEXT LINE, which is not white space (`next-line-white-space`,
  `numbers/parse-int/0064` to `0070`); it trimmed with .NET's `string.Trim`. U+FEFF was, and is,
  trimmed by every parser and by `String.prototype.trim`, which read the set from a list of its own
  before. `BigInt(string)` and the comparisons of a BigInt with a string (StringToBigInt) trimmed
  .NET's set: they trim U+FEFF now, so `BigInt("﻿1")` is `1n` instead of a SyntaxError, and no
  longer trim U+0085 (`SharedNumberConversionTests`).
- **Hexadecimal, octal and binary integers beyond 2^53 are rounded to the nearest double, ties to
  even**, as literals and as strings (`non-decimal-rounding`, 62 vectors of `numbers/literal` and
  `numbers/string-to-number`, such as `numbers/literal/0213`). They were rounded twice.
- **`Number()` and `parseFloat` complete for a decimal significand of more than 309 digits**
  (`long-significand-hang`, 6 vectors, such as `numbers/parse-float/0777`), **and give its value, not
  NaN, below 1e-308** (`long-significand-nan`, 12 vectors, such as `numbers/parse-float/0918`).
- **Numeric literals the grammar refuses are SyntaxErrors**: `07.5` (`legacy-octal-fraction`,
  `numbers/literal/0091`), `1e` (`empty-exponent`, `0105` and `0106`), `01n` and `08n`
  (`bigint-leading-zero`, `0137` to `0140`) and `.5n` (`bigint-fraction`, `0145` and `0146`). The
  scanner's digit runs let them through and the value code read them; the scanner now takes each
  literal's value from the shared library, which refuses them.
- **Canonical numeric keys are `Number::toString`'s.** `"1E+21"` and `"1E-07"`, the .NET `"R"`
  format's spellings, were classified as canonical numeric strings, so a typed array ignored them as
  keys; they are ordinary property keys now (`SharedNumberConversionTests`).

- **A Number equals a String through ToNumber only.** Three fast paths of `==` compared .NET's text of
  the number with the string, so `NaN == "NaN"` and `"NaN" == NaN` were `true`; they are `false`
  (ECMA-262 §7.2.14; `SharedNumberConversionTests`). The search for surviving duplicates of the area
  (bundle sjl-3-001, milestone SJL-3.7) found them.
- **The portable compiler's generated C# holds every number constant exactly.**
  `PortableCompiler.EmitCSharp` wrote a constant in .NET's `"R"` format, which does not read back as
  the same double for every value: `2.9802322387695312e-8` (2\*\*-25) was written
  `2.980232238769531E-08`, the double below it, and an infinite one, such as the literal `1e400`, was
  written `Infinity`, which C# does not compile. Each is written as its IEEE-754 bits now
  (`PortableCompilerTests`). The same search found it.

**Not corrected here.** A `NonOctalDecimalIntegerLiteral` (`08`, `09.5`) in strict mode code is still
accepted (`strict-non-octal-decimal`, `numbers/literal/0082`, `0084`, `0088` and `0090`): strictness
is the compiler's, and item SJL-14 answers it.

**Kept, as decision SJL-D-17 has them:** the `m` (`Decimal`) literal suffix, `Number.prototype.clz`,
and `toLocaleString`'s .NET format strings.
