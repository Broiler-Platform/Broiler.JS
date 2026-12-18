# v13 fix 3: exact replacements in selftest-v13.sh (each old text must occur once). python3 -I -B edit-selftest.py <file>
import sys
p = sys.argv[1]; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, old[:80]
    s = s.replace(old, new)

# header
rep("""# with TMP and TEMP equal to TMPDIR; 20a that no recorded call saw it; 20b that no file of the run folder holds its value.
""", """# with TMP and TEMP equal to TMPDIR; 20a that no recorded call saw it; 20b that no file of the run folder holds its value.
# v13 fix 3: every python3 call of the stage scripts runs in lib-v13.sh clean_env ('env -i', HOME, USER, LOGNAME, SHELL,
# PATH=/usr/local/bin:/usr/bin:/bin, TZ=UTC, TMPDIR/TMP/TEMP the label's folder): 2l takes clean_env by hand (a python
# recorder that writes only allowlisted values, whether FAKE_TEST_TOKEN is set and a count of other names), with a
# control call outside it; the fixture's fake compare_parse_corpus.py and classify_c.py add one line per call to
# fake/planted.log (whether FAKE_TEST_TOKEN is set, its name only), and 18o checks that steps a and b ran them without
# it, with a by-hand control call of each outside clean_env that sees it; 21 reads the stage scripts and finds no python3
# call outside clean_env, pyclean or dotnet_env but procs-v13.py measure (with a control copy holding a bare call).
""")

# fake classify_c.py
rep("""cat > "$PC/classify_c.py" <<'EOF'
import gzip, os, sys
# the self-test's classify_c.py: <records> <manifest> <base c> <after c> <base d1> <after d1> <out> --codes <f> ...
a = sys.argv[1:]
""", """cat > "$PC/classify_c.py" <<'EOF'
import gzip, os, sys
# the self-test's classify_c.py: <records> <manifest> <base c> <after c> <base d1> <after d1> <out> --codes <f> ...
# v13 fix 3: one line per call in <run>/fake/planted.log (the run folder found from this file's place: the first folder
# above it holding fake/dotnet), "classify absent|present": whether FAKE_TEST_TOKEN is set, its name only, nothing else
# of the environment. --control (18o): a by-hand call outside clean_env, "classify-control ...", and nothing more.
root = os.path.dirname(os.path.abspath(__file__))
while not os.path.isfile(os.path.join(root, "fake", "dotnet")) and root != "/":
    root = os.path.dirname(root)
kind = "classify-control" if "--control" in sys.argv[1:] else "classify"
with open(os.path.join(root, "fake", "planted.log"), "a") as f:
    f.write("%s %s\\n" % (kind, "present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
if kind != "classify":
    sys.exit(0)
a = sys.argv[1:]
""")

# fake compare_parse_corpus.py
rep("""cat > "$R/scripts/compliance/compare_parse_corpus.py" <<'EOF'
import sys
a = sys.argv[1:]
""", """cat > "$R/scripts/compliance/compare_parse_corpus.py" <<'EOF'
import os, sys
# the self-test's compare_parse_corpus.py (code of the candidate tree). v13 fix 3: one line per call in
# <run>/fake/planted.log, "compare absent|present" (whether FAKE_TEST_TOKEN is set, its name only); --control (18o): a
# by-hand call outside clean_env, "compare-control ...", and nothing more.
root = os.path.dirname(os.path.abspath(__file__))
while not os.path.isfile(os.path.join(root, "fake", "dotnet")) and root != "/":
    root = os.path.dirname(root)
kind = "compare-control" if "--control" in sys.argv[1:] else "compare"
with open(os.path.join(root, "fake", "planted.log"), "a") as f:
    f.write("%s %s\\n" % (kind, "present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
if kind != "compare":
    sys.exit(0)
a = sys.argv[1:]
""")

