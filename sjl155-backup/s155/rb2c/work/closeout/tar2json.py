# tar2json.py <pinned tar.gz> <prefix>: prints one JSON object {path: source} of the regular .js members under
# <top>/<prefix>, read from the tar without extracting it (RB-2 close-out, 2026-12-11, paper).
import json, sys, tarfile
tar_path, prefix = sys.argv[1], sys.argv[2]
out = {}
with tarfile.open(tar_path, "r:gz") as t:
    for m in t:
        if not m.isfile():
            continue
        parts = m.name.split("/", 1)
        if len(parts) < 2 or not parts[1].startswith(prefix) or not parts[1].endswith(".js"):
            continue
        out[parts[1]] = t.extractfile(m).read().decode("utf-8")
json.dump(out, sys.stdout)
