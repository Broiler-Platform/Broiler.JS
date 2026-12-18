# RB-32 designer: the owner-question limits of design-4.md section 12 (question <= 1000 characters, header <= 12
# characters, option labels <= 5 words). Reads the design path given as the first argument; prints one line per check.
import re
import sys

text = open(sys.argv[1], encoding="utf-8").read()
section = text.split("## 12. Owner-reserved points", 1)[1].split("## 13. Risks", 1)[0]
blocks = re.split(r"\n### ", section)[1:]
for block in blocks:
    title = block.splitlines()[0]
    headers = re.findall(r"\*\*Header:\*\* `([^`]*)`", block)
    for h in headers:
        print("HEADER", len(h), "ok" if len(h) <= 12 else "TOO LONG", h)
    # each run of consecutive '> ' lines is one question text
    quotes = re.findall(r"((?:^> .*\n?)+)", block, flags=re.M)
    for q in quotes:
        joined = " ".join(line[2:].strip() for line in q.strip().splitlines())
        print("QUESTION", len(joined), "ok" if len(joined) <= 1000 else "TOO LONG", title[:40], "|", joined[:50])
    labels = re.findall(r'^\d+\. \*\*"([^"]+)"\*\*', block, flags=re.M)
    for label in labels:
        words = len(label.replace(" (Recommended)", "").split())
        print("LABEL", words, "ok" if words <= 5 else "TOO LONG", label)