# 2l: clean_env by hand
rep("""t "2k dotnet_env --node refuses when NODE_BIN is not on the PATH (2)" 2 "$(rc_of bash -c '. "$1"; NODE_BIN=no-such-node-selftest; dotnet_env "$2" --node true' st "$L" "$ROOT/build/.tmp-L7")"
""", """t "2k dotnet_env --node refuses when NODE_BIN is not on the PATH (2)" 2 "$(rc_of bash -c '. "$1"; NODE_BIN=no-such-node-selftest; dotnet_env "$2" --node true' st "$L" "$ROOT/build/.tmp-L7")"
# v13 fix 3: clean_env, the cleared environment of every python3 call. The recorder writes the values of TMPDIR, TMP,
# TEMP, TZ and PATH, whether FAKE_TEST_TOKEN is set (its name only) and the number of names outside clean_env's set
# (HOME, USER, LOGNAME, SHELL, PATH, TZ, TMPDIR, TMP, TEMP, and LC_CTYPE, which python3 sets itself in the C locale);
# never another name or value.
PYREC='import os, sys
k = ("HOME", "USER", "LOGNAME", "SHELL", "PATH", "TZ", "TMPDIR", "TMP", "TEMP", "LC_CTYPE")
with open(sys.argv[1], "w") as f:
    for v in ("TMPDIR", "TMP", "TEMP", "TZ", "PATH"):
        f.write("%s=%s\\n" % (v, os.environ.get(v, "unset")))
    f.write("token %s\\n" % ("present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
    f.write("others %d\\n" % sum(1 for n in os.environ if n not in k))'
EC=$ROOT/fake/env-clean.txt
t "2l lib-v13.sh clean-env (by hand) runs python3 (rc 0)" 0 "$(rc_of bash "$L" clean-env L8 python3 -I -B -c "$PYREC" "$EC")"
t "2l clean_env: the planted token-named variable is absent (its name)" yes "$(xl 'token absent' "$EC")"
t "2l clean_env: no name outside its set (count)" yes "$(xl 'others 0' "$EC")"
t "2l clean_env: TMPDIR, TMP and TEMP the label's folder" 3 "$(grep -cxF -e "TMPDIR=$ROOT/build/.tmp-L8" -e "TMP=$ROOT/build/.tmp-L8" -e "TEMP=$ROOT/build/.tmp-L8" "$EC" || true)"
t "2l clean_env: TZ=UTC, PATH=/usr/local/bin:/usr/bin:/bin" 2 "$(grep -cxF -e TZ=UTC -e PATH=/usr/local/bin:/usr/bin:/bin "$EC" || true)"
t "2l clean-env - : no TMPDIR, TMP or TEMP, the planted name absent" yes "$(bash "$L" clean-env - python3 -I -B -c "$PYREC" "$EC" > /dev/null 2>&1 && grep -qx 'TMPDIR=unset' "$EC" && grep -qx 'TMP=unset' "$EC" && grep -qx 'TEMP=unset' "$EC" && grep -qx 'token absent' "$EC" && grep -qx 'others 0' "$EC" && echo yes || echo no)"
t "2l control: outside clean_env the recorder sees the planted name and other names" yes "$(python3 -I -B -c "$PYREC" "$EC" > /dev/null 2>&1 && grep -qx 'token present' "$EC" && grep -qE '^others [1-9][0-9]*$' "$EC" && echo yes || echo no)"
rm -f "$EC"
t "2l clean_env refuses a folder outside BUILD (2)" 2 "$(rc_of bash -c '. "$1"; clean_env "$2" true' st "$L" "$ROOT/notbuild3")"
t "2l clean_env refuses a .. part (2)" 2 "$(rc_of bash -c '. "$1"; clean_env "$2" true' st "$L" "$ROOT/build/../notbuild4")"
t "2l clean_env refuses no command (2)" 2 "$(rc_of bash -c '. "$1"; clean_env -' st "$L")"
t "2l neither refused folder made" no "$([ -e "$ROOT/notbuild3" ] || [ -e "$ROOT/notbuild4" ] && echo yes || echo no)"
""")

# 18o after 18e
rep("""t "18e both classify_c runs finished" yes "$([ -f "$S/b1/x6/b/classify-ref/unclassified.tsv" ] && [ -f "$S/b1/x6/b/classify-ref-k/differences.tsv.gz" ] && echo yes || echo no)"
""", """t "18e both classify_c runs finished" yes "$([ -f "$S/b1/x6/b/classify-ref/unclassified.tsv" ] && [ -f "$S/b1/x6/b/classify-ref-k/differences.tsv.gz" ] && echo yes || echo no)"
# v13 fix 3: the code of a repository tree runs in clean_env (run-step's pyclean): the candidate tree's
# compare_parse_corpus.py (18d) and the pinned classify_c.py (18e) recorded whether the planted name was set
PL18=$ROOT/fake/planted.log
t "18o step a's compare_parse_corpus.py (the candidate tree's) ran and recorded its call" yes "$(has '^compare ' "$PL18")"
t "18o compare_parse_corpus.py: the planted token-named variable absent in every call (by name)" 0 "$(grep -c '^compare present$' "$PL18" || true)"
t "18o step b's classify_c.py (the pinned tool) ran twice or more" yes "$([ "$(grep -c '^classify ' "$PL18" || true)" -ge 2 ] && echo yes || echo no)"
t "18o classify_c.py: the planted token-named variable absent in every call (by name)" 0 "$(grep -c '^classify present$' "$PL18" || true)"
python3 -I -B "$R/scripts/compliance/compare_parse_corpus.py" --control > /dev/null 2>&1 || true
python3 -I -B "$PC/classify_c.py" --control > /dev/null 2>&1 || true
t "18o control: the fake compare_parse_corpus.py outside clean_env sees the planted name" yes "$(has '^compare-control present$' "$PL18")"
t "18o control: the fake classify_c.py outside clean_env sees the planted name" yes "$(has '^classify-control present$' "$PL18")"
""")

