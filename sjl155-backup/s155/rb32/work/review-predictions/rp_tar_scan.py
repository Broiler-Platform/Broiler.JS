"""RB-32 predictions reviewer: read the pinned test262 tar in memory (no extraction) and count
(1) test/**/*.js files outside _FIXTURE by flags (module, raw, onlyStrict, noStrict) and the implied
    sloppy/strict variant counts, plus .json files under test/;
(2) the e populations by directory: language/eval-code/{direct,indirect}, annexB/**, language/{expressions,statements}/class/**;
(3) in eval-code direct+indirect: files with a direct-eval call shape (an 'eval(' not preceded by '.', a word
    character or '$'), files whose only eval calls are through '(0, eval)' or 'indirect' names;
(4) in the class population: async-gen private method files with 'yield*' over a sync iterator (file name has 'yield-star-sync').
Usage: rp_tar_scan.py <tar.gz>"""
import collections
import re
import sys
import tarfile

FLAGS = re.compile(r"flags:\s*\[([^\]]*)\]")
DIRECT = re.compile(r"(?<![.\w$])eval\s*\(")
cnt = collections.Counter()
popul = collections.Counter()
direct_files = collections.Counter()
ysync = collections.Counter()
with tarfile.open(sys.argv[1], "r:gz") as t:
    for m in t:
        if not m.isfile():
            continue
        name = m.name
        i = name.find("test/")
        if i < 0:
            continue
        rel = name[i:]
        if not rel.startswith("test/") or "_FIXTURE" in rel:
            continue
        if rel.endswith(".json"):
            cnt["json-files"] += 1
            continue
        if not rel.endswith(".js"):
            continue
        src = t.extractfile(m).read().decode("utf-8", "replace")
        meta = src[src.find("/*---"):src.find("---*/")] if "/*---" in src else ""
        fm = FLAGS.search(meta)
        flags = set(x.strip() for x in fm.group(1).split(",")) if fm else set()
        cnt["js-files"] += 1
        if "module" in flags:
            cnt["module"] += 1
        elif "raw" in flags:
            cnt["raw"] += 1
        else:
            if "onlyStrict" not in flags:
                cnt["sloppy-variant"] += 1
            if "noStrict" not in flags:
                cnt["strict-variant"] += 1
        for key, pre in (("eval-direct", "test/language/eval-code/direct/"),
                         ("eval-indirect", "test/language/eval-code/indirect/"),
                         ("annexB", "test/annexB/"),
                         ("class-expr", "test/language/expressions/class/"),
                         ("class-stmt", "test/language/statements/class/")):
            if rel.startswith(pre):
                popul[key] += 1
                if key.startswith("eval-"):
                    body = src[src.find("---*/"):] if "---*/" in src else src
                    if DIRECT.search(body):
                        direct_files[key] += 1
                if key.startswith("class-") and "async-gen-private-method" in rel and "yield-star-sync" in rel:
                    ysync[key] += 1
for k in sorted(cnt):
    print("ALL\t%s\t%d" % (k, cnt[k]))
for k in sorted(popul):
    print("POP\t%s\t%d" % (k, popul[k]))
for k in sorted(direct_files):
    print("DIRECT_EVAL_SHAPE\t%s\t%d" % (k, direct_files[k]))
for k in sorted(ysync):
    print("YIELD_STAR_SYNC_ASYNC_GEN_PRIVATE\t%s\t%d" % (k, ysync[k]))
