# Dated correction 1 to the 125a dated text (design-3a-amendment-2026-12-14-125a.md, 1b5d3f24)

Written 2026-12-14T21:21:03Z by the v13 fix 8 closer (SJL-15.5 B-1
redo, B1_STAGE=RB-6), between runs (gated.txt "none 2026-12-14T20:24:29Z"), before any retake of commit 3a's steps. A new
file beside the text it corrects. It is not edited after its listing.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute.

**Why a separate file.** The corrected text, `rb6a/design-3a-amendment-2026-12-14-125a.md`
(`1b5d3f24b495b3e87b53dbfc65b94c930ee21c0be3d4cd331e7e6fa1724d45ae`), is cont-listed (batch 2026-12-14T21:05:10Z). It is
also pinned by `mk-admit-v13.py` (`DATED_125A`) in the v13 list 4fc1838b. It stays as written. This file changes no
admit-v13.tsv row, no answer, no direction, no allow row and no reference row. Its findings come from the review of v13
fix 8 (records lens R-1, R-4, R-5, R-6; mechanism lens M-2). Outcomes are in `v13-fix8-report.md`, section 12.

## 1. Section 4, lines 113-117 (commit scope): the fixer's reading, not 125a's words

Lines 113-117 say:
- the text "reads no commit id";
- an admit-v13.tsv row is read against the reference at every commit's step d;
- nothing is retaken at commits 1, 1a and 2;
- from 3a on, a later commit that leaves these outputs as they are reads them as admitted against the reference.

These sentences correctly describe what the mechanism does:
- `check-step-v13.py`'s `admitted()` reads no commit id;
- against the previous commit, `prev_judge` also needs an allow-file row (98a);
- self-test 26g shows both sides.

They are, however, the v13 fix 8 fixer's reading of the mechanism's consequence. They are **not part of 125a's
decision**. 125a (records L1070) speaks only of commit 3a:
- the 29 moves of commit 3a are admitted at their observed outputs;
- the steps are retaken on o3a-r4 in a new commit folder with the 31-row allow file.

125a says nothing about commits before 3a or after it. Two points are left for the session to rule (report section 12):
- **Later commits (3b and on).** The 29 rows stay in effect there: a commit that leaves these outputs unchanged reads them
  as admitted against the reference.
- **A `--prev-is-ref` reading** (commit 1's form). The rows alone would admit the 29 moves. This is moot while commits 1,
  1a and 2 stay made and are not retaken.

Until the session rules, read lines 113-117 as a description of the mechanism, not as something 125a decided.

## 2. Section 3 (3a-24 and 3a-37): no route named for a drift after the retake

Section 3 sends a drift of either output to the owner as Q-155-85 "at the retake", as 125a says. The rows are exact at
3a's outputs, so a drift of 3a-24 or 3a-37 at 3b or any later commit also stops the step, on both sides. That is a safe
failure, but this text names no route for it. The route is for the session to record (report section 12). This text
does not decide it.

## 3. Section 1: direction labels and the 3a-44 note

All directions stand: 23 toward, and 6 away (3a-15, 3a-18, 3a-24, 3a-25, 3a-27, 3a-37), matching design-3a 5.2
(`rb2b/design-3a.md` 1777c696) row by row. Only some wording in the "direction; source" column is the fixer's own:
- **3a-15, 3a-25 and 3a-27** (lines 39, 44 and 45). The labels "RS2 escape (residual, 77a)", "program-scope walk
  (residual, 77a)" and "program-scope walk tail (residual, 77a)" are the fixer's summaries. design-3a 5.2's own cell reads
  only "**away** (residual)" for each (L850, L856, L858). design-3a L779 names the shape "Program-scope walk", citing 77a.
- **3a-44** (lines 62-63). The note says 5.2 guessed `undefined|function` for commit 2, and that commit 2 printed
  `undefined|undefined`. That correction was already recorded by 117a's text (`rb6a/design-3a-amendment-2026-12-14-117a.md`
  L74, L98 and L500), which the note does not cite. The admitted answers are unchanged.

## 4. Line count

The text has 135 newline-terminated lines (`wc -l`; the file ends `bf` and a newline). The fixer's report and action log
said 136, and both are corrected.

## 5. The header line of admit-v13.tsv

`admit-v13.tsv` (d38bb7a8) L1 says the table was written "from Broiler.JS 18345e2b ... each source at its logged
SHA-256". That holds for every row before L2304. Rows L2304-L2332 come from this text's section 2 block (lines 70-98) at
its pinned sum, `mk-admit-v13.py` `DATED_125A` = 1b5d3f24, which is not in Broiler.JS. The header line does not cover them.
Each of those rows names its own source in its last column. The list is not changed for this; a later mk-admit change can
name the second source in the header.
