# shellcheck shell=bash
# config-v13.sh: the one configuration file of the v13 scripts (SJL-15.5 B-1 redo, spec-v13.md sections 0.2, 0.3,
# 4.6, 4.7 and 10). Every path and constant the v13 shell scripts use is set here; the Python scripts take theirs as
# arguments. Sourced, never executed. It is in the v13 list, so a change makes a new list and a new B1_LIST_SHA256
# (spec 6.1) and the self-test is taken again (answer 87a).
#
# Self-test mode (spec 7): only when V13_SELFTEST=1 AND V13_SELFTEST_ROOT names a folder under $V13/selftest/ are the
# paths rebased under that root, the fake disk/load/process sources (DF_CMD, LOADAVG_FILE, PROC_ROOT) honoured, and
# the root's selftest-overrides.sh read. Outside that mode the overrides are ignored and the sources forced to the
# machine's own, so no environment variable can redirect a real run.

V13_SCRIPTS=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)

# --- paths (spec 0.2) -----------------------------------------------------------------------------------------------
SCRATCH_ROOT=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2
S=$SCRATCH_ROOT/s155
V13=$S/v13
# A copy of these scripts anywhere else would run real gated steps with code the v13 list does not cover (the script
# check reads the listed originals, and live()/the gate match launchers by this folder): refused in every mode.
if [ "$V13_SCRIPTS" != "$(cd "$V13/scripts" 2>/dev/null && pwd -P)" ]; then
  echo "config-v13.sh: these scripts run only from $V13/scripts (this copy is at $V13_SCRIPTS)" >&2; return 2 2>/dev/null || exit 2
fi
REPO=/home/user/broiler.js
WT=/home/user/js-sjl155
BRANCH=sjl-15-5
BUILD=/home/user/js-sjl155-build
SUITE=/dev/shm/js-sjl155-suite
NOTES=$S/b1
REF=$S/ref
LOGS=$S/b1/logs-v13
RS=$SCRATCH_ROOT/running-stages.txt
VM=/home/user/Broiler.VM
V13_LIST=$V13/scripts-sha256-v13.txt            # spec 6.1; its sha256 is B1_LIST_SHA256
CONT=$S/b1/scripts/scripts-sha256-cont.txt       # spec 6.3; append-only
ACTIONS_LOG=$S/b1/notes/actions-v13.log           # V13CHECK, HASHCHECK and DEPARTURE lines (spec 6.2-6.4)
ADMIT=$V13/scripts/admit-v13.tsv                  # written by mk-admit-v13.py from the merged list (spec 2.1)
COMMIT_ID_FILE=commit-id.txt                      # per commit folder: "<brief id> TAB <commit40>", cont-listed (90a's scope)
TERSER_DIR=$S/tools/terser                        # N-9: installed once from 783e5759's lock
TERSER_DIGEST_FILE=$V13/scripts/terser-digest-v13.txt   # its tree digest, recorded at RB-3 (N-9)
TRAILERS_FILE=$S/b1/notes/trailers.txt            # the two commit trailers exactly as carried (written by the session)
BUNDLE_PATH=$S/b1/bundle/sjl-15-5.bundle          # remade after every commit (PR-155-16)
BACKUP_SRC=$S/sjl155-backup                       # what backup-v13.sh puts under sjl155-backup/ (86a)
BACKUP_REMOTE=origin
BACKUP_BRANCH=claude/busy-lamport-m3yprr-sjl155-backup
BACKUP_PLAN=$S/b1/notes/plan.md
STEPC_ADMIT_LIST=$S/b1/notes/dated/stepc-admit-2026-12-11.tsv   # answer 93a's dated one-row list (spec 2.5 item 6)
MERGE_DIR=$S/b1/merge                            # merge-v13.sh's folder (spec 5.8)
V13_TMP=$V13/tmp                                 # backup's temporary index (spec 5.5); never ${TMPDIR:-/tmp}
HOME_FS=/home/user
SHM_FS=/dev/shm
DOTNET_ROOT_DIR=/root/.dotnet
DOTNET_BIN=$DOTNET_ROOT_DIR/dotnet
NODE_BIN=node