# 20a: control lines of every kind excluded
rep("""t "20a calls recorded by the fake dotnet and the fake runner (at least 20)" yes "$([ "$(grep -vc '^control ' "$PL" || true)" -ge 20 ] && echo yes || echo no)"
t "20a the planted token-named variable is absent in every recorded call (by name)" 0 "$(grep -v '^control ' "$PL" | grep -c ' present$' || true)"
""", """t "20a calls recorded by the fake dotnet, the fake runner, compare and classify (at least 20)" yes "$([ "$(grep -vEc '^([a-z]+-)?control ' "$PL" || true)" -ge 20 ] && echo yes || echo no)"
t "20a the planted token-named variable is absent in every recorded call (by name)" 0 "$(grep -vE '^([a-z]+-)?control ' "$PL" | grep -c ' present$' || true)"
""")

# 21: static reading of the stage scripts
rep("""
if list_check && [ "$(sha256sum "$REAL_LIST" | cut -d' ' -f1)" = "$REAL_B1" ]; then""", """
echo "== 21. every python3 call of the stage scripts in the cleared environment (v13 fix 3)"
# A python3 call (python3 followed by a flag, on a line that is not a comment) must follow 'clean_env <folder|-> ',
# 'pyclean ' or 'clean --node ' on its line; the one exception is run-v13.sh's procs-v13.py measure, which starts the
# step itself. pycalls prints "calls <n>" and one "BARE <file>:<line>" per call outside them.
pycalls() {
  python3 -I -B - "$@" <<'PY'
import re, sys
n = 0
for p in sys.argv[1:]:
    for i, line in enumerate(open(p, encoding="utf-8"), 1):
        if line.lstrip().startswith("#"):
            continue
        for m in re.finditer(r"(?<![\\w./-])python3 -", line):
            n += 1
            if re.search(r"(clean_env \\S+ |pyclean |clean --node )$", line[:m.start()]) or 'procs-v13.py" measure' in line:
                continue
            print("BARE %s:%d" % (p, i))
print("calls %d" % n)
PY
}
STAGE=(); for f in "$HERE"/*.sh; do [ "$(basename "$f")" = selftest-v13.sh ] || STAGE+=("$f"); done
pycalls "${STAGE[@]}" > "$ROOT/pycalls21.txt"
t "21 python3 calls found in the stage scripts (at least 20)" yes "$([ "$(sed -n 's/^calls //p' "$ROOT/pycalls21.txt")" -ge 20 ] && echo yes || echo no)"
t "21 no python3 call outside clean_env, pyclean or dotnet_env --node (procs-v13.py measure excepted)" 0 "$(grep -c '^BARE ' "$ROOT/pycalls21.txt" || true)"
t "21 run-step's compare_parse_corpus.py and classify_c.py calls run through pyclean" 2 "$(grep -cE 'pyclean python3 -I (scripts/compliance/compare_parse_corpus\\.py|"\\$TREE/\\.partc/classify_c\\.py")' "$HERE/run-step-v13.sh" || true)"
mkdir -p "$ROOT/pyc21"; cp "$HERE/run-step-v13.sh" "$ROOT/pyc21/run-step-copy.sh"; printf '%s\\n' '  python3 -I "$TREE/x.py" --planted-bare-call' >> "$ROOT/pyc21/run-step-copy.sh"
t "21 control: a bare call planted in a copy of run-step is found" 1 "$(pycalls "$ROOT/pyc21/run-step-copy.sh" | grep -c '^BARE ' || true)"

if list_check && [ "$(sha256sum "$REAL_LIST" | cut -d' ' -f1)" = "$REAL_B1" ]; then""")
open(p, "w").write(s)
print("ok")
