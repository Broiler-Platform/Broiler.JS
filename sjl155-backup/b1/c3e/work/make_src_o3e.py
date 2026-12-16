"""Make o3e's source under b1/c3e/src from the o3d copies under b1/c3e/read/o3d (stage RB-21, design-3e as accepted
under answers 140a-143a). Run as: python3 -I -B work/make_src_o3e.py with cwd b1/c3e. Every old text must occur exactly
once in the file it edits; src must be absent before; bytes outside the edits (BOM, CRLF lines) are kept."""
import os
import sys

C = 'Broiler.JS/Broiler.JavaScript.Compiler/'
MF = C + 'Syntax/FastCompiler.ModelFacts.cs'
RS = C + 'Syntax/FastCompiler.Resolutions.cs'
CF = C + 'Declarations/FastCompiler.CreateFunction.cs'
VI = C + 'Expressions/FastCompiler.VisitIdentifier.cs'
VP = C + 'Statements/FastCompiler.VisitProgram.cs'
VB = C + 'Statements/FastCompiler.VisitBlock.cs'
FC = C + 'FastCompiler.cs'
FS = C + 'Scope/FastFunctionScope.cs'
VC = C + 'Expressions/FastCompiler.VisitCallExpression.cs'
VA = C + 'Expressions/FastCompiler.VisitAssignmentExpression.cs'
VU = C + 'Expressions/FastCompiler.VisitUnaryExpression.cs'
VO = C + 'Expressions/FastCompiler.VisitObjectLiteral.cs'
VF = C + 'Statements/FastCompiler.VisitIfStatement.cs'
PY = 'scripts/performance/tests/test_phase3_architecture.py'

paths = open('paths.txt', encoding='utf-8').read().split()
assert sorted(paths) == sorted([MF, RS, CF, VI, VP, VB, FC, FS, VC, VA, VU, VO, VF, PY]), 'the 14 declared paths'
assert not os.path.exists('src'), 'src exists'

text = {p: open(os.path.join('read/o3d', p), 'rb').read().decode('utf-8') for p in paths}
count = {p: 0 for p in paths}


def rep(p, old, new):
    n = text[p].count(old)
    if n != 1:
        sys.exit('%s: old text found %d times: %r' % (p, n, old[:120]))
    text[p] = text[p].replace(old, new)
    count[p] += 1


def cut_lines(p, first, last, head, tail):
    """Delete lines first..last (1-based, inclusive) of the o3d file, asserting the first and last line's text."""
    lines = text[p].split('\n')
    assert lines[first - 1].rstrip('\r') == head, (p, first, lines[first - 1])
    assert lines[last - 1].rstrip('\r') == tail, (p, last, lines[last - 1])
    block = '\n'.join(lines[first - 1:last]) + '\n'
    rep(p, block, '')


# ---------------------------------------------------------------------------------------------------------------------
# Deletions by line range first, on the o3d text (line numbers read at o3d).
cut_lines(VI, 158, 271, '    // Whether <paramref name="functionDeclaration"/> has a direct `eval(...)` call', '')
cut_lines(FS, 358, 366, '    /// <summary>', '')