# --- pins (spec 0.3) ------------------------------------------------------------------------------------------------
REF_BASE=783e57592d09ac4410a169de6300fb8b7c9e7400
# The work branch's base and commit 2's merge: answer 97a (Q-155-54, "Base 783e5759, merge after 2"): the redo's branch
# starts at 783e5759 (A-2's base, REF_BASE), main (docs only) is merged after commit 2 by merge-v13.sh, R1 on top. A step
# with A3_PREV=ref (the first commit after the reference) needs its commit's parent to be WORK_BASE (spec 1.2 item 8).
# Values: ref-783e5759 (97a) | main-18345e2b (97a's option not taken) | pending (no WORK_BASE: every A3_PREV=ref step
# refused, rc 2).
WORK_BASE_RULE=ref-783e5759
case "$WORK_BASE_RULE" in
  main-18345e2b) WORK_BASE=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d ;;
  ref-783e5759) WORK_BASE=783e57592d09ac4410a169de6300fb8b7c9e7400 ;;
  *) WORK_BASE="" ;;
esac
# MERGE_RULE (answer 97a; spec 5.8): after-commit-2: merge-v13.sh makes the one merge of the redo, index-free, from commit 2
# (the branch head, its commit folder's id MERGE_AFTER_ID) and MERGE_MAIN (main, read at MERGE_MAIN_REF, read-only), takes
# no gated step on it, fast-forwards to it like a commit and backs up after; commit-candidate still refuses any object
# with more than one parent. refuse: no merge object is made at all (merge-v13.sh refuses).
MERGE_RULE=after-commit-2
MERGE_MAIN=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d          # main when 97a was answered (docs only against REF_BASE)
MERGE_MAIN_REF=refs/heads/main                                # read in $REPO; another commit there is conditional NEXT_Q (main moved)
MERGE_AFTER_ID=2                                              # the merge follows this commit (87a "commit 2 with merge and R1")
MERGE_BEFORE_IDS="1 1a 2"                                     # the commits made before the merge (the 12-08 file may be absent at these only;
                                                              # 1b and 1c are recorded as not made by answer 92a, NOT_MADE_IDS)
MERGE_PREFIX=docs/                                            # the merge brings main's paths under this prefix and nothing else
MERGE_ID_FILE=merge-id.txt                                    # "merge TAB <merge40>" in $MERGE_DIR, cont-listed by the session after the merge
DOCS_HOPS_MAX=3                                               # docs-only commits (the merge, R1, R2) a step may pass between it and its A3_PREV
DOCS_HOP_IDS="3a 3b"                                          # the only commit ids whose step may stand over docs-only commits (87a: "commit 2 with
                                                              # merge and R1, 3a, R2, 3b": the merge and R1 before 3a, R2 before 3b); any other id: none
# Paths a step reads from the archived tree under docs/ (run-step-v13.sh: the step-a tool, the probe harness, the closure
# classes) or that classify_c.py's records hold: a docs-only commit between a step and its previous gated commit must
# change none of them (docs_hops), so what a step is compared on cannot move without a gated step.
STEP_INPUT_PATHS="docs/evidence/sjl-12-001/tools/parse-corpus docs/evidence/sjl-15-001/probes docs/evidence/sjl-15-001/corrections docs/evidence/sjl-15-001/inputs/closure-suites.txt"
NOT_MADE_IDS="1b 1c"                                          # answer 92a: "1b and 1c recorded as not made"; a commit-id.txt naming one is refused
PARTC_COMMIT=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d      # where classify_c.py, codes-aid/ and the lists are filed
CLASSIFY_SHA256=6477d52f87ca398e98859bfdbb654c35fa81f91a00bd0e01d45386840c2c9a8b   # a0-hashes.txt item 2
REV_PASS_ABSENT_PATH=docs/evidence/sjl-15-001/decision-rule-revised-2026-12-03.md
REV_PASS_ABSENT_SHA256=fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33  # 41c's dated file
VM_COMMIT=731c0afc
TEST262_REF=ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
TEST262_TAR_PATH=src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz
TEST262_TAR_SHA256=f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040
TEST262_TOP=test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
MANIFEST_PATH=conformance/parse/corpus.manifest
MANIFEST_SHA256=1c5342104766f14d0c17d950537e4ed078a0c438c3652f8c65bff8c6c347e9cc
TERSER_LOCK_PATH=.github/actions/run-test262-shard/terser/package-lock.json
TERSER_LOCK_SHA256=ef5f027c0598dad83f489cf9893db187c9db3176693925e74c9d19deb1d56cfa
FREEZE_BASE=159fd811f74d0f43e7ed7327081267a96f8f1196
FREEZE_PATHSPEC='Broiler.ECMAScript/Broiler.ECMAScript.Frontend*'
# path:blob, the five frozen blobs (RECOVERED report L24, L539). The 12-08 file is absent at REF_BASE (filed later): absent
# allowed at REF_BASE, and (answer 97a) before the merge, at the commits MERGE_BEFORE_IDS on a branch based at REF_BASE
# that do not contain MERGE_MAIN; required at its blob at the merge and every commit after it (lib-v13.sh freeze_at).
FROZEN=(
  "docs/evidence/sjl-15-001/decision-rule.md:0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e"
  "docs/evidence/sjl-15-001/decision-rule-revised-2026-11-17.md:e97aa70b71cd030b74905a5fd64601aa5b7de1be"
  "docs/evidence/sjl-15-001/inputs/closure-suites.txt:8a8cf6c747c3f804351d5495d388dcc11a8a69cc"
  ".github/workflows/test262-evidence.yml:fc38229782ee1b2e93ecca9e990d182f5e44dbf2"
  "docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md:ba2023f7a36f4332da509cc95c083519bd850ae7"
)
FROZEN_ABSENT_AT_REF="docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md"
TFM=net10.0
TIMING_FQN=Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount
TIMING_PROJECT=Broiler.JavaScript.Compiler.Tests

