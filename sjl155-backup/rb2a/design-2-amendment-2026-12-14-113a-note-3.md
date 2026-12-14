# SJL-15.5 B-1 redo: a third dated note to the design-2 amendment of 2026-12-14, under the owner's answer 116a

## 0. What this text is [S]

- **Written 2026-12-14 (UTC, about 08:16Z)** at stage RB-5-2c (B1_STAGE=RB-5), **after** RB-5-2b's runs c2-a (rc 0)
  and c2-b (rc 10, two STOPs: `s155/b1/c2/b/check-stops.tsv`, sha256 480576f9) were seen, and after the owner's answer
  116a to Q-155-73. It is written **before** the first launch of commit 2's retake in `s155/b1/c2r` (labels
  `c2r-<step>`), and is hashed and listed in the cont list before that launch.
- It **does not edit** `s155/rb2a/design-2.md` (sha256 047d7d8d3a241f3700f0add0e4acbdff1ce0c0b1be764d2af7bffb6771feb30b),
  `s155/rb2a/design-2-amendment-2026-12-14-113a.md` (9d99fb8f7cc7d3a0f503192c815b24077f1b44f3a8a4534ccd0d4d5b27f3bea6)
  or its note-2 `s155/rb2a/design-2-amendment-2026-12-14-113a-note-2.md` (7a4f51962246cdffa06fc93e3893cf83b772b00fc7bdc925e449ff56ca155d67).
  All three are hashed dated texts.
- It does **one thing only**: it closes design-2 4.1's open step-b note ("if it gives a previous-commit row for them,
  that row's key and answers are copied into the file with the same design reference [open: the key form is v13's]")
  with the two rows 116a names (section 2). Nothing else in design-2, the amendment or note-2 changes. No code, v13,
  candidate, compile check or development check follows from it.

## 1. The owner's answer 116a, verbatim

The line below is copied byte for byte from `sjl-rest2/common-rules-1118-reconstructed.md` line 1031.

- Q-155-73 asked (2026-12-14T08:04:24Z). Answer 116a: "Add 2 rows, retake (Recommended)" - a dated note (a third note to design-2's amendment of 2026-12-14) closes design-2 4.1's open step-b note with two rows, key b|unclassified|K|J000072|sloppy and b|unclassified|K|J001979|sloppy, previous commit 1a's answer in part C's two-field form (b1/c1a/a/rows.tsv L141, L3933 via b1/c1a/a/parse-corpus-c.tsv.gz; checked equal to b1/c2/b/check-stops.tsv's prev column), now 'accepted -', design reference design-2 4.1 step b; 50a; 59a; each admitted against the reference (admit-v13.tsv 2135, 2137); commit 2's allow file written anew with eleven rows at a new path in a new commit folder b1/c2r with its own commit-id.txt, listed before the first launch; the seven steps retaken on o2r 5999dca4 (labels c2r-<step>); b1/c2/a and b1/c2/b kept as records; no code or v13 change; no compile or development check spent. Not taken: "Change v13, then retake"; "Hold commit 2".

## 2. The two step-b rows (design-2 4.1, step b; closes its open note)

Step b's comparison against the previous commit reads part C's classifier rows (`check-step-v13.py`, the part C block:
key `b|unclassified|<entry>|<id>|<variant>`, answers in classify_c's two-field form, outcome SPACE error type). For the
two K moves of design-2 4 step a (J000072, J001979, sloppy), part C's run against commit 1a's step-a parse corpus gives
one row each. Their key and answers, with the design reference, are these two allow-file rows (five TAB-separated
fields: step, key, previous answer at commit 1a, answer at commit 2, design reference):

```text
b	b|unclassified|K|J000072|sloppy	refused Broiler.JavaScript.Runtime.JSException:SyntaxError	accepted -	design-2 4.1 step b; 50a; 59a (116a)
b	b|unclassified|K|J001979|sloppy	refused Broiler.JavaScript.Runtime.JSException:SyntaxError	accepted -	design-2 4.1 step b; 50a; 59a (116a)
```

- **Previous (commit 1a):** `refused Broiler.JavaScript.Runtime.JSException:SyntaxError`, the first two fields of
  `s155/b1/c1a/a/rows.tsv` L141 and L3933, as part C reads them from `s155/b1/c1a/a/parse-corpus-c.tsv.gz`
  (K rows `J000072 sloppy` and `J001979 sloppy`: `refused`, `Broiler.JavaScript.Runtime.JSException:SyntaxError`);
  equal byte for byte to the prev column of `s155/b1/c2/b/check-stops.tsv` (480576f9).
- **Now (commit 2):** `accepted -`, equal to that file's now column.
- **Against the reference:** each admitted by `s155/v13/scripts/admit-v13.tsv` rows 2135 and 2137 (50a; 59a).
- **Design reference:** `design-2 4.1 step b; 50a; 59a (116a)`.

Commit 2's allow file is therefore eleven rows: the nine of `s155/b1/c2/allow-prev.txt` (748a710d; design-2 4.1's five
and the amendment's 5.3 four), byte for byte, then these two. Under 116a it is written anew at
`s155/b1/c2r/allow-prev.txt`, beside that folder's own `commit-id.txt`, and listed before c2r's first launch.
`s155/b1/c2/a` and `s155/b1/c2/b` stay as records.
