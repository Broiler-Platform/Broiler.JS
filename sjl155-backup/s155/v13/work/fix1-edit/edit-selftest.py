# v13-fix1 (after RB-3's smoke): selftest-v13.sh edits, exact replacements only.
import sys
p = sys.argv[1]; s = open(p, encoding="utf-8").read()
def rep(old, new, n=1):
    global s
    assert s.count(old) == n, (old[:80], s.count(old)); s = s.replace(old, new)

rep("""# stops a commit's step; a commit id recorded as not made), 19o (91) and 19p-19q (docs-only hops: a step input, an id).
""", """# stops a commit's step; a commit id recorded as not made), 19o (91) and 19p-19q (docs-only hops: a step input, an id).
# v13 fixer after RB-3's smoke: the fake dotnet records the environment of its last call of each kind; 2h-2j check that
# run-v13.sh's stop-servers runs in lib-v13.sh's dotnet_env (not the caller's environment), 16a2-16a3 that run-step's
# build, stop-servers and the machine record's sdk line share it.
""")

rep("""d=$(dirname "$0"); echo "fake dotnet $*" >> "$d/dotnet.log"
""", """d=$(dirname "$0"); echo "fake dotnet $*" >> "$d/dotnet.log"
# the environment of the last call of each kind (2h-2j, 16a2-16a3: the dotnet environment, spec 1.2 item 4, 4.2)
case "${1:-}" in build-server) en=build-server ;; build) en=build ;; test) en=test ;; --version) en=version ;; *) en=other ;; esac
env | LC_ALL=C sort > "$d/env-$en.txt"
""")

rep("""t "2g runs.tsv has four rows" 4 "$(grep -c . "$LG/runs.tsv")"
""", """t "2g runs.tsv has four rows" 4 "$(grep -c . "$LG/runs.tsv")"
# stop-servers' dotnet in the dotnet environment (lib-v13.sh dotnet_env), never the caller's: a run started with a
# session-shaped environment (RB-3's smoke-1: telemetry on, TMPDIR=/tmp; here a TMPDIR under the run folder)
mkdir -p "$ROOT/session-tmp"; rm -f "$ROOT/fake/env-build-server.txt"
env LANG=C.UTF-8 LANGUAGE=en LC_ALL=C.UTF-8 LC_CTYPE=C.UTF-8 BROILER_SELFTEST_X=1 TZ=Europe/Berlin TMPDIR="$ROOT/session-tmp" \\
  NUGET_SCRATCH="$ROOT/session-tmp/ns" DOTNET_CLI_TELEMETRY_OPTOUT=0 DOTNET_NOLOGO=0 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=0 \\
  bash "$HERE/run-v13.sh" L5 -- true > /dev/null 2>&1 || true
E5=$ROOT/env-stop-L5.txt; cp "$ROOT/fake/env-build-server.txt" "$E5" 2>/dev/null || : > "$E5"
xl() { if grep -qxF -- "$1" "$2"; then echo yes; else echo no; fi; }
t "2h stop-servers ran the fake dotnet (its environment recorded)" yes "$([ -s "$E5" ] && echo yes || echo no)"
t "2h stop-servers: DOTNET_CLI_TELEMETRY_OPTOUT=1" yes "$(xl DOTNET_CLI_TELEMETRY_OPTOUT=1 "$E5")"
t "2h stop-servers: DOTNET_NOLOGO=1" yes "$(xl DOTNET_NOLOGO=1 "$E5")"
t "2h stop-servers: DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1" yes "$(xl DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 "$E5")"
t "2h stop-servers: TMPDIR is BUILD/.tmp-<label>" yes "$(xl "TMPDIR=$ROOT/build/.tmp-L5" "$E5")"
t "2h stop-servers: NUGET_SCRATCH under it" yes "$(xl "NUGET_SCRATCH=$ROOT/build/.tmp-L5/NuGetScratch" "$E5")"
t "2h stop-servers: TZ=UTC" yes "$(xl TZ=UTC "$E5")"
t "2h stop-servers: no LANG, LANGUAGE, LC_* or BROILER_* variable" no "$(has '^(LANG|LANGUAGE|LC_[A-Za-z_]+|BROILER_[A-Za-z0-9_]+)=' "$E5")"
t "2h stop-servers: DOTNET_ROOT and the three build-server settings as run-step's" 4 "$(grep -cxF -e "DOTNET_ROOT=$ROOT/fake" -e MSBUILDDISABLENODEREUSE=1 -e DOTNET_CLI_USE_MSBUILD_SERVER=0 -e UseSharedCompilation=false "$E5")"
t "2h stop-servers: PATH led by the dotnet folder" yes "$(has "^PATH=$ROOT/fake:" "$E5")"
t "2i nothing written in the caller's TMPDIR" 0 "$(find "$ROOT/session-tmp" -mindepth 1 | wc -l)"
t "2i the label's dotnet folder and its NuGet scratch made under BUILD" yes "$([ -d "$ROOT/build/.tmp-L5/NuGetScratch" ] && echo yes || echo no)"
t "2i the run's stop-servers line" yes "$(has 'stop-servers: done, remaining:' <(tail -1 "$GL"))"
t "2j dotnet_env refuses a folder outside BUILD (2)" 2 "$(rc_of bash -c '. "$1"; dotnet_env "$2" true' st "$L" "$ROOT/notbuild")"
t "2j dotnet_env refuses a .. part (2)" 2 "$(rc_of bash -c '. "$1"; dotnet_env "$2" true' st "$L" "$ROOT/build/../notbuild2")"
t "2j neither folder made" no "$([ -e "$ROOT/notbuild" ] || [ -e "$ROOT/notbuild2" ] && echo yes || echo no)"
t "2j lib-v13.sh dotnet-env refuses a label with a / (2)" 2 "$(rc_of bash "$L" dotnet-env a/b true)"
""")

