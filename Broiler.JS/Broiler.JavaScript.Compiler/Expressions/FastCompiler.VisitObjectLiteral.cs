using System;
using System.Reflection;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static int tempHomeId;

    private static readonly MethodInfo PrepareAnonymousFunctionNameForPropertyUIntMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForProperty), [typeof(JSValue), typeof(uint)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForProperty(JSValue, uint) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForPropertyKeyStringMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForProperty), [typeof(JSValue), typeof(KeyString)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForProperty(JSValue, KeyString) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForPropertyJSValueMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForProperty), [typeof(JSValue), typeof(JSValue)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForProperty(JSValue, JSValue) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForGetterMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForGetter), [typeof(JSValue), typeof(JSValue)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForGetter(JSValue, JSValue) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForSetterMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForSetter), [typeof(JSValue), typeof(JSValue)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForSetter(JSValue, JSValue) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForGetterUIntMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForGetter), [typeof(JSValue), typeof(uint)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForGetter(JSValue, uint) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForSetterUIntMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForSetter), [typeof(JSValue), typeof(uint)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForSetter(JSValue, uint) not found");
    private static readonly MethodInfo PrepareAnonymousFunctionNameForFieldMethod = typeof(JSVariable)
        .GetMethod(nameof(JSVariable.PrepareAnonymousFunctionNameForField), [typeof(JSValue), typeof(string)])
        ?? throw new InvalidOperationException("JSVariable.PrepareAnonymousFunctionNameForField(JSValue, string) not found");
    private static readonly MethodInfo ToPropertyKeyValueMethod = typeof(JSValue)
        .GetMethod(nameof(JSValue.ToPropertyKeyValue), [typeof(JSValue)])
        ?? throw new InvalidOperationException("JSValue.ToPropertyKeyValue(JSValue) not found");

    // A computed PropertyName must be evaluated — including its ToPropertyKey
    // ToPrimitive/ToString side effects — before the property value expression
    // (PropertyDefinitionEvaluation evaluates PropertyName before the
    // AssignmentExpression). The runtime Add* call would otherwise defer the
    // ToPropertyKey until after the value was read, so perform it eagerly here.
    private static BExpression ToPropertyKeyValueExpr(BExpression keyExp)
        => BExpression.Call(null, ToPropertyKeyValueMethod, keyExp);

    // ClassFieldDefinitionEvaluation: if a field initializer is an anonymous
    // function definition, NamedEvaluation names it after the field. Computed keys
    // resolve the name from the runtime key value; everything else uses the
    // compile-time field name (which already carries the "#" for a private field).
    // Row NE1 (commit 3f; answers 131a, 132a and 148a): whether a name is passed, and whether the key's run-time value
    // is it, are the model's answers for the initializer; a literal or private key's name string stays the compiler's
    // own.
    private BExpression VisitFieldInitializer(in ElementUse element, BExpression nameExpr)
    {
        // Row NE1 (commit 6f): a class named by a computed key takes the name as it is created (CreateClass).
        if (IsClassNamedByKey(element.Value))
            anonymousClassNameKey = nameExpr;

        return ApplyFieldFunctionName(element, nameExpr, Visit(element.Value));
    }

    // For an entry whose value is a class its computed key names: a temporary the class reads its name from, which the key is
    // stored in when it is evaluated, before the value; null for any other entry and for a constant index, which is read as it is.
    private FastFunctionScope.VariableScope TakeClassNameKey(in EntryUse entry)
    {
        if (entry.Kind != AstPropertyKind.Data || !entry.Computed || !IsClassNamedByKey(entry.Value))
            return null;

        if (entry.Key.IsUInt)
        {
            anonymousClassNameKey = BExpression.Constant(entry.Key.UInt);
            return null;
        }

        var key = scope.Top.GetTempVariable(typeof(JSValue));
        anonymousClassNameKey = key.Variable;
        return key;
    }

    // Whether an expression is an anonymous class that a computed key's value names.
    private bool IsClassNamedByKey(Lib.Expression expression)
        => WithoutParentheses(expression) is Lib.ClassExpression @class && ClassNamedEvaluationOf(@class.Class).ByKey;

    // Names a function or a class that has no name yet by a property key's value: an index, a run-time value or a constant key.
    private static BExpression NameByKey(BExpression value, BExpression key)
    {
        if (key.Type == typeof(uint))
            return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyUIntMethod, value, key);

        if (key.Type.IsJSValueType())
            return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, value, key);

        return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyKeyStringMethod, value, key);
    }

    private BExpression ApplyFieldFunctionName(in ElementUse element, BExpression nameExpr, BExpression value)
    {
        if (!IsNamedEvaluation(element.Value, out var byKey))
            return value;

        if (byKey)
            return BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, value, nameExpr);

        var fieldName = element.Key.FunctionName();
        if (fieldName == null)
            return value;

        return BExpression.Call(null, PrepareAnonymousFunctionNameForFieldMethod, value, BExpression.Constant(fieldName, typeof(string)));
    }

    // A computed PropertyName whose value is an anonymous function/accessor is used
    // both as the property key and for NamedEvaluation of the value. Returning the
    // same key node for both emits it twice, so it is evaluated twice — a spec
    // violation (PropertyName must be evaluated once) that, inside a generator, also
    // suspends a `yield` key twice so the property is never added. When that double
    // use applies (and the key is not a literal constant, which is side-effect free),
    // rewrite the in-place key (`keyExp`) so it evaluates once into a temp and returns
    // it, and hand back a side-effect-free read of that temp for the name. The temp is
    // assigned by the key argument (evaluated first by the Add* call) before the value
    // argument reads it.
    private BExpression SpillComputedPropertyKey(ref BExpression keyExp, bool keyIsLiteral, in EntryUse entry, FastFunctionScope.VariableScope classKey)
    {
        // Row NE1 (commit 6f): a class named by the key read the temp as it was compiled, before the key was.
        if (classKey != null)
        {
            keyExp = BExpression.Block(BExpression.Assign(classKey.Variable, keyExp), classKey.Variable);
            classKey.Dispose();
            return classKey.Variable;
        }

        // Row NE1 (commit 3f; answers 131a and 148a): for a data entry, whether the key's value names the entry's value
        // is the model's answer; a method, a getter and a setter have it always (DefineMethod names
        // them, which is no named evaluation).
        if (keyIsLiteral || (entry.Kind == AstPropertyKind.Data && !(IsNamedEvaluation(entry.Value, out var byKey) && byKey)))
            return keyExp;

        var keyTemp = scope.Top.GetTempVariable(typeof(JSValue));
        var keyForName = keyTemp.Variable;
        keyExp = BExpression.Block(BExpression.Assign(keyTemp.Variable, keyExp), keyTemp.Variable);
        // An accessor's value reads this temp for its NamedEvaluation ("get "/"set " name),
        // so the temp must outlive the key assignment. Releasing it back to the pool lets a
        // sibling computed accessor reuse the same slot; across a `yield` key in a generator
        // the two accessors' keys then interleave on one slot and the earlier accessor is
        // lost (test262 .../object/accessor-name-computed-yield-expr). A data key consumes
        // its temp inline in the Add call, so it can still be pooled.
        if (entry.Kind is not (AstPropertyKind.Get or AstPropertyKind.Set))
            keyTemp.Dispose();
        return keyForName;
    }

    private BExpression ObjectLiteral(EntryUse[] entries, bool usesSuper)
    {
        // NamedEvaluation for a computed-key accessor: name the function "get "/"set "
        // followed by the property key (the function is created anonymous because the key
        // is not known at compile time).
        static BExpression PrepareAnonymousAccessorName(BExpression value, BExpression key, bool isGetter)
        {
            if (key.Type == typeof(uint))
                return BExpression.Call(null, isGetter ? PrepareAnonymousFunctionNameForGetterUIntMethod : PrepareAnonymousFunctionNameForSetterUIntMethod, value, key);

            return BExpression.Call(null, isGetter ? PrepareAnonymousFunctionNameForGetterMethod : PrepareAnonymousFunctionNameForSetterMethod, value, key);
        }

        bool hasProtoSetter = false;
        foreach (var protoEntry in entries)
        {
            if (protoEntry.IsProtoSetter)
            {
                hasProtoSetter = true;
                break;
            }
        }

        // Object literal methods/accessors that reference super need a home object,
        // so build the object into a temp and resolve super against its prototype (usesSuper).
        if (!hasProtoSetter && !usesSuper)
        {
            var elements = new Sequence<BElementInit>();

            foreach (var entry in entries)
            {
                if (entry.IsSpread)
                {
                    elements.Add(new BElementInit(JSObjectBuilder._FastAddRange, Visit(entry.Value)));
                    continue;
                }

                BExpression key = null;
                BExpression value = null;

                var classKey = TakeClassNameKey(entry);
                value = entry.Kind switch
                {
                    AstPropertyKind.Get =>
                        CreateFunction(entry.Function, inferredFunctionName: entry.Key.FunctionName("get"), createPrototype: false),
                    AstPropertyKind.Set =>
                        CreateFunction(entry.Function, inferredFunctionName: entry.Key.FunctionName("set"), createPrototype: false),
                    AstPropertyKind.Method =>
                        CreateFunction(entry.Function, createPrototype: false),
                    _ => entry.Shorthand is { } name ? VisitIdentifier(name, true) : VisitExpression(entry.Value)
                };

                if (entry.Computed)
                {
                    // there is a possibility of numeric index
                    var keyIsLiteral = entry.Key.IsUInt;
                    var num = entry.Key.UInt;
                    var keyExp = keyIsLiteral ? BExpression.Constant(num) : Visit(entry.Key.Node);

                    // Evaluate ToPropertyKey eagerly so a computed key's ToString/valueOf
                    // runs before the value expression (PropertyDefinitionEvaluation order).
                    if (!keyIsLiteral)
                        keyExp = ToPropertyKeyValueExpr(keyExp);

                    // When the value is an anonymous function/accessor, the computed
                    // PropertyName is consumed twice: as the property key and for
                    // NamedEvaluation of the value. Emitting the same key expression
                    // node twice evaluates it twice — a spec violation that, in a
                    // generator, suspends a `yield` key twice so the property is never
                    // added. Spill it into a temp so the key is evaluated once (in the
                    // add) and the name reads the stored value.
                    var keyForName = SpillComputedPropertyKey(ref keyExp, keyIsLiteral, entry, classKey);

                    // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method
                    // always.
                    if ((entry.Kind == AstPropertyKind.Data && IsNamedEvaluation(entry.Value, out _))
                        || (entry.Kind is AstPropertyKind.Method))
                    {
                        value = NameByKey(value, keyForName);
                    }

                    if (entry.Kind == AstPropertyKind.Get)
                    {
                        value = PrepareAnonymousAccessorName(value, keyForName, isGetter: true);
                        elements.Add(JSObjectBuilder.AddGetter(keyExp, value));
                        continue;
                    }

                    if (entry.Kind == AstPropertyKind.Set)
                    {
                        value = PrepareAnonymousAccessorName(value, keyForName, isGetter: false);
                        elements.Add(JSObjectBuilder.AddSetter(keyExp, value));
                        continue;
                    }

                    elements.Add(JSObjectBuilder.AddValue(keyExp, value));
                    continue;
                }

                key = PropertyKey(entry.Key);

                    // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method
                    // always.
                    if ((entry.Kind == AstPropertyKind.Data && IsNamedEvaluation(entry.Value, out _))
                        || (entry.Kind is AstPropertyKind.Method))
                    {
                        value = NameByKey(value, key);
                    }

                    switch (entry.Kind)
                    {
                        case AstPropertyKind.Get:
                            elements.Add(JSObjectBuilder.AddGetter(key, value));
                        break;

                    case AstPropertyKind.Set:
                        elements.Add(JSObjectBuilder.AddSetter(key, value));
                        break;

                    default:
                        elements.Add(JSObjectBuilder.AddValue(key, value));
                        break;
                }
            }

            if (elements.Any())
            {
                var r = JSObjectBuilder.New(elements);
                return r;
            }

            return JSObjectBuilder.New();
        }

        using var temp = scope.Top.GetTempVariable(typeof(JSObject));

        // Methods/accessors that reference super capture the home object as a
        // closure. The pooled temp above is also declared at the function level
        // (VariableParameters), and a doubly-declared variable cannot be captured
        // reliably, leaving super null at call time. Mirror the class compiler and
        // capture a dedicated, block-local home-object variable instead.
        var homeObjectVar = usesSuper ? BExpression.Parameter(typeof(JSObject), "#home" + tempHomeId++) : null;

        var statements = new Sequence<BExpression>
        {
            BExpression.Assign(temp.Variable, JSObjectBuilder.New())
        };

        if (usesSuper)
            statements.Add(BExpression.Assign(homeObjectVar, temp.Variable));

        foreach (var entry in entries)
        {
            if (entry.IsSpread)
            {
                statements.Add(JSObjectBuilder.AddRange(temp.Variable, Visit(entry.Value)));
                continue;
            }

            // Home object prototype for super.x inside this object's methods/accessors.
            BExpression MethodSuper() => usesSuper ? JSValueBuilder.SuperPrototypeOf(homeObjectVar) : null;

            BExpression key = null;
            var classKey = TakeClassNameKey(entry);
            BExpression value = entry.Kind switch
            {
                AstPropertyKind.Get =>
                    CreateFunction(entry.Function, super: MethodSuper(), inferredFunctionName: entry.Key.FunctionName("get"), createPrototype: false),
                AstPropertyKind.Set =>
                    CreateFunction(entry.Function, super: MethodSuper(), inferredFunctionName: entry.Key.FunctionName("set"), createPrototype: false),
                AstPropertyKind.Method =>
                    CreateFunction(entry.Function, super: MethodSuper(), createPrototype: false),
                _ => entry.Shorthand is { } name ? VisitIdentifier(name, true) : VisitExpression(entry.Value)
            };

            if (entry.Computed)
            {
                var keyIsLiteral = entry.Key.IsUInt;
                var num = entry.Key.UInt;
                var keyExp = keyIsLiteral ? BExpression.Constant(num) : Visit(entry.Key.Node);

                // Evaluate ToPropertyKey eagerly so a computed key's ToString/valueOf
                // runs before the value expression (PropertyDefinitionEvaluation order).
                if (!keyIsLiteral)
                    keyExp = ToPropertyKeyValueExpr(keyExp);

                // See the fast path above: spill the computed PropertyName so it is
                // evaluated exactly once when it is also used for NamedEvaluation.
                var keyForName = SpillComputedPropertyKey(ref keyExp, keyIsLiteral, entry, classKey);

                // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method
                // always.
                if ((entry.Kind == AstPropertyKind.Data && IsNamedEvaluation(entry.Value, out _))
                    || (entry.Kind is AstPropertyKind.Method))
                {
                    value = NameByKey(value, keyForName);
                }

                if (entry.Kind == AstPropertyKind.Get)
                {
                    value = PrepareAnonymousAccessorName(value, keyForName, isGetter: true);
                    statements.Add(JSObjectBuilder.AddGetter(temp.Variable, keyExp, value));
                    continue;
                }

                if (entry.Kind == AstPropertyKind.Set)
                {
                    value = PrepareAnonymousAccessorName(value, keyForName, isGetter: false);
                    statements.Add(JSObjectBuilder.AddSetter(temp.Variable, keyExp, value));
                    continue;
                }

                statements.Add(JSObjectBuilder.AddValue(temp.Variable, keyExp, value));
                continue;
            }

            key = PropertyKey(entry.Key);

            if (entry.IsProtoSetter)
            {
                // B.3.1: `__proto__: value` mutates [[Prototype]] directly, NOT via a property
                // assignment (which a preceding/following own "__proto__" data property would shadow).
                statements.Add(JSObjectBuilder.SetPrototype(temp.Variable, value));
                continue;
            }

            // Row NE1 (commit 3f): a data entry is named where the model passes a name; a method
            // always.
            if ((entry.Kind == AstPropertyKind.Data && IsNamedEvaluation(entry.Value, out _))
                || (entry.Kind is AstPropertyKind.Method))
            {
                value = NameByKey(value, key);
            }

            switch (entry.Kind)
            {
                case AstPropertyKind.Get:
                    statements.Add(JSObjectBuilder.AddGetter(temp.Variable, key, value));
                    break;

                case AstPropertyKind.Set:
                    statements.Add(JSObjectBuilder.AddSetter(temp.Variable, key, value));
                    break;

                default:
                    statements.Add(JSObjectBuilder.AddValue(temp.Variable, key, value));
                    break;
            }
        }

        statements.Add(temp.Variable);
        var blockVariables = new Sequence<BParameterExpression> { temp.Variable };
        if (usesSuper)
            blockVariables.Add(homeObjectVar);
        return BExpression.Block(blockVariables, statements);
    }
}