# --- constants (spec 4.5-4.7, 2.1, 2.5) -----------------------------------------------------------------------------
FLOOR_ARCHIVE=8192          # free MiB before the archive must be >= this + tree; after it >= this (PR-W2-15)
FLOOR_LOW=6144              # watchdog and projected-low floor (PR-W2-15; "6G floor")
CONSUMPTION_MIB=1600        # N-6: 1600 until RB-4, then RB-4's largest consumption peak x 1.25, rounded up to 64
KEEP_MARGIN=300             # projected low and worktree keep margin
SHM_FLOOR=64                # watchdog /dev/shm floor (exit 90)
SHM_SUITE_NEED_MIB=600      # /dev/shm free needed before extraction: 2 x RB-4's extracted size; 600 until RB-4
NEAR_CONSTANT_MIB=16        # FLAG near-constant when consumption-peak >= CONSUMPTION_MIB - this
PREV_RULE=admitted-and-predicted   # answer 98a (Q-155-55): a move against the previous commit is allowed only when its
                            # new answer is admitted against the reference AND the commit's allow file (A3_ALLOW, written
                            # before its first gated step) names it; anything else a STOP | strict | admitted | reference-only
B1PROBE_RULE=manifest       # answer 99a (Q-155-56): each B-1 probe read against its hashed expected answer, MATCH or DIFF;
                            # a DIFF stops the step; a move that matches is recorded (INFO), not judged by the list | strict
# Answer 105a (Q-155-62, "Read against the reference"; v13 fix 5; spec 2.6 item 3, N-33): a dated text written before
# commit 1 (dated-2026-12-12-b1probes-reference.md beside it) reads ff2-arrow-destructured against the reference's
# answer at every commit, and blockargs-arrow-non-simple-after against the reference's answer until 3a and against its
# manifest from 3a; any other move stops; departs from 99a for these two probes only. Its companion list, one row per
# probe and commit range: header "probe TAB from-commit TAB to-commit TAB read-against" (reference | manifest; to-commit
# "*" = the last id of B1REF_COMMIT_ORDER). check-step reads it at a commit's step d (a listed probe at a commit in a
# reference range is compared with the reference's answer at this run's reference folder: equal an INFO, a move a STOP;
# outside every reference range 99a's manifest rule applies); prestart refuses a commit's launch (commit not REF_BASE)
# and run-step a commit's step d while it is missing, not at HASHCHECK OK, or not of its form (91).
B1REF_LIST=$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv
# v13 fix 6: the answers 105a's dated text records for its two probes at RB-4's first taking (the corrected dated text
# dated-2026-12-12-b1probes-reference-r2.md, which supersedes dated-2026-12-12-b1probes-reference.md, its item 4's fence
# mended): header "probe TAB recorded-answer". check-ref-v13.py facts --b1ref-recorded compares the retaken $REF/d's
# answers with it; a difference is a REF105A-DIFF line and rc 10 (RB-4 stops to the session, then the owner, before
# commit 1). devcheck-v13.py reads B1REF_LIST as check-step does at step d (--b1ref-list ... --commit-id --ref "$REF/d").
B1REF_RECORDED=$S/b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv
B1REF_PROBES="ff2-arrow-destructured blockargs-arrow-non-simple-after"   # 105a's two probes, the only ones a reference row may name
# the commit ids in their order, as the list's ranges are read: 87a's order with 92a's 1b and 1c (not made, refused
# before step d) and B-1c2b's 3c to 3g (b1-replan-draft.md L47, not re-planned); a commit id outside it is refused at
# step d (2), since the list cannot place it
B1REF_COMMIT_ORDER="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g"
SNIPPETS_RULE=dev-and-d     # answer 94a (Q-155-51): the snippet set (B1_SNIPPETS, hashed before RB-4's first HELD) runs in
                            # the development checks and at every step d, the reference's included, its rows compared like
                            # any row (a snippet a commit is designed to move stops, Q-155-7) | dev-only (not taken)
