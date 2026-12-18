# v13 fix 3: spec items 2 and 18 (exact replacements). python3 -I -B edit-spec-items.py <spec-v13.md>
import sys
p = sys.argv[1]; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, old[:80]; s = s.replace(old, new)
rep("""   `dotnet_env` sees both; the by-hand `lib-v13.sh dotnet-env` the same; `--node` with `NODE_BIN` not on the `PATH`
   refused (2) (2k).
""", """   `dotnet_env` sees both; the by-hand `lib-v13.sh dotnet-env` the same; `--node` with `NODE_BIN` not on the `PATH`
   refused (2) (2k). [v13 fix 3:] `clean_env` by hand (`lib-v13.sh clean-env`) runs a python recorder that writes the
   values of `TMPDIR`, `TMP`, `TEMP`, `TZ` and `PATH`, whether `FAKE_TEST_TOKEN` is set and a count of the names
   outside `clean_env`'s set (and `LC_CTYPE`, which python3 sets itself): with a label the label's folder for all
   three, `TZ=UTC`, `PATH=/usr/local/bin:/usr/bin:/bin`, the planted name absent, no other name; with `-` none of the
   three; a control call outside it sees the planted name and other names; a folder outside `$BUILD`, a `..` part and
   no command refused (2), nothing made (2l).
""")
rep("""    for all three, `TZ=UTC`, node's folder last (`clean --node`), and no `FAKE_TEST_TOKEN` (18n).
""", """    for all three, `TZ=UTC`, node's folder last (`clean --node`), and no `FAKE_TEST_TOKEN` (18n). [v13 fix 3:] the
    fixture's fake `compare_parse_corpus.py` (the candidate tree's) and `classify_c.py` (the pinned tool) add one line
    per call to `fake/planted.log`, whether `FAKE_TEST_TOKEN` is set (its name only): step a's and step b's calls are
    there (classify twice or more) and none saw it, while a by-hand control call of each outside `clean_env` does (18o).
""")
open(p, "w").write(s); print("ok")
