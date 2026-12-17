import hashlib, os, sys

# make_src_o3f.py <c3f folder>: o3f's source for the 5 declared paths of design-3f 3.0, from the o3e copies under
# read/o3e, written under src (open mode x). Each edit's old text is asserted found exactly the stated number of times
# and to hold no carriage return (the edited regions are LF lines; every other byte, BOM and CRLF lines included, is
# kept). New comment lines are asserted at most 120 columns. Prints one line per file: edits, sha256.
root = sys.argv[1]
C = "Broiler.JS/Broiler.JavaScript.Compiler/"

MF = C + "Syntax/FastCompiler.ModelFacts.cs"
FC = C + "FastCompiler.cs"
VD = C + "Statements/FastCompiler.VisitVariableDeclaration.cs"
VA = C + "Expressions/FastCompiler.VisitAssignmentExpression.cs"
VO = C + "Expressions/FastCompiler.VisitObjectLiteral.cs"

edits = {MF: [], FC: [], VD: [], VA: [], VO: []}


def edit(path, old, new, count=1):
    edits[path].append((old, new, count))


# ---- ModelFacts.cs ------------------------------------------------------------------------------------------------
edit(MF, """using Broiler.JavaScript.Ast.Misc;
""", """using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
""")

edit(MF, """    /// its <c>Function</c> scope declares a <c>var</c> named <c>arguments</c>, and whether it is an arrow.
    /// </summary>
    internal sealed class FunctionParameterFacts(""", """    /// its <c>Function</c> scope declares a <c>var</c> named <c>arguments</c>, and whether it is an arrow. From commit 3f
    /// (row NE1; answers 131a, 132a and 148a) it also holds its named-evaluation answer: the name the model passes it at
    /// its site, or null, and whether a computed key names it at run time.
    /// </summary>
    internal sealed class FunctionParameterFacts(""")

edit(MF, """        bool hasArgumentsBinding, bool argumentsNeeded, bool argumentsMapped, bool declaresVarArguments, bool isArrow)
""", """        bool hasArgumentsBinding, bool argumentsNeeded, bool argumentsMapped, bool declaresVarArguments, bool isArrow,
        string namedEvaluationName, bool namedEvaluationByKey)
""")

edit(MF, """        internal bool IsArrow { get; } = isArrow;
    }
""", """        internal bool IsArrow { get; } = isArrow;

        // Row NE1 (commit 3f; answers 131a, 132a and 148a): the model's NamedEvaluationName of the function's node, the
        // name its named evaluation passes it, and whether its NamedEvaluationKey is not null (a computed key's value
        // names it at run time), copied once; neither for a function no named evaluation reaches (a method, a getter, a
        // setter, a function with its own name, a function at no named-evaluation site).
        internal string NamedEvaluationName { get; } = namedEvaluationName;

        internal bool NamedEvaluationByKey { get; } = namedEvaluationByKey;
    }
""")

edit(MF, """    /// <c>Function</c> scope, which from commit 3d the one pass over the model's scopes (<see cref="MapScopeDeclarations"/>)
    /// keeps where it declares a name.
    /// </remarks>""", """    /// <c>Function</c> scope, which from commit 3d the one pass over the model's scopes (<see cref="MapScopeDeclarations"/>)
    /// keeps where it declares a name. From commit 3f (row NE1) the same pass copies each function's named-evaluation
    /// answer, two lookups per function.
    /// </remarks>""")

