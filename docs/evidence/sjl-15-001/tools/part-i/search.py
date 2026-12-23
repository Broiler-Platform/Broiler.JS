#!/usr/bin/env python3
"""Bundle sjl-15-001's part I: the deletion search (decision-rule-revised-2026-12-08.md, part I, as the revisions of 2026-12-03
and 2026-12-03c read it), committed with SJL-15.5's commit 11.

    python3 -I docs/evidence/sjl-15-001/tools/part-i/search.py --tree <a clean tree of the commit> --out <file>
    python3 -I docs/evidence/sjl-15-001/tools/part-i/search.py --control --tree <a scratch copy of that tree> --out <file>

A word search, one name at a time, over Broiler.JS/ and Broiler.ECMAScript/ outside their docs/ folders: each member of the
deletion list (dispositions.md), then, over the compiler's project alone, the bridge's namespace and every type the old tree's
project declares. Every hit is listed with its file, its line and the kind the rule's revisions admit it under:

  record      a line of a changelog, a Markdown file, a JSON manifest or a PublicAPI list
  data        I-a: a line of a data file under Broiler.ECMAScript/data/
  comment     a code comment
  region      I-c: a #region label
  namespace   I-d, R-4: a namespace in a using directive
  string      words of a string literal: a message (answer 41e) or another one (I-b)
  facade      a file of an obsolete type dispositions.md keeps, the text of its obsolete mark, its test or its benchmark
  side-table  I-f: HoistingScope and AnnexBFunctionNames outside the compiler
  refusal     FastParseException, the compiler's refusal (answer 41g)
  external    R-2: Broiler.Regex.BroilerRegex.Validate
  other-type  another type's member of the same name; the declarations are listed above the hits
  FINDING     anything else

"other-type" is sound for the two facades because BJS0002 is an error in the engine's projects (Broiler.JS/Directory.Build.props), so
no code outside their files uses them. A member that FastCompiler or DirectEvalSupport itself declares under a listed name is a
FINDING, as the reading R-1 has it for FastCompiler. The exit code is 1 where there is a FINDING.

--control is the rule's two controls: in the scratch copy a deleted member is declared again and a compiler file calls the bridge.
Both must be reported; then both files are put back and read again.
"""

from __future__ import annotations

import argparse
import re
import subprocess
import sys
from collections import Counter
from pathlib import Path

ROOTS = ("Broiler.JS", "Broiler.ECMAScript")
COMPILER = "Broiler.JS/Broiler.JavaScript.Compiler/"
AST = "Broiler.JS/Broiler.JavaScript.Ast/"
BRIDGE = "Broiler.JavaScript.Parser.Bridge"

# (the deletion list's row, its members)
ITEMS: list[tuple[str, list[str]]] = [
    ("FastFunctionScope's scope analysis", [
        "FastFunctionScope", "variableScopeList", "GetVariable", "TryGetOwnVariable", "TryResolveBinding", "CreateVariable",
        "AddExternalVariable", "GetVisibleVariables", "GetWithFallbackVariables", "GetDirectEvalLexicalBindingNames",
        "GetImmediateVarEnvNames", "GetImmediateCatchParameterNames", "CreateEvalShadow", "EvalShadows", "MentionsArguments",
        "CapturedByNestedFunctions", "CapturedByHoistedFunctions", "HasNestedFunctions", "VariableScope"]),
    ("FreeNameScan", ["FreeNameScan", "Free", "FreeInOrder", "Dynamic", "SelfNameReferenced", "ForProgram", "Of", "Walker", "Hoister"]),
    ("The scope half of FastScope", ["FastScope", "FastScopeItem", "AddVariable", "MarkVarDeclaredName", "AddAnnexBName", "GetAnnexBNames",
                                     "GetVariables", "HoistingScope", "AnnexBFunctionNames"]),
    ("SyntaxValidation", ["SyntaxValidation", "ValidateProgram", "ContainsDirectEvalVarConflict", "VarDeclaredNamesCollector",
                          "ControlFlowValidator", "StrictModeValidator", "PrivateNameUsage"]),
    ("FastCompiler.EarlyErrors", ["ValidateFunctionEarlyErrors", "HasSimpleParameterList", "ParameterNamesContain", "CollectParameterNames",
                                  "CollectBindingNames", "ContainsLegacyOctalLiteral", "TryGetLegacyOctalToken", "LegacyOctalLiteralDetector"]),
    ("DirectEvalSupport.Validate and its checks", [
        "Validate", "ValidateDirectEvalEarlyErrors", "DirectEvalEarlyErrorValidator", "IsRestrictedDeclaration", "ContainsRestrictedDeclarator",
        "ContainsRestrictedBinding", "IsRestrictedName", "ContainsStrictReservedWordUsage"]),
]

