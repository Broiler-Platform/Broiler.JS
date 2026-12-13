#!/usr/bin/env python3
"""edit-selftest.py (v13 fix 7): inserts section 25 (sec25.sh.in with the four real fixtures and their sums) into
selftest-v13.sh before section 19's echo, and two header comment lines after fix 6's. Each anchor must occur once."""
import hashlib, sys
W = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix7-edit/"
T = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/selftest-v13.sh"
sec = open(W + "sec25.sh.in", encoding="utf-8").read()
for name in ("REFV25", "NOWV25", "ROWS25", "STOP25"):
    data = open(W + name.lower().replace("25", "25") + ".tsv" if name != "STOP25" else W + "stop25.txt", "rb").read()
    assert data.endswith(b"\n") and b"\r" not in data
    a = "@@%s@@%s" % (name, name)
    assert sec.count(a) == 1
    sec = sec.replace(a, data.decode("utf-8") + name)
    s = "@@SUM_%s@@" % name
    assert sec.count(s) == 1
    sec = sec.replace(s, hashlib.sha256(data).hexdigest())
assert "@@" not in sec
src = open(T, encoding="utf-8").read()
anchor = 'echo "== 19. the merge after commit 2'
assert src.count(anchor) == 1
src = src.replace(anchor, sec + anchor)
h_anchor = "# folder, and the real recorded file and corrected dated text read against each other and the superseded text.\n"
assert src.count(h_anchor) == 1
src = src.replace(h_anchor, h_anchor +
    "# v13 fix 7 (answer 111a), section 25: RB-5a-1r's 32 real step-d vector rows (copied, held to their sums) read under the\n"
    "# pre-fix vector pattern (exactly the 32 real STOP lines) and under the real admit-v13.tsv (32 NOTEs); a plain match|*\n"
    "# control under a plain-form fixture row (a NOTE, as before); rows the new pattern does not match still STOP.\n")
open(T, "w", encoding="utf-8", newline="\n").write(src)
print("ok")