edit(MF, """            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
            // scope's `var arguments`, and the arrow kind.
            var functionFacts = new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames, environment.DirectEvalInParameters,
                environment.DirectEvalInBody, environment.DirectEvalOrWithWithin, resolutions.Holders.Contains(offset), alias.Kind, alias.Holder,
                facts.IsStrict, facts.HasSeparateVariableEnvironment, facts.IsAsync, facts.IsGenerator, separateVariableNames,
                environment.Arguments != null, environment.ArgumentsNeeded, environment.ArgumentsMapped,
                DeclaresVarArgumentsOf(functionScopes, offset), facts.Kind == Sem.FunctionKind.Arrow);
""", """            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
            // scope's `var arguments`, and the arrow kind. Row NE1 (commit 3f; answers 131a, 132a and 148a): the model's
            // named-evaluation answer for the function's node.
            var functionFacts = new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames, environment.DirectEvalInParameters,
                environment.DirectEvalInBody, environment.DirectEvalOrWithWithin, resolutions.Holders.Contains(offset), alias.Kind, alias.Holder,
                facts.IsStrict, facts.HasSeparateVariableEnvironment, facts.IsAsync, facts.IsGenerator, separateVariableNames,
                environment.Arguments != null, environment.ArgumentsNeeded, environment.ArgumentsMapped,
                DeclaresVarArgumentsOf(functionScopes, offset), facts.Kind == Sem.FunctionKind.Arrow,
                model.NamedEvaluationName(facts.Node), model.NamedEvaluationKey(facts.Node) != null);
""")

edit(MF, """    // Rows FF4, DE2 and FF2 (commit 3c; reading (t), answer 134a): the var and top-level function declarations of a
""", """    /// <summary>
    /// One class's named-evaluation answer (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a), copied
    /// once from the model: the name its named evaluation passes it (<see cref="Sem.SemanticModel.NamedEvaluationName"/>),
    /// or null, and whether a computed key's value names it at run time (<see cref="Sem.SemanticModel.NamedEvaluationKey"/>
    /// is not null). A function's answer is held in its <see cref="FunctionParameterFacts"/>.
    /// </summary>
    internal readonly record struct NamedEvaluationAnswer(string Name, bool ByKey);

    /// <summary>
    /// The class map of one compile (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a): each class's
    /// <see cref="NamedEvaluationAnswer"/>, read from the model once, beside the per-function facts map, which holds each
    /// function's. A class is no function of the model, so the map is made in one pass over
    /// <see cref="Sem.SemanticModel.Scopes"/>: the model makes one <c>ClassBody</c> scope per class, whose node is the
    /// <see cref="Lib.ClassNode"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Keyed by the class's end</b>, the offset after its node's last character: the bridge starts a class after its
    /// last decorator but ends it at the class node's end, so the end is the one offset both sides share.
    /// </para>
    /// <para>
    /// A second class at one end throws, as a class the map does not hold does in <see cref="ClassNamedEvaluationOf"/>:
    /// one class must never read another's answer.
    /// </para>
    /// </remarks>
    /// <param name="model">The compile's semantic model.</param>
    private static Dictionary<int, NamedEvaluationAnswer> MapClassNamedEvaluations(Sem.SemanticModel model)
    {
        var map = new Dictionary<int, NamedEvaluationAnswer>();
        foreach (var scope in model.Scopes)
        {
            if (scope.Kind != Sem.ScopeKind.ClassBody || scope.Node is not Lib.ClassNode @class)
                continue;

            var end = @class.Span.Offset + @class.Span.Length;
            var answer = new NamedEvaluationAnswer(model.NamedEvaluationName(@class), model.NamedEvaluationKey(@class) != null);
            if (!map.TryAdd(end, answer))
                throw new InvalidOperationException("Two classes at one end of the source: the class map is keyed by the end of the class's node.");
        }

        return map;
    }

    // Rows FF4, DE2 and FF2 (commit 3c; reading (t), answer 134a): the var and top-level function declarations of a
""")

