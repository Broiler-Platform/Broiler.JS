# edit-closeout.py <rb2c folder>: the RB-2 close-out's edits (2026-12-11, paper) on RB-2c's verifier problems 2-4:
# the e-annexb `undefined` count (recounted by work/closeout/scan-undefined.js over the pinned tar), three line slips
# checked at 783e5759, and the stale citations in work/gen_snippets3b.py's header. Each old text must occur exactly
# once; the script refuses (rc 2) and writes nothing otherwise. Run on rb2c/work/pre-closeout/'s copies, it gives the
# edited files byte for byte.
import os
import sys

EDITS = {
    "design-3b.md": [
        # line slips (verified at 783e5759, read-only git show)
        ("`TryGetStaticIdentifierVariable` (`VisitIdentifier.cs` L263-285) and its callers",
         "`TryGetStaticIdentifierVariable` (`VisitIdentifier.cs` L263-288) and its callers"),
        ("`VisitIdentifier.cs` L263-285, L404-432;",
         "`VisitIdentifier.cs` L263-288, L404-432;"),
        ("`TryGetStaticByWalk` is the base's body (L265-284) unchanged.",
         "`TryGetStaticByWalk` is the base's body (L265-287) unchanged."),
        ("(`FastCompiler.cs` `BridgeRequestFor`, L125-145, asks",
         "(`FastCompiler.cs` `BridgeRequestFor`, L126-146, asks"),
        ("`VisitCallExpression.cs` L179-191; `compiled(",
         "`VisitCallExpression.cs` L178-191; `compiled("),
        # the e-annexb count (3.2, 9.5 twice)
        ("turn every `undefined` in eval code (72 e-annexb files whose direct-eval text names it, one engine vector, every probe\n"
         "naming it, 9.4, 9.5) into a run-time lookup. Kept, they stay at the base's answer: unmoved against 3a, and the two\n",
         "turn every `undefined` in eval code (32 e-annexb files, 64 rows, whose direct-eval code names it as an identifier, of\n"
         "the 96 whose eval string contains it; one engine vector, every probe naming it, 9.4, 9.5) into a run-time lookup.\n"
         "Kept, they stay at the base's answer: unmoved against 3a, and the two\n"),
        ("**Not in the scan's classes** [RECORDED: RB-2c's\n"
         "predictions review scan]: 72 e-annexb files (144 rows) whose direct-eval text names `undefined`\n"
         "(`func-*-eval-func-{no-skip-try,skip-early-err-*}`, `global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try,\n"
         "skip-early-err*}`): eval code's Inherited `undefined` keeps the base's fold (3.2), so unmoved by construction.",
         "**Not in the scan's classes** [scan: the RB-2 close-out's\n"
         "recount, `rb2c/work/closeout/scan-undefined.js` over the pinned tar `f58ce791`, acorn 8.18.0; corrected [S] from RB-2c's\n"
         "predictions review scan's 72, which is the count of files holding it inside a string literal of the eval code]: 96\n"
         "e-annexb files (192 rows) whose direct-eval string contains `undefined` (`func-*-eval-func-{no-skip-try,skip-early-err-*}`,\n"
         "`global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try,skip-early-err*}`, twelve families of 8); of these,\n"
         "**32 files (64 rows) name it as an identifier in eval code** (`func-*-eval-func-no-skip-try`,\n"
         "`global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try}`) and 64 hold it only inside a string literal of the\n"
         "eval code (the `skip-early-err` families). The 32 are the files the fold reaches: eval code's Inherited `undefined`\n"
         "keeps the base's fold (3.2), so unmoved by construction."),
        ("the 72 files whose direct-eval text names `undefined` keep the base's fold (3.2);",
         "the 32 files whose direct-eval code names `undefined` as an identifier (of the 96 whose eval string contains it) keep the base's fold (3.2);"),
        # section 0's status and section 14
        ("  No model identifier or e-mail address appears in this package; the message draft carries a placeholder for its\n"
         "  trailers.\n",
         "  **Corrected** [S] on 2026-12-11 at the RB-2 close-out on RB-2c's verifier problems: the e-annexb `undefined` count\n"
         "  (3.2, 9.5), three line slips (2, 3.1, 3.4) and `work/gen_snippets3b.py`'s header citations; no prediction, snippet\n"
         "  or probe changed (section 14); the pre-edit text is `rb2c/work/pre-closeout/design-3b.md`.\n"
         "  No model identifier or e-mail address appears in this package; the message draft carries a placeholder for its\n"
         "  trailers.\n"),
        ("byte-exact; (12) e-step reasons (e-eval's plan at `global-env-rec-with.js`; eval code's `undefined`; HA re-read). No\n"
         "e-step count changed (694, 2102, 5924).\n",
         "byte-exact; (12) e-step reasons (e-eval's plan at `global-env-rec-with.js`; eval code's `undefined`; HA re-read). No\n"
         "e-step count changed (694, 2102, 5924).\n"
         "\n"
         "**The RB-2 close-out (2026-12-11) [S]**, on RB-2c's independent verifier's problems: (13) the e-annexb files whose\n"
         "eval code names `undefined` recounted over the pinned tar (`work/closeout/scan-undefined.js`, rows and summary beside\n"
         "it): 32 files (64 rows) as an identifier, 96 (192 rows) with it anywhere in the eval string; the 72 was the\n"
         "string-literal count (3.2, 9.5; response decision 8); the prediction (unmoved, the base's fold) is unchanged; (14)\n"
         "line slips checked at `783e5759`: `TryGetStaticIdentifierVariable` L263-288, its body L265-287, `BridgeRequestFor`\n"
         "L126-146, `scope.Top.ThisExpression` in `VisitCallExpression.cs` from L178; (15) `work/gen_snippets3b.py`'s header\n"
         "citations (transcript L1493, report line 261, b1c2s partial L235; b1c2s partial L120-131, report lines 146-157); its\n"
         "output is unchanged byte for byte. Edit script `work/closeout/edit-closeout.py`; pre-edit copies\n"
         "`work/pre-closeout/`.\n"),
    ],
    "SESSION-RESPONSE-rb2c-draft.md": [
        ("   e-eval's `global-env-rec-with.js` builds an inherited-arguments plan (unmoved; M7's miss a named risk); eval code's\n"
         "   `undefined` (72 e-annexb files) keeps the base's fold (decision 15).\n",
         "   e-eval's `global-env-rec-with.js` builds an inherited-arguments plan (unmoved; M7's miss a named risk); eval code's\n"
         "   `undefined` (32 e-annexb files, 64 rows, name it as an identifier in eval code; 96 hold it in the eval string;\n"
         "   recounted at the RB-2 close-out, design 9.5) keeps the base's fold (decision 15).\n"),
        ("any file; the message draft carries a placeholder where the two trailers go.\n",
         "any file; the message draft carries a placeholder where the two trailers go. **Corrected** [S] at the RB-2 close-out\n"
         "(2026-12-11) on the verifier's problems: decision 8's e-annexb `undefined` count (design 9.5, 14); F-1's open steps\n"
         "(i) and (ii) are done for `rb2b/snippets-3a/` by that round (the `rb2b/design-3a.md` wording is not); pre-edit copy\n"
         "`work/pre-closeout/SESSION-RESPONSE-rb2c-draft.md`.\n"),
    ],
    "work/gen_snippets3b.py": [
        ("# [LOST]); c3b3-09's program is the one the B-1c2s cause-soundness review quotes (transcript L1494's report line 235),\n"
         "# put into the v13 answer form.\n",
         "# [LOST]); c3b3-09's program is the one the B-1c2s cause-soundness review quotes (transcript L1493, which is its report\n"
         "# line 261, b1c2s partial L235), put into the v13 answer form.\n"),
        ("# the predictions lens's ctl.js). Pre-fix copy: rb2c/work/pre-fix-rb2c/work/gen_snippets3b.py.\n",
         "# the predictions lens's ctl.js). Pre-fix copy: rb2c/work/pre-fix-rb2c/work/gen_snippets3b.py.\n"
         "# Citations corrected 2026-12-11 at the RB-2 close-out [S] (RB-2c verifier's problem 4); no generated text changed.\n"
         "# Pre-edit copy: rb2c/work/pre-closeout/work/gen_snippets3b.py.\n"),
        ("# descriptions and expected rows (b1c2s report lines 120-131, fixer CS3, verifier check 3).\n",
         "# descriptions and expected rows (b1c2s partial L120-131, report lines 146-157; fixer CS3, verifier check 3).\n"),
    ],
}


def main(root):
    out = {}
    for rel, edits in EDITS.items():
        with open(os.path.join(root, rel), encoding="utf-8") as fh:
            text = fh.read()
        for old, new in edits:
            n = text.count(old)
            if n != 1:
                print(f"REFUSED {rel}: old text occurs {n} times: {old[:80]!r}", file=sys.stderr)
                sys.exit(2)
            text = text.replace(old, new)
        out[rel] = text
    for rel, text in out.items():
        with open(os.path.join(root, rel), "w", encoding="utf-8") as fh:
            fh.write(text)
        print("edited", rel)


if __name__ == "__main__":
    main(sys.argv[1])
