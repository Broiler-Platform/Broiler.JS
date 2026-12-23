# The edits of the controls of parts E and H

The rule describes both controls and gives no edit. These are the edits, written before any judged run (2026-12-23). Each is applied to a
scratch copy of the after commit by `git apply`, and taken back after its run. [`../judged-runs.md`](../judged-runs.md) says when.

| File | What it does | What the run has to report |
|---|---|---|
| `part-e.patch` | Turns round the expected value of `semantics/named-evaluation/ne1/0001`, from `"f"` to `"g"`, as this bundle's earlier vector runs did | That vector, as a difference nothing classifies |
| `part-h.patch` | The compiler throws an `InvalidOperationException` where it reads that a function is a generator, a fact of the model | Findings |

Part I's controls are its script's own (`tools/part-i/search.py --control`), and part C's are `compare_parse_corpus.py control`'s.