edit(MF, """    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
    private FunctionParameterFacts FunctionFactsOf(AstFunctionExpression function)
""", """    /// <summary>
    /// The name the model's named evaluation passes <paramref name="expression"/> at its site (milestone SJL-15.5, commit
    /// 3f; row NE1; answers 131a, 132a and 148a): for an anonymous function expression, arrow or class, the model's name,
    /// read from the per-function facts map or the class map; null for every other node and where the model passes none
    /// (a function or class with its own name, a parenthesised or compound target, a method, a getter, a setter). The site
    /// that holds the expression asks; one lookup, no scan of the model.
    /// </summary>
    private string NamedEvaluationNameOf(AstExpression expression) => expression switch
    {
        AstFunctionExpression { IsStatement: false } function => FunctionFactsOf(function).NamedEvaluationName,
        AstClassExpression @class => ClassNamedEvaluationOf(@class).Name,
        _ => null,
    };

    /// <summary>
    /// Whether the model's named evaluation passes <paramref name="expression"/> a name at its site (commit 3f; row NE1;
    /// answers 131a, 132a and 148a), by a name the source fixes or by a computed key's run-time value
    /// (<paramref name="byKey"/>); false, with <paramref name="byKey"/> false, for every node the model passes none.
    /// </summary>
    private bool IsNamedEvaluation(AstExpression expression, out bool byKey)
    {
        switch (expression)
        {
            case AstFunctionExpression { IsStatement: false } function:
                var facts = FunctionFactsOf(function);
                byKey = facts.NamedEvaluationByKey;
                return byKey || facts.NamedEvaluationName != null;

            case AstClassExpression @class:
                var answer = ClassNamedEvaluationOf(@class);
                byKey = answer.ByKey;
                return byKey || answer.Name != null;

            default:
                byKey = false;
                return false;
        }
    }

    // Row NE1 (commit 3f): a class the map does not hold, or two classes at one end, throws, as FunctionFactsOf does: one
    // class must never read another's answer. The key is the end of the class's End token, the class node's end.
    private NamedEvaluationAnswer ClassNamedEvaluationOf(AstClassExpression @class)
    {
        var key = @class.End.Span.Offset + @class.End.Span.Length;
        if (classNamedEvaluations != null && classNamedEvaluations.TryGetValue(key, out var answer))
            return answer;

        throw new InvalidOperationException("No class of the semantic model at the end of this class: the class map is keyed by the end of the class's node.");
    }

    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
    private FunctionParameterFacts FunctionFactsOf(AstFunctionExpression function)
""")

# ---- FastCompiler.cs ----------------------------------------------------------------------------------------------
edit(FC, """    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;
""", """    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;

    // The class map (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a): each class's named-evaluation
    // answer, the name the model passes it and whether a computed key names it, by the end of the class's node, copied once
    // from the same semantic model; each function's answer is held in the per-function facts map above.
    private readonly Dictionary<int, NamedEvaluationAnswer> classNamedEvaluations;
""")

edit(FC, """        functionFactsByOffset = MapFunctionFacts(model, resolutions, functionScopes, out var programIsStrict);
""", """        functionFactsByOffset = MapFunctionFacts(model, resolutions, functionScopes, out var programIsStrict);
        // Row NE1 (commit 3f; answers 131a, 132a and 148a): each class's named-evaluation answer, from the same model in one
        // pass over its scopes; each function's is copied by the pass above.
        classNamedEvaluations = MapClassNamedEvaluations(model);
""")

# ---- VisitVariableDeclaration.cs ----------------------------------------------------------------------------------
edit(VD, """                        // NamedEvaluation: an anonymous class adopts the binding name
                        // during ClassDefinitionEvaluation (before static initializers
                        // run), so thread the name in via the hint consumed by CreateClass.
                        if (d.Init is AstClassExpression { Identifier: null })
                            anonymousClassNameHint = id.Name.Value;
""", """                        // Row NE1 (commit 3f; answers 131a, 132a and 148a): the name the model's named evaluation
                        // passes the initializer at this declarator, through its parentheses, or null where it passes
                        // none (a named function or class, a comma, any other expression). It is the source binding's
                        // name, also where the for-loop pass put a temporary in the declarator's place.
                        var namedEvaluationName = NamedEvaluationNameOf(d.Init);
                        // NamedEvaluation: an anonymous class adopts the binding name
                        // during ClassDefinitionEvaluation (before static initializers
                        // run), so thread the name in via the hint consumed by CreateClass.
                        if (d.Init is AstClassExpression && namedEvaluationName != null)
                            anonymousClassNameHint = namedEvaluationName;
""")