rep("""t "16a hashes.txt covers disk.log, watchdog.txt and the exit file" 3 "$(grep -cE '  \\./logs/(disk\\.log|watchdog\\.txt|ref-c\\.exit\\.txt)$' "$S/ref/c/hashes.txt")"
""", """t "16a hashes.txt covers disk.log, watchdog.txt and the exit file" 3 "$(grep -cE '  \\./logs/(disk\\.log|watchdog\\.txt|ref-c\\.exit\\.txt)$' "$S/ref/c/hashes.txt")"
# the dotnet environment (spec 1.2 item 4, 4.2): run-step's build, stop-servers (2h, label L5) and the machine record's
# sdk line (the last --version call: ref-c's machine-after) carry the same assignments, the label's folder apart
EB=$ROOT/env-build-ref-c.txt; cp "$ROOT/fake/env-build.txt" "$EB" 2>/dev/null || : > "$EB"
EV=$ROOT/env-version-ref-c.txt; cp "$ROOT/fake/env-version.txt" "$EV" 2>/dev/null || : > "$EV"
dnv() { grep -E '^(DOTNET_[A-Z_]+|MSBUILDDISABLENODEREUSE|UseSharedCompilation|NUGET_[A-Z_]+|TMPDIR|TZ|LANG|LANGUAGE|LC_[A-Za-z_]+|BROILER_[A-Za-z0-9_]+)=' "$1" | sed "s|/\\.tmp-$2|/.tmp-<label>|g" | LC_ALL=C sort; }
t "16a2 run-step's build ran in the dotnet environment of its label" yes "$(xl "TMPDIR=$ROOT/build/.tmp-ref-c" "$EB")"
t "16a2 run-step's build and stop-servers' shutdown: one environment (label apart)" yes "$([ -s "$EB" ] && [ -s "$E5" ] && [ "$(dnv "$EB" ref-c)" = "$(dnv "$E5" L5)" ] && echo yes || echo no)"
t "16a3 the machine record's sdk line read in the same environment" yes "$([ -s "$EV" ] && [ "$(dnv "$EV" ref-c)" = "$(dnv "$E5" L5)" ] && echo yes || echo no)"
t "16a3 machine-before.txt's sdk line" yes "$(has '^sdk: 10\\.0\\.100-selftest$' "$S/ref/c/logs/machine-before.txt")"
""")
open(p, "w", encoding="utf-8").write(s)
print("selftest edited")
