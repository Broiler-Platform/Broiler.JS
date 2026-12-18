# RB-32 fixer: replace design-4.md's sections 12-14 (from the "## 12. Owner-reserved points" heading to the end) with
# the text of tail-12-14.md. Arguments: the design path, the tail path. Asserts the heading occurs once and that the
# text before it is unchanged; writes the design in place.
import sys

design, tail = sys.argv[1], sys.argv[2]
text = open(design, encoding="utf-8").read()
new_tail = open(tail, encoding="utf-8").read()
mark = "## 12. Owner-reserved points"
assert text.count(mark) == 1, "heading count"
head = text.split(mark, 1)[0]
out = head + new_tail
open(design, "w", encoding="utf-8").write(out)
check = open(design, encoding="utf-8").read()
assert check.startswith(head) and check.endswith(new_tail)
print("spliced", len(head.splitlines()), "+", len(new_tail.splitlines()), "lines")