edit(VD, """                        if (!IsAnonymousFunctionDefinition(d.Init))
                            initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
""", """                        // Row NE1 (commit 3f; answers 131a and 148a): where the model passes no name, a pending
                        // name is cleared as before; where it passes one, the value is named with it explicitly, so
                        // that the name no longer depends on the store below inferring it (an eval code's root
                        // variable, a plain local, a with object's property and a for-loop temporary do not).
                        if (namedEvaluationName == null)
                            initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                        else
                            initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForFieldMethod, initExpr, BExpression.Constant(namedEvaluationName, typeof(string)));
""")

# ---- VisitAssignmentExpression.cs ---------------------------------------------------------------------------------
edit(VA, """            var shouldSuppressAnonymousFunctionName = left.WasParenthesized && IsAnonymousFunctionDefinition(right);
""", """            var shouldSuppressAnonymousFunctionName = left.WasParenthesized && IsAnonymousFunctionDefinition(right);
            // Row NE1 (commit 3f; answers 131a, 132a and 148a): the name the model's named evaluation passes the right side
            // of an `=` or a logical assignment to this identifier, through its parentheses; null for a compound operator, a
            // parenthesised target and a right side that is no anonymous definition. The flag above stays only as the
            // condition of the parenthesised logical target's clear.
            var namedEvaluationName = assignmentOperator is TokenTypes.Assign or TokenTypes.AssignBooleanAnd or TokenTypes.AssignBooleanOr or TokenTypes.AssignCoalesce
                ? NamedEvaluationNameOf(right)
                : null;
""")

edit(VA, """                return ShadowAssign(argumentsTarget, identifier, right, assignmentOperator, shouldSuppressAnonymousFunctionName);
""", """                return ShadowAssign(argumentsTarget, identifier, right, assignmentOperator, namedEvaluationName);
""")

edit(VA, """                return ShadowAssign(shadowVariable, identifier, right, assignmentOperator, shouldSuppressAnonymousFunctionName);
""", """                return ShadowAssign(shadowVariable, identifier, right, assignmentOperator, namedEvaluationName);
""")

edit(VA, """                if (assignmentOperator == TokenTypes.Assign && (!IsAnonymousFunctionDefinition(right) || shouldSuppressAnonymousFunctionName))
""", """                if (assignmentOperator == TokenTypes.Assign && namedEvaluationName == null)
""")

edit(VA, """                return AssignIdentifier(identifier, right, assignmentOperator);
""", """                return AssignIdentifier(identifier, right, assignmentOperator, namedEvaluationName);
""")

edit(VA, """                if (!IsAnonymousFunctionDefinition(right) || shouldSuppressAnonymousFunctionName)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else
                    // NamedEvaluation names the function from the target identifier here
""", """                if (namedEvaluationName == null)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else
                    // NamedEvaluation names the function with the model's name (row NE1) here
""")

edit(VA, """                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(identifier.Name.Value), BExpression.Constant(true));
                return JSVariableBuilder.Assign(variable.Variable, initExpr);
""", """                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
                return JSVariableBuilder.Assign(variable.Variable, initExpr);
""")

edit(VA, """                if (!IsAnonymousFunctionDefinition(right) || shouldSuppressAnonymousFunctionName)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else if (!IsDestructuringAssignmentExpression(right))
                    // NamedEvaluation from the target identifier (see the lexical branch above):
                    // a read-only binding such as a named function expression's own name rejects
                    // the write, so name the function here rather than via the assignment setter.
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(identifier.Name.Value), BExpression.Constant(true));
""", """                if (namedEvaluationName == null)
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(""), BExpression.Constant(false));
                else if (!IsDestructuringAssignmentExpression(right))
                    // NamedEvaluation with the model's name (row NE1; see the lexical branch above):
                    // a read-only binding such as a named function expression's own name rejects
                    // the write, so name the function here rather than via the assignment setter.
                    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
""")

