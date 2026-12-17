# RB-28 (SJL-15.5 B-1 redo, commit 3f), review fixer: writes the dated addendum c6 (155a) from c5, which it reads
# only (sha256 asserted). c6 carries c5 whole, adds the Revision c6 note and a files note, makes four asserted
# exact replacements (C.3's and H.2's pending-flag sentences, H.4 (2)'s and I.5's source-name sentences) and appends
# section J. Output opened mode x. Run: env -C <rb28/work> python3 -I -B make_addendum_c6.py <c5> <c6>
import hashlib
import sys
import textwrap

c5_path, c6_path = sys.argv[1], sys.argv[2]
C5_SHA = "4ee94516d359bf5e75137d2dfb5c13db31ce395a73715b801fb38d7abe898ae5"
raw = open(c5_path, "rb").read()
assert hashlib.sha256(raw).hexdigest() == C5_SHA, "c5 sha"
text = raw.decode("ascii")
WIDTH = 120


def fill(s, first="", rest=""):
    return textwrap.fill(" ".join(s.split()), width=WIDTH, initial_indent=first, subsequent_indent=rest,
                         break_long_words=False, break_on_hyphens=False)


def block(items):
    out = []
    for kind, s in items:
        if kind == "h":
            out.append(s)
        elif kind == "p":
            out.append(fill(s))
        elif kind == "li":
            out.append(fill(s, "- ", "  "))
        elif kind.startswith("n"):
            num = kind[1:] + ". "
            out.append(fill(s, num, " " * len(num)))
    return "\n\n".join(out)


def replace_once(t, old, new):
    assert t.count(old) == 1, ("count", old[:60], t.count(old))
    return t.replace(old, new)


# 1. The Revision c6 note, before the files list.
ANCHOR = "\nFiles this addendum goes with: "
note = block([
    ("p", "**Revision c6** (stage RB-28, B1_STAGE=RB-28, the review fixer of part A, 2026-12-17; records "
          "`b1/notes/RB-28-actions.log`). This text is `s155/rb26/design-3f-addendum-2026-12-17-c6.md`. It carries "
          "the c5 text `design-3f-addendum-2026-12-17-c5.md` (4ee94516) whole; c5, c4 (c3e56458), c3 (ef0ac616), c2 "
          "(745d4bb6), the c0 text (57562bbf) and design-3f (f05dd7a5) are not edited. 151a-154a stay binding as "
          "above. Under 155a (\"List reach-0, no stop (Recommended)\") it lists the three reach-0 items the part A0 "
          "verifier carried for a dated c6 (`b1/notes/RB-28-report.md` section 6 item 1) and the part A review's "
          "code-reading notes and record slips, as checked against the files: each changes no gated input (reach 0, "
          "each count with its source, J.1-J.3, J.6) and needs no code change, no new path and no prediction change, "
          "so the stage goes on (section J). Part A ran before this text: o3f f95342dc (tree f739ad6e) was made from "
          "src-c1 with `message-3f-c4.txt`, and c3f-compile-1, c3f-dev1 and c3f-diag-2 came out as predicted."),
    ("p", "What c6 changes against c5 (the whole diff is `rb28/work/addendum-c5-to-c6.diff`): this note; a note "
          "after the files list (no -c5 message or design check, J.7; the design check's L9 row label, J.5); C.3's "
          "and H.2's pending-flag sentences (J.3); H.4 (2)'s and I.5's source-name sentences (J.1); and a new "
          "section J. Every other line is byte-equal to c5. No code change, no new declared path, no predictions "
          "cell, no gated move, no allow or admit change and no message change."),
])
text = replace_once(text, ANCHOR, "\n" + note + "\n" + ANCHOR)