# ---------------------------------------------------------------------------------------------------------------------
# ModelFacts.cs
rep(MF, """    /// whether it is async or a generator, and (reading (t), answer 134a) the body declarations named like a parameter
    /// that get a binding of their own (<c>SeparateVariableName</c>).
    /// </summary>
    internal sealed class FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames, bool directEvalInParameters, bool directEvalInBody,
        bool directEvalOrWithWithin, bool createsArguments, ArgumentsAliasKind argumentsAlias, int argumentsAliasHolder,
        bool isStrict, bool hasSeparateVariableEnvironment, bool isAsync, bool isGenerator, SeparateVariableName[] separateVariableNames)
    {
""", """    /// whether it is async or a generator, and (reading (t), answer 134a) the body declarations named like a parameter
    /// that get a binding of their own (<c>SeparateVariableName</c>). From commit 3e (rows FF3 and FF6; answers 140a and
    /// 141a) it also holds whether it has an arguments binding, whether its arguments object is needed and mapped, whether
    /// its <c>Function</c> scope declares a <c>var</c> named <c>arguments</c>, and whether it is an arrow.
    /// </summary>
    internal sealed class FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames, bool directEvalInParameters, bool directEvalInBody,
        bool directEvalOrWithWithin, bool createsArguments, ArgumentsAliasKind argumentsAlias, int argumentsAliasHolder,
        bool isStrict, bool hasSeparateVariableEnvironment, bool isAsync, bool isGenerator, SeparateVariableName[] separateVariableNames,
        bool hasArgumentsBinding, bool argumentsNeeded, bool argumentsMapped, bool declaresVarArguments, bool isArrow)
    {
""")
rep(MF, """        internal SeparateVariableName[] SeparateVariableNames { get; } = separateVariableNames;
    }
""", """        internal SeparateVariableName[] SeparateVariableNames { get; } = separateVariableNames;

        // Row FF3 (commit 3e; answer 141a): EnvironmentFacts.Arguments is not null (the function has the arguments binding
        // FunctionDeclarationInstantiation creates; an arrow never has one), ArgumentsNeeded and ArgumentsMapped, copied once.
        internal bool HasArgumentsBinding { get; } = hasArgumentsBinding;

        internal bool ArgumentsNeeded { get; } = argumentsNeeded;

        internal bool ArgumentsMapped { get; } = argumentsMapped;

        // Row FF3 (commit 3e): whether the function's Function scope declares a `var` named `arguments` (BindingKind.Var,
        // not lexical), read from the model's declarations as SeparateVariableNamesOf reads that scope.
        internal bool DeclaresVarArguments { get; } = declaresVarArguments;

        // Row FF3 (commit 3e; answer 141a): a `var arguments` of a sloppy function with a simple parameter list and an
        // arguments binding is that binding, which the body's hoisting initialises to the arguments object, so its
        // parameters keep their cells as for a mapped object (the scalar-parameter refusal).
        internal bool ArgumentsVarInCells => HasArgumentsBinding && !IsStrict && HasSimpleParameterList && DeclaresVarArguments;

        // Row FF6 (commit 3e): FunctionFacts.Kind is Arrow, copied once; the lowering's function-kind tests read it.
        internal bool IsArrow { get; } = isArrow;
    }
""")
rep(MF, """    /// The model's Annex B alias answer for a block function named <c>arguments</c> (milestone SJL-15.5, commit 3a;
    /// amendment A-14; answer 53b): the binding its evaluation sets.
""", """    /// The model's Annex B alias answer for a block function named <c>arguments</c> (milestone SJL-15.5, commit 3a;
    /// amendment A-14; answer 53b): the binding its evaluation sets. From commit 3e (row AB1) also the kind of every block
    /// function's alias, of any name, which answers <c>Arguments</c> only for <c>arguments</c>.
""")
rep(MF, """            var functionFacts = new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames, environment.DirectEvalInParameters,
                environment.DirectEvalInBody, environment.DirectEvalOrWithWithin, resolutions.Holders.Contains(offset), alias.Kind, alias.Holder,
                facts.IsStrict, facts.HasSeparateVariableEnvironment, facts.IsAsync, facts.IsGenerator, separateVariableNames);
""", """            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
            // scope's `var arguments`, and the arrow kind.
            var functionFacts = new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames, environment.DirectEvalInParameters,
                environment.DirectEvalInBody, environment.DirectEvalOrWithWithin, resolutions.Holders.Contains(offset), alias.Kind, alias.Holder,
                facts.IsStrict, facts.HasSeparateVariableEnvironment, facts.IsAsync, facts.IsGenerator, separateVariableNames,
                environment.Arguments != null, environment.ArgumentsNeeded, environment.ArgumentsMapped,
                DeclaresVarArgumentsOf(functionScopes, offset), facts.Kind == Sem.FunctionKind.Arrow);
""")
rep(MF, """        return names == null ? Array.Empty<SeparateVariableName>() : names.ToArray();
    }

""", """        return names == null ? Array.Empty<SeparateVariableName>() : names.ToArray();
    }

    // Row FF3 (commit 3e; answer 141a): whether a function's Function scope, as the one pass over the model's scopes kept
    // it, declares a `var` named `arguments` (BindingKind.Var, not lexical); a function whose scope declares no name has none.
    private static bool DeclaresVarArgumentsOf(Dictionary<int, Sem.Scope> functionScopes, int offset)
    {
        if (!functionScopes.TryGetValue(offset, out var bodyScope))
            return false;

        foreach (var declaration in bodyScope.Declarations)
        {
            if (!declaration.IsLexical
                && declaration.Kind == Sem.BindingKind.Var
                && string.Equals(declaration.Name, "arguments", StringComparison.Ordinal))
                return true;
        }

        return false;
    }

""")
rep(MF, """    /// list from the same scope, so that the two are equal: an import binding and a module's <c>*default*</c> are left out;
    /// in a non-arrow function's <c>Function</c> scope a <c>var</c> or a top-level function named like a parameter, which
    /// is that parameter's binding, is left out; each name is kept once, at its first declaration; and a name is the
""", """    /// list from the same scope, so that the two are equal: an import binding and a module's <c>*default*</c> are left out;
    /// in a non-arrow function's <c>Function</c> scope a <c>var</c> or a top-level function named like a parameter, which
    /// is that parameter's binding, is left out, and from commit 3e (answer 140a) in any function's whose variable
    /// environment is not separate, an arrow's included; each name is kept once, at its first declaration; and a name is the
""")
rep(MF, """                    // A non-arrow function's var or top-level function named like a parameter is that parameter's binding.
                    AddDeclarations(declarations.Bodies, function.Span.Offset,
                        DeclaredNamesOf(scope, function.IsArrow ? null : model.FactsOf(function).ParameterNames, source));
""", """                    // A var or top-level function named like a parameter is that parameter's binding where the function's
                    // variable environment is not separate, an arrow's included (rows DE2 and FF4, commit 3e; answer 140a).
                    var bodyFacts = model.FactsOf(function);
                    AddDeclarations(declarations.Bodies, function.Span.Offset,
                        DeclaredNamesOf(scope, bodyFacts.HasSeparateVariableEnvironment ? null : bodyFacts.ParameterNames, source));
""")
rep(MF, """    // *default* left out, a var or top-level function named like one of parameterNames (a non-arrow function's, else null)
    // left out, each name once, at its first declaration; a name is the source's span where the source spells it so there,
""", """    // *default* left out, a var or top-level function named like one of parameterNames (from commit 3e a function's whose
    // variable environment is not separate, else null) left out, each name once, at its first declaration; a name is the
    // source's span where the source spells it so there,
""")
rep(MF, """    // Row RS3 (commit 3b; design-3b 3.5, the B-1c2s sketch): whether `identifier` names an Annex B alias the model gives a
    // Script's block function (row AB1). VisitProgram makes each such alias's binding as the global object's property (the
    // bridge admits every alias the model gives); a name the bridge admits and the model refuses is not in this list (a
    // residual of commit 3b's design, recorded open). A Global answer for a listed name keeps that storage, as a host's
    // argument name does. No compile under the eval flag (answer 114a: eval code, direct or indirect, and every compile
    // made while eval code runs) makes such a binding.
""", """    // Row RS3 (commit 3b; design-3b 3.5): whether `identifier` names an Annex B alias the model gives a Script's block
    // function (row AB1). From commit 3e (answer 141a) VisitProgram makes each such alias's binding, as the global object's
    // property, from this list, in place of the parser bridge's list. A Global answer for a listed name keeps that storage,
    // as a host's argument name does. No compile under the eval flag (answer 114a: eval code, direct or indirect, and every
    // compile made while eval code runs) makes such a binding.
""")
rep(MF, """    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
""", """    // Row AB1 (commit 3e; answers 140a and 141a): each function's or arrow's Annex B entry names, by its node's offset
    // (MapAnnexBEntryNames), and the offsets of the functions that are the whole of an if clause, copied by the constructor
    // from the parse's compact facts.
    private readonly Dictionary<int, IFastEnumerable<StringSpan>> annexBEntryNames;

    private readonly HashSet<int> ifClauseFunctionOffsets;

    // Row FF6 (commit 3e): whether a function is an arrow, read from its facts (FunctionFacts.Kind); false for none.
    private bool IsArrowOf(AstFunctionExpression function) => function != null && FunctionFactsOf(function).IsArrow;

    // Row AB1 (commit 3e; answers 140a and 141a): the names whose var binding a function's body makes at entry for its
    // block functions, from the model's aliases: each BlockFunctionAlias of its variable scope, and in an arrow `arguments`
    // where its alias is an existing var or function of the arrow; null where it has none.
    private IFastEnumerable<StringSpan> AnnexBEntryNamesOf(AstFunctionExpression function)
        => annexBEntryNames != null && annexBEntryNames.TryGetValue(function.Start.Span.Offset, out var names) ? names : null;

    // Row AB1 (commit 3e): the entry names as the lowering enumerates them, made once per compile.
    private static Dictionary<int, IFastEnumerable<StringSpan>> MapAnnexBEntryNames(ParseResolutions resolutions)
    {
        var map = new Dictionary<int, IFastEnumerable<StringSpan>>(resolutions.FunctionAnnexBAliasNames.Count);
        foreach (var (offset, names) in resolutions.FunctionAnnexBAliasNames)
        {
            var list = new Sequence<StringSpan>(names.Count);
            foreach (var name in names)
                list.Add(new StringSpan(name));

            map.Add(offset, list);
        }

        return map;
    }

    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
""")

