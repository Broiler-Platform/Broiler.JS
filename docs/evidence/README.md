# Evidence bundles

One folder per bundle. Each `README.md` says what the bundle shows, what it leaves out and what it does not claim. The
state of the programme they belong to is in
[`SharedLibraries.status.md`](../roadmap/SharedLibraries.status.md).

## The shared libraries moved

On 2026-12-28 `Broiler.ECMAScript/`, `conformance/`, `scripts/conformance/`, `scripts/frontend/` and `scripts/intl/` moved to the
repository [Broiler.ECMAScript](https://github.com/Broiler-Platform/Broiler.ECMAScript), which this one has as the submodule
`Broiler.ECMAScript/`. The bundles are records and were not edited: a path or a link in them to one of those folders is a path in
that repository now. A bundle's tool that builds against them, such as `sjl-13-001/tools/frontend-corpus`, builds at commit
`33643334`, the last before the move.

## The `sjl-*` bundles are pruned

On 2026-12-18 the raw run output of finished work was taken out of the tree: test262 shards, logs, per-run dumps and
comparisons. **All of it is in git at commit `a7367d0e`.**

| Kept | Why |
|---|---|
| Every bundle's `README.md`, rule files, correspondence, dispositions and `manifest.json` | They are the records |
| Every `retired-divergences*.tsv` | `scripts/conformance/*-divergences.txt` and the corpus's revision log name them |
| `sjl-11-001/inputs/`, `sjl-13-001/inputs/` | `RegExpBenchmarks`, `LimitsTests` and the fuzz seeds read them |
| `sjl-12-001/tools/`, `catalogue/` and `corpus/`; `sjl-13-001/tools/` and `classification/` | Later bundles' tools build on them, and so do `scripts/frontend/` and `scripts/compliance/` |
| `sjl-14-001/`'s tools, inputs, corrections and lane collector | They are the records. Part I was dropped on 2026-12-27 |
| `sjl-15-001/`: its rules, readings, comparisons, corrections, inputs and tools | They are the records of the cut-over. Its raw runs were pruned on 2026-12-27 (below) |
| `lanes/` | The controlled lane's record, which every lane measurement hashes |

To read one pruned file, or to put a whole bundle back beside what is kept:

```sh
git show a7367d0e:docs/evidence/sjl-10-001/identity.txt
git restore --source=a7367d0e -- docs/evidence/sjl-10-001
```

**`sjl-15-001` was pruned later**, on 2026-12-27: 2,087 files of raw run output, 231 MB. They are in git at `d74837ce`, so restore them from there:

```sh
git restore --source=d74837ce -- docs/evidence/sjl-15-001
```

Its `manifest.json` names every file as it was at that commit. Its `hashes.txt` is older and is left as it was.

**In a pruned bundle:**

- **The README still describes the bundle as it was collected.** Where it names a file that is no longer here, the name
  is plain text and not a link.
- **`manifest.json` and any hash list are unchanged.** They list the files at `a7367d0e`, so a restored file can be checked
  against them.
- **Rule files are byte for byte as they were filed**, because a run records the rule's hash. Their links to pruned
  files are dead.

**When a new bundle is judged,** keep the same set and prune the rest in the change that records the reading.
