import sys
class Doc:
    def __init__(self, p):
        self.p = p; self.s = open(p, encoding="utf-8").read(); self.n = 0
    def rep(self, old, new, count=1):
        c = self.s.count(old)
        if c != count:
            sys.exit("MISS (%d) in %s: %r" % (c, self.p, old[:90]))
        self.s = self.s.replace(old, new); self.n += 1
    def save(self):
        open(self.p, "w", encoding="utf-8").write(self.s); print(self.p, self.n, "edits")
