# SJL-15.5 B-1 redo: a second dated note to the design-2 amendment of 2026-12-14 (113a, 114a, 115a)

## 0. What this text is [S]

- **Written 2026-12-14 (UTC, about 07:15Z)** by RB-5-2a3's review fixer (B1_STAGE=RB-5). It was written **after** the three
  read-only reviews of RB-5-2a3 (amendment against the answers, code, procedure and records), after c2-compile-2 and
  c2-dev2 had run, and after the stage's close backup 151a9cb6.
- It **does not edit** `s155/rb2a/design-2-amendment-2026-12-14-113a.md` (sha256
  9d99fb8f7cc7d3a0f503192c815b24077f1b44f3a8a4534ccd0d4d5b27f3bea6) or `s155/rb2a/design-2.md` (047d7d8d). Both are
  hashed dated texts. Where this note corrects a reference, the amendment is read with the correction. Anything else
  here is a reading or a point for the session. **It decides nothing.** The items marked [S-open] wait for the
  session's ruling. Until then the amendment's own text stands, as the implementer's reading.
- **Nothing built changes.** o2r `5999dca4912f16ff1699e121a04c36545a2f4c4d` (tree 0081301c, o2r.diff b8f815e3) is
  kept. No mk-tree, compile, development or gated check follows from this note.
- Line numbers: amendment lines are 9d99fb8f's. Code lines are o2r's (`s155/b1/c2/src`), unless marked.

## 1. A reference corrected (amendment finding 1; checked, holds)

- **5.3, L272-273:** "if they differ from the predictions above, the stage stops (section 8)". Read **"(section 9)"**.
  Section 8 (L312) is the "Unexpected await" line. The devcmp stop rule is section 9 (L320-334). c2-dev2 was read
  under section 9 as written: line 21 of the stage log and `b1/dev/c2-dev2-devcmp.txt`.

## 2. 3.2's correction of the brief's premise: C-I's private names [S-open] (code finding 1, procedure finding 4; checked, holds)

- **The fact.** The brief said eval code's own compile must be unchanged, "its lists are non-null already". That is
  false for one list. JSGlobal.cs (o2r, unchanged since 153e42e8) L145 calls `context.PushDirectEvalCompilation()`.
  Its `privateNamesInScope` defaults to null (JSContext.cs L942-946). `DirectEvalPrivateNamesInScope` (L1046) reads
  the top of that stack. So the indirect eval's own compile (C-I) sent the library a null list of visible private
  names at o2. At o2r, FastCompiler.cs L181 makes it the empty list.
- **The outcome does not move** [code; run for the dev inputs]. Amendment 3.2 L127-134 gives the reason. The code
  reviewer reached the same result: the library reads the list only at DW L281 (whether EA0009 applies) and DW L1482
  (the root PrivateScope). The only difference left is EA0009 at C-I. C-I compiles the same `text` that
  ValidateIndirectEval (o2r L621-623) has already parsed against the same empty list, under 113a (JSGlobal.cs L132,
  then L149). c2-dev2's devcmp moved nothing outside T112, T113, T114 and T117.
- **For the session.** It is to rule whether 114a's words ("private names default to the empty list ... when the
  running eval gives none") cover C-I's own compile taking the empty list. Session item SI-1 in the stage log carries
  this. If the session does not read 114a that way, owner question Q-155-73 is drafted for it (stage log and report
  section 12). Until the ruling, 3.2 L124-126 is the implementer's reading and not a session decision.

## 3. Section 10, the commit message [S-open] (amendment finding 2; checked, holds)

- No answer, ruling or brief item names section 10's change to design-2 2.6's message: not 113a, 114a, 115a, (xlii),
  (xliii), or the brief's items (a)-(g). It follows from them:
  - 115a made the old parenthesis untrue ("no outcome moves ... but the duplicate-parameter check's").
  - S-1(a) made "copied once per compile" true.
- One clause of the new paragraph 3 (L348-350) describes no change at commit 2: "Indirect eval code ... take[s] the
  empty list ... of the caller's records". Indirect eval code's own records have been `Array.Empty` since commit 1
  (V046; JSContext.cs L2790, `CompileForEvaluate`). That clause is new at commit 2 only for the compiles eval code
  starts as it runs.
