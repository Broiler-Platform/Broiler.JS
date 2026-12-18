import hashlib, os, sys

# make_src_o4a.py <c4a folder>: o4a's source for the 12 declared paths of design-4 3.0's 4a row, written under src (open
# mode x): the 8 changed files from the R4 copies under read/r4 (equal to o3g's blobs; kept there by their paths inside
# the compiler folder) by asserted edits, the 4 new files
# copied from work/new. Each edit's old text is asserted found exactly once and to hold no carriage return (the edited
# regions are LF lines; every other byte, BOM and CRLF lines included, is kept). Every new comment line, in an edit or a
# new file, is asserted at most 120 columns; a new file is asserted to hold no carriage return and to end in LF. Prints
# one line per file: edits, lines, sha256.
root = sys.argv[1]
C = "Broiler.JS/Broiler.JavaScript.Compiler/"

PA = C + "Syntax/FastCompiler.Parse.cs"
FC = C + "FastCompiler.cs"
VL = C + "Expressions/FastCompiler.VisitLiteral.cs"
VT = C + "Expressions/FastCompiler.VisitTemplateExpression.cs"
VM = C + "Expressions/FastCompiler.VisitMeta.cs"
VI = C + "Expressions/FastCompiler.VisitIdentifier.cs"
RS = C + "Syntax/FastCompiler.Resolutions.cs"
MF = C + "Syntax/FastCompiler.ModelFacts.cs"
NEW = [C + "Syntax/SharedJoin.cs", C + "Syntax/FastCompiler.SharedLowering.cs",
       C + "Expressions/Shared/FastCompiler.LowerIdentifier.cs", C + "Expressions/Shared/FastCompiler.LowerLiteral.cs"]

edits = {p: [] for p in (PA, FC, VL, VT, VM, VI, RS, MF)}


def edit(path, old, new):
    edits[path].append((old, new))


ENTRY = """        // Row SC1 (commit 4; answers 132a and 165a): a node the join pairs is lowered from its shared-tree node.
        if (TryLowerShared({0}, out var shared)) return shared;
"""

# ---- Parse.cs (file 11): the shared tree's side of the join, made on the parse thread --------------------------------
edit(PA, """            var resolutions = mapResolutions ? MapResolutions(result.Tree, result.Model) : null;
            return (program, result.Model, resolutions);
""", """            var resolutions = mapResolutions ? MapResolutions(result.Tree, result.Model) : null;
            // Row SC1 (commit 4; answers 132a, 164a and 165a): the shared tree's side of the join, its nodes in the
            // bridge's order, made here where the compiler holds the shared tree; the constructor pairs it with the
            // bridged tree before the for-loop pass.
            if (resolutions != null)
                resolutions.SharedOrder = SharedJoin.LibraryOrder(result.Tree, span);
            return (program, result.Model, resolutions);
""")

# ---- FastCompiler.cs (file 12): the comments restated, the field, the pairing before the for-loop pass -------------
edit(FC, """    // from the model, are what lives with them.
    private readonly Dictionary<int, DirectEvalEntry> directEvalCalls;
""", """    // from the model, are what lives with them.
    // From commit 4 (row SC1; answers 132a, 164a and 165a) the shared tree's expression nodes live with them too,
    // through the join (sharedJoin), since a deferred body is lowered from them; the model itself is still dropped.
    private readonly Dictionary<int, DirectEvalEntry> directEvalCalls;
""")

edit(FC, """    // read.
    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;
""", """    // read.
    // From commit 4 (row SC1; answers 164a and 165a) a node of the library does stay reachable: the join keeps the
    // shared tree's expression nodes; this map still holds values copied from the model only.
    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;
""")

