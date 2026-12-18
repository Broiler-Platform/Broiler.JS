#!/usr/bin/env bash
# lib-v13.sh: shared functions of the v13 scripts (spec 6.2-6.4, 4.4 live(), 4.6). Sourced by the other scripts, or run
# directly for one function:  bash lib-v13.sh v13c <abs path> | hc <abs path> | dep <event UTC> <what> <why> <alt>
#                              | cont-record | cont-check | live [<root pid>] | utc | listed-by <abs path> <UTC>
#                              | confine <abs path> <what> | freeze_at <repo> <commit40> [<id>]
#                              | docs_hops <repo> <from40> <to40> <commit id>
#                              | stepc-owner <commit folder> <commit id> [<UTC>] | stepc-owner-expect <commit folder> <commit id>
#                              | b1ref-order | b1ref-list-for <commit id> | b1ref-ext-check <commit id> [<UTC>]
#                              | dotnet-env <label> [--node] <command...> | clean-env <label|-> <command...>
# V13CHECK: a v13-list file checked against the v13 list (reading (iii)); HASHCHECK: any other file checked against the
# cont list; hc() refuses a v13-list path (the "hc() fix"); dep() refuses a backdated DEPARTURE (spec 6.4).
# dotnet_env: the one environment every dotnet invocation of the v13 scripts runs in (spec 1.2 item 4, 4.2, 7.1);
# clean_env: the cleared environment every python3 call runs in but procs-v13.py measure (spec 1.2 item 4; v13 fix 3).
set -euo pipefail
# shellcheck source=config-v13.sh
. "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)/config-v13.sh"

utc() { date -u +%Y-%m-%dT%H:%M:%SZ; }
sha() { sha256sum "$1" | cut -d' ' -f1; }
is_hex40() { [[ "${1:-}" =~ ^[0-9a-f]{40}$ ]]; }
is_hex64() { [[ "${1:-}" =~ ^[0-9a-f]{64}$ ]]; }
die() { echo "$(basename "$0"): $*" >&2; exit 2; }
actions() { mkdir -p "$(dirname "$ACTIONS_LOG")"; printf '%s\n' "$*" >> "$ACTIONS_LOG"; }

# free MiB on a filesystem, through DF_CMD (a fake only in self-test mode, config-v13.sh)
free_mib() { "$DF_CMD" -mP "$1" | awk 'NR==2{print $4}'; }   # -P: one line per filesystem, never wrapped
load1() { cut -d' ' -f1 < "$LOADAVG_FILE"; }

