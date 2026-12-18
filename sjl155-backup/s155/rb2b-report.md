######## design
I've written the 3a design, the session response draft and their supporting files. It is all paper work: nothing was built, no dotnet or gated step ran, and neither repository was changed. A few things need your attention before RB-4, mainly owner point #2 and a likely problem in RB-1b's probe set (both below).

**How the design works**
- **Route and rows:** it follows 74a's route. It implements RS2's dynamic answers for sloppy direct eval and for a block function named `arguments`, the arrow part of FF5 (V015 and vector `ff5/0004`, already listed moves), and AB1 for the `arguments` alias only (53b's test, 59b's walk). RS1's `GetVariable` half, RS2's `with` part and RS3 stay with 3b. NE1 is not taken.
- **Mechanisms (all inside the compiler folder):**
  - a typed walk with an exhaustiveness guard;
  - offset maps that keep only dynamic answers and throw on a collision;
  - eval shadows decided by the model;
  - "rule (b)": an arrow's direct eval declares into the arrow's own frame;
  - a forwarding `arguments` binding per holder, registered on its frame;
  - 77a's tail-call hold for holders where the model says a direct eval or `with` stands within.
- **Residual table:** every recorded name is listed. Four shapes are re-written from 77a's words: the escaping closure, the program-scope walk in both forms, and the X3-K tail form. R-3 (d)/(e), X3-K's non-tail form, X3-N, F5 and X4 are marked lost; F9-R is retired.

**Snippets** (`snippets-3a/`): 32 in total — y04 byte-exact from transcript L1024 (text sha256 `844df8c1…`), seven diagnostics re-written from their descriptions, plus K14, FF5, control, residual and walk shapes.
- Against commit 2: 12 move toward the edition, 4 move away (the residuals), 16 are unmoved.
- node v22 departs from the edition on 9 of them; the edition column comes from tracing the clauses, with node's answer beside it.
- `MANIFEST.sha256` covers the 32 `.js` files only, in the form v13 reads. `SHA256SUMS` also covers the two expected-answer files.

**Predictions:**

| Step | Against commit 2 |
|---|---|
| a, b, c | No move (the timing test falls under 90a). |
| d | V015 `2→1` and `ff5/0004` (both on the list), plus the 16 snippet moves. |
| e-eval | 660/34, equal. The scan reaches 15 of 347 files. |
| e-annexb | 1999/99/4, equal. The only file reached is `block-decl-func-skip-arguments.js`, which fails at the base and still fails at 3a. |
| e-class | 5144/747/33, equal. Nothing is reached. |