edit(FC, """    private readonly ForLoopPreparation.Record forLoopRecord = new();
""", """    private readonly ForLoopPreparation.Record forLoopRecord = new();

    // Row SC1 (commit 4; answers 132a, 164a and 165a): the join of this compile's two trees, each bridged expression
    // node paired with the shared-tree node the bridge built it from, made once before the for-loop pass; null where
    // the two trees' orders differ anywhere, and every expression then keeps the bridged lowering. It keeps the shared
    // tree's expression nodes reachable for the compiler's life, since a deferred body is lowered after the constructor
    // returns.
    private readonly SharedJoin sharedJoin;
""")

edit(FC, """        ifClauseFunctionOffsets = resolutions.IfClauseFunctions;
        // The parser builds every loop as written; the for-loop pass rewrites the let/const/using
""", """        ifClauseFunctionOffsets = resolutions.IfClauseFunctions;
        // Row SC1 (commit 4; answers 132a, 164a and 165a): the expression lowering reads the shared tree's nodes. Each
        // bridged node the bridge made from a shared-tree node is paired with it once, before the for-loop pass, in the
        // bridge's order; a compile whose two orders differ anywhere keeps the bridged lowering for every expression.
        var sharedOrder = resolutions?.SharedOrder;
        sharedJoin = sharedOrder == null ? null : SharedJoin.Pair(sharedOrder, jScript);
        // The parser builds every loop as written; the for-loop pass rewrites the let/const/using
""")

# ---- the entry line of each ported override (file 13, part 4a) -----------------------------------------------------
edit(VL, """    protected override BExpression VisitLiteral(AstLiteral literal)
    {
""", """    protected override BExpression VisitLiteral(AstLiteral literal)
    {
""" + ENTRY.format("literal") + "\n")

edit(VT, """    protected override BExpression VisitTemplateExpression(AstTemplateExpression templateExpression)
    {
""", """    protected override BExpression VisitTemplateExpression(AstTemplateExpression templateExpression)
    {
""" + ENTRY.format("templateExpression") + "\n")

edit(VM, """    protected override BExpression VisitMeta(AstMeta astMeta)
    {
""", """    protected override BExpression VisitMeta(AstMeta astMeta)
    {
""" + ENTRY.format("astMeta") + "\n")

# ---- VisitIdentifier.cs (file 14): the entry line and the (offset, name) cores with AstIdentifier shims -------------
edit(VI, """    private bool TryResolveEvalShadow(AstIdentifier reference, out FastFunctionScope.VariableScope shadow)
    {
        shadow = null;
        var boundary = evalShadowBoundary;
        if (boundary == null)
            return false;

        var name = reference.Name;
        if (name.Equals("arguments"))
            return false;

        if (!TryGetReferenceFacts(reference, out var facts) || !facts.HasSloppyDirectEvalEntry)
            return false;
""", """    private bool TryResolveEvalShadow(AstIdentifier reference, out FastFunctionScope.VariableScope shadow)
        => TryResolveEvalShadow(reference.Start.Span.Offset, reference.Name, out shadow);

    // Row RS1 (commit 4; answers 132a and 165a): the same by the reference's offset and name, so that a shared-tree
    // identifier reaches it with the keys its bridged partner has.
    private bool TryResolveEvalShadow(int offset, StringSpan name, out FastFunctionScope.VariableScope shadow)
    {
        shadow = null;
        var boundary = evalShadowBoundary;
        if (boundary == null)
            return false;

        if (name.Equals("arguments"))
            return false;

        if (!TryGetReferenceFacts(offset, name, out var facts) || !facts.HasSloppyDirectEvalEntry)
            return false;
""")

edit(VI, """                if (NameReferenceOf(reference, out var shadowReference)
                    && shadowReference.FallbackKind == NameReferenceKind.Global
                    && !GlobalAnswerHasStorage(reference))
""", """                if (NameReferenceOf(offset, name, out var shadowReference)
                    && shadowReference.FallbackKind == NameReferenceKind.Global
                    && !GlobalAnswerHasStorage(offset, name))
""")

edit(VI, """    protected override BExpression VisitIdentifier(AstIdentifier identifier) => VisitIdentifier(identifier, true);
""", """    protected override BExpression VisitIdentifier(AstIdentifier identifier)
    {
""" + ENTRY.format("identifier") + """        return VisitIdentifier(identifier, true);
    }
""")