FACADES = (COMPILER + "Scope/FastFunctionScope.cs", COMPILER + "Declarations/FreeNameScan.cs", COMPILER + "CompilerObsoleteMarks.cs",
           "Broiler.JS/Broiler.JavaScript.Compiler.Tests/FreeNameScanTests.cs", "Broiler.JS/Broiler.JavaScript.Parser/FastScope.cs",
           "Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs", "Broiler.JS/Broiler.JavaScript.Parser/FastParser.cs")

MODIFIERS = r"(?:(?:public|private|protected|internal|static|readonly|override|virtual|abstract|sealed|new|partial|const|required|extern|unsafe|ref|async)\s+)+"


def grep(tree: Path, name: str, scopes: list[str]) -> list[tuple[str, int, str]]:
    specs = [*scopes, *(f":!{root}/docs" for root in ROOTS), ":!**/bin/**", ":!**/obj/**"]
    result = subprocess.run(["git", "grep", "--no-index", "-n", "-I", "-w", "-F", "-e", name, "--", *specs], cwd=tree, capture_output=True, text=True, encoding="utf-8")
    if result.returncode not in (0, 1):
        raise SystemExit(f"git grep failed: {result.stderr}")
    hits = []
    for line in result.stdout.splitlines():
        path, number, text = line.split(":", 2)
        hits.append((path, int(number), text.strip().lstrip("\ufeff")))
    return sorted(hits)


def without_literals(text: str) -> str:
    """The line without its string literals and its comment."""
    text = re.sub(r'\$?@?"(?:\\.|""|[^"\\])*"', '""', text)
    return re.sub(r"//.*|/\*.*?\*/", "", text)


def declares(name: str, text: str) -> bool:
    code = without_literals(text)
    word = re.escape(name)
    return bool(re.match(rf"{MODIFIERS}[\w.<>\[\]?,() ]*?\b{word}\s*(?:<[^>]*>)?\s*(?:\(|=|;|\{{|:|$)", code)
                or re.search(rf"\b(?:class|struct|record|enum|interface)\s+{word}\b", code)
                or re.match(rf"{word}\s*(?:=[^=>]*)?,?$", code)
                or re.search(rf"\b(?:in|out|ref)?\s*[\w<>\[\]?]+\s+{word}\s*[,)]", code) and re.search(r"\b(?:record|struct|class)\b", code))


class Search:
    def __init__(self, tree: Path) -> None:
        self.tree = tree
        self.lines: list[str] = []
        self.kinds: Counter[str] = Counter()
        self.raw: dict[str, list[str]] = {}

    def source(self, path: str) -> list[str]:
        if path not in self.raw:
            self.raw[path] = Path(self.tree, path).read_text(encoding="utf-8-sig", errors="replace").splitlines()
        return self.raw[path]

    def in_literal_block(self, path: str, number: int) -> bool:
        """Whether the line lies inside a raw string literal (three quotes)."""
        return sum(line.count('"""') for line in self.source(path)[:number - 1]) % 2 == 1

    def kind(self, name: str, hit: tuple[str, int, str], others: list[tuple[str, int, str]], own: list[tuple[str, int, str]]) -> str:
        path, number, text = hit
        if path.endswith((".md", ".json")) or path.endswith("PublicAPI.txt") or "PublicAPI." in path:
            return "record"
        if path.startswith("Broiler.ECMAScript/data/"):
            return "data"
        if path in FACADES or (name in ("FreeNameScan", "ForProgram") and "/benchmarks/" in path):
            return "facade"
        if text.startswith(("//", "*", "/*", "<!--")) or not path.endswith(".cs"):
            return "comment" if path.endswith((".cs", ".csproj", ".props", ".targets")) else "data"
        if text.startswith(("#region", "#endregion")):
            return "region"
        code = without_literals(text)
        if not re.search(rf"\b{re.escape(name)}\b", code):
            return "comment" if re.search(rf"//.*\b{re.escape(name)}\b", re.sub(r'"(?:\\.|[^"\\])*"', '""', text)) else "string"
        if self.in_literal_block(path, number):
            return "string"
        if re.match(rf"(?:global\s+)?using\s+(?:static\s+)?[\w.]*\b{re.escape(name)}\b[\w.]*;", code):
            return "namespace"
        if name in ("HoistingScope", "AnnexBFunctionNames") and not path.startswith(COMPILER):
            return "side-table"
        if name == "Validate" and re.search(r"\bBroilerRegex\.Validate\b", code):
            return "external"
        if own:
            return "FINDING"
        return "other-type" if others else "FINDING"

    def name(self, name: str, scopes: list[str]) -> None:
        hits = grep(self.tree, name, scopes)
        everywhere = hits if scopes == list(ROOTS) else grep(self.tree, name, list(ROOTS))
        declared = [hit for hit in everywhere if hit[0].endswith(".cs") and hit[0] not in FACADES and not hit[0].startswith(AST) and declares(name, hit[2])]
        # A member at the first level of a FastCompiler file is FastCompiler's own, and DirectEvalSupport's likewise.
        own = [hit for hit in declared if hit[0].startswith(COMPILER) and Path(hit[0]).name.startswith(("FastCompiler", "DirectEvalSupport"))
               and re.match(r"(?: {4}|\t)\S", self.source(hit[0])[hit[1] - 1])]
        others = [hit for hit in declared if hit not in own]
        found = [(self.kind(name, hit, others, own), hit) for hit in hits]
        self.kinds.update(kind for kind, _ in found)
        self.lines.append(f"-- {name}: {len(hits)} hit(s)" + "".join(f", {count} {kind}" for kind, count in sorted(Counter(kind for kind, _ in found).items())))
        if any(kind == "other-type" for kind, _ in found):
            self.lines += [f"   declared {path}:{number}: {text[:160]}" for path, number, text in others]
        self.lines += [f"   [{kind}] {path}:{number}: {text[:200]}" for kind, (path, number, text) in found]

    def run(self) -> None:
        for item, names in ITEMS:
            self.lines += ["", f"== {item} (Broiler.JS and Broiler.ECMAScript outside docs/)"]
            for name in names:
                self.name(name, list(ROOTS))

        self.lines += ["", f"== The bridge, in the compiler: {BRIDGE}, and its types"]
        bridge = set()
        for path in sorted(Path(self.tree, "Broiler.JS/Broiler.JavaScript.Parser/Bridge").glob("*.cs")):
            bridge |= set(re.findall(r"^\s*(?:internal|public)[\w ]*\b(?:class|struct|record|enum|interface)\s+(\w+)", path.read_text(encoding="utf-8-sig"), re.M))
        for name in [BRIDGE, *sorted(bridge)]:
            self.name(name, [COMPILER])

        self.lines += ["", f"== The old tree, in the compiler: every type {AST} declares"]
        types = set()
        for path in sorted(Path(self.tree, AST).rglob("*.cs")):
            if not {"bin", "obj"} & set(path.parts):
                types |= set(re.findall(r"^\s*(?:\[.*\]\s*)?(?:public|internal)[\w ]*\b(?:class|struct|record|enum|interface)\s+(\w+)", path.read_text(encoding="utf-8-sig"), re.M))
        # Types of that project that are no part of the tree: the engine's strings, sequences and tables, and the refusal.
        for name in sorted(types - {"StringSpan", "Sequence"}):
            hits = [hit for hit in grep(self.tree, name, [COMPILER]) if hit[0] not in FACADES]
            if name == "FastParseException":
                self.kinds["refusal"] += len(hits)
                self.lines += [f"-- {name}: {len(hits)} hit(s), all the compiler's refusal"] + [f"   [refusal] {path}:{number}: {text[:200]}" for path, number, text in hits]
            elif hits:
                self.name(name, [COMPILER])


