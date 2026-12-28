# How the shared JavaScript libraries are maintained

**Written 2026-12-27, for milestone SJL-16.4** (Broiler.VM's `docs/javascript-shared-libraries/milestones/sjl-16-close-out.md`). It collects rules that are already in force; where it and a linked record differ, the
record holds.

## Who owns what

| Component | Home | Owner |
|---|---|---|
| `Broiler.ECMAScript.Algorithms`, `.Intl`, `.Frontend`, `.Generation`, and the conformance vectors | This repository, [`Broiler.ECMAScript/`](../README.md) and [`conformance/`](../../conformance/vectors/README.md) | The Broiler.JS maintainer |
| `Broiler.Unicode.Algorithms`, `.Segmentation`, `.Generation` | Broiler.Unicode | Its maintainer |
| `Broiler.Regex` | Broiler.RegEx | Its maintainer |
| Each engine's adapters, embedded data tables and pins | The engine's own repository | That engine's owner |

One person holds every role today, so nothing here has an independent review (Broiler.VM's exception EX-30).

## Releases

- **There is no calendar.** A release is made when an engine needs a change that is on the default branch.
- **The shared packages have their own version stream**, tagged `ecmascript-v*` and published by the `Publish shared libraries` workflow
  ([publishing](../../docs/publishing.md)). It moves without the engine's version, and the engine's without it.
- **Every change a script can see** is in the [changelog](../CHANGELOG.md) under "Observable changes". A correction or new data is a minor version, a removal a major one.
- **Each engine moves its own pin in its own change**, with its own evidence: the vectors, test262 per path for the area, its closures and packages. Neither cites the other's.
- **Both engines name the same `Broiler.Regex` version** and move to another one together.

## A new version of the data

It covers Unicode, CLDR, the time zones and the calendars.

1. The version is chosen in a dated decision, with its source and the files' SHA-256.
2. The home moves its pin and regenerates. For Unicode that is Broiler.Unicode; for the rest it is [`data/`](../data/) here.
3. The vectors that depend on the data move in a new corpus revision.
4. The packages are released.
5. Each engine moves its own pin and tables in one change of its own. The rules that compare its tables with the generator's output byte for byte refuse half a move.

## A defect

1. It goes to the library's home, whichever engine showed it. An engine may add a failing vector; it does not fix a copy, since it has none.
2. The home adds the vector, sees it fail, then fixes the code and runs its rules and the Native AOT probe.
3. After the release each engine moves its pin.

An engine that cannot wait may go back to the earlier version. It may not fork the library or copy the algorithm. A workaround in an adapter needs a dated entry that names the defect
and the release that ends it. Behaviour only one engine needs becomes a parameter of the shared operation, or stays in that engine's adapter.

## Security

**A vulnerability is reported privately through GitHub**, in any of the four repositories, as each one's `SECURITY.md` says ([this one's](../../SECURITY.md)). The owner decided so on 2026-12-27.

1. The report goes to the library's home, whichever repository received it. The fix follows the steps of "A defect" above, in the private advisory until it is published.
2. A fix to a library both engines ship is released in both together, and the advisory names every affected package.

The libraries read untrusted text. So work that grows with the input is charged to the caller's meter, recursion is bounded, and a crash found by fuzzing becomes a vector.

## A process that hosts both engines

NuGet resolves one version of each shared package for the whole process. Each engine declares the lowest version it accepts, and pins the exact one it was tested with: Broiler.VM by version and hash in its
allow-list (rule I1), Broiler.JS by version in `Directory.Packages.props`, and the shared libraries it builds itself. When a shared major version or a data version moves, both engines move in releases made together.

## A new area

An area joins through the programme's extraction gate (Broiler.VM's `docs/javascript-shared-libraries/roadmap.md`, section 5): two implementations in merged code; a table of every
difference between them; a contract that names no engine; no reference between the engines; the deployment boundaries kept; a list of what each engine deletes; and the owners'
acceptance. Its vectors come before its code. A refusal is recorded, and each copy that stays points to that record.