# 2. A files note after the files list paragraph.
FILES_END = "replaces `message-3f-c3.txt` 72221cc1, not edited).\n"
files_note = fill(
    "c6 makes no -c5 message and no -c5 design check (J.7): `b1/c3f/message-3f-c4.txt` (973117f8) stays the final "
    "message, cmp-equal to o3f's body; in `b1/c3f/design-check-o3f-c4.md` (33dc5e9c, not edited) the L9 row's "
    "label `(message-3f-c3.txt)` reads `(message-3f-c4.txt)`, its quoted wording being byte-present in both (J.5).")
text = replace_once(text, FILES_END, FILES_END + "\n" + files_note + "\n")

# 3. The four sentences, each replaced once.
text = replace_once(
    text,
    "static element clears (it is cleared only at L58, L71 and L137). There:",
    "static element clears but through its own code (cleared only at L58, L71 and L137; c6 J.3). There:")
text = replace_once(
    text,
    "while the pending flag is set (L43-L44), which a static element does not clear (cleared only at L58, L71, L137)."
    " So a",
    "while the pending flag is set (L43-L44), which a static element clears only through its own code (L58, c6 J.3)."
    " So a")
text = replace_once(
    text,
    "   plain local; 3f gives the source name; the specification gives the source name. This is L6's \"a class "
    "assigned in a",
    "   plain local; 3f gives the source name (but for a head named `native`, c6 J.1); the specification gives the\n"
    "   source name. This is L6's \"a class assigned in a")
text = replace_once(
    text,
    "where the carrier is a `JSVariable` and names nothing where it is a plain local) takes the source name at 3f, "
    "as in the",
    "where the carrier is a `JSVariable` and names nothing where it is a plain local) takes the source name at 3f "
    "(but\nfor a head named `native`, c6 J.1), as in the")

