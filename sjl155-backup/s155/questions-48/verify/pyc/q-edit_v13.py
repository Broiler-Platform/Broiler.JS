# Exact replacements in s155/v13 (each old text must occur exactly once). Run with python3 -I.
import sys
V13 = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/'

def apply(path, pairs):
    s = open(path, encoding='utf-8').read()
    for old, new in pairs:
        n = s.count(old)
        if n != 1:
            sys.exit(f'{path}: {n} occurrences of {old[:70]!r}')
        s = s.replace(old, new)
    open(path, 'w', encoding='utf-8').write(s)

# --- config-v13.sh: comments only ------------------------------------------------------------------------------
apply(V13 + 'scripts/config-v13.sh', [
    ("# The work branch's base and commit 2's merge are owner-reserved and NOT decided here (RB-1 verify problem 3; the RB-2a\n"
     "# design reads them otherwise).",
     "# The work branch's base and commit 2's merge are owner-reserved and NOT decided here: Q-155-54 (RB-1 verify problem\n"
     "# 3; s155/questions-48/QUESTIONS.md)."),
    ("# MERGE_RULE: refuse (strict default, the only value v13 implements)",
     "# MERGE_RULE (Q-155-54): refuse (strict default, the only value v13 implements)"),
    ("# Q-155-48: strict (default until answered)",
     "# Q-155-55: strict (default until answered)"),
    ("# the B-1 probe question (number set by the questions writer): strict (default until answered:",
     "# Q-155-56, how step d reads the B-1 probes: strict (default until answered:"),
    ("# 89a's \"snippets\" (owner-reserved; number set by the questions writer). Strict default",
     "# Q-155-51, how 89a's \"snippets\" reads (owner-reserved). Strict default"),
    ("# B-1 probe ids that measure SharedSyntaxBridge.CheckDynamicFunction (12-04b item 4; spec 2.6)",
     "# B-1 probe ids that measure SharedSyntaxBridge.CheckDynamicFunction (12-04b item 4; spec 2.6; Q-155-52)"),
])

# --- scripts/README.md ----------------------------------------------------------------------------------------
apply(V13 + 'scripts/README.md', [
    ("4. **Owner answers into constants.** Set `PREV_RULE` (Q-155-48), `B1PROBE_RULE` (the B-1 probe question),\n"
     "   `SNIPPETS_RULE` (89a's snippets: `dev-and-d`, the strict default, or `dev-only`) and `WORK_BASE_RULE` (the branch's\n"
     "   base: `pending`, the strict default, `main-18345e2b` or `ref-783e5759`) in `config-v13.sh` from the answers. The\n"
     "   question numbers are the questions writer's (`../../questions-48/`).",
     "4. **Owner answers into constants.** Set `PREV_RULE` (Q-155-55), `B1PROBE_RULE` (Q-155-56),\n"
     "   `SNIPPETS_RULE` (Q-155-51, 89a's snippets: `dev-and-d`, the strict default, or `dev-only`) and `WORK_BASE_RULE`\n"
     "   (Q-155-54, the branch's base: `pending`, the strict default, `main-18345e2b` or `ref-783e5759`) in `config-v13.sh`\n"
     "   from the answers. The questions are `../../questions-48/QUESTIONS.md` (Q-155-48 to Q-155-56); Q-155-50's first\n"
     "   option, Q-155-52's second and Q-155-54's first also need v13 changes, reviewed and self-tested before their use."),
    ("| 2.1 previous commit, `PREV_RULE` (Q-155-48) |", "| 2.1 previous commit, `PREV_RULE` (Q-155-55) |"),
    ("`B1PROBE_RULE=strict` until the B-1 probe question is answered:",
     "`B1PROBE_RULE=strict` until the B-1 probe question (Q-155-56) is answered:"),
    ("until the snippets question is answered.", "until the snippets question (Q-155-51) is answered."),
])
print('v13 edits applied')