edit(VI, """    private bool TryGetStaticIdentifierVariable(AstIdentifier identifier, out FastFunctionScope.VariableScope variable)
    {
        if (identifier.Name.Equals("arguments") || !NameReferenceOf(identifier, out var reference))
            return TryGetStaticByWalk(identifier, out variable);

        switch (reference.Kind)
        {
            case NameReferenceKind.Dynamic when reference.HasWithEntry:
                return TryGetStaticByWalk(identifier, out variable);
            case NameReferenceKind.Dynamic:
                return TryGetStorageByKind(identifier, reference.FallbackKind, out variable);
            default:
                return TryGetStorageByKind(identifier, reference.Kind, out variable);
        }
    }
""", """    private bool TryGetStaticIdentifierVariable(AstIdentifier identifier, out FastFunctionScope.VariableScope variable)
        => TryGetStaticIdentifierVariable(identifier.Start.Span.Offset, identifier.Name, out variable);

    // Row RS1 (commit 4; answers 132a and 165a): the same by the identifier's offset and name.
    private bool TryGetStaticIdentifierVariable(int offset, StringSpan name, out FastFunctionScope.VariableScope variable)
    {
        if (name.Equals("arguments") || !NameReferenceOf(offset, name, out var reference))
            return TryGetStaticByWalk(name, out variable);

        switch (reference.Kind)
        {
            case NameReferenceKind.Dynamic when reference.HasWithEntry:
                return TryGetStaticByWalk(name, out variable);
            case NameReferenceKind.Dynamic:
                return TryGetStorageByKind(offset, name, reference.FallbackKind, out variable);
            default:
                return TryGetStorageByKind(offset, name, reference.Kind, out variable);
        }
    }
""")

edit(VI, """    private bool TryGetStorageByKind(AstIdentifier identifier, NameReferenceKind kind, out FastFunctionScope.VariableScope variable)
    {
        if (kind == NameReferenceKind.Global && !GlobalAnswerHasStorage(identifier))
        {
            variable = null;
            return false;
        }

        return TryGetStaticByWalk(identifier, out variable);
    }
""", """    private bool TryGetStorageByKind(AstIdentifier identifier, NameReferenceKind kind, out FastFunctionScope.VariableScope variable)
        => TryGetStorageByKind(identifier.Start.Span.Offset, identifier.Name, kind, out variable);

    // Row RS1 (commit 4; answers 132a and 165a): the same by the identifier's offset and name.
    private bool TryGetStorageByKind(int offset, StringSpan name, NameReferenceKind kind, out FastFunctionScope.VariableScope variable)
    {
        if (kind == NameReferenceKind.Global && !GlobalAnswerHasStorage(offset, name))
        {
            variable = null;
            return false;
        }

        return TryGetStaticByWalk(name, out variable);
    }
""")

edit(VI, """    private bool IsHostArgumentName(AstIdentifier identifier)
        => hostArgumentNames != null && hostArgumentNames.Contains(identifier.Name.Value);
""", """    private bool IsHostArgumentName(AstIdentifier identifier) => IsHostArgumentName(identifier.Name);

    // Row RS1 (commit 4; answers 132a and 165a): the same test for a name.
    private bool IsHostArgumentName(StringSpan name)
        => hostArgumentNames != null && hostArgumentNames.Contains(name.Value);
""")

edit(VI, """    private bool GlobalAnswerHasStorage(AstIdentifier identifier)
        => IsHostArgumentName(identifier) || IsScriptAnnexBAliasName(identifier);
""", """    private bool GlobalAnswerHasStorage(AstIdentifier identifier)
        => GlobalAnswerHasStorage(identifier.Start.Span.Offset, identifier.Name);

    // Row RS1 (commit 4; answers 132a and 165a): the same test by the identifier's offset and name.
    private bool GlobalAnswerHasStorage(int offset, StringSpan name)
        => IsHostArgumentName(name) || IsScriptAnnexBAliasName(name);
""")

