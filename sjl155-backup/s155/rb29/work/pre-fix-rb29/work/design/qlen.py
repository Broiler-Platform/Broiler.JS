"""RB-29: the owner-question limits of design-3g section 12 (question <= 1000 characters, header <= 12 characters,
option labels <= 5 words). Reads the design given as argv[1]; prints one line per question form."""
import re
import sys

text = open(sys.argv[1], encoding="utf-8").read()
section = text.split("## 12. Owner-reserved points", 1)[1].split("## 13.", 1)[0]
parts = re.split(r"\n### ", section)[1:]
for part in parts:
    qid = part.split(":", 1)[0].split(" ", 1)[0]
    header = re.search(r"\*\*Header:\*\* `([^`]*)`", part)
    forms = re.split(r"\n\*\*Up-front form\*\*", part)
    for n, form in enumerate(forms):
        quote = " ".join(l[2:].strip() for l in form.splitlines() if l.startswith("> "))
        labels = re.findall(r"^\d\. \*\*\"([^\"]+)\"\*\*", form, flags=re.M)
        print("%s form%d question_chars=%d header=%s header_chars=%d labels=%s label_words=%s" % (
            qid, n + 1, len(quote), header.group(1) if header else "-", len(header.group(1)) if header else 0,
            "|".join(labels), ",".join(str(len(l.split())) for l in labels)))