**Allow file:** the draft has two rows already admitted by the list. The 16 snippet rows can only be filed if you admit them (owner point #1). Their previous answers must be copied from commit 2's actual step d before the file is frozen.

**B-1 probes:** I propose nine controls (`b1probes-3a/`). Two of them carry only medium confidence that commit 2 matches node.

**Owner points** (drafted, nothing asked), labelled `Q-155-57+ (RB-2b, provisional number)`:
- **#1:** how to read the 16 designed moves at step d. Recommended: admit all of them by row before 3a, as 79a did.
- **#2:** whether y04's surviving text may run at step d as a snippet. 94a makes every snippet run there, while 89a and 95a keep window-1 text out. This one has to be answered before RB-4, because it decides what gets hashed.
- **#3:** whether the redo's 3a fixes any residual — the escape fix, the engine fix outside the compiler folder, or both. Recommended: neither, as 77a decided.

**Findings for other stages:**
- **Correction to facts-3a:** commit 2's y04 answer equals node's because the base's bridge hoists a `var arguments` into such arrows, just as V8 does. It is not only a V8 deviation, as facts-3a §5.3 read it.
- **RB-1b's probes:**
  - `blockargs-arrow-non-simple-after` will probably throw at the reference and at commits 1–2. That is a DIFF that stops commit 1's step d under 99a. This is my paper reading at medium confidence.
  - RB-1b's two held probes would differ from their expected answers at the reference and match only at 3a.
- **rb2a sums out of date:** `rb2a/design-2.md` and `design-1-1c.md` no longer match `rb2a/MANIFEST.sha256`, because RB-1b updated them afterwards. I read the updated texts.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/`:

| File | sha256 |
|---|---|
| `design-3a.md` (707 lines) | `be6fbc567600216ea062b814c2d9d9461a2b8b1295a78e82e8803a7024657bf7` |
| `SESSION-RESPONSE-rb2b-draft.md` (208 lines) | `d859d4e7d2b825d6b85f1117eed5e5246627f2faa9d842de17b08b3ab41f3dc6` |
| `snippets-3a/SHA256SUMS` | `8faabebe94bb22517f8ac333d93923881c8a3c6e31859b7d33bc675e3f9b1e26` |
| `snippets-3a/MANIFEST.sha256` | `ff94214730a2a98cb5acae13cf5fdd380438aa5852596a98b5b1fffc16c6b86b` |
| `snippets-3a/expected.tsv` | `5c2dd8e6d3cb18c989006e5b37c2830a8d21e169f51e2f8b206e83e3f595b1e6` |
| `snippets-3a/expected-rows.tsv` | `40b8374d1fbbfcecdda51ddb8bb9c82ef86c77964d51fe2719ee5eff2c1efbde` |
| `allow-prev-3a.draft.tsv` | `6fa021b01d63aa01b83dd9c41a9f45ce183916c7bee51d94cb824b0f94e5f079` |
| `b1probes-3a/probes-3a.js` | `438ba2c9277bbb6d59de9aeb8387a87dc3d720482169b5f51b8de57d13219b0c` |
| `b1probes-3a/expected-3a.tsv` | `ee4165051ef7f612484e0049afb467e781bdcd2bdd52e25e7c4ce056567bcce4` |
| `b1probes-3a/manifest-3a.tsv` | `0d17e4602e9864630288fe4663d056b523fd4c9ce4157e61e0cf8ffd0311ba9e` |

The scan scripts, node answers and generators are in `work/design3a/`, and their sums are in the session response's last section. No file I wrote holds a model identifier or an email address. The commit message draft carries the trailer placeholder in place of the trailer lines.

######## fixed
1. All 29 findings are dealt with: 28 fixed, 1 recorded (DS-11). Section 12 of `design-3a.md` lists each finding and its outcome. All of this is paper work: nothing was built, no dotnet or gated step ran, and neither repository was changed.
2. Two choices to confirm: owner point #1 now recommends a different option, and the y04 snippets are hashed in a separate conditional manifest.
3. The fixes added two new design residuals with no record behind them: R-3a-1 (`3a-18`) and R-3a-2 (`3a-37`, and `3a-24` now held by the holder clause alone).

Copies of everything as it was before the fix are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/work/pre-fix/` (`PRE-FIX.sha256`; the design was `be6fbc56…`). I moved the `review-*` folders, unchanged, to `rb2b/work/review-evidence/`, because the design cites their scans.

**Outcomes**

| Finding | Outcome |
|---|---|
| RF-1 (blocking) | Fixed. Owner point #1 is redrafted with 74a's own words and every option's departures quoted. It now recommends "Ask at the stop", which is the rule the records give. 79a is no longer cited as precedent. §7.4, §8 and the allow-file header are renumbered to match. |
| RF-2 / P-7 (blocking) | Fixed. Owner point #2 quotes the 89a dated text in full, names `3a-01` to `3a-08`, and says what each option does to them. Those eight snippets are now conditional and hashed separately in `snippets-3a/MANIFEST-y04-conditional.sha256`. `MANIFEST.sha256` holds the other 30. |
| RF-3 | Fixed. K1 is quoted verbatim. 3a moves K1's non-simple-arrow `arguments` form, and that move is recorded under K1 and K14. |
| RF-4 | Fixed. X3-K's tail form stays [LOST]. The re-derived shapes are labelled [S] as R-3a-1 to R-3a-3 wherever they appear. |
| RF-5 | Fixed. F-3 is withdrawn. RB-1b's fixer rewrote the rb2a designs again at 11:32Z; the design notes this, and I diffed them: nothing changes 3a. |
| RF-6 to RF-8 | Fixed. The step-e counts are now tagged [RECORDED]. The 59b quote and the dev8 comment are corrected. |
| DS-1 (blocking) | Fixed. An arrow's Dynamic `arguments` now goes to the eval shadow before the base's own routes. At program scope there is no outer binding, so the base's run-time lookup stays and nothing moves there. |
| DS-2 (blocking) | Fixed. A holder has exactly one `arguments` binding. New snippet `3a-33`. |
| DS-3 to DS-8 | Fixed. The cell is now made after the parameters, in the body scope (`3a-34`). Rule (b) now uses the arrow's own facts (`3a-35`). M5's predicate is now "holders, or arrows with a direct eval in their own body" (`3a-36`). Each entry's reason is derived from the public API. The strict test comes first. A null alias makes no holder (`3a-38`). |
| DS-9, DS-10 | Fixed. #3 option 2 is labelled [S]. The rethrow is now `Catch(p, Throw(p, typeof(JSValue)))`. |
| DS-11 | Recorded, not fixed. R-3a-3 is a known difference with no snippet: the compiler has no binding to forward to at program scope, and making one needs a runtime change outside the compiler folder. |
| P-1 (blocking) | Fixed. RB-1b's `s12-blockargs` is added as a predicted toward move, with a conditional allow row. |
| P-2 (blocking) | Fixed. `3a-32` is now a toward move (`2:2` → `2:1`). `3a-18` is now away (`3:number` → `ReferenceError:undefined`), as new residual R-3a-1. |
| P-3 to P-6 | Fixed. `3a-26`'s call is no longer in tail position. M5 is narrowed and `ff5/0006` is unmoved. §7.1 gets the step-a reach; I re-ran the review's scan to name all 7 rows. §7.5 gets the 120 e-eval files. |
| P-8 to P-10 | Fixed. 4 probes proposed and 5 held (`b1probes-3a/held-3a/`). F-2 is now high confidence with code cites. The vector list and the node-versus-edition counts are corrected. |

**New totals**
- **Snippets:** 38 against commit 2: 15 toward, 6 away, 17 unmoved. Node v22 departs from the edition on 10, and the edition sets no answer on 2 more.
- **Step-d moves:** 22, including `s12-blockargs`.
- **Allow draft:** 24 rows. Two are admitted by the hashed list. The other 22 apply only if the owner admits them under #1, and 7 of those also need #2.

**Sums** (`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/MANIFEST.sha256`, everything except `work/`; all lines check OK)

| File | sha256 |
|---|---|
| `MANIFEST.sha256` | `9b3ad2acd65b5edc4550f56733d99ffe53cbe3fdfc1c5fbe816087f78fe8f8f7` |
| `design-3a.md` (1000 lines) | `a9755937856f162c2564e44d31c4c9d861a4c0531e3a5a3366b530aed9781527` |
| `SESSION-RESPONSE-rb2b-draft.md` | `d76215000fd8fc2b803587b5064a70724ad9b0de12c9f1bfb815174f4e59bb79` |
| `allow-prev-3a.draft.tsv` | `5d6f0f4d2f9cf6989d9d5dbf610e2a30d3425c046b2424ce37b2adbac5e5e472` |
| `snippets-3a/MANIFEST.sha256` | `4e80b098efaec8f9d07caed8b110c7dcc65a709ed1e2f97dd0a100ee68b9db72` |
| `snippets-3a/MANIFEST-y04-conditional.sha256` | `64340a1d7ce6500a8ce5cf5fff611a312f7cc2c18c31bdd91cbc2645f92d18c5` |
| `snippets-3a/SHA256SUMS` | `c4cad53495ed9c363907adafffe4d74dfdbd8de45d492c4e101b7e6d5371bbb2` |
| `snippets-3a/expected.tsv` | `81b23c2acbe0efaf102d4c66098698eb575b11f16ad5ab913037188c7cc2d207` |
| `snippets-3a/expected-rows.tsv` | `762011bd20e09758422f63fa9a34b3964824de16bd98232322468776af8dcbd0` |
| `b1probes-3a/probes-3a.js` | `0d5074761b3b82269a2d9ea3059485221eb45c8887e07b1d2df6bf8f4edfd967` |
| `b1probes-3a/expected-3a.tsv` | `d9f64104ab9c06dc5aab3304f9077cfbb8e30b24e7387ea90c73734b1a2fdcdd` |
| `b1probes-3a/manifest-3a.tsv` | `825e3192462b51b76fa6c3d12b82c21bed33771b417ac405f587cc5f36d835be` |

The y04 text is unchanged (sha256 `844df8c1…`). `facts-3a.md` (`30583f5b…`) and `code-map-3a.md` (`b58c84ea…`) are unchanged. The sums for the `work/` scripts are in the session response's last section.

**Owner questions** (all labelled `Q-155-57+ (RB-2b, provisional number)`)
- **#1:** 3a's 22 designed step-d moves. Recommended: "Ask at the stop", the records' rule. The other options are admitting the toward moves only, admitting all, or leaving K14 unmoved, each with its departures quoted. It blocks RB-6.
- **#2:** whether `3a-01` to `3a-08` may run at step d. The options are keeping them as named (recommended; this reverses the dated text's reading and touches 89a's not-taken "Hold for a copy"), re-deriving them (also a re-writing), or development checks only (departs from 94a). It must be answered before RB-4.
- **#3:** whether the redo's 3a fixes any residual. Recommended: no, as 77a. Option 2 is labelled [S], with two candidate mechanisms.

**For the session, outside this stage**
- **RB-1b's set:** RB-1b's probe `blockargs-arrow-non-simple-after` will throw at the reference and at commits 1 to 2 (high confidence, from code). That DIFF would stop commit 1's step d under 99a. The same row of RB-1b's snippet `s12-blockargs` has a wrong D1/D2 expectation at commits 1 and 2. This needs settling with RB-1b before RB-4.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/`:
- `design-3a.md`
- `SESSION-RESPONSE-rb2b-draft.md`
- `MANIFEST.sha256`

######## verify
{
 "ok": false,
 "checks": [
  {
   "name": "MANIFEST -c",
   "result": "rb2b/MANIFEST.sha256: 54 lines, all OK. It lists exactly the files outside work/ (diffed against find). snippets-3a/MANIFEST.sha256 (30), MANIFEST-y04-conditional.sha256 (8) and SHA256SUMS (40) are all OK. All 12 sums the fixer reported match. The 25 sums in the session response's last section and the 44 lines of work/pre-fix/PRE-FIX.sha256 are all OK; the pre-fix design is be6fbc56.",
   "pass": true
  },
  {
   "name": "Snippet expected rows re-run with node v22.23.5",
   "result": "I ran all 38 snippets with my own runner (verify/bin/runone.js: a classic Script via vm.runInThisContext, with print defined). Every output equals the node v22 column of expected-rows.tsv. expected.tsv's predicted values and kinds match expected-rows. Both v13 output sha256 columns recompute for all 38. Directions I recomputed from the predicted, edition and commit-2 columns give 15 toward, 6 away and 17 unmoved. Node departs from the edition on 10 rows (01-05, 07, 08, 11, 13, 33), and the edition sets no answer on 24 and 37. All 9 B-1 probes (4 proposed, 5 held) give their expected answers when wrapped in RB-1b's prelude and epilogue. RB-1b's s12-blockargs reproduces with node, and both of its allow-row sums recompute (3ef0e9f6 with the row as THROWS TypeError, 972912a8 as now).",
   "pass": true
  },
  {
   "name": "Tags byte-exact (sample 25+)",
   "result": "Records quotes: 48 quoted spans were found verbatim in the sources. I checked the ellipsis quotes piece by piece against the records: 74a, 76a, 77a, rules lines 399/402/410/428, 88a, 89a, 94a, 98a, K1 (verbatim), K14, the 89a dated text, and the [RECORDED] e-step counts (facts-3a 9.4 and transcript L1698). One nit: K5's quote drops '(SL:4190-4192)' and the bold without an ellipsis. Code tags: I read about 30 [code] citations at 783e5759 by git show. Accurate examples: SyntaxTree L328; PublicAPI L130-157; SemanticModel L583-597, L612-614, L1139-1144, L1160-1166, L1458/1462/1480; VisitIdentifier L22, L95-96, L336, L355, L395-396, L404-407, L431-434, L483; CreateFunction L18, L331-338, L389-391, L400-403, L418-424, L469-480; VisitCallExpression L148; BridgeScopes L204-205; FastCompiler L684-690, L769-774, L790; VisitBlock L31-49; JSContext L723-729, L1325-1327, L1635-1639; CallFrames L338-350, L512; JSFunction L213, L1038; IL VisitTryCatchFinally L16-21; BExpression L56, L548. One tag is misread: section 3.2 cites SemanticModel.cs L1221-1232 for each entry's reason, and those lines say the opposite of the design's rule (see problems).",
   "pass": false
  },
  {
   "name": "At least two predictions per step re-derived independently",
   "result": "Step a: P unchanged, since every file 3a declares is under the compiler folder. My own acorn check (verify/bin/evn.js) confirms all 7 named corpus rows have the shape of an eval only in a nested arrow. But the prediction 'no K refusal' fails under section 3.2's reason derivation (see problems). Step b: parser-sha256 unchanged (no Parser file changes). The Issue914 programs have no block function or eval. Step c: Issue912P3Char.ArrowBlockArgumentsStillHoists and the Issue971 L52 arrow row both answer 'function' under M4 at program scope, so no test moves, provided the reason derivation is fixed. Step d: V015 `(() => eval('var x = 2'))()` gives 2 -> 1 under rule (b) (VisitCallExpression L148 activation). RB-1b's blockargs-arrow-non-simple-after throws TypeError at the base: confirmed from BridgeScopes L204-205, FastCompiler L684-690/L769-774 and VisitBlock L31-49. Step e: e-annexb's block-decl-func-skip-arguments.js fails at its first IIFE (a simple function's copy-out, Static) both before and after 3a. e-class code is strict, so nothing is reached. The recorded counts 694=660/34, 2102=1999/99/4 and 5924=5144/747/33 are confirmed in the records. Snippets: I re-derived the edition answers of 01, 11, 12, 13, 16, 17, 18, 25, 26, 32, 33, 34 and 36 from B.3.2.1 and EvalDeclarationInstantiation, and all agree with the edition column.",
   "pass": false
  },
  {
   "name": "Owner-reserved points drafted, not decided",
   "result": "#1 to #3 are labelled 'Q-155-57+ (RB-2b, provisional number)' and each option's departures are quoted. Nothing is admitted. The allow draft's snippet rows are all CONDITIONAL. The y04 snippets are kept in a separate conditional manifest. #2 quotes the 89a dated text and matches the rb2a file as it now stands (5dded9db). #3 option 2 is labelled [S].",
   "pass": true
  },
  {
   "name": "No model identifier or user email",
   "result": "grep over rb2b (outside verify/ and t262) finds no model name, email or trailer. The commit-message draft carries only a placeholder for the trailers.",
   "pass": true
  },
  {
   "name": "Nothing written outside rb2b/",
   "result": "Files changed outside rb2b since 10:00Z are under rb2a/, b1probes/, questions-48/, bk/ and bkstage/. Their content and names attribute them to RB-1b's fixer (rb2a/work/edit-rb1b-fix-*.py) and to other stages, not RB-2b. I found nothing written by RB-2b outside rb2b/.",
   "pass": true
  },
  {
   "name": "Repos unchanged",
   "result": "In /home/user/broiler.js, git status is clean and HEAD is 18345e2b. In /home/user/Broiler.VM, git status is clean and HEAD is 731c0afc. 783e5759 equals 18345e2b outside docs/.",
   "pass": true
  }
 ],
 "problems": [
  "Blocking (soundness and predictions): design-3a.md section 3.2, lines 189-198, the DS-6 fix. The rule derives each entry's reason as follows: a Parameters entry gives SloppyDirectEval only where DirectEvalInParameters, and BlockFunction otherwise. Its parenthetical assumes some functions have no separate Parameters scope. The code shows otherwise. DeclarationsWalk.cs L2077 at 783e5759 makes a Parameters scope for every function. DeclarationsWalk.cs L636-644 adds the Parameters scope to `gaining` for a body eval whenever the variable environment is not separate (HasSeparateVariableEnvironment = HasParameterExpressions, DeclarationTables.cs L439). The cited SemanticModel.cs L1221-1232 says the same thing: the Parameters entry is 'the parameters' environment itself, which is also the body's VariableEnvironment (step 29.d)'. So for any sloppy simple function or arrow with a body eval (for example `function f(){ eval(''); return Math; }`, V015, 3a-16, 3a-17, 3a-32, 3a-33, 3a-36, 3a-19, 3a-26, ff5/0004), the derived innermost reason is BlockFunction while Resolution.Reason is SloppyDirectEval. Under the design's own rule, the walk then throws. That is a K refusal at step a and a compile failure in tests and probes. It contradicts the predictions in 7.1 ('predicted none'), 7.3 (no test moves) and 7.4 (V015 2->1). HasSloppyDirectEvalEntry and CreatesArguments, both computed from these entries, would also be wrong. A correct rule would be: a Parameters entry is SloppyDirectEval where DirectEvalInParameters, or where DirectEvalInBody and the function has no parameter expressions; a Function entry is SloppyDirectEval where DirectEvalInBody; otherwise BlockFunction, which only arises for the name `arguments`.",
  "Nit: design-3a.md section 1 (line 91) quotes K5 as \"`(eval)(...)` as a direct call | no row beyond FF5's arrow\". It drops '(`SL:4190-4192`)', the bold and '(V015)' without marking the elision. predeclared.md section 7 at 18345e2b reads \"FF5: `(eval)(...)` as a direct call (`SL:4190-4192`) | **no row** beyond FF5's arrow (V015)\".",
  "Nit: section 10 #2 cites `rb2a/dated-2026-12-11-window1-lost.md L171-184`. The quoted sentences now sit at L173-179 and L184-185 of the file as rewritten at 11:31Z, though their text is unchanged."
 ],
 "owner_questions": []
}