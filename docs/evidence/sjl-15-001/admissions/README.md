# The admission texts of commits 3a, 3b and 3e

Commits 3a to 3g of SJL-15.5 were gated by seven steps, one of which held 82 snippets to the answers of the commit before. Where a
commit moved an answer, the owner admitted it by row, and a dated text recorded the rows. The bundle's README said that the texts
would be filed at a later records commit. They are filed here on 2026-12-23, with commit 11, byte for byte as they stand on the branch
`claude/busy-lamport-m3yprr-sjl155-backup`. The paths they name are of the machine they were written on, which is gone.

| Text | What it admits | SHA-256 |
|---|---|---|
| [`commit-3a-answer-125a-2026-12-14.md`](commit-3a-answer-125a-2026-12-14.md) | 3a: 29 snippets, 23 toward the specification's answer and 6 away | `1b5d3f24b495b3e87b53dbfc65b94c930ee21c0be3d4cd331e7e6fa1724d45ae` |
| [`commit-3a-answer-125a-2026-12-14-correction-1.md`](commit-3a-answer-125a-2026-12-14-correction-1.md) | A correction of the text above | `03eacc6c94b7964c05aa530e64ad1c1cd508293d7eda3c70b47341ef54b499b9` |
| [`commit-3b-answer-129a-2026-12-15.md`](commit-3b-answer-129a-2026-12-15.md) | 3b: 4 snippets, 1 of them (3b-17) away | `bae9fbbd0b889c9a4f82e96a671f511b14cde4dc200293769d56459cd723ca18` |
| [`commit-3e-answers-140a-141a-2026-12-16.md`](commit-3e-answers-140a-141a-2026-12-16.md) | 3e: 6 snippets, all toward | `7a6378fd4e97b839504ccc636c8de725f0be7b3e4db1f50b28407bbc0fa1564c` |

**The 7 answers admitted as wrong, on 2026-12-23**, run on commit 10e in the script host as they were then:

| Snippet | Now |
|---|---|
| 3a-18, 3a-25, 3a-27, 3b-17 | Right |
| 3a-15 | Wrong still at commit 10e, right from commit 11a |
| 3a-24, 3a-37 | End in a stack error, as they do in node 22 |

The snippets are tests from commit 11c, `Broiler.JS/Broiler.JavaScript.Integration.Tests/EvalSnippets/`, but for 3a-24 and 3a-37, whose
answer depends on the stack.