def control(tree: Path) -> tuple[list[str], bool]:
    support = Path(tree, COMPILER, "DirectEvalSupport.cs")
    parse = Path(tree, COMPILER, "Syntax/FastCompiler.Parse.cs")
    originals = {path: path.read_bytes() for path in (support, parse)}
    support.write_bytes(re.sub(rb"\n}\s*$", b"\n\n    private static bool ContainsRestrictedBinding(string text) => false;\n}\n", originals[support], count=1))
    parse.write_bytes(re.sub(rb"\n}\s*$", b"\n\n    private static object Bridged(BridgeRequest request) => Broiler.JavaScript.Parser.Bridge.SharedSyntaxBridge.Request(default, request);\n}\n", originals[parse], count=1))
    lines = ["# Part I's controls: ContainsRestrictedBinding declared again in DirectEvalSupport.cs, and the bridge called from FastCompiler.Parse.cs."]
    try:
        planted = Search(tree)
        planted.run()
    finally:
        for path, blob in originals.items():
            path.write_bytes(blob)
    found = [line for line in planted.lines if line.startswith("   [FINDING]")]
    lines += found
    reported = any("ContainsRestrictedBinding" in line for line in found) and any("SharedSyntaxBridge" in line for line in found)
    again = Search(tree)
    again.run()
    left = again.kinds["FINDING"]
    lines += [f"-- both reported: {reported}", f"-- put back: {left} finding(s) left"]
    return lines, reported and left == 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--tree", required=True)
    parser.add_argument("--commit", default="(not given)", help="the commit the tree is of, for the file's first line")
    parser.add_argument("--out", required=True)
    parser.add_argument("--control", action="store_true")
    args = parser.parse_args()
    tree = Path(args.tree).resolve()
    if args.control:
        lines, good = control(tree)
    else:
        search = Search(tree)
        search.run()
        good = search.kinds["FINDING"] == 0
        lines = [f"# Part I's deletion search at {args.commit}, by search.py", "# " + ", ".join(f"{count} {kind}" for kind, count in sorted(search.kinds.items())), *search.lines]
    Path(args.out).write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
    print(lines[1] if not args.control else "\n".join(lines[-2:]))
    return 0 if good else 1


if __name__ == "__main__":
    sys.exit(main())
