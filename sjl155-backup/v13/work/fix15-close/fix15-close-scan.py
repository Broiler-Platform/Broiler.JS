"""Close of v13 fix 15: secret scan of the new files, by variable name only.

Run by env -C <sjl-rest2> python3 -I -B <this> <s155>. Reads files only; prints counts, paths and variable names, never
a value. No environment variable is read, listed or counted: the scan is of names written in the files.
Files: regular files with mtime at or after 2026-12-18 05:43:00 UTC under the named folders (no walk rooted at
sjl-rest2 or s155), plus the named files.
"""
import os
import re
import sys
import calendar
import time

S155 = sys.argv[1]
SINCE = calendar.timegm(time.strptime("2026-12-18 05:43:00", "%Y-%m-%d %H:%M:%S"))
FOLDERS = ["v13/work/fix15-edit", "v13/work/fix15-harness", "v13/work/fix15-dry", "v13/work/fix15-close",
           "v13/work/pre-fix-15", "v13/docs", "b1/notes",
           "v13/selftest/run-20261218T060042Z-2255", "v13/selftest/run-20261218T060516Z-5195",
           "v13/selftest/run-20261218T063005Z-21200"]
NAMED = ["v13/scripts/lib-v13.sh", "v13/scripts/selftest-v13.sh", "v13/scripts/README.md", "v13/spec-v13.md",
         "v13/scripts-sha256-v13.txt", "v13/MANIFEST.sha256", "v13/work/list-fc9c0684.txt",
         "v13/work/list-4777bd65.txt", "v13/work/list-8a59813e.txt", "v13/work/pre-fix-15-files.sha256",
         "v13/work/fix15-edit-files.sha256", "v13/work/fix15-harness-files.sha256", "v13/work/fix15-dry-files.sha256",
         "v13/selftest/selftest-v13-d51c22ab-close.out", "v13-fix15-report.md", "../running-stages.txt",
         "b1/scripts/scripts-sha256-cont.txt"]
SECRET = re.compile(r"(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}"
                    r"|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})")
NAME = re.compile(r"\b([A-Za-z_][A-Za-z0-9_]*(?:TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH)[A-Za-z0-9_]*)\s*=",
                  re.IGNORECASE)
ADDR = re.compile(r"[A-Za-z0-9._%+-]+@([A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,})")

files = []
for d in FOLDERS:
    root = os.path.join(S155, d)
    if not os.path.isdir(root):
        print("absent folder", d)
        continue
    for dp, dn, fn in os.walk(root):
        for f in fn:
            p = os.path.join(dp, f)
            if os.path.isfile(p) and not os.path.islink(p) and os.stat(p).st_mtime >= SINCE:
                files.append(p)
for n in NAMED:
    p = os.path.normpath(os.path.join(S155, n))
    if os.path.isfile(p):
        files.append(p)
    else:
        print("absent file", n)
files = sorted(set(files))
inrun = sum(1 for p in files if "/v13/selftest/run-" in p)
secret_files, names, addr_files, domains = [], set(), [], set()
for p in files:
    try:
        t = open(p, "rb").read().decode("utf-8", "replace")
    except OSError:
        continue
    if SECRET.search(t):
        secret_files.append(p)
    for m in NAME.finditer(t):
        names.add(m.group(1))
    ds = set(m.group(1).lower() for m in ADDR.finditer(t))
    if ds:
        addr_files.append(p)
        domains |= ds
print("files", len(files), "outside run folders", len(files) - inrun)
print("secret-shaped value files", len(secret_files))
for p in secret_files:
    print("  secret-shaped", os.path.relpath(p, S155))
print("secret-shaped names", len(names))
for n in sorted(names):
    print("  name", n)
print("address-shaped files", len(addr_files), "outside run folders",
      sum(1 for p in addr_files if "/v13/selftest/run-" not in p))
for p in addr_files:
    if "/v13/selftest/run-" not in p:
        print("  address file", os.path.relpath(p, S155))
print("address domains", " ".join(sorted(domains)))