# ---------------------------------------------------------------------------------------------------------------------
# Resolutions.cs
rep(RS, """        internal List<string> ScriptAnnexBAliasNames { get; } = new();
    }
""", """        internal List<string> ScriptAnnexBAliasNames { get; } = new();

        // Commit 3e (row AB1; answer 141a): every block function's alias kind, by the offset of its function's node.
        internal Dictionary<int, ArgumentsAliasKind> AnnexBAliasKinds { get; } = new();

        // Commit 3e (row AB1; answers 140a and 141a): each function's or arrow's Annex B entry names, by the offset of its
        // node: the name of each block function whose alias the model gives as a BlockFunctionAlias of that function's
        // variable scope (59b's walk), and `arguments` in an arrow also where its alias is an existing var or function of the
        // arrow; never `arguments` in a function that is not an arrow; each name once, in source order.
        internal Dictionary<int, List<string>> FunctionAnnexBAliasNames { get; } = new();

        internal HashSet<(int Function, string Name)> FunctionAnnexBAliasNameSet { get; } = new();

        // Commit 3e (row AB1; answer 141a): the offset of the function of each if clause that is a function declaration
        // (Declaration.IsIfClauseFunction).
        internal HashSet<int> IfClauseFunctions { get; } = new();
    }
""")
rep(RS, """    /// RS1 to RS3; design-3b 3.1 and 3.5 as amended, A-1, A-2 and A-13) every IdentifierReference's answer is also kept
    /// (<see cref="NameReference"/>), and the name of each block function the model gives the Script's Annex B alias.
    /// </summary>
""", """    /// RS1 to RS3; design-3b 3.1 and 3.5 as amended, A-1, A-2 and A-13) every IdentifierReference's answer is also kept
    /// (<see cref="NameReference"/>), and the name of each block function the model gives the Script's Annex B alias. From
    /// commit 3e (row AB1) every block function's alias kind, each function's and arrow's Annex B entry names and the if
    /// clauses' functions are kept too (<see cref="MapAnnexBAlias"/>).
    /// </summary>
""")
rep(RS, """            declaration =>
            {
                MapArgumentsAlias(resolutions, model, declaration);
                MapScriptAnnexBAlias(resolutions, model, declaration);
            });
""", """            declaration => MapAnnexBAlias(resolutions, model, declaration));
""")
old_alias = text[RS][text[RS].index('    /// <summary>\n    /// A block function named <c>arguments</c>\'s alias facts'):text[RS].index('    // Answer 59b\'s walk, a composition of public answers')]
assert old_alias.endswith('            resolutions.ScriptAnnexBAliasNames.Add(name.Name);\n    }\n\n'), 'the two alias reads end'
rep(RS, old_alias, """    /// <summary>
    /// A block function's Annex B alias (milestone SJL-15.5, commits 3a, 3b and 3e; rows AB1 and RS2; amendment A-14, answers
    /// 53b, 59b, 140a and 141a): read once per FunctionDeclaration whose declaration the model calls a block function, from
    /// the model's <c>AnnexBAlias</c>, with its variable scope by answer 59b's walk. It keeps the alias's kind
    /// (<see cref="ParseResolutions.AnnexBAliasKinds"/>); for a block function named <c>arguments</c> its alias facts, as
    /// since commit 3a: a <c>BlockFunctionAlias</c> whose variable scope is a function's or an arrow's makes that function a
    /// holder (design-3a 3.2's clause 2), and one of eval code's top level is recorded; each <c>BlockFunctionAlias</c>'s
    /// name in its variable scope's entry list, the Script's (since commit 3b; a null variable scope counted as the
    /// Script's) or a function's or an arrow's, but <c>arguments</c> in a function that is not an arrow, whose alias is its
    /// arguments binding or its own holder binding; <c>arguments</c> in an arrow's list also where its alias is an existing
    /// var or function of the arrow; and an if clause's function by its offset (<c>Declaration.IsIfClauseFunction</c>).
    /// The bridge's own lists are not read (answer 53b).
    /// </summary>
    private static void MapAnnexBAlias(ParseResolutions resolutions, Sem.SemanticModel model, Lib.FunctionDeclaration statement)
    {
        var function = statement.Function;
        if (function.Name is not { } name || model.DeclarationOf(name) is not { IsBlockFunction: true } declaration)
            return;

        var offset = function.Span.Offset;
        var isArguments = name.Name == "arguments";
        if (declaration.IsIfClauseFunction)
            resolutions.IfClauseFunctions.Add(offset);

        var alias = model.AnnexBAlias(declaration);
        var kind = ArgumentsAliasKind.None;
        if (alias != null)
        {
            switch (alias.Kind)
            {
                case Sem.BindingKind.BlockFunctionAlias:
                    kind = ArgumentsAliasKind.BlockFunctionAlias;
                    break;
                case Sem.BindingKind.Arguments:
                    kind = ArgumentsAliasKind.Arguments;
                    break;
                case Sem.BindingKind.Var:
                case Sem.BindingKind.Function:
                    kind = ArgumentsAliasKind.VarOrFunction;
                    break;
                default:
                    if (isArguments)
                        throw new InvalidOperationException("A block function named 'arguments' has an Annex B alias that is neither its own, the arguments binding nor an existing var or function declaration.");
                    break;
            }
        }

        if (!resolutions.AnnexBAliasKinds.TryAdd(offset, kind))
            throw new InvalidOperationException("Two block functions at one offset of the source: the alias kinds are keyed by the offset of the function's node.");

        var holder = -1;
        if (kind == ArgumentsAliasKind.BlockFunctionAlias || (isArguments && kind == ArgumentsAliasKind.VarOrFunction))
        {
            var varScope = ArgumentsAliasVarScopeOf(model, model.ScopeOf(statement));
            var varScopeKind = varScope == null ? Sem.FunctionKind.Script : model.FactsOf(varScope.Node).Kind;
            if (kind == ArgumentsAliasKind.VarOrFunction)
            {
                // Row AB1 (commit 3e; answer 140a): `arguments` whose alias is an existing var or function of an arrow is in
                // the arrow's list, so that the arrow's body makes its own binding of the name, as the bridge's list did.
                if (varScopeKind == Sem.FunctionKind.Arrow)
                    AddAnnexBEntryName(resolutions, varScope.Node.Span.Offset, name.Name);
            }
            else if (varScopeKind == Sem.FunctionKind.Script)
            {
                resolutions.ScriptAnnexBAliasNames.Add(name.Name);
            }
            else if (varScopeKind == Sem.FunctionKind.EvalCode)
            {
                if (isArguments)
                    resolutions.EvalLevelArgumentsAlias = true;
            }
            else
            {
                if (isArguments)
                {
                    holder = varScope.Node.Span.Offset;
                    resolutions.Holders.Add(holder);
                }

                if (!isArguments || varScopeKind == Sem.FunctionKind.Arrow)
                    AddAnnexBEntryName(resolutions, varScope.Node.Span.Offset, name.Name);
            }
        }

        if (isArguments && !resolutions.ArgumentsAliases.TryAdd(offset, (kind, holder)))
            throw new InvalidOperationException("Two block functions at one offset of the source: the alias facts are keyed by the offset of the function's node.");
    }

    // Row AB1 (commit 3e): a name in a function's or an arrow's entry list, once, in source order.
    private static void AddAnnexBEntryName(ParseResolutions resolutions, int functionOffset, string name)
    {
        if (!resolutions.FunctionAnnexBAliasNameSet.Add((functionOffset, name)))
            return;

        if (!resolutions.FunctionAnnexBAliasNames.TryGetValue(functionOffset, out var names))
        {
            names = new List<string>();
            resolutions.FunctionAnnexBAliasNames.Add(functionOffset, names);
        }

        names.Add(name);
    }

""")
rep(RS, """    /// ordinary binding of <c>arguments</c> (a program-level or eval-level declaration, case (iii), forwarded by the base's
    /// rule for a global-object-backed binding); at the first non-arrow function, its materialised binding; at a Script's
    /// program root nothing, its materialised arguments object included (cases (i) and (ii)), and at eval code's top level
    /// nothing but an eval-level binding. Each arrow eval-shadow boundary crossed on the way gets its shadow of
""", """    /// ordinary binding of <c>arguments</c> (a program-level or eval-level declaration, case (iii), forwarded by the base's
    /// rule for a global-object-backed binding); at the first non-arrow function, its materialised binding; at a Script's
    /// program root the binding it holds of the name, which from commit 3e (row FF3, answer 141a) is never an arguments
    /// object, a Script having none, and at eval code's top level nothing but an eval-level binding. Each arrow eval-shadow
    /// boundary crossed on the way gets its shadow of
""")
rep(RS, """                // A Script's program root holds no binding the model names: only the arguments object a top-level reference
                // materialised (the base's own deviation), which the chain never takes (case (ii)).
                if (current.Function == null && current.Parent == null && !isDirectEvalCompilation)
                    break;

                outer = own;
""", """                // Row FF3 (commit 3e; answer 141a): a Script's program root makes no arguments object, so a binding of the
                // name there is one the model names (a var or an Annex B alias), which the chain forwards to.
                outer = own;
""")
rep(RS, """            if (current.IsEvalShadowBoundary && current.Function is { IsArrowFunction: true })
""", """            if (current.IsEvalShadowBoundary && IsArrowOf(current.Function))
""")
rep(RS, """        var start = holder.IsArrowFunction && !FunctionFactsOf(holder).DirectEvalInParameters ? holderScope.Parent : holderScope;
""", """        var start = IsArrowOf(holder) && !FunctionFactsOf(holder).DirectEvalInParameters ? holderScope.Parent : holderScope;
""")
rep(RS, """    // (rule (b)). Generator and async bodies have no frame-pop try. Row FF6 (commit 3c): the kind is the model's.
    private static bool HoldsFrameBindings(AstFunctionExpression function, FunctionParameterFacts facts)
        => facts != null
            && !facts.IsGenerator
            && !facts.IsAsync
            && facts.DirectEvalOrWithWithin
            && (facts.CreatesArguments || (function.IsArrowFunction && facts.DirectEvalInBody));
""", """    // (rule (b)). Generator and async bodies have no frame-pop try. Row FF6 (commits 3c and 3e): the kinds are the model's.
    private static bool HoldsFrameBindings(FunctionParameterFacts facts)
        => facts != null
            && !facts.IsGenerator
            && !facts.IsAsync
            && facts.DirectEvalOrWithWithin
            && (facts.CreatesArguments || (facts.IsArrow && facts.DirectEvalInBody));
""")