edit(VI, """    private bool TryGetStaticByWalk(AstIdentifier identifier, out FastFunctionScope.VariableScope variable)
    {
        variable = null;
        if (withBoundaries.Count == 0)
        {
            variable = scope.Top.GetVariable(identifier.Name, true);
            return true;
        }

        var boundary = withBoundaries.Peek();
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (!current.TryGetOwnVariable(identifier.Name, out var ownVariable))
                continue;
""", """    private bool TryGetStaticByWalk(AstIdentifier identifier, out FastFunctionScope.VariableScope variable)
        => TryGetStaticByWalk(identifier.Name, out variable);

    // Row RS1 (commit 4; answers 132a and 165a): the same walk for a name.
    private bool TryGetStaticByWalk(StringSpan name, out FastFunctionScope.VariableScope variable)
    {
        variable = null;
        if (withBoundaries.Count == 0)
        {
            variable = scope.Top.GetVariable(name, true);
            return true;
        }

        var boundary = withBoundaries.Peek();
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (!current.TryGetOwnVariable(name, out var ownVariable))
                continue;
""")

edit(VI, """    private BExpression WithObjectLookupOr(AstIdentifier identifier, BExpression fallback)
    {
        var argumentsKey = KeyOfName(identifier.Name);
""", """    private BExpression WithObjectLookupOr(AstIdentifier identifier, BExpression fallback)
        => WithObjectLookupOr(identifier.Name, fallback);

    // Row RS1 (commit 4; answers 132a and 165a): the same read for a name.
    private BExpression WithObjectLookupOr(StringSpan name, BExpression fallback)
    {
        var argumentsKey = KeyOfName(name);
""")

# ---- Resolutions.cs (file 15): the (offset, name) cores and the ParseResolutions member ------------------------------
edit(RS, """using Broiler.JavaScript.Ast.Expressions;
using Lib = Broiler.ECMAScript.Syntax;
""", """using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Lib = Broiler.ECMAScript.Syntax;
""")

edit(RS, """        internal HashSet<string> InheritedNames { get; } = new(StringComparer.Ordinal);
    }
""", """        internal HashSet<string> InheritedNames { get; } = new(StringComparer.Ordinal);

        // Row SC1 (commit 4; answers 132a, 164a and 165a): the shared tree's side of the join, its nodes in the parser
        // bridge's order, made on the parse thread beside this walk: the one member that holds nodes of the shared
        // tree, which the constructor pairs with the bridged tree. Null where the diagnosis switch turns the join off.
        internal SharedJoin.Order SharedOrder { get; set; }
    }
""")

edit(RS, """    private bool NameReferenceOf(AstIdentifier identifier, out NameReference reference)
    {
        var references = nameReferences;
        if (references != null
            && references.TryGetValue(identifier.Start.Span.Offset, out var candidate)
            && identifier.Name.Equals(candidate.Name))
        {
""", """    private bool NameReferenceOf(AstIdentifier identifier, out NameReference reference)
        => NameReferenceOf(identifier.Start.Span.Offset, identifier.Name, out reference);

    // Row RS1 (commit 4; answers 132a and 165a): the same lookup by an identifier's offset and name, which a shared-tree
    // identifier gives as its bridged partner does.
    private bool NameReferenceOf(int offset, StringSpan name, out NameReference reference)
    {
        var references = nameReferences;
        if (references != null
            && references.TryGetValue(offset, out var candidate)
            && name.Equals(candidate.Name))
        {
""")