# 4. Section J.
J = block([
    ("h", "## J. Revision c6 under 155a: the part A0 verifier's three items and the part A review, checked against "
          "the files"),
    ("p", "Read against o3e (`git show 9c7a5dda`, GIT_OPTIONAL_LOCKS=0) and src-c1 (7d3f1b88, unchanged, = o3f's "
          "blobs); line numbers are o3e's unless marked src-c1. Part A's runs stand as predicted: c3f-compile-1 0 "
          "warnings and 0 errors, c3f-dev1 CLEAN with devcmp differing only on V039 `\"f\"`, V041 `\"a\"`, V042 "
          "`\"x\"`, c3f-diag-2 17 of 17 at `predictions-3f-c1.tsv` column 6 (`b1/c3f/diag-2-reading.md` ed0fd7f1). "
          "None of J needs a code change, a new path or a changed prediction (J.6), so under 155a none is a stop "
          "or an owner question."),
    ("h", "### J.1 A source name `native` (the verifier's item 1, widened; L6 and the L-lines overstated there)"),
    ("p", "`HasPlaceholderName` answers true for the string `\"native\"` whatever the pending flag "
          "(`R/JSVariable.cs` L36-L37), so a function, arrow or class that 3f names `native` (its source binding is "
          "named `native`) still looks like a placeholder after 3f's wrapper:"),
    ("li", "**A for-loop head named `native`** (the verifier's item). Where the for-loop pass renamed the head name "
           "to its carrier temporary (`C/ForLoopPreparation.cs` L178, L1023, L1050): at a `const` head's declarator "
           "(src-c1 VD L93-L94; a class by the hint, src-c1 VD L68-L69), its test and update, and a `let` head's "
           "update. Where the carrier is a `JSVariable`, its setter tests the value again (`InferAnonymousFunctionName` "
           "L128-L139, from the `Value` setter L217-L224) and renames it to the carrier's `<d>:<n>`: 3f then equals "
           "o3e (the carrier's name), not the source name that I.5, H.1's K9 row, H.4 (2) and the message -c4's L6 "
           "item give. Where the carrier is a plain local nothing tests it again, and 3f gives `\"native\"`, the "
           "source name, toward the specification, as I.5 says."),
    ("li", "**Any other store that names nothing** (L1-L5, L7-L9; widened by this fixer). 3f's `\"native\"` holds "
           "only until the value meets the next naming test: a declarator or `=` of it as a non-definition clears "
           "it to `\"\"` (src-c1 VD L91-L92, and the `=` clear of VisitAssignmentExpression), just as it clears "
           "o3e's unnamed value (pending `\"\"`), so from then on 3f's answer equals o3e's (`\"\"`) where the "
           "specification keeps `\"native\"`."),
    ("p", "**Listed (155a)**: L6 and the L-lines are overstated for the one source name `native` (no move against "
          "o3e at a `JSVariable` carrier; elsewhere a move toward the specification that the next clear undoes). "
          "Reach 0: FORHEAD 0 on every gated population (design 3.9 L6, 7.3; I.6); the word `native` 0 in the e "
          "lists (347, 1051 and 2962 files), snippets-d-82, b1probes-86, the bundle and the 17 drafts, and 6 in the "
          "vectors, all `note:` lines of `intl__numbers-and-text.vectors` L3763-L3828 about locale numbering "
          "systems, no binding (`rb28/work/recount-reach-c6.txt` ebe52d26 by `rb28/work/recount_reach_c6.py` "
          "c2e2c727); step c, a git grep -w of `native` at o3e over Compiler.Tests, Parser.Tests and "
          "Integration.Tests: C# comments, a C# parameter named `native` (NativeBitwiseOperatorTests), csproj asset "
          "lists, expected strings (`[native code]`, `at native in ...`) and two Intl strings (Issue753Tests L268, "
          "L273), no JavaScript binding named `native`."),
    ("h", "### J.2 The re-entry flag beyond naming tests (the verifier's item 2; away, under A1)"),
    ("p", "`toStringCalled` is a per-object field (`R/JSObject.cs` L666). `JSObject.ToString` "
          "(`R/JSObject.DynamicDispatch.cs` L32-L51) sets it at L40 and resets it only at L45, for a returned value "
          "other than the object; it stays set where the method returns the object itself or throws (L42). Every "
          "later C#-side `ToString` of that object, anywhere in the runtime, then answers `\"Stack overflow\"` with "
          "no user call: not only the later naming tests I.4 names but also, for example, the not-a-function "
          "error's message (`R/JSException.cs` L226-L228, `$\"{value} is not a function\"`). Example: a class whose "
          "static `name` object's `toString` returns the object itself, logically assigned where the store names "
          "nothing (the test answers false, so the object stays its `name`), then `C.name()`: 3f throws \"Stack "
          "overflow is not a function\" with no `toString` call; o3e calls `toString` once there and throws "
          "\"[object Object] is not a function\". JavaScript-level conversions go through `ToPrimitive` "
          "(`StringValue`, `R/JSObject.cs` L688-L694, `ToPrimitive` from L774) and are not touched. At a writable "
          "`JSVariable` store (K1) o3e's setter already converts first, so nothing is new there."),
    ("p", "**Listed under A1 (away; 155a)**: I.4 and H.4 (3) are read with J.2. Reach 0: STATICNAME 0 (C.3.2), no "
          "class on any LOGOP right side, SHADOW_ASG 0 and no definition among the ARGSW hits (I.6)."),
    ("h", "### J.3 The pending flag cleared by a static element's own code (the verifier's item 3; a correction)"),
    ("p", "L58 is `PrepareAnonymousFunctionNameForDestructuring`'s clear (`R/JSVariable.cs` L48-L60), which the "
          "compiler emits at a declarator or an `=` whose value the model does not name (src-c1 VD L91-L92, o3e "
          "VD L80-L81; the `=` clear of VisitAssignmentExpression). User code in a static block or a static field "
          "initializer reaches it when it puts the class itself through such a declarator or `=`: `static { var t "
          "= this; }` sets the class's own `name` to `\"\"` and clears its pending flag. After that `\"\"` is no "
          "placeholder, at o3e and 3f alike (the static code runs inside the class's creation, unchanged by 3f), "
          "so at a logical arm or an L7 `=` write 3f's wrapper renames nothing: for a class with no static `name` "
          "element the L-lines' toward move does not happen (3f `\"\"`, o3e `\"\"`, the specification the binding "
          "name), and A1's rename of a pending `\"\"` static `name` does not happen either (3f, o3e and the "
          "specification `\"\"`); a static `name` of `\"native\"` defined before that code is itself replaced by "
          "`\"\"` by the clear, at o3e and 3f alike, while one defined after it stays a placeholder (the "
          "`\"native\"` test ignores the flag), so A1 holds for it as C.3 says. C.3's and H.2's sentences \"which no static element clears\" are restated so in "
          "place; I.3's \"cleared only at L58, L71 and L137\" holds as written."),
    ("p", "**Listed (155a; a correction)**. Reach 0: no class on any LOGOP right side or at an L7 write in any "
          "gated input, and STATICNAME 0 (C.3.2, I.6); at a declarator a class is named by the hint at its "
          "creation, before its static elements run (A.3), so J.3 does not reach it."),
    ("h", "### J.4 The part A review's code-reading notes (code-soundness lens; nothing moves)"),
    ("n1", "**The spill and naming gates of a computed data key agree by the model's contract.** The key is "
           "spilled where `IsNamedEvaluation(p.Init, out var byKey) && byKey` (src-c1 VO L89-L91) and the value is "
           "named where `IsNamedEvaluation(p.Init, out _)` (src-c1 VO L237, L286, L385, L435). For a node the "
           "model answers the name or the key, never both (`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/"
           "SemanticModel.cs` L758), and a key whose value the source writes is not folded (L803-L805), so a "
           "computed key always answers by key and both gates hold together; a uint-literal key is a constant. "
           "Were the contract to fold a computed key, its expression would be emitted twice; recorded, no code "
           "change."),
    ("n2", "**Run-time cost only.** An anonymous function or arrow at a declarator whose store is a writable "
           "`JSVariable` now meets two placeholder tests (the explicit field helper, then the setter's "
           "`InferAnonymousFunctionName`, L128-L139 from L221, which answers false at L43) where o3e made one; "
           "compile cost adds one pass over `model.Scopes` and two dictionary reads per function and class. No "
           "answer moves; step c's timing test measures the host, and Q-155-115's on-stop form covers a fail."),
    ("h", "### J.5 The texts and records (design-fidelity and checks-and-procedure lenses)"),
    ("n1", "**Comments.** Seven added comment lines in o3f cite \"Row NE1 (commit 3f)\" with no answer number "
           "(`b1/c3f/o3f.diff` L133, L143, L253, L266, L279, L292, L533: ShadowAssign's `=` and logical arms, the "
           "four VisitObjectLiteral arms, ClassNamedEvaluationOf); the other twelve cite 131a, 132a, 148a or 152a, "
           "and each of the five files has an added comment citing row NE1 with answers 131a and 132a. Design 3.0 "
           "(L172) reads \"new and reworded comments cite row NE1 and answers 131a/132a\": read as met file by file "
           "(every new comment names the row; the answers are cited in each file), with the comment rule's "
           "prohibitions holding (`b1/c3f/greps-o3f.txt` all five none). A comment change would be a code change "
           "and a remake; not made, recorded for R4."),
    ("n2", "**The design check's L9 row label.** `b1/c3f/design-check-o3f-c4.md` (33dc5e9c) L106 cites "
           "`(message-3f-c3.txt)` though its section 7 header names `message-3f-c4.txt`; the L9 wording it quotes "
           "is byte-present in -c4 (the -c3 to -c4 diff touches only the L4, L6 and A1 lines), so the label reads "
           "`message-3f-c4.txt`. Not edited; no -c5 design check (J.7)."),
    ("n3", "**The diag-2 reading's maker ran twice.** `b1/c3f/diag-2-reading.md` (ed0fd7f1) L3 says its maker ran "
           "\"once\"; it ran twice (`b1/notes/RB-28-actions.log` lines 64-65): run 1 at 2026-12-17T10:00:38Z "
           "stopped on its totals assertion before writing, two Edit calls changed only that assertion (14 to 13 "
           "rows at node) and the result text, and run 2 at 2026-12-17T10:01:03Z wrote the file. No per-row "
           "assertion changed; column 6 gives 13 rows at node and 4 away (3f-07, -09, -10, -17)."),
    ("n4", "**Records.** actions-v13.log L41279 (the implementer's own DEPARTURE) carries a typed time form "
           "(`2026-12-17T10:04Z-bounds`), read as bounds by RB-28-actions.log line 71 (after 2026-12-17T10:04:04Z, "
           "before 2026-12-17T10:06:30Z); `b1/notes/RB-28-report.md` (e812bd5b) has an empty section 8 heading, "
           "its section 9 heading's \"log lines 69-77\" covers the backup (69-76) and the report append (77) but "
           "not the close (78-79), and its \"log line 79\" for the close batch is line 78. The implementer's five "
           "rc prints, its find walk through v13/scripts and the reviewers' slips are recorded by late DEPARTUREs "
           "(actions-v13.log L41344-L41356). No hashed file is edited."),
    ("h", "### J.6 Gated reach, predictions, steps, allow and admit: confirmed under c6"),
    ("p", "J.1-J.3 have gated reach 0 with the sources named in each; J.4 and J.5 move no answer. No draft holds a "
          "binding or head named `native` (recount: 0 in the 17 drafts), a static block or element that stores "
          "the class itself, or a static `name` object converted later (`predictions-3f-c1.tsv` 8f8cb7fe, C.3.3, "
          "I.8), and c3f-diag-2 met column 6 on all 17 rows, so no cell moves. Design 9's step predictions "
          "(section E), the 3-row allow file (`rb24/allow-prev-3f.draft.tsv` f728a177, data rows d32ceeb7), "
          "admit-v13.tsv L2260-L2262 (57368f73) and the development prediction (section F, confirmed by c3f-dev1) "
          "stand. src-c1 (7d3f1b88) stands: no code change, no 6th path."),
    ("h", "### J.7 The message: -c4 stands, and o3f with it"),
    ("p", "c6 changes no message wording. J.1 and J.3 name cases where 3f moves nothing against o3e, through the "
          "runtime's own `\"native\"` placeholder and pending-flag clear (unchanged by 3f); the message names each "
          "change 3f makes (148a), and c5 I.4 already read its \"at least once more\" and \"throws\" with the "
          "runtime's flag exceptions without rewording them. J.2 is a consequence, through the runtime's re-entry "
          "flag, of the extra conversion the message already names (\"converted to a string at least once more, "
          "which can run user code\"). J.4 and J.5 move no answer. So `b1/c3f/message-3f-c4.txt` (973117f8) stays "
          "the final message, o3f f95342dc (its body cmp-equal to that file) stays the candidate, and no -c5 "
          "message, -c5 design check or remake is made. Should the next verifier or the session read J.1-J.3 as "
          "needing words in the message, the route is a -c5 message and a remake of o3f by mk-tree from src-c1 "
          "(tree f739ad6e byte-identical) before any gated step or commit-candidate, a procedure point drafted to "
          "the session by this fixer, not taken here."),
])
text = text + "\n" + J + "\n"

data = text.encode("ascii")
assert chr(64).encode() not in data, "no at-sign"
old_lines = set(raw.decode("ascii").splitlines())
for i, line in enumerate(text.splitlines(), 1):
    if line not in old_lines:
        assert len(line) <= WIDTH, ("width", i, len(line))
with open(c6_path, "xb") as out:
    out.write(data)
print("c6 written", hashlib.sha256(data).hexdigest(), len(text.splitlines()), "lines")
