#!/usr/bin/env python3
"""mk-tree-v13.py: an index-free tree and commit object over a pinned source folder (spec 5.3). Run with python3 -I.

  mk-tree-v13.py --repo <worktree> --parent <40-hex> --src <pinned folder> --sums <sha256sum file> --paths <declared
                 list> --deleted <deleted.txt> --message <file>

Refuses (rc 2): a parent that is not 40 hex, or not the worktree's HEAD; GIT_INDEX_FILE set; a sums file that does not
check (every line OK, paths relative to --src) or does not list exactly the declared paths; a declared path that is
also in deleted.txt, absolute, or holds "..". Then it writes each source file with `git hash-object -w --no-filters`,
builds the new tree from the parent's tree level by level with `git ls-tree` and `git mktree` (no index file is read or
written, the worktree is not written), makes the object with `git commit-tree <tree> -p <parent> -F <message>`, and
prints "<commit40> <tree40>". A path keeps its mode if the parent has it (100644 or 100755), else 100755 when the source
file is executable, else 100644. Symbolic links and submodules under a touched folder are kept as they are; a declared
path that is one is refused. Each V13CHECK line for this script precedes its call (the caller's v13c; reading (iii)).
"""
import hashlib, os, re, subprocess, sys

HEX40 = re.compile(r"[0-9a-f]{40}")


def die(msg):
    sys.stderr.write("mk-tree-v13.py: " + msg + "\n")
    sys.exit(2)


def git(repo, *args, data=None):
    p = subprocess.run(["git", "-C", repo, *args], input=data, capture_output=True)
    if p.returncode != 0:
        die("git %s: %s" % (" ".join(args), p.stderr.decode("utf-8", "replace").strip()))
    return p.stdout


def read_list(path):
    out = []
    for line in open(path, encoding="utf-8"):
        line = line.rstrip("\n")
        if line and not line.startswith("#"):
            out.append(line)
    return out


def check_path(p):
    if p.startswith("/") or "\\" in p or any(part in ("", ".", "..") for part in p.split("/")):
        die("path %r is not a clean relative path" % p)


def ls_tree(repo, tree):
    entries = {}
    if tree is None:
        return entries
    raw = git(repo, "ls-tree", "-z", tree)
    for rec in raw.split(b"\0"):
        if not rec:
            continue
        meta, name = rec.split(b"\t", 1)
        mode, typ, sha = meta.decode().split(" ")
        entries[name.decode("utf-8")] = (mode, typ, sha)
    return entries


def build(repo, tree, changes, deletes):
    """changes: {relpath: (mode or None, blob)}; deletes: set of relpaths; returns the new tree id, or None if empty."""
    entries = ls_tree(repo, tree)
    sub_changes, sub_deletes = {}, {}
    for p, v in changes.items():
        if "/" in p:
            d, rest = p.split("/", 1)
            sub_changes.setdefault(d, {})[rest] = v
        else:
            old = entries.get(p)
            if old and old[1] != "blob":
                die("declared path %s is a %s in the parent" % (p, old[1]))
            if old and old[0] == "120000":
                die("declared path %s is a symbolic link in the parent" % p)
            mode = old[0] if old else v[0]
            entries[p] = (mode, "blob", v[1])
    for p in deletes:
        if "/" in p:
            d, rest = p.split("/", 1)
            sub_deletes.setdefault(d, set()).add(rest)
        else:
            if p not in entries or entries[p][1] != "blob":
                die("deleted path %s is not a file of the parent" % p)
            del entries[p]
    for d in set(sub_changes) | set(sub_deletes):
        old = entries.get(d)
        if old and old[1] != "tree":
            die("%s is a %s in the parent, not a folder" % (d, old[1]))
        new = build(repo, old[2] if old else None, sub_changes.get(d, {}), sub_deletes.get(d, set()))
        if new is None:
            entries.pop(d, None)
        else:
            entries[d] = ("040000", "tree", new)
    if not entries:
        return None
    lines = b"".join(("%s %s %s\t" % entries[n]).encode() + n.encode("utf-8") + b"\0" for n in sorted(entries))
    return git(repo, "mktree", "-z", data=lines).decode().strip()


def main():
    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    need = {"--repo", "--parent", "--src", "--sums", "--paths", "--deleted", "--message"}
    if set(a) != need or len(sys.argv) != 15:
        die("usage: " + " ".join("%s <..>" % k for k in sorted(need)))
    if "GIT_INDEX_FILE" in os.environ:
        die("GIT_INDEX_FILE is set; refused")
    repo, parent, src = a["--repo"], a["--parent"], a["--src"]
    if not HEX40.fullmatch(parent):
        die("parent %r is not a full 40-hex id" % parent)
    head = git(repo, "rev-parse", "HEAD").decode().strip()
    if head != parent:
        die("parent %s is not HEAD (%s)" % (parent, head))
    declared = read_list(a["--paths"])
    deleted = read_list(a["--deleted"])
    for p in declared + deleted:
        check_path(p)
    if set(declared) & set(deleted):
        die("paths both declared and deleted: %s" % sorted(set(declared) & set(deleted)))
    if len(set(declared)) != len(declared):
        die("a declared path is listed twice")
    sums = {}
    for line in read_list(a["--sums"]):
        m = re.fullmatch(r"([0-9a-f]{64}) [ *](.+)", line)
        if not m:
            die("sums line %r is not sha256sum's form" % line)
        p = m.group(2)
        p = p[2:] if p.startswith("./") else p
        sums[p] = m.group(1)
    bad = []
    for p, want in sorted(sums.items()):
        f = os.path.join(src, p)
        got = hashlib.sha256(open(f, "rb").read()).hexdigest() if os.path.isfile(f) and not os.path.islink(f) else "missing"
        if got != want:
            bad.append("%s: FAILED (%s)" % (p, got))
    if bad:
        die("sums check failed: " + "; ".join(bad))
    if set(sums) != set(declared):
        die("the sums file lists %d paths, the declared list %d; they differ: %s" % (
            len(sums), len(declared), sorted(set(sums) ^ set(declared))[:10]))
    sys.stderr.write("mk-tree-v13.py: %d OK\n" % len(sums))
    changes = {}
    for p in declared:
        f = os.path.join(src, p)
        blob = git(repo, "hash-object", "-w", "--no-filters", "--", os.path.abspath(f)).decode().strip()
        mode = "100755" if os.access(f, os.X_OK) else "100644"
        changes[p] = (mode, blob)
    ptree = git(repo, "rev-parse", parent + "^{tree}").decode().strip()
    tree = build(repo, ptree, changes, set(deleted))
    if tree is None:
        die("the new tree would be empty")
    commit = git(repo, "commit-tree", tree, "-p", parent, "-F", os.path.abspath(a["--message"])).decode().strip()
    print("%s %s" % (commit, tree))


if __name__ == "__main__":
    main()