# --- the dotnet environment (spec 1.2 item 4, 4.2, 7.1) --------------------------------------------------------------
# Every dotnet invocation of these scripts (run-step's builds, tests, tools, probes, snippets and test262 runner; the
# machine record's sdk line; run-v13.sh's stop-servers) goes through dotnet_env, which starts the command under 'env -i'
# with an allowlist only, so nothing else of the session's environment reaches it (no token, key, credential, address
# or session variable reaches a build, a test, node or NuGet):
#   - passed from the caller when set, by name (DOTNET_PASS_NAMES): HOME, USER, LOGNAME, SHELL; the proxy (HTTPS_PROXY,
#     HTTP_PROXY, NO_PROXY, in both cases) and the CA files (SSL_CERT_FILE, SSL_CERT_DIR, NODE_EXTRA_CA_CERTS,
#     REQUESTS_CA_BUNDLE, CURL_CA_BUNDLE), which the package restore needs to reach its feed;
#   - PATH rebuilt: $DOTNET_ROOT_DIR, then /usr/local/bin:/usr/bin:/bin (python3, git, bash, timeout, env), then, with
#     --node only (step e's run_test262.py: Terser and the reference engine), the folder of $NODE_BIN as the caller's
#     PATH finds it;
#   - set (DOTNET_ASSIGN): DOTNET_ROOT, telemetry off (no deviceid, MachineId or queued TelemetryStorageService files,
#     no host but the restore's), no first-run experience, no node reuse, no MSBuild server, no shared compilation;
#     TMPDIR, TMP and TEMP all the folder under $BUILD, NuGet's scratch NUGET_SCRATCH=<folder>/NuGetScratch; TZ=UTC.
# So LANG, LANGUAGE, every LC_* and BROILER_* are absent (run_probes.sh's clean()) unless a caller names one in the
# command's own NAME=VALUE list (run-step's BROILER_VECTORS_REPORT, PROGRAM, PROBE_SECONDS). Package restore keeps
# NuGet's own folders under HOME (the package folder, its http-cache, NuGet.Config), as the restore needs them (spec 7.1).
DOTNET_PASS_NAMES="HOME USER LOGNAME SHELL HTTPS_PROXY HTTP_PROXY NO_PROXY https_proxy http_proxy no_proxy SSL_CERT_FILE SSL_CERT_DIR NODE_EXTRA_CA_CERTS REQUESTS_CA_BUNDLE CURL_CA_BUNDLE"
DOTNET_SYS_PATH=/usr/local/bin:/usr/bin:/bin
dotnet_tmp() { # dotnet_tmp <label>: the run's dotnet folder, $BUILD/.tmp-<label> (run-step's TMPDIR; stop-servers' too)
  [[ "${1:-}" =~ ^[A-Za-z0-9._-]+$ ]] || { echo "dotnet_tmp: label '${1:-}': letters, digits, . _ - only" >&2; return 2; }
  printf '%s/.tmp-%s\n' "$BUILD" "$1"
}
dotnet_assign() { # dotnet_assign <tmpdir>: DOTNET_ASSIGN, the NAME=VALUE list dotnet_env sets (PATH and the passed names apart)
  DOTNET_ASSIGN=("DOTNET_ROOT=$DOTNET_ROOT_DIR" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
    MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false
    "TMPDIR=$1" "TMP=$1" "TEMP=$1" "NUGET_SCRATCH=$1/NuGetScratch" TZ=UTC)
}
dotnet_env() { # dotnet_env <tmpdir> [--node] [NAME=VALUE...] <command...>: the command in the dotnet environment;
  # <tmpdir> must lie strictly under $BUILD (lexically, no ".." part) and is created with its NuGetScratch folder; rc 2
  # if refused (or, with --node, when $NODE_BIN is not found on the caller's PATH)
  local t=${1:-} keep=() v p=$DOTNET_ROOT_DIR:$DOTNET_SYS_PATH nb; shift || true
  case "/$t/" in */../*|*/./*) echo "dotnet_env: refused, $t has a . or .. part" >&2; return 2 ;; esac
  case "$t" in "${BUILD%/}"/?*) ;; *) echo "dotnet_env: refused, $t is not under $BUILD" >&2; return 2 ;; esac
  if [ "${1:-}" = --node ]; then
    shift
    nb=$(command -v -- "$NODE_BIN" 2>/dev/null || true)
    [[ "$nb" == /* ]] || { echo "dotnet_env: --node, but $NODE_BIN is not on the caller's PATH" >&2; return 2; }
    p=$p:$(dirname "$nb")
  fi
  [ $# -gt 0 ] || { echo "dotnet_env: no command" >&2; return 2; }
  mkdir -p "$t/NuGetScratch" || return 2
  dotnet_assign "$t"
  for v in $DOTNET_PASS_NAMES; do [ -z "${!v+x}" ] || keep+=("$v=${!v}"); done
  env -i ${keep[@]+"${keep[@]}"} "PATH=$p" "${DOTNET_ASSIGN[@]}" "$@"
}

# --- the cleared environment for python (spec 1.2 item 4; v13 fix 3) -------------------------------------------------
# clean_env: dotnet_env's 'env -i' without the dotnet settings, the proxy or the CA files. Every python3 call of the v13
# scripts runs in it: the code of a repository tree (run-step's compare_parse_corpus.py from the candidate tree, the
# pinned classify_c.py under $TREE/.partc; run_test262.py runs in dotnet_env --node, which is as cleared) and v13's own
# (check-step-v13.py, the inline python3 -c of run-step and listed_by, procs-v13.py's scans). The one exception is
# run-v13.sh's 'procs-v13.py measure', which starts the step itself (wrap-v13.sh, run-step-v13.sh), whose environment
# interface (spec 1.3) it must pass on; every python call of the step is cleared on its own. Passed by name when set:
# HOME, USER, LOGNAME, SHELL (CLEAN_PASS_NAMES); PATH=$DOTNET_SYS_PATH (/usr/local/bin:/usr/bin:/bin, python3 there);
# TZ=UTC; with a folder (not "-"), TMPDIR, TMP and TEMP all that folder, which must lie strictly under $BUILD as for
# dotnet_env (made if missing). Nothing else: no token, key, credential, address, proxy, LANG/LC_* or session variable.
# None of these scripts reads a variable (checked by name: no os.environ, getenv or tempfile use in check-step-v13.py,
# procs-v13.py's scans, compare_parse_corpus.py or classify_c.py at PARTC_COMMIT); everything they need is an argument.
CLEAN_PASS_NAMES="HOME USER LOGNAME SHELL"
clean_env() { # clean_env <tmpdir|-> [NAME=VALUE...] <command...>: the command in the cleared environment; rc 2 if refused
  local t=${1:-} keep=() v a=(TZ=UTC); shift || true
  if [ "$t" != - ]; then
    case "/$t/" in */../*|*/./*) echo "clean_env: refused, $t has a . or .. part" >&2; return 2 ;; esac
    case "$t" in "${BUILD%/}"/?*) ;; *) echo "clean_env: refused, $t is not under $BUILD (or -)" >&2; return 2 ;; esac
    mkdir -p "$t" || return 2
    a+=("TMPDIR=$t" "TMP=$t" "TEMP=$t")
  fi
  [ $# -gt 0 ] || { echo "clean_env: no command" >&2; return 2; }
  for v in $CLEAN_PASS_NAMES; do [ -z "${!v+x}" ] || keep+=("$v=${!v}"); done
  env -i ${keep[@]+"${keep[@]}"} "PATH=$DOTNET_SYS_PATH" "${a[@]}" "$@"
}

# --- output confinement (spec 1.2 item 10) ---------------------------------------------------------------------------
# confine <path> <what>: rc 0 when <path> is absolute and resolves strictly under one of CONFINE_ROOTS with no symbolic
# link below that root (its realpath equals the root's realpath plus the path's own lexical tail); otherwise one
# "CONFINE-REFUSED" line on stderr and rc 2. Nothing is written either way.
confine() {
  local p=${1:-} what=${2:-path} r rr rl lex tail res
  if [[ "$p" != /* ]]; then echo "CONFINE-REFUSED $what '$p': not an absolute path" >&2; return 2; fi
  lex=$(realpath -m -s -- "$p"); res=$(realpath -m -- "$p")
  for r in "${CONFINE_ROOTS[@]}"; do
    rl=$(realpath -m -s -- "$r"); rr=$(realpath -m -- "$r")
    case "$lex" in "$rl"/?*) tail=${lex#"$rl"/} ;; *) continue ;; esac
    [ "$res" = "$rr/$tail" ] && return 0
    echo "CONFINE-REFUSED $what '$p': a symbolic link below $r (resolves to $res)" >&2; return 2
  done
  echo "CONFINE-REFUSED $what '$p': not under ${CONFINE_ROOTS[*]}" >&2; return 2
}

# --- the v13 list (spec 6.1, 6.2) ------------------------------------------------------------------------------------
in_v13_list() { [ -f "$V13_LIST" ] && awk -v p="$1" '{ sub(/^[0-9a-f]{64}  \*?/, ""); if ($0 == p) f=1 } END{exit !f}' "$V13_LIST"; }
v13_listed_sum() { awk -v p="$1" '{ s=substr($0,1,64); r=$0; sub(/^[0-9a-f]{64}  \*?/, "", r); if (r == p) print s }' "$V13_LIST" | tail -1; }

v13c() { # v13c <abs path>: one V13CHECK line; rc 0 OK, 1 FAIL
  # OK form:   V13CHECK <UTC> <path> <sum> <list> <list sum> OK
  # FAIL form: V13CHECK <UTC> <path> <listed sum|unlisted> <list> <list sum|none> FAIL <found sum|missing> <reason>
  local p=${1:?path} want got lsha t
  t=$(utc)
  lsha=$( [ -f "$V13_LIST" ] && sha "$V13_LIST" || echo none)
  want=$(v13_listed_sum "$p" 2>/dev/null || true)
  got=$( [ -f "$p" ] && sha "$p" || echo missing)
  if [[ "$p" != /* ]]; then actions "V13CHECK $t $p ${want:-unlisted} $V13_LIST $lsha FAIL $got not-absolute"; return 1; fi
  if [ -z "${B1_LIST_SHA256:-}" ]; then actions "V13CHECK $t $p ${want:-unlisted} $V13_LIST $lsha FAIL $got B1_LIST_SHA256-unset"; return 1; fi
  if [ "$lsha" != "$B1_LIST_SHA256" ]; then actions "V13CHECK $t $p ${want:-unlisted} $V13_LIST $lsha FAIL $got list-is-not-B1_LIST_SHA256"; return 1; fi
  if [ -z "$want" ]; then actions "V13CHECK $t $p unlisted $V13_LIST $lsha FAIL $got not-in-the-list"; return 1; fi
  if [ "$want" = "$got" ]; then actions "V13CHECK $t $p $got $V13_LIST $lsha OK"; return 0; fi
  actions "V13CHECK $t $p $want $V13_LIST $lsha FAIL $got sum-differs"; return 1
}
v13run() { # v13run <abs script> <args...>: a V13CHECK line for the script, then bash it; rc 91 on a FAIL (spec 6.2)
  local f=${1:?script}; shift
  v13c "$f" || { echo "V13CHECK FAIL for $f: not run" >&2; return 91; }
  bash "$f" "$@"
}

# --- the cont list (spec 6.3) ----------------------------------------------------------------------------------------
cont_lookup() { # prints "<sum> <batch UTC>" of the last listing of <path>
  awk -v p="$1" '/^# batch /{b=$3; next} /^#/{next} { s=substr($0,1,64); r=$0; sub(/^[0-9a-f]{64}  \*?/, "", r); if (r == p) { out=s " " b } } END{ if (out != "") print out }' "$CONT"
}
hc() { # hc <abs path>: one HASHCHECK line; rc 0 OK, 1 FAIL, 2 REFUSED (not absolute, or a v13-list path: use v13c)
  local p=${1:?path} t got rec want bt c
  t=$(utc)
  if [[ "$p" != /* ]]; then
    actions "HASHCHECK-REFUSED $p (not an absolute path)"; echo "HASHCHECK-REFUSED $p (not an absolute path)" >&2; return 2
  fi
  c=$(realpath -e -- "$p" 2>/dev/null || echo "$p")   # the v13-list test on the canonical spelling too (reading (iii))
  if in_v13_list "$p" || in_v13_list "$c"; then
    actions "HASHCHECK-REFUSED $p (in the v13 list; use v13c)"; echo "HASHCHECK-REFUSED $p (in the v13 list; use v13c)" >&2; return 2
  fi
  got=$( [ -f "$p" ] && sha "$p" || echo missing)
  rec=$( [ -f "$CONT" ] && cont_lookup "$p" || true)
  want=${rec%% *}; bt=${rec#* }
  # the batch precedes the check; the same second is allowed (the HASHCHECK line itself is what precedes the use)
  if [ -n "$rec" ] && [ "$want" = "$got" ] && ! [[ "$bt" > "$t" ]]; then
    actions "HASHCHECK $t $p $got listed $bt OK"; return 0
  fi
  actions "HASHCHECK $t $p $got listed ${bt:-none} FAIL${rec:+ want=$want}"; return 1
}
cont_entries() { grep -cvE '^(#|$)' "$CONT" || true; }
cont_record() { # record the cont list's sum, byte count and entries (at each launch)
  mkdir -p "$LOGS"; printf '%s %s %s %s\n' "$(utc)" "$(sha "$CONT")" "$(stat -c %s "$CONT")" "$(cont_entries)" >> "$LOGS/cont-recorded.txt"
}
cont_check() { # each path listed once; sha256sum -c of the cont list; its first recorded bytes unchanged; rc 0/1
  [ -f "$CONT" ] || { echo "cont list $CONT missing"; return 1; }
  local bad dup
  # A file is listed once only (README): a changed file is written under a new path, so every listing stays checkable
  # and hc()'s last listing is its only listing.
  dup=$(grep -vE '^(#|$)' "$CONT" | sed -E 's/^[0-9a-f]{64}  \*?//' | LC_ALL=C sort | uniq -d | head -5 | tr '\n' ' ')
  [ -z "$dup" ] || { echo "cont list: listed more than once: $dup"; return 1; }
  bad=$(grep -vE '^(#|$)' "$CONT" | sha256sum -c --quiet 2>&1 || true)
  [ -z "$bad" ] || { echo "cont list entries FAIL: $bad"; return 1; }
  if [ -s "$LOGS/cont-recorded.txt" ]; then
    local last s n
    last=$(tail -1 "$LOGS/cont-recorded.txt"); s=$(echo "$last" | cut -d' ' -f2); n=$(echo "$last" | cut -d' ' -f3)
    [ "$(head -c "$n" "$CONT" | sha256sum | cut -d' ' -f1)" = "$s" ] || { echo "cont list: its first $n bytes no longer hash to $s (not append-only)"; return 1; }
  fi
  echo "cont list OK: $(sha "$CONT") $(cont_entries) entries"
}

listed_by() { # listed_by <abs path> <UTC>: the earliest cont-recorded time <= UTC whose recorded prefix of the cont list
  # covers the path's listing at its current sum and still hashes to the recorded sum; prints it, rc 0; rc 1 if none.
  # The proof comes from cont-recorded.txt (written by launch-v13.sh at each launch), not from a batch header's text.
  [ -f "$CONT" ] && [ -f "$LOGS/cont-recorded.txt" ] && [ -f "$1" ] || return 1
  clean_env - python3 -I -c '
import hashlib, sys
cont, rec, path, limit, want = sys.argv[1:6]
data = open(cont, "rb").read()
end, off = None, 0
for line in data.split(b"\n"):
    t = line.decode("utf-8", "replace")
    if t and not t.startswith("#") and len(t) > 66:
        s, p = t[:64], t[66:]
        if p.startswith("*"):
            p = p[1:]
        if p == path and s == want and end is None:
            end = off + len(line) + 1
    off += len(line) + 1
if end is None:
    sys.exit(1)
best = None
for line in open(rec, encoding="utf-8"):
    f = line.split()
    if len(f) < 3 or not f[2].isdigit():
        continue
    when, s, n = f[0], f[1], int(f[2])
    if when <= limit and end <= n <= len(data) and hashlib.sha256(data[:n]).hexdigest() == s:
        best = when if best is None or when < best else best
if best is None:
    sys.exit(1)
print(best)
' "$CONT" "$LOGS/cont-recorded.txt" "$1" "$2" "$(sha "$1")"
}

# --- a step folder's hashes.txt (spec 1.4: every file but itself, written last, by the folder's last writer) ----------
hash_folder() { ( cd "$1" && find . -type f ! -name hashes.txt -print0 | LC_ALL=C sort -z | xargs -0 -r sha256sum > hashes.txt ); }

# --- DEPARTURE lines (spec 6.4) --------------------------------------------------------------------------------------
dep() { # dep <event UTC> <what> <why> <alternative not taken>
  local ev=${1:?event UTC} what=${2:?what} why=${3:?why} alt=${4:?alternative} now
  [[ "$ev" =~ ^[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}Z$ ]] || { echo "dep: event time $ev is not YYYY-MM-DDTHH:MM:SSZ" >&2; return 2; }
  now=$(utc)
  if [[ "$ev" < "$now" ]]; then echo "dep: refused, event $ev is earlier than now $now (a DEPARTURE is written before, never afterwards)" >&2; return 2; fi
  actions "DEPARTURE $ev $what | $why | $alt"
}

# --- live() (spec 4.4, reading (ix)) ---------------------------------------------------------------------------------
live() { clean_env - python3 -I "$V13_SCRIPTS/procs-v13.py" live --root-pid "${1:-$$}" --scripts "$V13_SCRIPTS" --proc "$PROC_ROOT"; }

# --- the machine record (spec 1.2 item 6; VM-REF w17-after.machine.txt) ----------------------------------------------
machine_record() { # machine_record <title> <dotnet tmpdir>: the sdk line is read in the dotnet environment (dotnet_env)
  echo "=== $1"
  echo "time: $(utc)"
  echo "loadavg: $(cat "$LOADAVG_FILE")"
  echo "nproc: $(nproc)"
  echo "sdk: $( [ -x "$DOTNET_BIN" ] && dotnet_env "${2:-}" "$DOTNET_BIN" --version 2>/dev/null || echo none)"
  echo "os: $( . /etc/os-release 2>/dev/null && echo "${PRETTY_NAME:-unknown}" || echo unknown)"
  echo "kernel: $(uname -srm)"
  echo "disk-home: $(free_mib "$HOME_FS") MiB free ($HOME_FS)"
  echo "disk-shm: $(free_mib "$SHM_FS") MiB free ($SHM_FS)"
  echo "procs-matching: $(clean_env - python3 -I "$V13_SCRIPTS/procs-v13.py" gate --root-pid $$ --scripts "$V13_SCRIPTS" --proc "$PROC_ROOT" || true)"
}

# --- step c's timing rule, the decision (spec 2.5 items 1-4; answer 90a) ----------------------------------------------
stepc_decide() { # stepc_decide <class: timing-only|other> <c-35c check rc> <commit id>: prints the action
  local cls=$1 c2=$2 id=${3:-} in90a=0 x
  for x in $STEPC_90A_COMMITS; do [ "$id" != "$x" ] || in90a=1; done
  if [ "$c2" != 0 ] && [ "$c2" != 10 ]; then echo stop-rerun-incomplete   # the rerun gave no answer for a stopped key
  elif [ "$cls" = timing-only ] && [ "$c2" = 0 ] && [ "$in90a" = 1 ]; then echo continue-90a
  elif [ "$cls" = timing-only ] && [ "$c2" = 0 ]; then echo stop-outside-90a
  elif [ "$cls" = timing-only ]; then echo stop-both-failed
  else echo stop-other; fi
}

# --- the freeze re-read (spec 1.2 item 5; 5.8, answer 97a) -----------------------------------------------------------
freeze_at() { # freeze_at <repo> <commit40> [<commit id>|-]: the frozen blobs and the Frontend freeze at the commit; rc 0/1
  # The 12-08 file (FROZEN_ABSENT_AT_REF) may be absent only at REF_BASE, and, under MERGE_RULE=after-commit-2 on a
  # branch based at REF_BASE, at a commit before the merge: one that contains REF_BASE, does not contain MERGE_MAIN, and
  # whose id is one of MERGE_BEFORE_IDS (or "-": a development object, read by ancestry alone). At the merge and after
  # it the file is required at its blob, like the other four.
  local repo=$1 c=$2 id=${3:--} e p b got rc=0 before=0 x
  if [ "$MERGE_RULE" = after-commit-2 ] && [ -n "${WORK_BASE:-}" ] && [ "$WORK_BASE" = "$REF_BASE" ] \
     && git -C "$repo" merge-base --is-ancestor "$REF_BASE" "$c" 2>/dev/null \
     && ! git -C "$repo" merge-base --is-ancestor "$MERGE_MAIN" "$c" 2>/dev/null; then
    if [ "$id" = - ]; then before=1; else for x in $MERGE_BEFORE_IDS; do [ "$id" != "$x" ] || before=1; done; fi
  fi
  for e in "${FROZEN[@]}"; do
    p=${e%%:*}; b=${e##*:}
    got=$(git -C "$repo" rev-parse -q --verify "$c:$p" 2>/dev/null || echo absent)
    if [ "$got" = "$b" ]; then echo "frozen OK $p $b"
    elif [ "$got" = absent ] && [ "$p" = "$FROZEN_ABSENT_AT_REF" ] && [ "$c" = "$REF_BASE" ]; then echo "frozen absent-at-reference $p (filed after $REF_BASE)"
    elif [ "$got" = absent ] && [ "$p" = "$FROZEN_ABSENT_AT_REF" ] && [ "$before" = 1 ]; then
      echo "frozen absent-before-the-merge $p (commit $id contains $REF_BASE, not $MERGE_MAIN; answer 97a)"
    else echo "frozen FAIL $p want $b found $got (commit $id)"; rc=1; fi
  done
  if git -C "$repo" diff --quiet "$FREEZE_BASE" "$c" -- "$FREEZE_PATHSPEC"; then echo "frontend freeze OK (git diff --quiet $FREEZE_BASE $c -- $FREEZE_PATHSPEC)"
  else echo "frontend freeze FAIL"; rc=1; fi
  return $rc
}

# --- docs-only commits between a step's commit and its previous gated commit (spec 1.2 item 8; 5.8, answer 97a) --------
# v13 fix 10 (answer 130a): the ids that may stand over at most ONE docs-only commit (R3 before 3c), never a merge. Held
# here beside docs_hops, not in config-v13.sh, whose DOCS_HOP_IDS (3a 3b) and DOCS_HOPS_MAX stay as they are.
# v13 fix 14 (2026-12-17, answer 160a, ruling (civ)): 4 joins it (R4 before 4, the records commit after 3g), in fix 10's
# form: one docs-only hop at most, never a merge, none of STEP_INPUT_PATHS, nothing outside docs/; by id and count, not
# pinned to R4's id (as (lxxii)(2) ruled for 3c). DOCS_HOP_ONE_ANSWER_OF names each id's answer in the merge refusal.
# Under fix 14 every other id (5 and later included) was refused: 160a was commit 4's alone (superseded by fix 15,
# below: 4a and 5 to 11). Its dated text: ../docs/docs-hop-160a-2026-12-17.md (d6e05d9d).
# v13 fix 15 (2026-12-18, answers 165a and 169a, ruling (cvii)): 165a splits commit 4 into 4a, 4b, 4c and 4d and makes
# no commit 4, so 160a's hop moves from 4 to 4a (R4 before 4a) and 4 is refused; 169a lets each of 5 to 11 stand over
# at most one docs-only commit in the same form (never a merge, no step input, nothing outside docs/; by id and count).
# 4b, 4c and 4d have no hop: each stands on the one before (its parent is its previous gated commit). The answer map
# is read with a default text, so an id without an answer cannot stop the shell (fix 14 close MN-2). Dated text:
# ../docs/docs-hop-169a-2026-12-18.md (with 165a's ../docs/split-4-165a-2026-12-18.md).
DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"
declare -gA DOCS_HOP_ONE_ANSWER_OF=([3c]=130a [4a]=160a [5]=169a [6]=169a [7]=169a [8]=169a [9]=169a [10]=169a [11]=169a)
docs_hops() { # docs_hops <repo> <from40> <to40> <commit id>: walks first parents from <from> (the commit's parent) to <to>
  # (the previous gated commit, its folder's commit-id.txt). Hops are allowed only for a step of a commit whose id is in
  # DOCS_HOP_IDS (87a: the merge and R1 before 3a, R2 before 3b), at most DOCS_HOPS_MAX, or in DOCS_HOP_ONE_IDS (130a:
  # R3 before 3c; 160a: R4 before 4a under 165a; 169a: 5 to 11), at most one and not a merge; every commit passed must
  # change nothing outside docs/ against its first parent and none of STEP_INPUT_PATHS (what a step reads from its tree
  # under docs/); a two-parent one must be the recorded merge (MERGE_RULE=after-commit-2, second parent MERGE_MAIN,
  # $MERGE_DIR/$MERGE_ID_FILE at HASHCHECK OK naming it). Prints one "hop" line each; rc 0, 1 (refused), 2 (merge-id.txt not at its listed sum: a hash refusal,
  # run-step's 91).
  local repo=$1 c=$2 to=$3 id=${4:--} n=0 np p1 mf x ok=0 ip max=$DOCS_HOPS_MAX one=0
  if [ "$c" != "$to" ]; then
    for x in $DOCS_HOP_IDS; do [ "$id" != "$x" ] || ok=1; done
    for x in $DOCS_HOP_ONE_IDS; do [ "$id" != "$x" ] || { ok=1; one=1; max=1; }; done
    [ "$ok" = 1 ] || { echo "docs-hops FAIL: commit $id may not stand over docs-only commits (only $DOCS_HOP_IDS: the merge and R1 before 3a, R2 before 3b; 87a, 97a; 5 to 11 over one docs-only commit each; 169a; 4a over one docs-only commit, R4 before 4a; 160a, moved from 4 to 4a by 165a; and 3c over one docs-only commit, R3 before 3c; 130a)"; return 1; }
  fi
  while [ "$c" != "$to" ]; do
    n=$((n + 1))
    [ "$n" -le "$max" ] || { echo "docs-hops FAIL: $to not reached within $max first-parent steps"; return 1; }
    p1=$(git -C "$repo" rev-parse -q --verify "$c^1" 2>/dev/null) || { echo "docs-hops FAIL: $c has no parent ($to not reached)"; return 1; }
    np=$(git -C "$repo" rev-list --parents -n1 "$c" | wc -w)
    git -C "$repo" diff --quiet "$p1" "$c" -- . ":(exclude)${MERGE_PREFIX%/}" || { echo "docs-hops FAIL: $c changes paths outside $MERGE_PREFIX against its first parent"; return 1; }
    for ip in $STEP_INPUT_PATHS; do
      git -C "$repo" diff --quiet "$p1" "$c" -- "$ip" || { echo "docs-hops FAIL: $c changes $ip, a step input, against its first parent"; return 1; }
    done
    if [ "$np" = 3 ]; then
      [ "$one" = 0 ] || { echo "docs-hops FAIL: $c is a merge; commit $id may stand over one docs-only commit only (${DOCS_HOP_ONE_ANSWER_OF[$id]:-no answer mapped})"; return 1; }
      [ "$MERGE_RULE" = after-commit-2 ] || { echo "docs-hops FAIL: $c is a merge, MERGE_RULE=$MERGE_RULE"; return 1; }
      [ "$(git -C "$repo" rev-parse "$c^2")" = "$MERGE_MAIN" ] || { echo "docs-hops FAIL: merge $c's second parent is not $MERGE_MAIN"; return 1; }
      mf=$MERGE_DIR/$MERGE_ID_FILE
      hc "$mf" 2> /dev/null || { echo "docs-hops FAIL: $mf: HASHCHECK FAIL (the session lists it after the merge)"; return 2; }
      [ "$(awk -F'\t' '$1=="merge"{print $2}' "$mf")" = "$c" ] || { echo "docs-hops FAIL: $mf does not name $c"; return 1; }
      echo "hop $c merge (parents $p1 $MERGE_MAIN; $mf; docs only)"
    elif [ "$np" = 2 ]; then echo "hop $c docs-only (parent $p1)"
    else echo "docs-hops FAIL: $c has $((np - 1)) parents"; return 1; fi
    c=$p1
  done
  return 0
}

# --- step c's owner record (v13 fix 11; answer 136a, ruling (lxxvii); per commit since v13 fix 13, answer 147a, ruling
# (lxxxviii); spec 2.5) -------------------------------------------------------------------------------------------------
# The ids whose step c, stopped on the timing test alone with its same-binary 35c rerun passing outside 90a (run-step's
# stop-outside-90a: c/STEPC.txt 'stop'), still hands c -> c-35c to the label map, under the owner's answer filed in the
# commit folder as STEPC_OWNER_FILE and listed before step d's first launch there (commit-candidate reads it). Held here
# beside docs_hops, not in config-v13.sh, whose STEPC_90A_COMMITS (90a) stays as it is. Each answer is for its own commit
# only (136a: 3c; 147a: 3e; 170a: 4a-4d, v13 fix 15); every id not in the table (3d, 3f, 3g; 4, 5 to 11) keeps 90a's
# end. A dated text is pinned by its
# SHA-256 (a change is a new text at a new path and a new v13 list).
# v13 fix 13 (2026-12-16, answer 147a, ruling (lxxxviii)): fix 11's single answer (STEPC_OWNER_IDS="3c",
# STEPC_OWNER_ANSWER, STEPC_OWNER_TEXT, STEPC_OWNER_TEXT_SHA256, STEPC_OWNER_PRIOR_LIST) is now this per-commit table,
# one stepc_owner_row line per commit id: <id> <answer> <dated text under v13/docs> <its pinned sha256> <the prior list>
# <the fix that superseded it (for a row whose prior list is '-': the fix that added the row)> <the ruling>. 3c's row
# holds fix 11's values unchanged; 3e's is 147a's. STEPC_OWNER_IDS is the table's ids in its order. The prior list is
# the v13 list under which the commit's steps a, b, c and c-35c were taken, superseded by the named fix:
# commit-candidate accepts it in place of the current list for steps a, b and c only, of that commit, on the owner route
# (c/STEPC.txt 'stop'); d and the e steps name the current list (136a: "the stage goes on to d and the three e steps and
# the commit"; ruling (lxxvii): a, b, c and c-35c kept as taken; 147a: "carries 3e's a-c"; ruling (lxxxviii): "the
# carry of b1/c3e-g a, b, c, c-35c under the list they were taken with").
STEPC_OWNER_FILE=stepc-owner.txt
STEPC_OWNER_IDS=""
declare -gA STEPC_OWNER_ANSWER_OF=() STEPC_OWNER_TEXT_OF=() STEPC_OWNER_TEXT_SHA256_OF=() STEPC_OWNER_PRIOR_LIST_OF=() \
  STEPC_OWNER_FIX_OF=() STEPC_OWNER_RULING_OF=()
stepc_owner_row() { # stepc_owner_row <id> <answer> <dated text name> <its sha256> <prior list> <fix> <ruling>: one row
  STEPC_OWNER_IDS="${STEPC_OWNER_IDS:+$STEPC_OWNER_IDS }$1"
  STEPC_OWNER_ANSWER_OF[$1]=$2
  STEPC_OWNER_TEXT_OF[$1]=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd -P)/docs/$3
  STEPC_OWNER_TEXT_SHA256_OF[$1]=$4
  # close of v13 fix 15 (2026-12-18, selftest review should-fix 1): a prior list '-' means none and is held empty, so
  # commit-candidate's carry test ([ -n "$carry" ]) is false and no env.txt line can match it; any other value as given
  if [ "$5" = - ]; then STEPC_OWNER_PRIOR_LIST_OF[$1]=""; else STEPC_OWNER_PRIOR_LIST_OF[$1]=$5; fi
  STEPC_OWNER_FIX_OF[$1]=$6
  STEPC_OWNER_RULING_OF[$1]=$7
}
stepc_owner_row 3c 136a stepc-owner-136a-2026-12-15.md 280cdf1f503492e1fd7dd0841a2ba6f022be383f4a65a43c61571e432ad3cd4c \
  c67f0b3d9b035e58a1a049848e50bb39ac560633858021096143fa33d2d90407 11 '(lxxvii)'
stepc_owner_row 3e 147a stepc-owner-147a-2026-12-16.md 164c6e92ffe2f7866a358eb07041cfffe18d2eee4ed3611d784acda5967151d6 \
  ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc 13 '(lxxxviii)'
# v13 fix 15 (2026-12-18, answer 170a, ruling (cvii)): rows 4a, 4b, 4c and 4d (165a's split of commit 4), each answer
# 170a, given up front: one dated text, ../docs/stepc-owner-170a-2026-12-18.md, pinned here. A timing-only
# fail-then-pass continues with both takings reported; both failing still stops; every other branch as for 3c and 3e.
# Their prior list is '-', none: 170a comes before 4a's candidate stage, so each lettered commit's seven steps run under
# one v13 list and no carry is needed. commit-candidate reads a row's prior list only for a step whose env.txt names
# another list than the current one (on the owner route); run-step writes a 64-hex sum there, never '-', so such a step
# is refused as for an id outside the table. The fix column names the fix that added the row (15). 3c's and 3e's rows
# are unchanged; ids outside the table (4, which 165a does not make, and 5 to 11) keep 90a's end.
# Close of v13 fix 15 (2026-12-18, selftest review should-fix 1): stepc_owner_row holds the '-' as an empty prior list,
# so commit-candidate finds no carry for 4a-4d whatever a step's env.txt names, even 'B1_LIST_SHA256=-' (9z11).
stepc_owner_row 4a 170a stepc-owner-170a-2026-12-18.md 601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af - 15 '(cvii)'
stepc_owner_row 4b 170a stepc-owner-170a-2026-12-18.md 601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af - 15 '(cvii)'
stepc_owner_row 4c 170a stepc-owner-170a-2026-12-18.md 601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af - 15 '(cvii)'
stepc_owner_row 4d 170a stepc-owner-170a-2026-12-18.md 601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af - 15 '(cvii)'
stepc_owner_listed() { # stepc_owner_listed <commit id>: rc 0 when the id is a row of the table
  local x
  for x in $STEPC_OWNER_IDS; do [ "${1:-}" != "$x" ] || return 0; done
  return 1
}
stepc_owner_expect() { # stepc_owner_expect <commit folder> <commit id>: prints the record the folder's figures give, 4
  # TAB-separated lines: commit <id> <commit40 of commit-id.txt>; answer <the id's answer> <its dated text> <its pinned
  # sum>; first c outcome= duration= (c/timing.txt line 1) wideMs= baselineMs= ratio= (line 2); rerun c-35c outcome=
  # duration= (c-35c/timing.txt line 1) check-step.rc=<c-35c/check-step.rc>; an id not in the table: one line on stderr,
  # rc 2 (v13 fix 13)
  local cd=$1 id=$2 rx='s/^timing [^ ]* outcome=\([A-Za-z]*\) duration=\([^ ]*\)$/outcome=\1\tduration=\2/p'
  stepc_owner_listed "$id" || { echo "stepc-owner-expect: commit $id is not in STEPC_OWNER_IDS ($STEPC_OWNER_IDS)" >&2; return 2; }
  printf 'commit\t%s\t%s\n' "$id" "$(awk -F'\t' 'NF==2{print $2; exit}' "$cd/$COMMIT_ID_FILE")"
  printf 'answer\t%s\t%s\t%s\n' "${STEPC_OWNER_ANSWER_OF[$id]}" "${STEPC_OWNER_TEXT_OF[$id]}" "${STEPC_OWNER_TEXT_SHA256_OF[$id]}"
  printf 'first\tc\t%s\t%s\n' "$(sed -n "1$rx" "$cd/c/timing.txt")" \
    "$(sed -n '2s/^times wide=[0-9]* wideMs=\([0-9]*\) baselineMs=\([0-9]*\) baseline=[0-9]* ratio=\([0-9.]*\)$/wideMs=\1\tbaselineMs=\2\tratio=\3/p' "$cd/c/timing.txt")"
  printf 'rerun\tc-35c\t%s\tcheck-step.rc=%s\n' "$(sed -n "1$rx" "$cd/c-35c/timing.txt")" "$(cat "$cd/c-35c/check-step.rc")"
}
stepc_owner() { # stepc_owner <commit folder> <commit id> [<UTC>]: one "stepc-owner OK" line and rc 0 when step c's stop is
  # answered by the folder's owner record (the id's row: 136a for 3c, 147a for 3e), else one "stepc-owner REFUSED:
  # <reason>" line and rc 1. Branches, in order: the id in STEPC_OWNER_IDS (the table); c/STEPC.txt 'stop' at
  # c/check-step.rc 10; the timing key (c|TIMING_PROJECT|TIMING_FQN) the only stop key of c/check-stops.tsv, c/timing.txt
  # the failed taking with its times; c-35c at its hashes, check-step.rc 0 and its timing outcome Passed (else both
  # takings failed), c-35c/STEPC.txt run-step's stop-outside-90a line naming the id; the id's dated text at its pinned
  # sum; the record present, naming the id's answer (v13 fix 13: its own branch), byte-equal to stepc_owner_expect, at
  # HASHCHECK OK and in a recorded cont list by <UTC> (listed_by; commit-candidate passes step d's first launch in the
  # folder, else now).
  local cd=$1 id=${2:--} lim=${3:-} keys l1 l2 re1 re2 r o rec when an tx ts ra
  [ -n "$lim" ] || lim=$(utc)
  stepc_owner_listed "$id" || { echo "stepc-owner REFUSED: commit $id is not in STEPC_OWNER_IDS ($STEPC_OWNER_IDS; the per-commit owner table, each answer for its own commit only): 90a's end, the 35c/73a stop"; return 1; }
  an=${STEPC_OWNER_ANSWER_OF[$id]}; tx=${STEPC_OWNER_TEXT_OF[$id]}; ts=${STEPC_OWNER_TEXT_SHA256_OF[$id]}
  [ -f "$cd/c/STEPC.txt" ] && [ "$(cat "$cd/c/STEPC.txt")" = stop ] || { echo "stepc-owner REFUSED: $cd/c/STEPC.txt does not read 'stop'"; return 1; }
  [ -f "$cd/c/check-step.rc" ] && [ "$(cat "$cd/c/check-step.rc")" = 10 ] || { echo "stepc-owner REFUSED: $cd/c/check-step.rc is not 10"; return 1; }
  keys=$( [ ! -f "$cd/c/check-stops.tsv" ] || cut -f1 "$cd/c/check-stops.tsv" | LC_ALL=C sort -u )
  [ "$keys" = "c|$TIMING_PROJECT|$TIMING_FQN" ] || { echo "stepc-owner REFUSED: c/check-stops.tsv holds a stop key other than the timing test $TIMING_FQN, or none: not a timing-only stop"; return 1; }
  l1=$( [ ! -f "$cd/c/timing.txt" ] || sed -n 1p "$cd/c/timing.txt" ); l2=$( [ ! -f "$cd/c/timing.txt" ] || sed -n 2p "$cd/c/timing.txt" )
  re1='^timing [^ ]+ outcome=Failed duration=[^ ]+$'; re2='^times wide=[0-9]+ wideMs=[0-9]+ baselineMs=[0-9]+ baseline=[0-9]+ ratio=[0-9.]+$'
  [[ $l1 =~ $re1 ]] && [[ $l2 =~ $re2 ]] || { echo "stepc-owner REFUSED: c/timing.txt does not hold the first taking's failure with its times"; return 1; }
  [ -f "$cd/c-35c/hashes.txt" ] && (cd "$cd/c-35c" && sha256sum -c --status hashes.txt) || { echo "stepc-owner REFUSED: $cd/c-35c/hashes.txt does not check"; return 1; }
  r=$( [ -f "$cd/c-35c/check-step.rc" ] && cat "$cd/c-35c/check-step.rc" || echo missing)
  o=$( [ -f "$cd/c-35c/timing.txt" ] && sed -n '1s/^timing [^ ]* outcome=\([A-Za-z]*\) duration=[^ ]*$/\1/p' "$cd/c-35c/timing.txt" || true)
  [ "$r" = 0 ] && [ "$o" = Passed ] || { echo "stepc-owner REFUSED: the 35c rerun did not pass (c-35c/check-step.rc $r, timing outcome ${o:-none}): both takings failed, a stop ($an: both failing still stops)"; return 1; }
  [ -f "$cd/c-35c/STEPC.txt" ] && grep -qx "STEPC fail-then-pass first=.* rerun=passed (.*) outside 90a's scope (commit $id): the 35c/73a stop" "$cd/c-35c/STEPC.txt" \
    || { echo "stepc-owner REFUSED: $cd/c-35c/STEPC.txt is not run-step's fail-then-pass stop outside 90a for commit $id"; return 1; }
  [ -f "$tx" ] && [ "$(sha "$tx")" = "$ts" ] || { echo "stepc-owner REFUSED: the dated text $tx is not at its pinned sum $ts"; return 1; }
  rec=$cd/$STEPC_OWNER_FILE
  [ -f "$rec" ] || { echo "stepc-owner REFUSED: $rec missing (answer $an's owner record, filed and listed in the cont list before step d's first launch)"; return 1; }
  # v13 fix 13 (147a): the record's answer is the table's for this id (136a in 3c's folder, 147a in 3e's), by its own branch
  ra=$(awk -F'\t' '$1=="answer"{print $2; exit}' "$rec")
  [ "$ra" = "$an" ] || { echo "stepc-owner REFUSED: $rec names answer ${ra:-none}, not answer $an, the table's for commit $id (each answer is for its own commit)"; return 1; }
  stepc_owner_expect "$cd" "$id" | cmp -s - "$rec" || { echo "stepc-owner REFUSED: $rec is not the owner record of this folder's figures (lib-v13.sh stepc-owner-expect prints it)"; return 1; }
  hc "$rec" || { echo "stepc-owner REFUSED: $rec: HASHCHECK FAIL (not in the cont list at its sum)"; return 1; }
  when=$(listed_by "$rec" "$lim") || { echo "stepc-owner REFUSED: $rec was not in a recorded cont list by step d's first launch ($lim)"; return 1; }
  echo "stepc-owner OK commit $id: answer $an ($tx $ts); first taking $(sed -n 1p "$cd/c/timing.txt" | cut -d' ' -f3-) $(sed -n 2p "$cd/c/timing.txt" | cut -d' ' -f2-); 35c rerun $(sed -n 1p "$cd/c-35c/timing.txt" | cut -d' ' -f3-), check-step.rc 0; record $rec $(sha "$rec") listed by $when (limit $lim); label c -> c-35c"
}

# --- answer 140a's B-1 reference list from commit 3e (v13 fix 12; answers 140a and 105a; spec 2.6 item 3, N-33, N-34) --
# config-v13.sh's B1REF_LIST (105a's companion list of 2026-12-12) stays as it is and is the list of every commit before
# B1REF_EXT_FROM. From that id on (3e and every later id of B1REF_COMMIT_ORDER) a commit's step d, and its development
# checks (devcheck-v13.py --b1ref-list "$(lib-v13.sh b1ref-list-for <id>)"), read the list below in its place: 105a's
# rows but ff2-arrow-destructured's, which reads it against the reference to 3d and against its manifest from 3e (140a,
# "the new reference list"). Its proof of having been written in time is its own (140a, "the change to the 'written before
# commit 1' proof"): at its pinned sum, at HASHCHECK OK, of 105a's form, and in a recorded cont list by the first launch
# of a commit after B1REF_EXT_BASE (commit 3d, o3d, on which 3e sits; launch-events.log's first start line whose commit=
# descends from it, else now); config's list keeps 105a's "before commit 1", checked by run-step as before. Held here
# beside DOCS_HOP_ONE_IDS and STEPC_OWNER_IDS, not in config-v13.sh (ruling (lxxxiv): config not edited). A change is a
# new list at a new path, a new pin and a new v13 list.
# v13 fix 14 (2026-12-17, answer 161a, ruling (civ)): the B-1 commit order is held here, extended past 3g to commits 4 to
# 11 (164a's map: 4 expressions, 5 statements, 6 functions and classes, 7 modules, 8 eval, 9 deferral and tiering, 10
# the bridge out, 11 tests and records). config-v13.sh's B1REF_COMMIT_ORDER (spec 2.6 item 3: 1 1a 1b 1c 2 3a 3b 3c 3d
# 3e 3f 3g) is not edited; when it holds exactly those 12 ids (or already this order: lib sourced again), it is set here
# to B1REF_COMMIT_ORDER_161A, so every script that sources lib (run-step's step d, prestart, b1ref_list_for,
# b1ref_ext_governs, b1ref_ext_check and the check-step calls they make) reads the extended order; any other value is
# left as it is (4 to 11 then stay outside it and are refused, as before). 'lib-v13.sh b1ref-order' prints it (for
# devcheck-v13.py --b1ref-order). 'to-commit *' of a B-1 reference list is now commit 11: 105a's '1 * reference' and
# '3a * manifest' rows and 140a's '3e * manifest' and '3a * manifest' rows reach 11; from 3e on 140a's list is the one
# read (b1ref_ext_governs), so at 4 to 11 both probes are read against their manifests. Commits 4 to 11 take 3e's route
# (B1REF_EXT_FROM, the pin, the base and the proof unchanged); 1 to 3g read exactly as before. Dated texts:
# ../docs/b1ref-order-161a-2026-12-17.md (6993916e) and, for b1ref_ext_first below,
# ../docs/b1ref-ext-first-162a-2026-12-17.md (bf9f9fbc) (fix 14 close RS-2).
# v13 fix 15 (2026-12-18, answer 165a, ruling (cvii)): commit 4 is split into 4a, 4b, 4c and 4d and is not made, so the
# order read is B1REF_COMMIT_ORDER_165A (4 replaced by 4a-4d), set as 161a's was: over config's exact 12 ids, or over
# 161a's or 165a's order already set (lib sourced again); any other value is left as it is. 4 is then outside it
# (b1ref-list-for rc 2, b1ref_ext_check refused, run-step's step d rc 2). 'to-commit *' is still commit 11. 4a to 4d
# take 3e's route (140a's list, its pin, base and proof) as 4 did; 1 to 3g read exactly as before.
# B1REF_COMMIT_ORDER_161A is kept as a name. Dated text: ../docs/split-4-165a-2026-12-18.md.
B1REF_COMMIT_ORDER_CONFIG_161A="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g"
B1REF_COMMIT_ORDER_161A="$B1REF_COMMIT_ORDER_CONFIG_161A 4 5 6 7 8 9 10 11"
B1REF_COMMIT_ORDER_165A="$B1REF_COMMIT_ORDER_CONFIG_161A 4a 4b 4c 4d 5 6 7 8 9 10 11"
case "${B1REF_COMMIT_ORDER:-}" in
  "$B1REF_COMMIT_ORDER_CONFIG_161A"|"$B1REF_COMMIT_ORDER_161A"|"$B1REF_COMMIT_ORDER_165A") B1REF_COMMIT_ORDER=$B1REF_COMMIT_ORDER_165A ;;
esac
B1REF_EXT_FROM=3e
B1REF_EXT_ANSWER=140a
B1REF_EXT_LIST=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd -P)/docs/b1probe-ref-2026-12-16-140a.tsv
B1REF_EXT_SHA256=d4a690f47914466414df25538bcc20b401e69045b836a85abad5c78bf76e9a28
B1REF_EXT_BASE=34e40da4a6091e5935650fb0a2aa585e0d5e4225
b1ref_ext_governs() { # b1ref_ext_governs <commit id>: rc 0 when the id is B1REF_EXT_FROM or a later id of
  # B1REF_COMMIT_ORDER, 1 when an earlier one, 2 when the order does not hold it
  local id=${1:-} i=0 n=-1 f=-1 x
  for x in $B1REF_COMMIT_ORDER; do [ "$x" != "$id" ] || n=$i; [ "$x" != "$B1REF_EXT_FROM" ] || f=$i; i=$((i + 1)); done
  [ "$n" -ge 0 ] && [ "$f" -ge 0 ] || return 2
  [ "$n" -ge "$f" ]
}
b1ref_list_for() { # b1ref_list_for <commit id>: prints the list that commit's step d and development checks read; rc 2
  # (and nothing on stdout) for an id outside B1REF_COMMIT_ORDER
  local r=0
  b1ref_ext_governs "${1:-}" || r=$?
  case $r in
    0) echo "$B1REF_EXT_LIST" ;;
    1) echo "$B1REF_LIST" ;;
    *) echo "b1ref-list-for: commit ${1:-} is not in B1REF_COMMIT_ORDER ($B1REF_COMMIT_ORDER)" >&2; return 2 ;;
  esac
}
b1ref_ext_first() { # prints the time of launch-events.log's first start line whose commit= descends from B1REF_EXT_BASE
  # in $REPO and is not it, rc 0; nothing, rc 0, when the log is absent or names no such launch. v13 fix 14 (2026-12-17,
  # answer 162a, ruling (civ); fix 12 close M-1): a base that does not resolve in $REPO (the log present), or a start
  # line before that first launch whose commit does not resolve there, is refused, not skipped: one reason on stdout,
  # rc 1 (b1ref_ext_check refuses with it). A line after that first launch is not judged (it cannot change the limit).
  # The whole of awk's output is read (no early exit), so awk never writes into a closed pipe.
  local lf=$LOGS/launch-events.log
  [ -f "$lf" ] || return 0
  [ -n "$(git -C "$REPO" rev-parse -q --verify "$B1REF_EXT_BASE^{commit}" || true)" ] \
    || { echo "the base B1REF_EXT_BASE $B1REF_EXT_BASE cannot be resolved in $REPO, so the first launch of a commit after it cannot be found (answer 162a: refused, not skipped)"; return 1; }
  awk '$2=="start" { for (i=3;i<=NF;i++) if (index($i, "commit=") == 1) { print $1, substr($i, 8); break } }' "$lf" \
    | { out="" r=0
        while read -r t c; do
          [ -z "$out" ] || continue
          [ "$c" != "$B1REF_EXT_BASE" ] || continue
          if [ -z "$(git -C "$REPO" rev-parse -q --verify "$c^{commit}" || true)" ]; then
            out="launch-events.log's start line at $t names commit=$c, which cannot be resolved in $REPO, so the first launch of a commit after $B1REF_EXT_BASE cannot be found (answer 162a: refused, not skipped)"; r=1
          elif git -C "$REPO" merge-base --is-ancestor "$B1REF_EXT_BASE" "$c"; then out=$t; fi
        done
        [ -z "$out" ] || echo "$out"
        exit "$r"; }
}
b1ref_ext_check() { # b1ref_ext_check <commit id> [<UTC>]: one "b1ref-ext OK" line and rc 0 when answer 140a's list may
  # be read at that commit's step d in place of config's, else one "b1ref-ext REFUSED: <reason>" line and rc 1.
  # Branches, in order: the id in B1REF_COMMIT_ORDER; the id at or after B1REF_EXT_FROM; the list present; at its pinned
  # sum; at HASHCHECK OK; of 105a's list's form (check-step-v13.py b1ref-check, the B-1 order (lib's since v13 fix 14)
  # and config's probes); in a recorded
  # cont list (listed_by) by <UTC>, default the first launch of a commit after B1REF_EXT_BASE (b1ref_ext_first), else now;
  # v13 fix 14 (162a): with no <UTC>, b1ref_ext_first's refusal (an unresolved base or start line) is this one's.
  local id=${1:-} lim=${2:-} r=0 got br when which
  b1ref_ext_governs "$id" || r=$?
  [ "$r" != 2 ] || { echo "b1ref-ext REFUSED: commit $id is not in B1REF_COMMIT_ORDER ($B1REF_COMMIT_ORDER)"; return 1; }
  [ "$r" = 0 ] || { echo "b1ref-ext REFUSED: commit $id comes before $B1REF_EXT_FROM: config's B1REF_LIST (answer 105a's list) is its list, not answer $B1REF_EXT_ANSWER's"; return 1; }
  [ -f "$B1REF_EXT_LIST" ] || { echo "b1ref-ext REFUSED: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST is missing"; return 1; }
  got=$(sha "$B1REF_EXT_LIST")
  [ "$got" = "$B1REF_EXT_SHA256" ] || { echo "b1ref-ext REFUSED: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST is not at its pinned sum $B1REF_EXT_SHA256 (found $got): an edited list"; return 1; }
  hc "$B1REF_EXT_LIST" || { echo "b1ref-ext REFUSED: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST: HASHCHECK FAIL (not in the cont list at its sum)"; return 1; }
  br=$(clean_env - python3 -I "$V13_SCRIPTS/check-step-v13.py" b1ref-check --b1ref-list "$B1REF_EXT_LIST" --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES") \
    || { echo "b1ref-ext REFUSED: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST is not of answer 105a's list's form: $br"; return 1; }
  if [ -n "$lim" ]; then which="given"
  else
    lim=$(b1ref_ext_first) || { echo "b1ref-ext REFUSED: $lim"; return 1; }
    if [ -n "$lim" ]; then which="the first launch of a commit after $B1REF_EXT_BASE"; else lim=$(utc); which="now: no launch of a commit after $B1REF_EXT_BASE"; fi
  fi
  when=$(listed_by "$B1REF_EXT_LIST" "$lim") || { echo "b1ref-ext REFUSED: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST was not in a recorded cont list by $lim ($which; $B1REF_EXT_ANSWER: written before commit $B1REF_EXT_FROM)"; return 1; }
  echo "b1ref-ext OK commit $id: answer $B1REF_EXT_ANSWER's list $B1REF_EXT_LIST $got (pinned) in place of config's B1REF_LIST $B1REF_LIST from commit $B1REF_EXT_FROM; in the cont list recorded at $when, by $lim ($which)"
}

# --- archsize (spec 4.8)---------------------------------------------------------------------------------------------
archsize_line() { # archsize_line <repo> <commit40>: "<MiB> <files> <bytes>"
  local bytes files
  bytes=$(git -C "$1" archive --format=tar "$2" | wc -c)
  files=$(git -C "$1" ls-tree -r --name-only "$2" | wc -l)
  echo "$(( (bytes + 1048575) / 1048576 )) $files $bytes"
}

if [ "${BASH_SOURCE[0]}" = "$0" ]; then
  fn=${1:-}; shift || true
  case "$fn" in
    v13c|hc|dep|cont_record|cont_check|live|utc|confine|freeze_at|docs_hops|stepc_owner|stepc_owner_expect) "$fn" "$@" ;;
    stepc-owner) stepc_owner "$@" ;;
    stepc-owner-expect) stepc_owner_expect "$@" ;;
    b1ref-order) echo "$B1REF_COMMIT_ORDER" ;;
    b1ref-list-for) b1ref_list_for "$@" ;;
    b1ref-ext-check) b1ref_ext_check "$@" ;;
    cont-record) cont_record ;;
    cont-check) cont_check ;;
    listed-by) listed_by "$@" ;;
    dotnet-env) dt=$(dotnet_tmp "${1:-}") || exit 2; shift; dotnet_env "$dt" "$@" ;;
    clean-env) if [ "${1:-}" = - ]; then shift; clean_env - "$@"; else dt=$(dotnet_tmp "${1:-}") || exit 2; shift; clean_env "$dt" "$@"; fi ;;
    *) echo "usage: lib-v13.sh v13c|hc|dep|cont-record|cont-check|live|utc|listed-by|confine|freeze_at|docs_hops|stepc-owner|stepc-owner-expect|b1ref-order|b1ref-list-for|b1ref-ext-check|dotnet-env|clean-env ..." >&2; exit 2 ;;
  esac
fi
