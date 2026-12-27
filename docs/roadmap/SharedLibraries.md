# Shared JavaScript libraries — Broiler.JS's half of the programme

Broiler.JS and Broiler.VM's JavaScript profile share one implementation of each JavaScript language algorithm, data set
and front-end stage. This repository hosts most of those libraries and consumes all of them. The engine keeps its own
value model, object model, execution, IL back end, hosting and resource policy.

> **The programme is owned in the Broiler.VM repository.** Its roadmap, ledger, decisions, area designs and milestone
> files are under `Broiler.VM/docs/javascript-shared-libraries/`, and the milestone files hold every exit gate. The
> state of this repository's half is in [`SharedLibraries.status.md`](SharedLibraries.status.md).

**Condensed 2026-12-18.** This file used to hold every area verdict in full and a dated note for every step. That text
is this file at commit `a7367d0e`. To read it:

```sh
git show a7367d0e:docs/roadmap/SharedLibraries.md
```

A citation of a decision this file no longer spells out, such as `D-js-annexb-aliases` or an answer by number, is to
that text.

## What is left

In the order to do it. The lane is `win-x64-r7-5800x`
([its record](../evidence/lanes/win-x64-r7-5800x/README.md)).

| # | Item | Waits on | Done when |
|---|---|---|---|
| 1 | **SJL-15, part J**: the compile measurement of bundle [`sjl-15-001`](../evidence/sjl-15-001/README.md)'s rule. Arm B is `18345e2b`, arms A and A-again `2e1c8ea9`, with [`collect-part-j.py`](../evidence/sjl-15-001/collect-part-j.py). The rule's other parts are [read met](../evidence/sjl-15-001/comparison-2/README.md) | A lane session | Part J is read. It is no gate clause |
| 2 | **SJL-14, part I**: the parse measurement. Arm B is `69a8a13b`, arms A and A-again `83a9bd82`, with [`collect-part-i.py`](../evidence/sjl-14-001/collect-part-i.py) | A lane session | Part I is read, and clause 6 with it |
| 3 | **SJL-11.5, part B**: the regular-expression measurement. Arm B is `5429c406`, arm A the merge `b2b226cd` with its own `Program.cs`, with [`collect-lane.py`](../evidence/sjl-11-001/collect-lane.py) | A lane session | Part B is read. It is no gate clause |
| 4 | **SJL-7, part B**: the Unicode measurement, taken again. Arm B is `3916bd2b`, arm A `4b8e7bcd`, the code current on 2026-12-27 ([the rule's revision](../evidence/sjl-7-001/decision-rule-revised-2026-12-27.md)), with [`collect-lane.py`](../evidence/sjl-7-001/collect-lane.py) | A lane session | JSD-0031's fifth reason is answered for this engine |
| 5 | **SJL-11.6**: [the exit reading](https://github.com/Broiler-Platform/Broiler.VM/blob/main/docs/javascript-shared-libraries/milestones/sjl-11-6-exit-reading.md) is in Broiler.VM and reads every clause met, confirmed by the owner on 2026-12-27 | Nothing | Done |
| 6 | **SJL-14.6**: the bundle's `manifest.json`, the reading of clauses 1 to 6, and the exit reading | 2 | Every clause is read |
| 7 | **SJL-15.6**: done 2026-12-24. The exit reading is Broiler.VM's `docs/javascript-shared-libraries/milestones/sjl-15-6-exit-reading.md`, and reads every clause met | Nothing | Done |
| 8 | **SJL-16**: this repository's part of the close-out | 5, 6 and 7 | The sweep finds no surviving deleted member, and the reference arms are retired |

The hold on `Broiler.ECMAScript.Frontend*` until SJL-15.5 was complete (decision D-js-last-model-commit) has ended with it.

### Small follow-ups

- *(Closed 2026-12-24.)* **Row M28**, `String.prototype.split` where a RegExp's `@@split` is `undefined` or `null`, and **`BannedSymbols.HostCulture.txt`'s header**: merged as
  Broiler-Platform/Broiler.JS#1246.
- *(Closed 2026-12-24.)* **Thai** under `usage: "search"` reports `ignorePunctuation` as `false`, as the pinned reference does. **The Intl design document**
  explains row T37 in two places. **An architecture test**, `HostCultureTests`, holds every product project to the globalization rules.
- **Corpus revision 46** (2026-12-27) retires 319 divergence fields that no longer hold. **What still differs in Broiler.JS** is 42 vectors, each classified:
  - **Two gaps of the shared Intl library, which no milestone answers:** a unit pattern without `{0}` is dropped, so `ar`'s "an hour" is written `1` (8 vectors, rows N5d and U15); and
    a currency pattern is always the `latn` system's, which is wrong for `ar-EG` and `fa` (3, row N3c).
  - **Three answers for the owner:** the hour cycle of `ja` with `hour12: true` (1, row T10); the Hebrew list's `ו-` before a word that is not Hebrew (3, row S1b); and the raw text of
    a tagged template that begins with a right brace, `` String.raw`}a` ``, which the owner's answer 168a kept and which is a plain fix now (2, row T28).
  - **Not defects:** the `m` suffix (2, decision SJL-D-17); `af` and `lt` durations (2, decision D34); CLDR's own data where the reference's differs (7, rows N3c, S1b and P3); and a host
    without a locale's culture (14).
- **The host collation provider** does not apply `numeric` or `caseFirst`. It is recorded as out of scope, not as a
  defect.
- **`LibraryRunTests`**, as SJL-17.5 revised it, waits for the owner's acknowledgement.

## What this repository hosts

Decision **SJL-D-1 (b)**, taken on 2026-10-11, places the libraries by component:

| Library | Package | Home |
|---|---|---|
| Language algorithms: number conversion, numerics, text, Date, the Temporal core, time-zone algorithms | `Broiler.ECMAScript.Algorithms` | **This repository** |
| Intl algorithms over a data provider, collation included (milestone SJL-17) | `Broiler.ECMAScript.Intl` | **This repository** |
| The frontend: tokenizer, parser, canonical syntax tree, positions, diagnostics, static semantics | `Broiler.ECMAScript.Frontend` | **This repository** |
| The shared conformance vectors | `Broiler.ECMAScript.Conformance` (test-only) | **This repository** |
| Locale data: Broiler.VM's CLDR generator and its pins (SJL-D-1 (b-ii)) | no package (SJL-D-6 (c)); `Broiler.ECMAScript.IntlData` reserved | **This repository** |
| Time data: the time-zone and calendar generators and their pins (SJL-D-1 (b-iii)) | no package (SJL-D-6 (c)); `Broiler.ECMAScript.TimeData` reserved | **This repository** |
| Unicode character data and algorithms | the Broiler.Unicode packages | Broiler.Unicode, under SJL-7.1's owner conditions; otherwise this repository |
| Regular expressions | `Broiler.Regex` | Broiler.RegEx, fixed to Broiler.VM's requirements (SJL-D-14 (a)) |

The shared projects live in their own folder, solution filter and version stream, apart from the
`Broiler.JavaScript.*` engine packages (milestone SJL-2).

## The decisions this plan carries

Every decision was taken on 2026-10-11 by the owner, who holds every role the programme names. This
plan is the Broiler.JS record of the part each one asks of this repository:

| Decision | What it asks of Broiler.JS |
|---|---|
| **SJL-D-1 (b)** homes | Host the libraries and generators in the table above. A sub-area of Unicode that Broiler.Unicode does not meet SJL-7.1's owner conditions for comes here, with the reason recorded |
| **SJL-D-2 (a)** package identity | The neutral prefix `Broiler.ECMAScript`, one package per boundary: `.Algorithms`, `.Intl`, `.Frontend`, `.Conformance`; `.TimeData` and `.IntlData` reserved. No reservation of the prefix on nuget.org is required. Broiler.JSeal's package gate admits it unchanged |
| **SJL-D-3** versioning | A separate version stream for the shared packages, with its own solution filter, pack invocation and tag prefix; semantic versioning, an API baseline, package validation against the last published version, and a changelog with "Observable changes" and "Data" headings. A specification correction and a data-version change are each a minor version. The engines declare minimum versions in their nuspecs and pin exact versions in their lock files. `docs/publishing.md` records it at SJL-2.13 |
| **SJL-D-4 (c)** how Broiler.VM obtains the packages | While an area is in development, its preview packages reach Broiler.VM through Broiler.VM's committed, hash-pinned feed, not through nuget.org (SJL-3's home clause 3); anything a Broiler.VM package release depends on is published to nuget.org first, so the home publishes before such a release |
| **SJL-D-5 (a)** assurance | Every relevant unit of a shared project carries a Broiler Code Assurance annotation, the artefacts are generated, and CI gates on them from the project's first commit; an area moves into a shared library only once that gate is active. Broiler.VM's release reads the review state of the revision it ships |
| **SJL-D-6 (c)** data | This repository holds the locale- and time-data generators and their pins; each engine embeds the tables they generate, in an assembly of its own; shared code reads tables through a provider. Every Broiler.JS behaviour that changes because pinned data replaces host data is a correction under SJL-D-16 |
| **SJL-D-9** fork policy | Fixes to a shared area flow through the shared library, in both directions. Engine code does not flow between the engines, and neither engine is the other's upstream. Evidence does not transfer. A shared library is never patched inside an engine: an engine pins back, or carries a dated adapter workaround naming the upstream defect and the release that removes it |
| **SJL-D-14 (a), (i)** regular expressions | Broiler.JS moves onto the fixed `Broiler.Regex` at SJL-11, and its .NET translator retires only after Broiler.Regex implements duplicate named groups |
| **SJL-D-16 (a)** observable corrections | A difference where a shared library follows the specification and this engine did not is a correction, listed by name in the changelog and admitted by the area's rule; a per-difference decision only for a difference with a known dependent consumer |
| **SJL-D-17** non-standard extensions | `Decimal` and `m` literals, `Number.prototype.clz`, `String.prototype.contains`, the .NET format-string extension to `toLocaleString`, and the SpiderMonkey-style date heuristics with the culture-dependent legacy `Date.parse` **stay in Broiler.JS**. Where one needs a shared primitive, a parameter of a shared operation provides it, such as a lexer flag that admits the `m` suffix |
| **SJL-D-18** no unification | Whole-runtime unification is **not planned**: `JSValue` and Broiler.VM's `JsValue` stay as they are, and so do objects, frames, dispatch, back ends, budgets and hosting. SJL-16 confirms it, or reopens it only on new evidence |
| **SJL-D-23 (a)** the pilot | The programme continues past the SJL-3 pilot, a choice taken before the pilot ran. SJL-3's criteria are its exit clauses and stop nothing else |

Decisions an area applies are in the table of the next section. SJL-D-7, SJL-D-8 and SJL-D-13 are Broiler.VM's alone.

## Area verdicts

**Every area was accepted, and none was refused.** Broiler.VM's JSD of each area states the conditions and the owner's
decisions. This engine's corrections are in [`Broiler.JS/CHANGELOG.md`](../../Broiler.JS/CHANGELOG.md), and its public
types in [`docs/public-api.md`](../public-api.md).

| Area | Verdict | Decisions recorded with it | This engine is on it since |
|---|---|---|---|
| Number conversion (SJL-3.1) | JSD-0065 | SJL-D-10 | 2026-10-12 |
| Numerics (SJL-4.1) | JSD-0067 | SJL-D-15 (a): unbounded BigInt | 2026-10-14 |
| Text algorithms (SJL-5.1) | JSD-0070 | | 2026-10-15 |
| Date (SJL-6.1) | JSD-0072 | SJL-D-19: providers for host policy | 2026-10-16 |
| Unicode (SJL-7.1) | JSD-0074, placed with Broiler.Unicode | SJL-D-6 (c) | 2026-10-16 |
| Time-zone and calendar data (SJL-8.1) | JSD-0076 | SJL-D-20, SJL-D-21; tzdb 2026e | 2026-10-17 |
| The Temporal core (SJL-10.1) | JSD-0078 | `tc39/proposal-temporal@e8cc03fc` | 2026-10-19 |
| Regular expressions (SJL-11.1) | JSD-0081, placed with Broiler.RegEx | SJL-D-14 (a), (i) | 2026-11-19 |
| Locale data and the Intl algorithms (SJL-9.1) | JSD-0082 | SJL-D-22 (a) with (c), SJL-D-24 | 2026-11-10 |
| Collation (SJL-17.1) | JSD-0084, an adoption | | 2026-11-16 |
| The frontend's syntax half (SJL-13.1) | JSD-0083 | SJL-D-11, SJL-D-12 | 2026-11-23 |
| Static semantics (SJL-15.1) | JSD-0088 | | In progress |

### What stays in this engine

Each is a policy or an extension of this engine, and no shared operation:

- **Numbers.** The `m` literal suffix, `Number.prototype.clz`, and `toLocaleString`'s .NET format strings.
- **Numerics.** `Math.fround`, `clz32`, `imul`, `max`, `min` and `sign`; `Math.random`'s generator. **A Float16 NaN
  keeps its sign and the high bits of its payload when written**, and reads back as the platform's quiet NaN.
- **Text.** The JSON drivers, `split`, `replace`, string search, and the non-standard `contains`. `JSON.parse` reads 512
  levels and then throws a `RangeError`.
- **Date.** Storage, argument conversion, the CLR converters, and **the slash-date heuristic with the culture-dependent
  fallback of `Date.parse`** (SJL-D-17).
- **Temporal.** The `JSTemporal*` objects, `relativeTo` resolution, and `Temporal.Now`'s clock and host zone.
- **Regular expressions.** The `RegExp` objects, the `Symbol` protocols and the legacy statics. This engine passes no
  meter. A pattern past the library's nesting limit is refused.
- **Intl.** The Intl objects and legacy constructors, and a **host-culture provider for the locales the shared data
  lacks**. The shared main data covers the locales of
  [`broiler-js.txt`](../../Broiler.ECMAScript/data/intl/locales/broiler-js.txt) (JSD-0082, decision D5). A locale only
  the host lists is answered by the host (decision D7).
- **Collation.** The host provider for CJK, for every locale outside `de`, `en`, `es`, `sv` and `th`, and for a
  collation the shared data does not carry, such as `eor` and `emoji` (JSD-0084, decision E3).

## The frontend contract (SJL-12)

Broiler.VM's JSD-0080 is the contract, with the owner's decisions D1 to D42 of 2026-10-19. The home's design document is
[`Broiler.ECMAScript/docs/frontend/design.md`](../../Broiler.ECMAScript/docs/frontend/design.md). In short:

- **In:** an immutable parse request, with the source, the goal, the feature switches, the limits, the inherited context
  and the providers.
- **Out:** an immutable tree, side tables and diagnostics as data. A diagnostic carries a code, and each engine renders
  its own text (SJL-D-11).
- **Never:** ambient state, an engine type, or an exception for a syntax error.
- **The tree is canonical** (SJL-D-12 (a)). `Ast` and `Parser` stay as adapter packages (SJL-D-12 (i)).

## The shared syntax library (SJL-13)

`Broiler.ECMAScript.Frontend` is done at library commit `d4b330d8`, and is published in the shared stream. The home
clauses 1 to 3 are read met in bundle [`sjl-13-001`](../evidence/sjl-13-001/README.md), clause 3 on its rule's third
revision, which is weaker evidence.

## Broiler.JS on the shared syntax library (SJL-14)

The cut-over merged on 2026-11-23 as `83a9bd82`. This engine parses with the shared library alone, and its own parser,
scanner and literal code are deleted. The compiler reads the shared tree since SJL-15.5, as `PortableCompiler` and
`ModuleSourceAnalysis` did before. The bridge builds the old tree for the obsolete packages' callers alone.

Decisions D40 to D56 and D64 are this milestone's. Those that still bind:

| Decision | What it asks |
|---|---|
| D41 | The compiler moves to the shared tree at SJL-15.5. The bridge then remains only behind the obsolete adapter packages |
| D47 | The parse runs on a thread with the stack the library documents. The library's explicit stacks replace it if part I shows the hop's cost |
| D48 | Part I is taken as written on the controlled lane, by the owner's choice of 2026-11-18 |
| D50 | `Ast`'s tree types, `Parser`'s facade and `FastScope` are obsolete, with the removal version `1.0.0`, by [`dispositions.md`](../evidence/sjl-14-001/dispositions.md) |
| D56 | The bundle's `manifest.json` is written at its evidence step |

Bundle [`sjl-14-001`](../evidence/sjl-14-001/README.md) reads parts A, D, J and K met on weaker evidence, parts E to H
met, part C not met, and part I not taken.

## Shared static semantics (SJL-15)

**SJL-15.2, the model, is done.** It landed in ten model commits, the last of them `159fd811`, and is published as
`0.1.0-preview.13`. Its design, stage by stage, with where it differs from each engine, is in
[`design.md`](../../Broiler.ECMAScript/docs/frontend/design.md).

**SJL-15.5, the cut-over, is done** (2026-12-18 to 2026-12-23, commits 1 to 11). The compiler parses with the library, lowers its tree and reads
the semantic model; its own early-error checks, scope analysis and free-name walk are deleted, and no engine project reads the bridge
or an obsolete type. `FastFunctionScope` and `FreeNameScan` stay as obsolete facades until version `1.0.0`. The bundle's README has each commit's record.

The decisions that still bind:

| Decision | What it asks |
|---|---|
| D61 | A divergence field a cut-over answers is retired by the next corpus revision, followed by Broiler.VM's pin move |
| D64, second half | Class T, an error now raised earlier, is listed by row before any run |
| D65 | No package edge from `Broiler.ECMAScript.Frontend` to Broiler.Regex until both engines have moved onto it. It is taken again after SJL-11.4. *(Taken 2026-12-27, Broiler.VM's answer 242a: no edge)* |
| D-measure | Part J, the compiler's measurement, is a rule part and no gate clause |
| D-js-dispositions | Every public type SJL-15.5 empties is obsolete, with the removal version `1.0.0`, by bundle [`sjl-15-001`](../evidence/sjl-15-001/README.md)'s `dispositions.md`. *(Noted 2026-12-23.)* Two things that file does not list: `FastCompiler` stays and loses its base class `AstMapVisitor<BExpression>` (answer 213a), and four overloads of `ListOfExpressionsExtensions` that take a `FastPool.Scope` are obsolete with the same removal version. [`public-api.md`](../public-api.md) has both |

## Invariants

1. **No edge between the engines, in either direction.** No shared project references a
   `Broiler.JavaScript.*` engine project or package, or anything in Broiler.VM (rule SL1). This engine
   references the shared packages the way any consumer does.
2. **The shared libraries implement the specification only.** Extensions stay in this engine's
   adapters (SJL-D-17).
3. **Adapters hold no algorithm.** An adapter converts values, orders coercions, raises this engine's
   errors and charges; the algorithm is the library's.
4. **Deletion in the same change.** A cut-over that leaves a member of its area's deletion list in
   place has not removed the duplication.
5. **Each repository's gate is met by its own evidence.** Agreement between the engines is a
   cross-check, never an oracle; the two test262 runners' totals are never compared.
6. **No cross-engine speed comparison**, in any document. Each measurement compares this engine with
   itself, under a rule written before the run.
