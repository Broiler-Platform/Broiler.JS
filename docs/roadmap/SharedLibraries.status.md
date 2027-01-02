# Shared JavaScript libraries — status and evidence

The state of Broiler.JS's half of the shared JavaScript libraries programme. What is left to do is in
[`SharedLibraries.md`](SharedLibraries.md). The programme's ledger over all four repositories is
`Broiler.VM/docs/javascript-shared-libraries/status.md`. Neither record advances the other.

**Condensed 2026-12-18.** The earlier text, with a dated history in every row, is this file at commit `a7367d0e`. The
bundles' raw run output was pruned the same day; [the evidence index](../evidence/README.md) says how to read it.

## State

**Nothing is accepted.** One person holds every role the programme names, so nothing can be confirmed independently.
"Met" means met on the retained bundle. "Weaker evidence" means the rule was revised after its runs were seen.

| Item | Clauses of this repository | Next |
|---|---|---|
| **SJL-0**, records and baselines | 8 to 11 met. Bundle [`sjl-0-001`](../evidence/sjl-0-001/README.md) | Nothing |
| **SJL-1**, conformance vectors | 1 to 3 and half of 6 met. [`sjl-1-001`](../evidence/sjl-1-001/README.md) | Nothing |
| **SJL-2**, the shared folder | 7 to 10 met. [`sjl-2-001`](../evidence/sjl-2-001/README.md) | Nothing |
| **SJL-3**, number conversion | 1 to 7 and half of 14 met; clause 7's measurement was read met on the lane. [`sjl-3-001`](../evidence/sjl-3-001/README.md) | Nothing. Broiler.VM's clause 13 is withdrawn |
| **SJL-4**, numerics | 1 to 7 met, clause 5 on weaker evidence. [`sjl-4-001`](../evidence/sjl-4-001/README.md) | Nothing. Broiler.VM's clause 9 is withdrawn |
| **SJL-5**, text | 1 to 5 met. [`sjl-5-001`](../evidence/sjl-5-001/README.md) | Nothing |
| **SJL-6**, Date | 1 to 5 met. [`sjl-6-001`](../evidence/sjl-6-001/README.md) | Nothing |
| **SJL-7**, Unicode | 5 to 8 met. Part B, the measurement, is void and not taken again. [`sjl-7-001`](../evidence/sjl-7-001/README.md) | Nothing |
| **SJL-8**, time zones and calendars | 1 to 11 met. [`sjl-8-001`](../evidence/sjl-8-001/README.md) | Nothing |
| **SJL-9**, locale data and Intl | 1 to 10 read met, 7 and 9 on weaker evidence. [`sjl-9-001`](../evidence/sjl-9-001/README.md) | Nothing |
| **SJL-10**, Temporal | All met. [`sjl-10-001`](../evidence/sjl-10-001/README.md) | Nothing |
| **SJL-11**, regular expressions | **4 to 7 read met** (2026-12-27, confirmed by the owner). The cut-over is merged as `b2b226cd`; parts A, D and E met, part C met on weaker evidence, part B dropped. [`sjl-11-001`](../evidence/sjl-11-001/README.md) | Nothing |
| **SJL-12**, the frontend contract | 1 to 3 met, and half of 7 and 8. [`sjl-12-001`](../evidence/sjl-12-001/README.md) | Nothing |
| **SJL-13**, the shared syntax library | 1 to 3 met, clause 3 on weaker evidence. [`sjl-13-001`](../evidence/sjl-13-001/README.md) | Nothing |
| **SJL-14**, this engine's syntax | **1 to 5 read met** (2026-12-27, confirmed by the owner), 2 and 3 on weaker evidence; **6 is withdrawn** (2026-12-27), never met. The cut-over is merged as `83a9bd82`; parts A, D, J and K met on weaker evidence, E to H met, **C not met, which is no clause, and I never taken**. [`sjl-14-001`](../evidence/sjl-14-001/README.md) | Nothing |
| **SJL-15**, static semantics | **1 to 3, 10 and 11 read met** (2026-12-24, confirmed by the owner), 10 and 11 on weaker evidence. The model is done: part B met at each model commit, parts F and G at `159fd811`. The cut-over is done, commits 1 to 11, and parts A, C, D, E, H and I read met at `2e1c8ea9`. [`sjl-15-001`](../evidence/sjl-15-001/README.md) | Nothing. Part J is dropped |
| **SJL-17**, collation | 1 to 5 read met. [`sjl-17-001`](../evidence/sjl-17-001/README.md) | Nothing |
| **SJL-16**, close-out | This repository's part is done (2026-12-27): the plan pair is in its final state, the maintenance guide is filed, and the reference arms are retired. Broiler.VM's bundle `sjl-16-001` holds the sweep | Nothing |

The engine's packages depend on the shared stream's `0.1.0-preview.19`. The submodule stays at the commit of `0.1.0-preview.18`, with the
conformance corpus at revision 50: revision 51 holds this engine's former readings of `date/web-text/0004`, `0021` and `0022`, which a new
revision has to change before the submodule moves.

## Decision records

Every decision of the programme was taken on 2026-10-11. This repository records them here:

| Decision | Recorded in |
|---|---|
| SJL-D-1 to SJL-D-6, SJL-D-9, SJL-D-14, SJL-D-16 to SJL-D-18, SJL-D-23 | [`SharedLibraries.md`](SharedLibraries.md), "The decisions this plan carries" |
| SJL-D-10, SJL-D-15, SJL-D-19 to SJL-D-22, SJL-D-24 | [`SharedLibraries.md`](SharedLibraries.md), "Area verdicts" |
| SJL-D-11, SJL-D-12 | [`SharedLibraries.md`](SharedLibraries.md), "The frontend contract (SJL-12)" |
| SJL-D-3's publishing rules | [`docs/publishing.md`](../publishing.md) |
| SJL-D-25's public types | [`docs/public-api.md`](../public-api.md), under each area's "Public API changes" |