edit(VA, """                return BinaryOperation.Assign(variable.Expression, suppressedRight, assignmentOperator);
            }

            // `x op= v` on a numeric local: the store targets the raw double.
""", """                return BinaryOperation.Assign(variable.Expression, suppressedRight, assignmentOperator);
            }

            // Row NE1 (commit 3f; answers 131a and 148a): a logical assignment to an unparenthesised name passes the model's
            // name to an anonymous right side, named explicitly as part of evaluating it (which runs only when the
            // assignment is performed), in the parenthesised arm's form, so that a store that infers no name (an eval code's
            // root variable, a plain local or parameter) still names it. A numeric local holds only numbers, so no
            // definition reaches the numeric arm below.
            if (namedEvaluationName != null)
            {
                var namedRight = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                    Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
                if (variable.SpeculativeNumericFlag != null)
                    return ThroughSpeculativeSlot(variable,
                        slot => BinaryOperation.Assign(slot, namedRight, assignmentOperator));

                return BinaryOperation.Assign(variable.Expression, namedRight, assignmentOperator);
            }

            // `x op= v` on a numeric local: the store targets the raw double.
""")

edit(VA, """    // cannot be used as an ordinary assignable expression.
    private BExpression ShadowAssign(FastFunctionScope.VariableScope shadow, AstIdentifier identifier, AstExpression right, TokenTypes assignmentOperator, bool suppressAnonymousFunctionName)
""", """    // cannot be used as an ordinary assignable expression. Row NE1 (commit 3f; answers 131a and 148a): namedEvaluationName
    // is the name the model's named evaluation passes the right side, or null; no clear is added for a parenthesised
    // target of a logical operator here.
    private BExpression ShadowAssign(FastFunctionScope.VariableScope shadow, AstIdentifier identifier, AstExpression right, TokenTypes assignmentOperator, string namedEvaluationName)
""")

edit(VA, """            if (!IsAnonymousFunctionDefinition(right) || suppressAnonymousFunctionName)
                initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(identifier.Name.Value), BExpression.Constant(false));
""", """            if (namedEvaluationName == null)
                initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(identifier.Name.Value), BExpression.Constant(false));
            else
                // Row NE1 (commit 3f): named explicitly, so that the name does not depend on the forwarded write's store.
                initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
""")

edit(VA, """                var logical = BExpression.Block(
                    new Sequence<BParameterExpression> { referenceTemp.Variable, currentTemp.Variable },
                    captureReference,
                    BExpression.Assign(currentTemp.Expression, current),
                    BExpression.Condition(
                        condition,
                        EvalShadowBuilder.SetCaptured(target, referenceTemp.Expression, Visit(right)),
""", """                // Row NE1 (commit 3f): the right side named explicitly where the model passes a name.
                var logical = BExpression.Block(
                    new Sequence<BParameterExpression> { referenceTemp.Variable, currentTemp.Variable },
                    captureReference,
                    BExpression.Assign(currentTemp.Expression, current),
                    BExpression.Condition(
                        condition,
                        EvalShadowBuilder.SetCaptured(target, referenceTemp.Expression, namedEvaluationName == null
                            ? Visit(right)
                            : BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                                Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true))),
""")

edit(VA, """    private BExpression AssignIdentifier(AstIdentifier identifier, AstExpression right, TokenTypes assignmentOperator)
    {
""", """    // Row NE1 (commit 3f; answers 131a and 148a): namedEvaluationName is the name the model's named evaluation passes the
    // right side, which the caller gives for `=` and the logical operators only, or null.
    private BExpression AssignIdentifier(AstIdentifier identifier, AstExpression right, TokenTypes assignmentOperator, string namedEvaluationName)
    {
""")