# ---------------------------------------------------------------------------------------------------------------------
# CreateFunction.cs
rep(CF, """        if (!functionDeclaration.IsArrowFunction)
            previousThis = null;
""", """        if (!facts.IsArrow)
            previousThis = null;
""")
rep(CF, """        var previousNewTarget = functionDeclaration.IsArrowFunction ? scope.Top.NewTargetExpression : null;
""", """        var previousNewTarget = facts.IsArrow ? scope.Top.NewTargetExpression : null;
""")
rep(CF, """            previous: functionDeclaration.IsArrowFunction ? current : null,
""", """            previous: facts.IsArrow ? current : null,
""")
rep(CF, """            cs.CanScalarReplaceLocals = TryPlanScalarReplacement(functionDeclaration, facts.IsAsync || facts.IsGenerator, out var capturedNames, out var hoistedCapturedNames, out var hasNestedFunction, out var mentionsArguments);
            cs.CapturedByNestedFunctions = capturedNames;
            cs.CapturedByHoistedFunctions = hoistedCapturedNames;
            cs.HasNestedFunctions = hasNestedFunction;
            cs.MentionsArguments = mentionsArguments;
""", """            // Row FF5 (commit 3e; answer 141a): a direct eval or a `with` within the function is the model's
            // DirectEvalOrWithWithin, in place of the compiler's own scans for a direct eval call.
            cs.CanScalarReplaceLocals = TryPlanScalarReplacement(functionDeclaration, facts.IsAsync || facts.IsGenerator, facts.DirectEvalOrWithWithin, out var capturedNames, out var hoistedCapturedNames, out var hasNestedFunction);
            cs.CapturedByNestedFunctions = capturedNames;
            cs.CapturedByHoistedFunctions = hoistedCapturedNames;
            cs.HasNestedFunctions = hasNestedFunction;
""")
rep(CF, """            cs.SuperConstructor = superConstructor ?? (functionDeclaration.IsArrowFunction ? previousScope.SuperConstructor : null);
""", """            cs.SuperConstructor = superConstructor ?? (facts.IsArrow ? previousScope.SuperConstructor : null);
""")
rep(CF, """            if (!functionDeclaration.IsArrowFunction)
                inMemberInitializer = false;
""", """            if (!facts.IsArrow)
                inMemberInitializer = false;
""")
rep(CF, """            // AppendAnnexBOuterBindingAssignments. Set right before visiting the body
            // so parameter initializers cannot consume it first.
            pendingAnnexBFunctionNames = isStrictFunction
                ? null
                : (functionDeclaration.Body as AstBlock)?.AnnexBFunctionNames;
""", """            // AppendAnnexBOuterBindingAssignments. Set right before visiting the body
            // so parameter initializers cannot consume it first.
            // Row AB1 (commit 3e; answers 140a and 141a): the names are the model's (AnnexBEntryNamesOf), in place of the
            // parser bridge's list on the body.
            pendingAnnexBFunctionNames = isStrictFunction || functionDeclaration.Body is not AstBlock
                ? null
                : AnnexBEntryNamesOf(functionDeclaration);
""")
rep(CF, """            // A function whose body (or parameter list) contains a direct eval must
            // materialize its `arguments` binding eagerly — the eval body resolves an
            // unqualified `arguments` through the runtime scope chain to this function's
            // activation, and if the function never directly referenced `arguments` itself
            // there would be no binding for the eval to find. (Arrow functions inherit
            // `arguments` from the enclosing function and have none of their own, so they
            // are excluded.)
            var containsEval = !functionDeclaration.IsArrowFunction
                && (ParametersContainDirectEval(functionDeclaration) || BodyContainsDirectEval(functionDeclaration));
            if (containsEval)
                MaterializeArgumentsBinding();
""", """            // A function that eval code may run in must materialize its `arguments` binding
            // eagerly — the eval body resolves an unqualified `arguments` through the runtime
            // scope chain to this function's activation, and if the function never directly
            // referenced `arguments` itself there would be no binding for the eval to find.
            // Row FF3 (commit 3e; answer 141a): where the model says the object is needed (ArgumentsNeeded, which every
            // direct eval of the function's code, of its arrows and of a nested class's heritage or keys sets, and which an
            // arrow, having no binding, never has) and a direct eval or a `with` can reach the function's bindings by name
            // (DirectEvalOrWithWithin), in place of the compiler's own scans for a direct eval call.
            if (facts.ArgumentsNeeded && facts.DirectEvalOrWithWithin)
                MaterializeArgumentsBinding();
""")
rep(CF, """            var holdsFrame = HoldsFrameBindings(functionDeclaration, sloppyFacts);
""", """            var holdsFrame = HoldsFrameBindings(sloppyFacts);
""")
rep(CF, """createPrototype: createPrototype && !functionDeclaration.IsArrowFunction);
""", """createPrototype: createPrototype && !facts.IsArrow);
""")
rep(CF, """                if (!isStrictFunction && !functionDeclaration.IsArrowFunction && createPrototype)
""", """                if (!isStrictFunction && !facts.IsArrow && createPrototype)
""")
rep(CF, """                // than left to the conjunction below — see TieringRecompileContract.
                if (createPrototype
                    && !createClass
                    && !functionDeclaration.IsArrowFunction
""", """                // than left to the conjunction below — see TieringRecompileContract.
                // Row FF3 (commit 3e; answer 141a): whether the function's arguments object is needed is the model's
                // ArgumentsNeeded.
                if (createPrototype
                    && !createClass
                    && !facts.IsArrow
""")
rep(CF, """                    && TieringRecompileContract.Admits(functionDeclaration, mentionsArguments))
""", """                    && TieringRecompileContract.Admits(functionDeclaration, facts.ArgumentsNeeded))
""")
rep(CF, """        if (!functionDeclaration.IsArrowFunction && DeclarationsOf(body, functionDeclaration) is { } hoisted)
""", """        if (!IsArrowOf(functionDeclaration) && DeclarationsOf(body, functionDeclaration) is { } hoisted)
""")
rep(CF, """        if (!functionDeclaration.IsArrowFunction)
        {
            foreach (var lexicalBinding in CollectTopLevelLexicalBindings(body.Statements))
""", """        if (!IsArrowOf(functionDeclaration))
        {
            foreach (var lexicalBinding in CollectTopLevelLexicalBindings(body.Statements))
""")
rep(CF, """        // A sloppy function with a simple parameter list gets a MAPPED arguments object, and
        // the mapping is built out of the parameters' JSVariable cells
        // (MaterializeArgumentsBinding). Any mention at all is refused rather than only the
        // mapped case, because `arguments` is materialized lazily on first reference — long
        // after the parameters have been created here.
        if (cs.MentionsArguments)
            return NoCapturedNames;
""", """        // A sloppy function with a simple parameter list gets a MAPPED arguments object, and
        // the mapping is built out of the parameters' JSVariable cells
        // (MaterializeArgumentsBinding).
        // Row FF3 (commit 3e; answer 141a): the model's facts, known before the parameters are created here, in place of
        // the hazard detector's mention of the name: a mapped object (ArgumentsMapped), or a `var arguments` that shares
        // the function's binding of the object (ArgumentsVarInCells), keeps the parameters' cells.
        var facts = FunctionFactsOf(functionDeclaration);
        if (facts.ArgumentsMapped || facts.ArgumentsVarInCells)
            return NoCapturedNames;
""")
rep(CF, """    private static bool TryPlanScalarReplacement(AstFunctionExpression functionDeclaration, bool isAsyncOrGenerator,
        out IReadOnlySet<string> capturedNames, out IReadOnlySet<string> hoistedCapturedNames,
        out bool hasNestedFunction, out bool mentionsArguments)
    {
        capturedNames = NoCapturedNames;
        hoistedCapturedNames = NoCapturedNames;
        hasNestedFunction = false;
        // Conservative default: the paths below that return without running the detector have
        // not looked, and "did not look" must read as "may mention it".
        mentionsArguments = true;

        // Row FF6 (commit 3c): the caller passes the model's FunctionFacts.IsAsync || IsGenerator.
        if (isAsyncOrGenerator
            || ParametersContainDirectEval(functionDeclaration)
            || BodyContainsDirectEval(functionDeclaration))
        {
            return false;
        }
""", """    private static bool TryPlanScalarReplacement(AstFunctionExpression functionDeclaration, bool isAsyncOrGenerator,
        bool directEvalOrWithWithin, out IReadOnlySet<string> capturedNames, out IReadOnlySet<string> hoistedCapturedNames,
        out bool hasNestedFunction)
    {
        capturedNames = NoCapturedNames;
        hoistedCapturedNames = NoCapturedNames;
        hasNestedFunction = false;

        // Row FF6 (commit 3c): the caller passes the model's FunctionFacts.IsAsync || IsGenerator.
        // Row FF5 (commit 3e; answer 141a): and EnvironmentFacts.DirectEvalOrWithWithin, a direct eval of any strictness, or
        // a `with`, in the function's own code or in any function, arrow, class heritage, key or field initialiser nested in
        // it, any of which may read the function's locals by name.
        if (isAsyncOrGenerator || directEvalOrWithWithin)
            return false;
""")
rep(CF, """        hoistedCapturedNames = CollectHoistedFunctionCaptures(functionDeclaration.Body);
        // A nested function's mention lands in Captured rather than here, because the detector
        // scans nested functions instead of descending into them.
        mentionsArguments = detector.MentionsArguments || detector.Captured.Contains("arguments");
        return true;
""", """        hoistedCapturedNames = CollectHoistedFunctionCaptures(functionDeclaration.Body);
        return true;
""")
rep(CF, """        public bool HasNestedFunction { get; private set; }

        /// <summary>
        /// Whether this function's own body names <c>arguments</c>. A parameter that an
        /// <c>arguments</c> object may map has to keep its cell — see
        /// <see cref="CollectScalarParameterNames"/>.
        /// </summary>
        public bool MentionsArguments { get; private set; }

        public readonly HashSet<string> Captured = new(StringComparer.Ordinal);

        protected override AstNode VisitIdentifier(AstIdentifier identifier)
        {
            if (identifier.Name.Equals("arguments"))
                MentionsArguments = true;
            return identifier;
        }

""", """        public bool HasNestedFunction { get; private set; }

        public readonly HashSet<string> Captured = new(StringComparer.Ordinal);

""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitIdentifier.cs
rep(VI, """        if (identifier.Name.Equals("arguments")
            && scope.Top.Function?.IsArrowFunction == true)
        {
            if (parameterInitializerDepth > 0)
""", """        if (identifier.Name.Equals("arguments")
            && IsArrowOf(scope.Top.Function))
        {
            if (parameterInitializerDepth > 0)
""")
rep(VI, """                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));

            if (scope.Top.Function?.IsArrowFunction == true
            )
            {
""", """                    : JSContextBuilder.ResolveIdentifierOrUndefined(KeyOfName(identifier.Name));

            // Row FF3 (commit 3e; answer 141a): a Script has no arguments binding (EnvironmentFacts.Arguments is null for a
            // Script, and an arrow has none of its own), so at a Script's program root, an arrow's at its top level among
            // them, a reference, read or written, leaves this branch and resolves as any other name: a Script's var or Annex
            // B binding of the name, a with object's property, the global object's, or none. A root the compiler was given
            // host argument names for (a module wrapper compiled as a Script, whose root binds its call's arguments) keeps
            // the object below.
            if (scope.Top.RootScope.Function == null && hostArgumentNames == null)
                return VisitIdentifierByResolution(identifier, throwIfMissing);

            if (IsArrowOf(scope.Top.Function))
            {
""")
rep(VI, """            return MaterializeArgumentsBinding().Expression;
        }

        if (TryResolveEvalShadow(identifier, out var shadow))
""", """            return MaterializeArgumentsBinding().Expression;
        }

        return VisitIdentifierByResolution(identifier, throwIfMissing);
    }

    // The resolution of a name the branches above leave (every name but `this`, a folded `undefined` and an `arguments`
    // the branch keeps; from commit 3e a Script's top-level `arguments` too): an eval shadow, the static binding, else the
    // run-time lookup.
    private BExpression VisitIdentifierByResolution(AstIdentifier identifier, bool throwIfMissing)
    {
        if (TryResolveEvalShadow(identifier, out var shadow))
""")
rep(VI, """        var argumentsObject = JSArgumentsBuilder.New(functionScope.ArgumentsExpression);
        if (!IsStrictMode
            && functionScope.Function != null
            && HasSimpleParameterList(functionScope.Function))
        {
""", """        var argumentsObject = JSArgumentsBuilder.New(functionScope.ArgumentsExpression);
        // Row FF3 (commit 3e; answer 141a): mapped where the model says the function's object is (ArgumentsMapped: needed,
        // and the function's own code sloppy with a simple parameter list), not by the strictness of the code where the
        // first reference is compiled.
        if (functionScope.Function != null
            && FunctionFactsOf(functionScope.Function).ArgumentsMapped)
        {
""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitProgram.cs
rep(VP, """        // skip them here.
        if (!IsStrictMode && !isDirectEvalCompilation && program.AnnexBFunctionNames != null)
        {
            var top = this.scope.Top;
            var annexBEn = program.AnnexBFunctionNames.GetFastEnumerator();
            while (annexBEn.MoveNext(out var v))
            {
                if (lexicalBindings.Contains(v.Value) || scope.TryGetOwnVariable(v, out _))
""", """        // skip them here.
        // Row AB1 (commit 3e; answer 141a): the names are the model's Script aliases (programAnnexBAliasNames, each
        // BlockFunctionAlias of the Script in source order), in place of the parser bridge's list on the program.
        if (!IsStrictMode && !isDirectEvalCompilation && programAnnexBAliasNames != null)
        {
            var top = this.scope.Top;
            foreach (var annexBName in programAnnexBAliasNames)
            {
                var v = new StringSpan(annexBName);
                if (lexicalBindings.Contains(v.Value) || scope.TryGetOwnVariable(v, out _))
""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitBlock.cs
rep(VB, """                    && scope.RootScope.Function is { IsArrowFunction: false } rootFunction)
""", """                    && scope.RootScope.Function is { } rootFunction
                    && !IsArrowOf(rootFunction))
""")

# ---------------------------------------------------------------------------------------------------------------------
# FastCompiler.cs
rep(FC, """    // function declarations. Consumed and cleared by the first VisitBlock so
    // inner blocks do not pick them up.
    private IFastEnumerable<StringSpan> pendingAnnexBFunctionNames;
""", """    // function declarations. Consumed and cleared by the first VisitBlock so
    // inner blocks do not pick them up. From commit 3e (row AB1) the names are the model's.
    private IFastEnumerable<StringSpan> pendingAnnexBFunctionNames;
""")
rep(FC, """        programAnnexBAliasNames = resolutions.ScriptAnnexBAliasNames.ToArray();
        hostArgumentNames = argsList;
""", """        programAnnexBAliasNames = resolutions.ScriptAnnexBAliasNames.ToArray();
        hostArgumentNames = argsList;
        // Row AB1 (commit 3e; answers 140a and 141a): each function's Annex B entry names and the if clauses' functions,
        // from the same walk.
        annexBEntryNames = MapAnnexBEntryNames(resolutions);
        ifClauseFunctionOffsets = resolutions.IfClauseFunctions;
""")
rep(FC, """        if (rootFunction?.IsArrowFunction == true
            && !HasSimpleParameterList(rootFunction)
""", """        if (IsArrowOf(rootFunction)
            && !HasSimpleParameterList(rootFunction)
""")
rep(FC, """        // per declaration. A BlockFunctionAlias whose variable scope is a function's or an arrow's (a holder) sets that
        // holder's own binding and nothing else (B.3.2.1: fenv.SetMutableBinding creates it), before the non-simple arrow's
        // skip below; a plain declaration the model admits no alias for (a parameter binds the name, a lexical conflict)
""", """        // per declaration. A BlockFunctionAlias whose variable scope is a function's or an arrow's (a holder) sets that
        // holder's own binding and nothing else (B.3.2.1: fenv.SetMutableBinding creates it); a plain declaration the
        // model admits no alias for (a parameter binds the name, a lexical conflict)
""")
rep(FC, """            // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.None && !declarationFacts.IsGenerator && !declarationFacts.IsAsync)
                return;
        }

        if (currentFunction?.IsArrowFunction == true
            && !HasSimpleParameterList(currentFunction)
            && (name.Equals("arguments") || name.Equals("eval")))
        {
            return;
        }

""", """            // Row FF6 (commit 3c): the kind is the model's (FunctionFacts.IsGenerator and IsAsync).
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.None && !declarationFacts.IsGenerator && !declarationFacts.IsAsync)
                return;

            // Row AB1 (commit 3e; answer 141a): in a function whose variable environment is separate from its parameters'
            // (FunctionFacts.HasSeparateVariableEnvironment), an alias the model gives as an existing var of the body
            // (VarOrFunction) is the body's own binding of the name, which the body's hoisting made from the parameters'
            // object; the declaration sets it, not that object. A function with one environment keeps the path below.
            if (declarationFacts.ArgumentsAlias == ArgumentsAliasKind.VarOrFunction
                && FunctionFactsOf(currentFunction) is { IsArrow: false, HasSeparateVariableEnvironment: true })
            {
                var bodyBinding = GetAnnexBOuterBinding(name, currentBinding);
                if (bodyBinding != null && bodyBinding != currentBinding)
                    statements.Add(BExpression.Assign(bodyBinding.Expression, value));

                return;
            }
        }

        // Rows AB1 and FF4 (commit 3e; answer 140a): a block function named `arguments` or `eval` in an arrow with
        // parameter expressions takes the path below as in any function: an `eval` alias is the arrow's own
        // BlockFunctionAlias binding, and `arguments` is decided above or by the arrow's entry list.

""")
rep(FC, """        if (name.Equals("arguments") && currentFunction is { IsArrowFunction: false })
""", """        if (name.Equals("arguments") && currentFunction != null && !IsArrowOf(currentFunction))
""")
rep(FC, """        => CreateFunction(functionExpression, functionExpression.IsArrowFunction ? scope.Top.Super : null);
""", """        => CreateFunction(functionExpression, IsArrowOf(functionExpression) ? scope.Top.Super : null);
""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitCallExpression.cs
rep(VC, """            var disallowArgumentsDeclaration = scope.Top.Function != null && !scope.Top.Function.IsArrowFunction;
""", """            var disallowArgumentsDeclaration = scope.Top.Function != null && !IsArrowOf(scope.Top.Function);
""")
rep(VC, """            var evalArrow = scope.Top.Function is { IsArrowFunction: true } enclosingArrow ? enclosingArrow : null;
""", """            var evalArrow = IsArrowOf(scope.Top.Function) ? scope.Top.Function : null;
""")
rep(VC, """                && s.Function is { IsArrowFunction: true, Body: Broiler.JavaScript.Ast.AstBlock arrowBody }
""", """                && IsArrowOf(s.Function)
                && s.Function.Body is Broiler.JavaScript.Ast.AstBlock arrowBody
""")
rep(VC, """    private static bool EnclosedByOrdinaryFunction(FastFunctionScope scope)
""", """    private bool EnclosedByOrdinaryFunction(FastFunctionScope scope)
""")
rep(VC, """            if (!s.Function.IsArrowFunction)
                return true;
""", """            if (!IsArrowOf(s.Function))
                return true;
""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitAssignmentExpression.cs, VisitUnaryExpression.cs, VisitObjectLiteral.cs
rep(VA, """                && scope.Top.Function?.IsArrowFunction != true
""", """                && !IsArrowOf(scope.Top.Function)
""")
rep(VU, """                            && scope.Top.RootScope.Function is { IsArrowFunction: false })
""", """                            && scope.Top.RootScope.Function is { } argumentsRootFunction
                            && !IsArrowOf(argumentsRootFunction))