- The message is not remade here. A remake would cost a new object, a compile check and the last development check,
  for text only. The session accepts section 10 as a consequence of 115a and S-1(a), or rejects it. Session item SI-2
  carries this.

## 4. Comment and message wording (code findings 2 and 3; checked, both hold) [S-open]

- **FastCompiler.cs L174-180 (114a's comment) and message paragraph 3** say that "the library refuses there ... a var
  a caller's record binds (EA0007)". Two parts of that are loose:
  - **Where EA0007 fires.** A RUN compile's own records are empty, so DW L1372 has nothing to check its vars against.
    EA0007 fires one level down, at the validating parse of a direct eval written in RUN-compiled code: that call's
    chain is now non-null (DW, the `inherited` branch). Amendment 3.3 L146-149 says so correctly.
  - **What the default reaches.** The eval flag is held over the whole run. So the default reaches every compile made
    while eval code runs, including a tiering recompile (3.3 L184-187), not only the compiles that code starts.
  - **Possible wording, comment and message text only:** "so that a direct eval in such code receives a described
    chain and the library refuses there a var that a caller's record binds (EA0007)", and "every compile made while
    eval code runs". No behaviour changes.
- **DirectEvalSupport.cs L159-162** says the re-parse's list is "the same list" as the model's answer. That text stood
  at 153e42e8 L159-161 and was not introduced by commit 2. The lists are equivalent, not the same:
  - For sloppy outer eval code, the model's chain puts an empty record of the outer program's lexical names in front
    of the outer's records (DW, the `ScopeKind.Script when ... EvalCode, IsStrict: false` case).
  - For strict outer eval code, the model's chain does not inherit the outer's records.
- **Disposition proposed (not decided).** Both are text only. Leave them for commit 3's design or a later cleanup:
  S-3/S-4 pattern for the second, S-2's rewording for the first. Remaking for them would spend a compile check and
  the last development check (Q-155-39) before RB-5-2b, with no behaviour to check. Session item SI-3.

## 5. 3.3's readings, for the session [S-open] (amendment findings 3 and 4; checked, both hold)

- **L181-182, the code cache's goal mix.** The text says it "stays a residual with M4 for commit 3's design".
  (xliii)(2) asks for the further M1 reaches only "as recorded readings", and 114a assigns only M4 to commit 3. So read
  L181-182 as a recorded reading, until the session confirms the goal mix goes to commit 3's design next to M4.
  Session item SI-4.
- **L150-153, M2's top-level form.** In an evalScript RUN program, `let x; eval("var x")` with no block moves from the
  run-time EA0006 refusal (1a, o2) to EA0007 at the inner call's validating parse (o2r) [inference]. It is refused at
  every commit, and only the message may move. No tar file calls `$262.evalScript` inside eval text (scan m1-m2 2.3),
  so no gated input reaches it.
  - 114a names only M2's block form. The reviewer reads this case as part of 114a's "M2 as the library's EA0007",
    message only and not reached. The session may record that reading. Session item SI-5.

## 6. A scan figure (amendment finding 5; checked, holds)

- `s155/b1/c2/scan-114a/m1-m2-114a.md` 2.1 has "117 raw (90 stripped) are in `language/expressions/dynamic-import`".
  Read **"117 raw (83 stripped)"**. The fixer re-ran the scan read-only over the scan's own extraction, with its S2
  pattern and strip, and got: 179 raw, 135 stripped, 117 raw and 83 stripped in dynamic-import. The amendment does not
  cite this figure, and no result depends on it.

## 7. The design check before mk-tree (procedure finding 3; checked)

- `b1/c2/design-check-o2r.txt` (c422df2e) was written at 06:40:06Z. That is 17 s before the amendment's final bytes
  (06:40:23Z), and the check names no sum for the amendment.
- The fixer read the check line by line against 9d99fb8f. The reading is in
  `s155/b1/c2/design-check-o2r-read-against-9d99fb8f-2026-12-14.txt`: every line holds, and no difference was found.
- The order of events is still the session's to record. Session item SI-6 in the stage log carries it.