# Answer 93a (Q-155-50): a dated one-row list, hashed before the reference run, admits exactly this test failing with a
# SyntaxError at commit STEPC_ADMIT_COMMIT's step c; the same test failing at 1a or later stops (spec 2.5 item 6).
STEPC_ADMIT_COMMIT=1
STEPC_ADMIT_KEY='c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype'
# A pattern of the failure message, the trx's ErrorInfo/Message: context.Eval turns the bridge's FastParseException into
# JSEngine.NewSyntaxError (CoreScript.Compile's catch at 783e5759), whose JSException.Message is the error's message
# property alone (no "SyntaxError" in it); EE0075's text "'super' keyword unexpected here" (BridgeMessages.cs L94-96) is
# rendered only by the bridge's refusal, so a message holding it is that SyntaxError's (spec 2.5 item 6; the session's
# reading of 93a's "that SyntaxError failure"). The list's message field must be exactly this.
STEPC_ADMIT_MSG="glob:*'super' keyword unexpected here*"
STEPC_90A_COMMITS="1 1a 1b 1c 2 3a 3b"   # answer 90a's scope, as its words name it (1b, 1c: NOT_MADE_IDS, refused before); the id is read from commit-id.txt
# Answer 91a (Q-155-48): $LOGS/gate.lock and run-v13.sh's gate are the machine's only gated lock while SJL-15.5 runs:
# every gated run of any repository goes through them; PR-155-20's window-2 clauses are recorded as spent (spec 4.2).
GATE_POLL_S=10              # gate poll (VM-REF gate logs: 10-s polls)
GATE_STALL_S=1800           # a "gate <label> STALL" line once the gate has waited this long (the run is not stopped)
GATE_LOAD_MAX=1.00          # PASS needs load1 <= this
GATE_WAIT_LOG_S=60          # a WAIT line at the first check, then at most once a minute
SAMPLE_S=5                  # disk sampler period
KILL_GRACE_S=30             # watchdog: TERM, then KILL after this
PROBE_SECONDS=60            # run_probes.sh's own default, written out
SNIPPET_SECONDS=60          # development snippets' time bound
DEV_MAX_CHECKS=3            # DEVSTOP_Q Q-155-39 after the third
STEPS_ALL="a b c d e-eval-neg e-annexb-neg e-class-neg"
E_SUBSET_eval='test/language/eval-code/'
E_SUBSET_annexb='test/annexB/'
E_SUBSET_class='test/language/statements/class/elements/;test/language/expressions/class/elements/'
# Population check at RB-4 (spec 2.7; read at c3a4 by B-1c2s's verifier, TRANSCRIPT L1698; review point R-9)
E_POP_eval="347 694 6 660:34:0"
E_POP_annexb="1051 2102 18 1999:99:4"
E_POP_class="2962 5924 706 5144:747:33"
V13_SELFTEST_ACTIVE=0
DF_CMD=df
LOADAVG_FILE=/proc/loadavg
PROC_ROOT=/proc
SELFTEST_STOP_AFTER_HEAD=0
DYNFN_PREFIX=dynfn-         # B-1 probe ids that measure SharedSyntaxBridge.CheckDynamicFunction (12-04b item 4; spec 2.6; answer 95a keeps the rule)
# Backup hygiene (spec 5.5). MODEL_RE is anchored on model-name tokens: a family name as a word or right after the
# vendor word ("<vendor><family>", "<vendor>-<family>"), an old instant-tier id, or the vendor word with a version not inside a
# path ("<vendor> 2", "<vendor>2", "<vendor> 3.7", "<vendor>-3-7", "<vendor>-4-x": the version starts 1-9, is not
# preceded by "/", a letter, a digit, "_", "." or "-", and is not followed by "/", a letter or a digit). A scratch
# path such as /tmp/claude-0/... or /tmp/claude-1/... never matches ("/" before it; 0 is no version), nor does the
# session trailer's key word. The pattern names no identifier itself.
MODEL_FAM='[Oo][Pp][Uu][Ss]|[Ss][Oo][Nn][Nn][Ee][Tt]|[Hh][Aa][Ii][Kk][Uu]|[Ff][Aa][Bb][Ll][Ee]'
MODEL_RE="(^|[^A-Za-z0-9])($MODEL_FAM)([^A-Za-z0-9]|\$)|[Cc][Ll][Aa][Uu][Dd][Ee][- ]?($MODEL_FAM)|[Cc][Ll][Aa][Uu][Dd][Ee]-[Ii][Nn][Ss][Tt][Aa][Nn][Tt]|(^|[^/A-Za-z0-9_.-])[Cc][Ll][Aa][Uu][Dd][Ee][- ]?[1-9][0-9]*([.-][0-9]+)*([^/A-Za-z0-9]|\$)"
EMAIL_RE='[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}'
# The message files the hygiene rule names (the only files whose exact trailer lines are exempt): the backup's own
# <message file>, $TRAILERS_FILE, and under $BACKUP_SRC a relative path matching BACKUP_MSG_RE.
BACKUP_MSG_RE='(^|/)(message-[A-Za-z0-9._-]+|backup-message|trailers)\.txt$'