""")
rep(VO, """    private static bool ObjectLiteralUsesSuper(AstObjectLiteral objectExpression)
    {
        var detector = new SuperUsageDetector();
""", """    // Row FF6 (commit 3e): the function kinds are the model's (IsArrowOf), here and in the detector.
    private bool ObjectLiteralUsesSuper(AstObjectLiteral objectExpression)
    {
        var detector = new SuperUsageDetector(this);
""")
rep(VO, """                || p.Init is not AstFunctionExpression { IsArrowFunction: false } function
""", """                || p.Init is not AstFunctionExpression function
                || IsArrowOf(function)
""")
rep(VO, """    private sealed class SuperUsageDetector : AstReduce
""", """    private sealed class SuperUsageDetector(FastCompiler compiler) : AstReduce
""")
rep(VO, """            if (functionExpression.IsArrowFunction)
            {
                VisitParams(functionExpression.Params);
""", """            if (compiler.IsArrowOf(functionExpression))
            {
                VisitParams(functionExpression.Params);
""")

# ---------------------------------------------------------------------------------------------------------------------
# VisitIfStatement.cs
rep(VF, """            var generatorTrueCase = ifStatement.True is AstExpressionStatement { Expression: AstFunctionExpression generatorTrueFunctionDeclaration }
""", """            var generatorTrueCase = IsIfClauseFunctionDeclaration(ifStatement.True, out var generatorTrueFunctionDeclaration)
""")
rep(VF, """                : ifStatement.False is AstExpressionStatement { Expression: AstFunctionExpression generatorFalseFunctionDeclaration }
""", """                : IsIfClauseFunctionDeclaration(ifStatement.False, out var generatorFalseFunctionDeclaration)
""")
rep(VF, """        var trueCase = ifStatement.True is AstExpressionStatement { Expression: AstFunctionExpression trueFunctionDeclaration }
""", """        var trueCase = IsIfClauseFunctionDeclaration(ifStatement.True, out var trueFunctionDeclaration)
""")
rep(VF, """            var elseCase = ifStatement.False is AstExpressionStatement { Expression: AstFunctionExpression falseFunctionDeclaration }
""", """            var elseCase = IsIfClauseFunctionDeclaration(ifStatement.False, out var falseFunctionDeclaration)
""")
rep(VF, """            BExpression.TailCallTransparentTryFinally(result, PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }
}
""", """            BExpression.TailCallTransparentTryFinally(result, PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }

    // Row AB1 (commit 3e; answer 141a): whether an if clause is a function declaration is the model's answer
    // (Declaration.IsIfClauseFunction, kept for each clause's function by the offset of its node), so a parenthesised
    // function expression as a clause is an expression statement. The tree's own flag, which the parser bridge sets for a
    // FunctionDeclaration clause alone, is cross-checked: a clause the tree holds as a declaration that the model's set
    // does not hold throws, as a miss of the per-function facts map does.
    private bool IsIfClauseFunctionDeclaration(AstStatement clause, out AstFunctionExpression function)
    {
        if (clause is AstExpressionStatement { Expression: AstFunctionExpression candidate })
        {
            var isIfClauseFunction = ifClauseFunctionOffsets != null && ifClauseFunctionOffsets.Contains(candidate.Start.Span.Offset);
            if (candidate.IsStatement && !isIfClauseFunction)
                throw new System.InvalidOperationException("An if clause the tree holds as a function declaration is not one the semantic model calls an if clause's function: the if clauses' functions are keyed by the offset of the function's node.");

            if (isIfClauseFunction)
            {
                function = candidate;
                return true;
            }
        }

        function = null;
        return false;
    }
}
""")

# ---------------------------------------------------------------------------------------------------------------------
# test_phase3_architecture.py (answer 143a)
rep(PY, """        for guard in (
            "ParametersContainDirectEval",
            "BodyContainsDirectEval",
            "VisitFunctionExpression",
""", """        for guard in (
            "DirectEvalOrWithWithin",
            "VisitFunctionExpression",
""")

# ---------------------------------------------------------------------------------------------------------------------
os.mkdir('src')
for p in paths:
    assert count[p] > 0, ('unchanged', p)
    os.makedirs(os.path.join('src', os.path.dirname(p)), exist_ok=True)
    with open(os.path.join('src', p), 'xb') as f:
        f.write(text[p].encode('utf-8'))
for p in paths:
    print(count[p], p)
print('total', sum(count.values()))