edit(RS, """    private bool TryGetReferenceFacts(AstIdentifier identifier, out ReferenceFacts facts)
    {
        var offset = identifier.Start.Span.Offset;
        var name = identifier.Name.Value;
        return TryGetFacts(referenceFacts, offset, name, out facts) || TryGetFacts(bindingFacts, offset, name, out facts);
    }
""", """    private bool TryGetReferenceFacts(AstIdentifier identifier, out ReferenceFacts facts)
        => TryGetReferenceFacts(identifier.Start.Span.Offset, identifier.Name, out facts);

    // Row RS1 (commit 4; answers 132a and 165a): the same by an identifier's offset and name.
    private bool TryGetReferenceFacts(int offset, StringSpan name, out ReferenceFacts facts)
    {
        var text = name.Value;
        return TryGetFacts(referenceFacts, offset, text, out facts) || TryGetFacts(bindingFacts, offset, text, out facts);
    }
""")

edit(RS, """    private bool TryGetArgumentsRoute(AstIdentifier identifier, out ReferenceFacts facts, out FastFunctionScope.VariableScope binding)
    {
        binding = null;
        if (!TryGetReferenceFacts(identifier, out facts) || facts.FirstLowered is not { } first)
            return false;
""", """    private bool TryGetArgumentsRoute(AstIdentifier identifier, out ReferenceFacts facts, out FastFunctionScope.VariableScope binding)
        => TryGetArgumentsRoute(identifier.Start.Span.Offset, identifier.Name, out facts, out binding);

    // Row RS1 (commit 4; answers 132a and 165a): the same route by an identifier's offset and name.
    private bool TryGetArgumentsRoute(int offset, StringSpan name, out ReferenceFacts facts, out FastFunctionScope.VariableScope binding)
    {
        binding = null;
        if (!TryGetReferenceFacts(offset, name, out facts) || facts.FirstLowered is not { } first)
            return false;
""")

# ---- ModelFacts.cs (file 16): the direct-eval entry's offset core -------------------------------------------------
edit(MF, """    private DirectEvalEntry DirectEvalEntryFor(AstIdentifier callee)
    {
        var key = callee.Start.Span.Offset;
        if (directEvalCalls != null && directEvalCalls.TryGetValue(key, out var entry))
""", """    private DirectEvalEntry DirectEvalEntryFor(AstIdentifier callee) => DirectEvalEntryFor(callee.Start.Span.Offset);

    // Row SC1 (commit 4; answers 132a and 165a): the same entry by the eval identifier's offset, which a shared-tree
    // identifier gives as its bridged partner does.
    private DirectEvalEntry DirectEvalEntryFor(int key)
    {
        if (directEvalCalls != null && directEvalCalls.TryGetValue(key, out var entry))
""")


def comment_lines_ok(text, where):
    for line in text.split("\n"):
        s = line.strip()
        if s.startswith("//") or s.startswith("/*") or s.startswith("*"):
            assert len(line) <= 120, "%s: comment line over 120 columns: %r" % (where, line)


out = []
for path, items in edits.items():
    data = open(os.path.join(root, "read/r4", path[len(C):]), "rb").read()
    text = data.decode("utf-8")
    for old, new in items:
        assert "\r" not in old, (path, old[:60])
        n = text.count(old)
        assert n == 1, "%s: old text found %d times: %r" % (path, n, old[:80])
        comment_lines_ok(new, path)
        text = text.replace(old, new, 1)
    target = os.path.join(root, "src", path)
    os.makedirs(os.path.dirname(target), exist_ok=True)
    blob = text.encode("utf-8")
    with open(target, "xb") as f:
        f.write(blob)
    out.append("%s edits=%d lines=%d sha256=%s" % (path, len(items), blob.count(b"\n"), hashlib.sha256(blob).hexdigest()))

for path in NEW:
    blob = open(os.path.join(root, "work/new", path[len(C):]), "rb").read()
    assert b"\r" not in blob, path
    assert blob.endswith(b"\n") and not blob.startswith(b"\xef\xbb\xbf"), path
    comment_lines_ok(blob.decode("utf-8"), path)
    target = os.path.join(root, "src", path)
    os.makedirs(os.path.dirname(target), exist_ok=True)
    with open(target, "xb") as f:
        f.write(blob)
    out.append("%s new lines=%d sha256=%s" % (path, blob.count(b"\n"), hashlib.sha256(blob).hexdigest()))

print("\n".join(out))