edit(VA, """            // non-parenthesized anonymous RHS to this overload.
            if (IsAnonymousFunctionDefinition(right))
                value = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                    value, BExpression.Constant(identifier.Name.Value), BExpression.Constant(true));
""", """            // non-parenthesized anonymous RHS to this overload, with the model's name (row NE1).
            if (namedEvaluationName != null)
                value = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                    value, BExpression.Constant(namedEvaluationName), BExpression.Constant(true));
""")

edit(VA, """        var key = KeyOfName(identifier.Name);
        using var withObjectTemp = scope.Top.GetTempVariable(typeof(JSObject));
        using var valueTemp = scope.Top.GetTempVariable(typeof(JSValue));
""", """        // Row NE1 (commit 3f; answers 131a and 148a): a logical assignment's right side, named explicitly where the model
        // passes a name, in each of the two paths below.
        BExpression NamedRight() => namedEvaluationName == null
            ? Visit(right)
            : BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod,
                Visit(right), BExpression.Constant(namedEvaluationName), BExpression.Constant(true));

        var key = KeyOfName(identifier.Name);
        using var withObjectTemp = scope.Top.GetTempVariable(typeof(JSObject));
        using var valueTemp = scope.Top.GetTempVariable(typeof(JSValue));
""")

edit(VA, """            BinaryOperation.Assign(valueTemp.Expression, Visit(right), assignmentOperator),
""", """            BinaryOperation.Assign(valueTemp.Expression, NamedRight(), assignmentOperator),
""", count=2)

# ---- VisitObjectLiteral.cs ----------------------------------------------------------------------------------------
edit(VO, """    private BExpression ApplyFieldFunctionName(AstClassProperty property, BExpression nameExpr, BExpression value)
    {
        if (!IsAnonymousFunctionDefinition(property.Init))
            return value;

        if (property.Computed)
            return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, value, nameExpr);
""", """    // Row NE1 (commit 3f; answers 131a, 132a and 148a): whether a name is passed, and whether the key's run-time value is
    // it, are the model's answers for the initializer; a literal or private key's name string stays the compiler's own.
    private BExpression ApplyFieldFunctionName(AstClassProperty property, BExpression nameExpr, BExpression value)
    {
        if (!IsNamedEvaluation(property.Init, out var byKey))
            return value;

        if (byKey)
            return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, value, nameExpr);
""")

edit(VO, """        if (keyIsLiteral || !IsAnonymousFunctionDefinition(p.Init))
            return keyExp;
""", """        // Row NE1 (commit 3f; answers 131a and 148a): for a data entry, whether the key's value names the entry's value is
        // the model's answer; a method, a constructor, a getter and a setter keep the shape test (DefineMethod names them,
        // which is no named evaluation).
        if (keyIsLiteral || !(p.Kind == AstPropertyKind.Data
                ? IsNamedEvaluation(p.Init, out var byKey) && byKey
                : IsAnonymousFunctionDefinition(p.Init)))
            return keyExp;
""")

edit(VO, """                    if (p.Kind is AstPropertyKind.Data or AstPropertyKind.Method or AstPropertyKind.Constructor
                        && IsAnonymousFunctionDefinition(p.Init))
""", """                    // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method and a
                    // constructor keep the shape test.
                    if ((p.Kind == AstPropertyKind.Data && IsNamedEvaluation(p.Init, out _))
                        || (p.Kind is AstPropertyKind.Method or AstPropertyKind.Constructor && IsAnonymousFunctionDefinition(p.Init)))
""", count=2)