if [ "${V13_SELFTEST:-0}" = 1 ]; then
  _st_root=${V13_SELFTEST_ROOT:-}
  case "$_st_root" in
    "$V13"/selftest/?*) ;;
    *) echo "config-v13.sh: V13_SELFTEST=1 needs V13_SELFTEST_ROOT under $V13/selftest/" >&2; return 2 2>/dev/null || exit 2 ;;
  esac
  [ -d "$_st_root" ] || { echo "config-v13.sh: $_st_root is not a folder" >&2; return 2 2>/dev/null || exit 2; }
  _st_root=$(cd "$_st_root" && pwd -P)
  case "$_st_root" in "$V13"/selftest/?*) ;; *) echo "config-v13.sh: selftest root resolves outside $V13/selftest" >&2; return 2 2>/dev/null || exit 2 ;; esac
  V13_SELFTEST_ACTIVE=1
  S=$_st_root/s; REPO=$_st_root/repo; WT=$_st_root/wt; BUILD=$_st_root/build; SUITE=$_st_root/shm/suite
  NOTES=$S/b1; REF=$S/ref; LOGS=$S/b1/logs-v13; RS=$_st_root/running-stages.txt; VM=$_st_root/vm
  V13_LIST=$_st_root/scripts-sha256-v13.txt; CONT=$S/b1/scripts/scripts-sha256-cont.txt
  ACTIONS_LOG=$S/b1/notes/actions-v13.log; ADMIT=$_st_root/admit-v13.tsv
  TERSER_DIR=$_st_root/tools/terser; TERSER_DIGEST_FILE=$_st_root/terser-digest-v13.txt
  TRAILERS_FILE=$_st_root/trailers.txt; BUNDLE_PATH=$S/b1/bundle/sjl-15-5.bundle; BACKUP_SRC=$S/sjl155-backup
  BACKUP_REMOTE=$_st_root/backup-remote.git; BACKUP_PLAN=$S/b1/notes/plan.md
  STEPC_ADMIT_LIST=$S/b1/notes/dated/stepc-admit-2026-12-11.tsv; MERGE_DIR=$S/b1/merge
  B1REF_LIST=$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv; B1REF_RECORDED=$S/b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv
  V13_TMP=$_st_root/tmp; HOME_FS=$_st_root; SHM_FS=$_st_root/shm; DOTNET_ROOT_DIR=$_st_root/fake; DOTNET_BIN=$_st_root/fake/dotnet
  DF_CMD=${DF_CMD_OVERRIDE:-df}; LOADAVG_FILE=${LOADAVG_FILE_OVERRIDE:-/proc/loadavg}; PROC_ROOT=${PROC_ROOT_OVERRIDE:-/proc}
  # Test-only knobs and pins (fake repository, fake suite tar, short timers), from the self-test's own file.
  if [ -f "$_st_root/selftest-overrides.sh" ]; then
    # shellcheck disable=SC1091
    . "$_st_root/selftest-overrides.sh"
  fi
  unset _st_root
fi

# The output roots (spec 1.2 item 10): every <out>, --dir, --out and <commit folder> argument must resolve (realpath,
# with no symbolic link below the root) strictly under one of these. They are built from $S and $REF, which the
# self-test's selftest-overrides.sh (read above, in self-test mode only) could reassign; outside self-test mode no
# override is read. The Python scripts derive four roots of their own from their location (confine() there): the
# real $S/b1, $S/ref, $S/ref-verify and $V13/selftest in every mode, so in self-test mode they differ from these
# (which are rebased under the self-test root) but still hold the self-test's outputs, all under $V13/selftest. In
# real mode the two sets are equal, and both accept an output under $V13/selftest.
CONFINE_ROOTS=("$S/b1" "$REF" "$REF-verify" "$V13/selftest")