edit(VO, """                if (p.Kind is AstPropertyKind.Data or AstPropertyKind.Method or AstPropertyKind.Constructor
                    && IsAnonymousFunctionDefinition(p.Init))
""", """                // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method and a
                // constructor keep the shape test.
                if ((p.Kind == AstPropertyKind.Data && IsNamedEvaluation(p.Init, out _))
                    || (p.Kind is AstPropertyKind.Method or AstPropertyKind.Constructor && IsAnonymousFunctionDefinition(p.Init)))
""")

edit(VO, """            if (p.Kind is AstPropertyKind.Data or AstPropertyKind.Method or AstPropertyKind.Constructor
                && IsAnonymousFunctionDefinition(p.Init))
""", """            // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method and a
            // constructor keep the shape test.
            if ((p.Kind == AstPropertyKind.Data && IsNamedEvaluation(p.Init, out _))
                || (p.Kind is AstPropertyKind.Method or AstPropertyKind.Constructor && IsAnonymousFunctionDefinition(p.Init)))
""")

# ---- comment wrapping -----------------------------------------------------------------------------------------------
import re

TAG = re.compile(r"^\s*///\s*</?[a-z]+>\s*$")
PREFIX = re.compile(r"^(\s*///? )")


def rewrap(old, new, width=120):
    # A run of consecutive new comment lines (not lines of the old text) with one prefix, no bare XML tag line among
    # them, is re-filled to the width when one of its lines is longer; the words and their order are kept.
    old_lines = set(old.split("\n"))
    lines = new.split("\n")
    result, i = [], 0
    while i < len(lines):
        m = PREFIX.match(lines[i])
        if not m or lines[i] in old_lines or TAG.match(lines[i]):
            result.append(lines[i]); i += 1; continue
        prefix, j = m.group(1), i
        while j < len(lines) and lines[j].startswith(prefix) and PREFIX.match(lines[j]).group(1) == prefix \
                and lines[j] not in old_lines and not TAG.match(lines[j]):
            j += 1
        run = lines[i:j]
        if max(len(l) for l in run) > width:
            # an XML doc tag's name and its attribute stay on one line
            joined = " ".join(l[len(prefix):] for l in run)
            joined = joined.replace("<see cref=", "<see\x00cref=").replace("<paramref name=", "<paramref\x00name=")
            words = [w.replace("\x00", " ") for w in joined.split()]
            cur = prefix
            for w in words:
                if cur != prefix and len(cur) + 1 + len(w) > width:
                    result.append(cur); cur = prefix + w
                else:
                    cur = cur + w if cur == prefix else cur + " " + w
            result.append(cur)
        else:
            result.extend(run)
        i = j
    return "\n".join(result)


for _p in edits:
    edits[_p] = [(o, rewrap(o, n), c) for (o, n, c) in edits[_p]]

# ---- apply ----------------------------------------------------------------------------------------------------------
paths = [p for p in open(os.path.join(root, "paths.txt")).read().split("\n") if p]
assert sorted(paths) == sorted(edits), paths
for p in paths:
    if os.path.exists(os.path.join(root, "src", p)):
        sys.exit("src exists: " + p)
out = {}
long_lines = []
for p in paths:
    text = open(os.path.join(root, "read/o3e", p), "rb").read().decode("utf-8")
    n = 0
    for old, new, count in edits[p]:
        assert "\r" not in old and "\r" not in new, (p, old[:60])
        found = text.count(old)
        assert found == count, (p, found, count, old[:80])
        # every new comment line at most 120 columns
        for line in new.split("\n"):
            if line.strip().startswith(("//", "///")) and line not in old.split("\n") and len(line) > 120:
                long_lines.append((p.split("/")[-1], len(line), line.strip()[:60]))
        text = text.replace(old, new)
        n += count
    out[p] = (text.encode("utf-8"), n)
for item in long_lines:
    print("LONG", *item)
assert not long_lines, len(long_lines)
for p in paths:
    dst = os.path.join(root, "src", p)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    with open(dst, "xb") as f:
        f.write(out[p][0])
    print(p, "edits", out[p][1], hashlib.sha256(out[p][0]).hexdigest())
