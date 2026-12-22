using System;
using System.Collections.Generic;
using Broiler.ECMAScript;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using System.Globalization;
using System.Reflection;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Whether the fields are given nothing but primitive literals, or no value at all. Storing those in the object a class
    // without a superclass has just created runs no code that could tell whether the initializers have a frame, and a frame is
    // a good part of what constructing such an object costs. (A superclass can hand back a Proxy, whose traps can tell.)
    private bool InitializersRunNoCode(IFastEnumerable<AstClassProperty> fields)
    {
        var en = fields.GetFastEnumerator();
        while (en.MoveNext(out var field))
        {
            var element = ElementUseOf(field);
            if (element.Value != null && !IsPrimitiveLiteral(element))
                return false;
        }

        return true;
    }

    private static bool IsPrimitiveLiteral(in ElementUse field)
    {
        if (field.Shared is Lib.FieldDefinition { Value: { } value })
        {
            return WithoutParentheses(value) is Lib.StringLiteral or Lib.BooleanLiteral or Lib.NullLiteral
                || (WithoutParentheses(value) is Lib.NumericLiteral number && (number.Flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0);
        }

        return field.Value is AstLiteral { TokenType: TokenTypes.Number or TokenTypes.String or TokenTypes.BigInt
            or TokenTypes.True or TokenTypes.False or TokenTypes.Null };
    }

    // Builds the property-key expression for a BigInt literal property name. The key
    // is the value's canonical decimal string, BigInt::toString (the shared library's
    // BigIntText, SJL-4.5); a value that is an array index is emitted as an integer key,
    // mirroring the numeric-literal path (so `4294967295n` and `4294967295` resolve to the same slot).
    private BExpression BigIntPropertyKey(string literalText)
    {
        var value = BigIntLiteralValue(literalText);
        // 4294967295 (uint.MaxValue) is not an array index — it names the string property
        // "4294967295" — so exclude it from the integer-key fast path (see PropertyKey).
        if (value >= 0 && value < uint.MaxValue)
            return BExpression.Constant((uint)value);

        return KeyOfName(BigIntText.ToString(value, 10, null));
    }

    // A BigInt literal property name uses the canonical value of its numeric part
    // (`0n` → 0, `0x10n` → 16); the `n` suffix only marks the literal as a BigInt. The value is
    // the shared library's (SJL-3.5), of a literal the scanner has already checked; Broiler.JS sets
    // no width on a BigInt literal beyond the source's own length.
    private static System.Numerics.BigInteger BigIntLiteralValue(string literalText)
    {
        NumericLiterals.Evaluate(literalText, strict: false, new LengthLimit(long.MaxValue), out var literal, out _);
        return literal.BigInt;
    }

    private static readonly MethodInfo ValidateClassStaticPropertyNameKeyStringMethod = typeof(JSClassStaticPropertyValidator)
        .PublicMethod(nameof(JSClassStaticPropertyValidator.Validate), KeyStringsBuilder.RefType)
        ?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(KeyString) not found");
    private static readonly MethodInfo ValidateClassStaticPropertyNameJSValueMethod = typeof(JSClassStaticPropertyValidator)
        .PublicMethod(nameof(JSClassStaticPropertyValidator.Validate), typeof(JSValue))
        ?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(JSValue) not found");


    // Wrap a (value-discarding) statement so it executes inside a runtime strict-mode
    // scope. Used for a computed ClassElementName assignment: class code is strict, so
    // the key expression's member stores etc. must observe the live runtime strict flag.
    private static BExpression WrapStatementInStrictMode(BExpression statement)
    {
        var strictScope = BExpression.Parameter(typeof(IDisposable), "#strictScope");
        return BExpression.Block(
            new Sequence<BParameterExpression> { strictScope },
            BExpression.Assign(strictScope, BExpression.Call(null, EnterStrictModeDisposableMethod, BExpression.Constant(true))),
            BExpression.TryFinally(statement, BExpression.Call(strictScope, DisposeMethod)));
    }

    // Whether a computed ClassElementName expression contains a store whose throw-on-
    // failure is gated by the LIVE runtime strict flag — an assignment, an update
    // (`++`/`--`) or a `delete`. These are compiled with the surrounding (sloppy)
    // context's store IL, so only a runtime strict-mode scope around the key evaluation
    // makes them throw as the spec requires for a strict class body (#867). A store-free
    // key needs no such scope; emitting one anyway is not just wasted work — its
    // try/finally yields invalid IL when the class expression is evaluated in value
    // position (a call argument, a for-init), because the evaluation stack is non-empty
    // on entry to the try region (#912). Descends into nested functions/classes so an
    // IIFE store in the key (also sloppy-compiled, also runtime-gated) keeps the scope.
    // Row SC1 (commit 6d): both facts of a key of the library's tree are read there, `await` and `yield` in a class's
    // superclass and own computed keys among them.
    private static (bool MaySuspend, bool Stores) ScanComputedKey(in ElementUse element)
    {
        var key = element.Shared switch
        {
            Lib.MethodDefinition method => method.Key,
            Lib.FieldDefinition field => field.Key,
            _ => null,
        };

        if (key == null)
            return (AwaitYieldParameterDetector.Contains(element.Key.Node), ComputedKeyContainsStore(element.Key.Node));

        var suspension = new SuspensionScan();
        suspension.Visit(key);
        var store = new StoreScan();
        store.Visit(key);
        if (SharedJoin.IsChecking
            && ((!suspension.Found && AwaitYieldParameterDetector.Contains(element.Key.Node)) || (!store.Found && ComputedKeyContainsStore(element.Key.Node))))
        {
            throw new InvalidOperationException("The scan of the shared tree misses a store or a suspension of the computed key at " + key.Span.Offset + ".");
        }

        return (suspension.Found, store.Found);
    }

    private static bool ComputedKeyContainsStore(AstNode key)
    {
        if (key == null)
            return false;

        var detector = new ComputedKeyStoreDetector();
        detector.Visit(key);
        return detector.Found;
    }

    private sealed class ComputedKeyStoreDetector : Broiler.JavaScript.Ast.AstReduce
    {
        public bool Found { get; private set; }

        protected override AstNode VisitBinaryExpression(AstBinaryExpression binaryExpression)
        {
            if (binaryExpression.Operator.IsAssignmentOperator())
            {
                Found = true;
                return binaryExpression;
            }

            return base.VisitBinaryExpression(binaryExpression);
        }

        protected override AstNode VisitUnaryExpression(AstUnaryExpression unaryExpression)
        {
            if (unaryExpression.Operator is UnaryOperator.Increment
                or UnaryOperator.Decrement or UnaryOperator.@delete)
            {
                Found = true;
                return unaryExpression;
            }

            return base.VisitUnaryExpression(unaryExpression);
        }
    }

    private BExpression GetClassElementName(in ElementUse element)
    {
        // A `#x` element's name is a private name; a public `"#x"` element's is a string.
        var name = element.Computed ? Visit(element.Key.Node) : PropertyKey(element.Key);
        return element.Computed && name.Type.IsJSValueType()
            ? BExpression.Call(null, NormalizePropertyKeyMethod, name)
            : name;
    }

    // The accessor's own name, used to label the synthesized getter/setter functions
    // ("get x" / "set x"). Null for a computed / non-identifier name (the function name
    // is then a generic "get"/"set", which is not observable to the auto-accessor tests).
    private static string AutoAccessorNameLabel(in ElementUse element) => element.Key.Kind switch
    {
        EntryKeyKind.Name => element.Key.Name.Value,
        EntryKeyKind.Private => element.Key.Name.Value[1..],
        _ => null,
    };

    // Diagnostic text for the minted private backing-field key (it already carries the
    // leading '#' that MintPrivateName expects); uniqueness comes from the mint counter.
    private static string AutoAccessorBackingLabel(in ElementUse element)
        => "#" + (AutoAccessorNameLabel(element) ?? "accessor");

    private static BExpression ValidateStaticPropertyName(in ElementUse element, BExpression name)
    {
        // Only a public static element can collide with the reserved "prototype"
        // name. A private name (`#x`) lives in the marker-prefixed private namespace
        // and can never be "prototype", so it needs no validation — and skipping it
        // avoids passing a per-evaluation minted key (a captured local) by reference,
        // which would load a stale value for the static field's key.
        if (!element.IsStatic || element.IsPrivate)
            return name;

        return name.Type switch
        {
            var type when type == typeof(KeyString) => BExpression.Call(null, ValidateClassStaticPropertyNameKeyStringMethod, name),
            var type when type == typeof(JSValue) => BExpression.Call(null, ValidateClassStaticPropertyNameJSValueMethod, name),
            _ => name,
        };
    }

    // Row NE1 (commit 6f; answer 185a): the key whose value names the anonymous class about to be compiled, `{ [k]: class { } }`
    // or `[k] = class { }`, by an expression that reads it without evaluating it again; set by the site for that class alone.
    // A name the source fixes is the model's, and CreateClass reads it itself.
    private BExpression anonymousClassNameKey;

    // Row SC1 (commit 6b): the class's name, superclass, elements, text and position are read from either tree (ClassUse).
    private BExpression CreateClass(AstClassExpression classExpression)
    {
        var @class = ClassUseOf(classExpression);
        // Row NE1 (commit 6f; answer 185a): the name an anonymous class's named evaluation passes it, at every site.
        // ClassDefinitionEvaluation sets it BEFORE the static fields and blocks run, so it is given here and not where the
        // class object is stored. The key is consumed at once, so that a class inside this one does not take it.
        var (modelName, namedByKey) = ClassNamedEvaluationOf(classExpression);
        var nameKey = anonymousClassNameKey;
        anonymousClassNameKey = null;
        if (SharedJoin.IsChecking && namedByKey != (nameKey != null))
            throw new InvalidOperationException("A class the model names by its key's value is compiled without that key, or another class with one.");

        var scope = pool.NewScope();
        var tempVar = this.scope.Top.GetTempVariable(JSClassBuilder.Type);
        var hasSuperClass = @class.Heritage != null;

        var prototypeElements = new Sequence<BElementInit>();
        var staticElements = new Sequence<BBinding>();

        // The class name is an immutable (const-like) binding scoped to the class
        // body, created BEFORE the ClassHeritage is evaluated so the heritage
        // expression resolves the class name to this (still-uninitialized) binding
        // rather than an outer one. `class x extends x {}` thus reads x in its TDZ
        // and throws a ReferenceError (its runtime assignment happens far below,
        // after the heritage has already run as the first emitted statement).
        FastFunctionScope classNameScope = null;
        FastFunctionScope.VariableScope innerNameVar = null;
        if (@class.Name is { } declaredName)
        {
            classNameScope = this.scope.Push(new FastFunctionScope(this.scope.Top));
            // initialize: false → the binding starts in its temporal dead zone, so the
            // heritage reading it (`class x extends x {}`) throws a ReferenceError. Its
            // value is set further below once the class object exists.
            innerNameVar = classNameScope.CreateVariable(declaredName.Name, newScope: true, initialize: false);
        }

        // need to save super..
        // create a super variable...
        BExpression superExp;
        if (hasSuperClass)
        {
            // All parts of a class definition are strict mode code, including the
            // heritage (ClassHeritage) expression. A function expression there
            // (`class extends function () { ... }`) must therefore be strict — so
            // its `arguments`/`caller` are poison pills and `arguments.callee`
            // inside it throws.
            var previousStrictMode = IsStrictMode;
            IsStrictMode = true;
            try
            {
                superExp = VisitExpression(@class.Heritage);
            }
            finally
            {
                IsStrictMode = previousStrictMode;
            }
        }
        else
        {
            superExp = JSContextBuilder.Object;
        }

        var superVar = BExpression.Parameter(typeof(JSValue));

        // [[HomeObject]] holders for DYNAMIC super resolution. GetSuperBase reads the
        // home object's CURRENT [[Prototype]] on every super access, so
        // `Object.setPrototypeOf(C, X)` / `setPrototypeOf(C.prototype, X)` is observed
        // (matching the object-literal super path). The home objects are the class
        // itself (for static members and the super() target) and its prototype (for
        // instance members and the constructor's super.x). They cannot be captured as
        // plain locals: a method's function object is built DURING the class object's
        // construction (MemberInit), and the closure rewriter snapshots a plain captured
        // local at that moment — when the class/prototype do not yet exist. A JSVariable
        // is a heap box whose REFERENCE is captured (stable) while its value is filled in
        // after the class is built (the same mechanism the inner class-name binding uses).
        var homeConstructorVar = BExpression.Parameter(typeof(JSVariable), "#super-home-ctor");
        var homePrototypeVar = BExpression.Parameter(typeof(JSVariable), "#super-home-proto");
        BExpression StaticSuper() => JSValueBuilder.SuperPrototypeOf(JSVariable.ValueExpression(homeConstructorVar));
        BExpression InstanceSuper() => JSValueBuilder.SuperPrototypeOf(JSVariable.ValueExpression(homePrototypeVar));

        var stmts = new Sequence<BExpression>(@class.Elements.Count)
        {
            BExpression.Assign(superVar, superExp),
            // ClassDefinitionEvaluation reads the superclass's "prototype" exactly once
            // (protoParent), which the JSClass constructor does when the class object is
            // built. The previous extra read here re-invoked a `prototype` getter on the
            // heritage (test262: class/definition/prototype-getter expects `calls === 1`),
            // so it is dropped; super property access resolves the home object's CURRENT
            // [[Prototype]] dynamically and never needed this cached value.
            // Allocate the (empty) home-object boxes before any member function object is
            // created, so the methods capture these stable references. The JSVariable
            // names are EMPTY: a named binding would re-run NamedEvaluation when the
            // class object is stored into it, renaming an anonymous `class {}` to the
            // holder's name instead of its binding's.
            BExpression.Assign(homeConstructorVar, JSVariableBuilder.New("")),
            BExpression.Assign(homePrototypeVar, JSVariableBuilder.New(""))
        };

        BExpression retValue = tempVar.Variable;

        var memberInits = new Sequence<AstClassProperty>();
        var computedMemberNames = new Dictionary<AstClassProperty, BExpression>();
        // Public instance auto-accessors: maps the element to the class-scope variable
        // holding its minted private backing-field key, consumed by the constructor's
        // InitMembers to install the backing field.
        var autoAccessorBackingKeys = new Dictionary<AstClassProperty, BExpression>();
        var classScopeVariables = new Sequence<BParameterExpression> { superVar, homeConstructorVar, homePrototypeVar };
        ElementUse? constructor = null;

        // Non-static private methods/accessors are installed PER INSTANCE (not on the
        // prototype) so that a `return`-override object carries them and a second
        // installation throws. Each function object is created once here, into a
        // class-scope variable, and referenced by the constructor's InitMembers. A
        // getter and setter sharing a private name merge into one element.
        var privateInstanceElements = new List<PrivateInstanceElement>();
        var privateElementByName = new Dictionary<string, PrivateInstanceElement>(StringComparer.Ordinal);

        // Static data field initializations are deferred to run AFTER the class is
        // defined and its name binding is set (ClassDefinitionEvaluation evaluates
        // static field initializers last) — so an initializer that references the
        // class name sees the constructor, and adding a static private field to a
        // (self-)sealed constructor throws. Static methods/accessors stay in the
        // constructor's object initializer and so are installed first.
        //
        // Per ES2022 §16.3 (ClassStaticBlock) the static elements run in textual class-body
        // order: a static field, a static block, and another static field interleave (the
        // block sees the first field's value and the second field sees the block's effect).
        // The deferred initializers therefore share ONE source-ordered list, with each entry
        // tagged as either a field (StaticBlock == null) or a block (Name/Value unused).
        var staticInits = new List<(BExpression Name, BExpression Value, bool IsPrivate, AstFunctionExpression StaticBlock)>();

        PrivateInstanceElement PrivateElementFor(in ElementUse element, BExpression keyName)
        {
            var pname = element.Key.Name.Value;
            if (!privateElementByName.TryGetValue(pname, out var instanceElement))
            {
                instanceElement = new PrivateInstanceElement { Key = keyName };
                privateElementByName[pname] = instanceElement;
                privateInstanceElements.Add(instanceElement);
            }
            return instanceElement;
        }

        BParameterExpression SharedMemberFunctionVar(BExpression fx, string label)
        {
            var fnVar = BExpression.Parameter(fx.Type, string.Create(CultureInfo.InvariantCulture, $"{label}$pf{privateKeyVarCounter++}"));
            classScopeVariables.Add(fnVar);
            stmts.Add(BExpression.Assign(fnVar, fx));
            return fnVar;
        }
        var ownPrivateNames = CollectPrivateNames(@class.Elements);
        var directEvalPrivateNames = CombinePrivateNames(this.scope.Top.DirectEvalPrivateNames, ownPrivateNames);
        // Every declared private name — instance AND static — gets a per-evaluation
        // minted key. ClassDefinitionEvaluation creates a fresh Private Name for each
        // `#x` on every class evaluation (§sec-runtime-semantics-evaluate-name), so a
        // static private element installed by one evaluation must be absent on the
        // constructor produced by another (e.g. `C1.access.call(C2)` is a TypeError).
        // Static private members reference the minted-key variable through their
        // closure exactly like instance members do.
        var mintablePrivateNames = ownPrivateNames;

        // Mint a fresh private-name key per declared `#x` for THIS class evaluation,
        // each stored in a class-scope variable that all member references close
        // over. Two evaluations of the same class text therefore use distinct keys,
        // so a private element installed by one is absent on instances of the other
        // (the key is the per-evaluation PrivateBrand). The names are registered on
        // the compiler's private-name stack while members compile, so a nested
        // class's `#x` shadows an enclosing one.
        Dictionary<string, BExpression> privateNameScope = null;
        // A direct eval inside a member can reference this class's private names, but
        // the eval is compiled separately and resolves them to the stable
        // marker-prefixed constant key (it cannot see the minted-key variables). So
        // when the class body might contain a direct eval, fall back to constant keys
        // for the whole class — losing per-evaluation brand distinctness for that
        // class but keeping private names visible to the eval (#667). The common
        // (eval-free) class still gets unique per-evaluation brands.
        if (mintablePrivateNames != null && !ClassBodyMayDirectEval(@class.Elements))
        {
            privateNameScope = new Dictionary<string, BExpression>(mintablePrivateNames.Length);
            foreach (var privateName in mintablePrivateNames)
            {
                // A getter and setter share one private name — mint it only once.
                if (privateNameScope.ContainsKey(privateName))
                    continue;

                // The variable MUST be named: a method that references the key by
                // address (a private-method call `o.#m()` passes the key as an
                // `in KeyString` argument) resolves the captured closure variable by
                // name, and the name must be unique across nested class evaluations.
                var privateKeyVar = BExpression.Parameter(
                    typeof(KeyString), string.Create(CultureInfo.InvariantCulture, $"{privateName}$pk{privateKeyVarCounter++}"));
                classScopeVariables.Add(privateKeyVar);
                stmts.Add(BExpression.Assign(privateKeyVar, JSObjectBuilder.MintPrivateName(privateName)));
                privateNameScope[privateName] = privateKeyVar;
            }

            PushPrivateNameScope(privateNameScope);
        }

        // The class-name binding (classNameScope / innerNameVar) was created above,
        // before the heritage, so the constructor, methods, accessors and static
        // blocks close over the same immutable binding; assigning to it
        // (`class C { m() { C = 1; } }`) is a TypeError. It lives in a dedicated
        // class scope so it does not leak to the enclosing scope and does not
        // collide with the outer, mutable declaration binding, which is (re)created
        // after this scope is popped.

        foreach (var element in @class.Elements)
        {
            var isPrivateName = element.IsPrivate;

            // ECMA-262 ClassDefinitionEvaluation evaluates every ClassElementName
            // (the computed key) in source order, before any static field
            // initializer or method definition that follows it. Pre-evaluate each
            // computed key here, in order, into a class-scope variable so a later
            // element's key cannot run ahead of an earlier element's abrupt
            // completion (computed-property-abrupt-completion) and so mixed
            // static/instance keys observe source order. Methods, accessors and
            // static data fields then consume the cached value instead of
            // re-evaluating it inside the deferred MemberInit; instance fields read
            // it at construction time via ComputedMemberNames.
            if (element.Computed
                && element.Kind is AstPropertyKind.Data or AstPropertyKind.Get
                    or AstPropertyKind.Set or AstPropertyKind.Method)
            {
                var computedNameVar = BExpression.Parameter(typeof(JSValue), string.Create(CultureInfo.InvariantCulture, $"#className{computedMemberNames.Count}"));
                classScopeVariables.Add(computedNameVar);
                var keyAssign = BExpression.Assign(computedNameVar, ValidateStaticPropertyName(element, GetClassElementName(element)));
                // The computed key evaluates as strict-mode code at runtime too, so a store
                // inside it (e.g. to a non-extensible object) throws. The runtime strict
                // scope is a try/finally, which must not wrap a `yield`/`await` inside the
                // key (it would disrupt the generator/async state machine); a computed key
                // can only contain those when the enclosing function is a generator/async,
                // so skip the runtime wrap there (the compile-time strict flag still applies).
                var (mayContainSuspension, containsStore) = ScanComputedKey(element);
                // Only wrap in the runtime strict-mode scope when the key actually has an
                // inline store whose throw is strict-gated (#867). A store-free key needs no
                // scope, and its try/finally would be invalid IL in value position (#912).
                var needsRuntimeStrictScope = !mayContainSuspension && containsStore;
                stmts.Add(needsRuntimeStrictScope ? WrapStatementInStrictMode(keyAssign) : keyAssign);
                computedMemberNames[element.Bridged] = computedNameVar;
            }

            BExpression name;
            // var el = element.IsStatic ? staticElements : prototypeElements;
            switch (element.Kind)
            {
                case AstPropertyKind.Init:
                    staticInits.Add((null, null, false, element.Function));
                    break;

                case AstPropertyKind.Data:
                {
                    // A public auto-accessor (`accessor x = v`) desugars to a private
                    // backing field plus a getter/setter pair on the home object (the
                    // prototype for an instance accessor, the constructor for a static
                    // one). The getter reads / setter writes the backing field — its
                    // private-field brand check yields the spec TypeError when a `static`
                    // accessor is read through a derived class. Private auto-accessors
                    // (`accessor #x`) keep the plain private-field treatment below.
                    BExpression autoAccessorBackingKey = null;
                    if (element.IsAutoAccessor && !isPrivateName)
                    {
                        var backingLabel = AutoAccessorBackingLabel(element);
                        autoAccessorBackingKey = BExpression.Parameter(typeof(KeyString), string.Create(CultureInfo.InvariantCulture, $"{backingLabel}$acc{privateKeyVarCounter++}"));
                        classScopeVariables.Add((BParameterExpression)autoAccessorBackingKey);
                        stmts.Add(BExpression.Assign(autoAccessorBackingKey, JSObjectBuilder.MintPrivateName(backingLabel)));

                        var accessorName = element.Computed
                            ? computedMemberNames[element.Bridged]
                            : ValidateStaticPropertyName(element, GetClassElementName(element));
                        var nameLabel = AutoAccessorNameLabel(element);
                        var getterFx = JSObjectBuilder.CreateAutoAccessorGetter(autoAccessorBackingKey, nameLabel);
                        var setterFx = JSObjectBuilder.CreateAutoAccessorSetter(autoAccessorBackingKey, nameLabel);
                        var getterAdd = JSObjectBuilder.AddGetter(accessorName, getterFx, JSPropertyAttributes.ConfigurableProperty);
                        var setterAdd = JSObjectBuilder.AddSetter(accessorName, setterFx, JSPropertyAttributes.ConfigurableProperty);
                        if (element.IsStatic)
                        {
                            staticElements.Add(getterAdd);
                            staticElements.Add(setterAdd);
                        }
                        else
                        {
                            prototypeElements.Add(getterAdd);
                            prototypeElements.Add(setterAdd);
                        }
                    }

                    if (element.IsStatic)
                    {
                        name = element.Computed
                            ? computedMemberNames[element.Bridged]
                            : ValidateStaticPropertyName(element, GetClassElementName(element));
                        BExpression value;
                        if (element.Value == null)
                            value = JSUndefinedBuilder.Value;
                        else
                        {
                            // A static field initializer evaluates with `this` bound to
                            // the constructor (the class object) per
                            // ClassDefinitionEvaluation, so `this.x` and `this.name`
                            // observe the class itself. The deferred AddValue below runs
                            // after `retValue` (the constructor) is assigned, so binding
                            // `this` to it here is valid. The computed key was already
                            // evaluated above against the outer `this`.
                            var top = this.scope.Top;
                            var savedThis = top.ThisExpression;
                            var savedSuper = top.Super;
                            // Bind `this` to the constructor through the home-object box,
                            // not the raw `retValue` temp. A static field initializer can
                            // be an arrow (`static f = () => this`) whose function object is
                            // built during the deferred field installation; the closure
                            // rewriter snapshots a plain captured local at that moment, so a
                            // raw temp is captured stale ([object Object]). The JSVariable box
                            // (already assigned the constructor before the static field inits
                            // run, same as StaticSuper) is captured by stable reference. A
                            // direct `static g = this` reads the same box's current value.
                            top.ThisExpression = JSVariable.ValueExpression(homeConstructorVar);
                            // A static field initializer can reference super (e.g.
                            // `static f = () => super.m()`); its [[HomeObject]] is the
                            // constructor, so super property access resolves against the
                            // constructor's prototype (StaticSuper). Without this the
                            // enclosing scope has no super and an arrow that reads super
                            // produces invalid IL.
                            top.Super = StaticSuper();
                            // A static field initializer is a member initializer too, so
                            // `arguments` (and a direct super() call) are forbidden in it.
                            var savedInMemberInitializer = inMemberInitializer;
                            inMemberInitializer = true;
                            try
                            {
                                value = VisitFieldInitializer(element, name);
                            }
                            finally
                            {
                                top.ThisExpression = savedThis;
                                top.Super = savedSuper;
                                inMemberInitializer = savedInMemberInitializer;
                            }
                        }
                        // Deferred to after the class binding (see staticInits). A
                        // public static auto-accessor stores its initializer in the
                        // private backing field on the constructor, not as a public data
                        // property (the public name is the getter/setter installed above).
                        if (autoAccessorBackingKey != null)
                            staticInits.Add((autoAccessorBackingKey, value, true, null));
                        else
                            staticInits.Add((name, value, isPrivateName, null));
                        break;
                    }
                    // The computed key (if any) was already evaluated, in source
                    // order, into ComputedMemberNames above; the initializer runs
                    // per-instance during construction (InitMembers). A public instance
                    // auto-accessor records its backing key so InitMembers installs the
                    // private backing field (not a public data property).
                    if (autoAccessorBackingKey != null)
                        autoAccessorBackingKeys[element.Bridged] = autoAccessorBackingKey;
                    memberInits.Add(element.Bridged);
                    break;
                }

                case AstPropertyKind.Get:
                    name = element.Computed
                        ? computedMemberNames[element.Bridged]
                        : ValidateStaticPropertyName(element, GetClassElementName(element));
                    if (element.IsStatic)
                    {
                        var fx = CreateFunction(element.Function, StaticSuper(),
                            inferredFunctionName: element.Key.FunctionName("get"), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForGetterMethod, fx, name);
                        staticElements.Add(JSObjectBuilder.AddGetter(name, fx, JSPropertyAttributes.ConfigurableProperty));
                        break;
                    }
                    else
                    {
                        var fx = CreateFunction(element.Function, InstanceSuper(),
                            inferredFunctionName: element.Key.FunctionName("get"), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForGetterMethod, fx, name);
                        if (isPrivateName)
                            PrivateElementFor(element, name).Getter = SharedMemberFunctionVar(fx, "#get");
                        else
                            prototypeElements.Add(JSObjectBuilder.AddGetter(name, fx, JSPropertyAttributes.ConfigurableProperty));
                    }
                    break;

                case AstPropertyKind.Set:
                    name = element.Computed
                        ? computedMemberNames[element.Bridged]
                        : ValidateStaticPropertyName(element, GetClassElementName(element));
                    if (element.IsStatic)
                    {
                        var fx = CreateFunction(element.Function, StaticSuper(),
                            inferredFunctionName: element.Key.FunctionName("set"), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForSetterMethod, fx, name);
                        staticElements.Add(JSObjectBuilder.AddSetter(name, fx, JSPropertyAttributes.ConfigurableProperty));
                    }
                    else
                    {
                        var fx = CreateFunction(element.Function, InstanceSuper(),
                            inferredFunctionName: element.Key.FunctionName("set"), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForSetterMethod, fx, name);
                        if (isPrivateName)
                            PrivateElementFor(element, name).Setter = SharedMemberFunctionVar(fx, "#set");
                        else
                            prototypeElements.Add(JSObjectBuilder.AddSetter(name, fx, JSPropertyAttributes.ConfigurableProperty));
                    }
                    break;

                case AstPropertyKind.Constructor:
                    constructor = element;
                    break;

                case AstPropertyKind.Method:
                    name = element.Computed
                        ? computedMemberNames[element.Bridged]
                        : ValidateStaticPropertyName(element, GetClassElementName(element));
                    if (element.IsStatic)
                    {
                        var fx = CreateFunction(element.Function, StaticSuper(),
                            inferredFunctionName: element.Key.FunctionName(), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        // A computed-key method has no compile-time inferred name; set it
                        // from the runtime key value (SetFunctionName) so `name` reflects the
                        // key, e.g. `[Symbol('x')]() {}` → "[x]", `[1]() {}` → "1".
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, fx, name);
                        staticElements.Add(JSObjectBuilder.AddValue(name, fx, isPrivateName ? JSPropertyAttributes.ConfigurableReadonlyValue : JSPropertyAttributes.ConfigurableValue));
                    }
                    else
                    {
                        var fx = CreateFunction(element.Function, InstanceSuper(),
                            inferredFunctionName: element.Key.FunctionName(), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames);
                        if (element.Computed)
                            fx = BExpression.Call(null, PrepareAnonymousFunctionNameForPropertyJSValueMethod, fx, name);
                        if (isPrivateName)
                            PrivateElementFor(element, name).Method = SharedMemberFunctionVar(fx, "#m");
                        else
                            prototypeElements.Add(JSObjectBuilder.AddValue(name, fx, JSPropertyAttributes.ConfigurableValue));
                    }
                    break;

                default:
                    throw new NotSupportedException();
            }
        }

        // A named class uses its own name; an anonymous class adopts the name its
        // site gives it (NamedEvaluation) so static field initializers
        // observe `this.name`. The runtime placeholder-rename on the binding store is
        // then skipped because the constructor already carries a real name.
        var className = @class.Name?.Name.Value ?? modelName ?? string.Empty;

        // The function that installs the class's private methods and fields on its `this` (InitializeInstanceElements), in a
        // frame of its own as the initializers of a class without a written constructor run.
        BExpression CreateFieldInitializer()
        {
            using var s = this.scope.Push(new FastFunctionScope(null, null, super: InstanceSuper(), memberInits: memberInits, directEvalPrivateNames: directEvalPrivateNames, computedMemberNames: computedMemberNames));
            s.PrivateInstanceElements = privateInstanceElements;
            s.AutoAccessorBackingKeys = autoAccessorBackingKeys;
            var inits = new Sequence<BExpression>();
            inits.AddRange(s.InitList);
            var variables = new Sequence<BParameterExpression> { s.Context, s.StackItem };
            inits.Add(BExpression.Assign(s.Context, JSContextBuilder.Current));
            inits.Add(BExpression.Assign(s.StackItem, CallStackItemBuilder.NewFieldInitializers(s.Context, scriptInfo, @class.Line, ColumnInSource(@class.Line, @class.Column),
                @class.Code.Offset, @class.Code.Offset + @class.Code.Length)));
            var members = new Sequence<BExpression>();
            InitMembers(members, s);
            members.Add(BExpression.Empty);
            inits.Add(BExpression.TryFinally(BExpression.Block(members), JSContextStackBuilder.Pop(s.StackItem, s.Context)));
            inits.Add(JSUndefinedBuilder.Value);
            variables.AddRange(s.VariableParameters);

            var lambda = BExpression.Lambda<JSFunctionDelegate>(className, BExpression.Block(variables, inits), s.Arguments);
            BExpression function = JSFunctionBuilder.New(lambda, StringSpanBuilder.New(className), StringSpanBuilder.Empty, 0);
            if (withBoundaries.Count > 0 || evalShadowBoundary != null || IsEvalCode)
                function = CaptureEnclosingScopes(function, looksUpNames: true);

            return BExpression.Convert(function, typeof(JSValue));
        }

        if (constructor is { Function: var constructorFunction })
        {
            // super.x in the constructor body / field initializers resolves against
            // the superclass prototype, while super(...) targets the superclass
            // constructor. Pass both so each resolves correctly. Only a DERIVED class
            // constructor gets a super-constructor binding: a base class constructor must
            // reject super() (it is the signal that distinguishes the two — see the super
            // call check in VisitCallExpression).
            // A super() in direct eval code binds `this` where the constructor's compiled code cannot install the private
            // methods and fields right after it, so a derived constructor that holds a direct eval hands the eval a function
            // that installs them on its `this`, made once per class evaluation, beside the methods.
            // Initializers that name a binding of the constructor, or hold a direct eval, run in that function too, called where
            // they are installed: compiled into the constructor they would see its parameters and variables.
            var installFieldsByCall = InitializersNeedTheirOwnScope(constructor.Value, memberInits);
            BExpression fieldInitializer = null;
            if (installFieldsByCall
                || (hasSuperClass && (memberInits.Any() || privateInstanceElements.Count > 0) && FunctionFactsOf(constructorFunction).DirectEvalOrWithWithin))
                fieldInitializer = SharedMemberFunctionVar(CreateFieldInitializer(), "#fields");

            var fx = CreateFunction(constructorFunction, InstanceSuper(), true, className, memberInits, directEvalPrivateNames: directEvalPrivateNames, computedMemberNames: computedMemberNames,
                thisIsUninitialized: hasSuperClass, superConstructor: hasSuperClass ? StaticSuper() : null, privateInstanceElements: privateInstanceElements,
                autoAccessorBackingKeys: autoAccessorBackingKeys, fieldInitializer: fieldInitializer, installFieldsByCall: installFieldsByCall);
            staticElements.Add(JSClassBuilder.AddConstructor(fx));
        }
        else
        {
            if (memberInits.Any() || privateInstanceElements.Count > 0)
            {
                // super.x in instance field initializers resolves against the home
                // object's prototype (the superclass prototype), so give the synthetic
                // default constructor scope that super binding.
                using var s = this.scope.Push(new FastFunctionScope(null, null, super: InstanceSuper(), memberInits: memberInits, directEvalPrivateNames: directEvalPrivateNames, computedMemberNames: computedMemberNames, thisIsUninitialized: hasSuperClass));
                s.PrivateInstanceElements = privateInstanceElements;
                s.AutoAccessorBackingKeys = autoAccessorBackingKeys;
                var args = s.Arguments;
                var @this = s.ThisExpression;
                var inits = new Sequence<BExpression>() { };

                inits.AddRange(s.InitList);
                if (hasSuperClass)
                    // The synthetic default constructor calls super() before it has a frame, so its new.target is the
                    // pending one still. The innermost frame is that of the code that constructs the object.
                    inits.Add(JSFunctionBuilder.InvokeSuperConstructor(StaticSuper(), JSContextBuilder.PendingNewTarget, @this, args));

                var variables = new Sequence<BParameterExpression>();
                if (!hasSuperClass && InitializersRunNoCode(memberInits))
                {
                    InitMembers(inits, s);
                }
                else
                {
                    // The initializers run in a frame of their own, as a written constructor's do: entering it takes the pending
                    // new.target over, which a `new` or a call in an initializer would find otherwise, and the run-time lookup
                    // of names tells from it whose code is running.
                    variables.Add(s.Context);
                    variables.Add(s.StackItem);
                    inits.Add(BExpression.Assign(s.Context, JSContextBuilder.Current));
                    inits.Add(BExpression.Assign(s.StackItem, CallStackItemBuilder.NewFieldInitializers(s.Context, scriptInfo, @class.Line, ColumnInSource(@class.Line, @class.Column),
                        @class.Code.Offset, @class.Code.Offset + @class.Code.Length)));
                    var members = new Sequence<BExpression>();
                    InitMembers(members, s);
                    members.Add(BExpression.Empty);
                    inits.Add(BExpression.TryFinally(BExpression.Block(members), JSContextStackBuilder.Pop(s.StackItem, s.Context)));
                }

                inits.Add(@this);
                variables.AddRange(s.VariableParameters);

                var lambda = BExpression.Lambda<JSFunctionDelegate>(className, BExpression.Block(variables, inits), args);
                BExpression fx = JSFunctionBuilder.New(lambda, StringSpanBuilder.New(className), StringSpanBuilder.Empty, 1);
                // Only initializers inside a scope the run-time lookup walks have one to keep; in eval code, the scopes
                // around the eval call, which hold the variables of the function that ran it.
                if (withBoundaries.Count > 0 || evalShadowBoundary != null || IsEvalCode)
                    fx = CaptureEnclosingScopes(fx, looksUpNames: true);

                staticElements.Add(JSClassBuilder.AddConstructor(fx));
            }
        }

        // Function.prototype.toString must report the class's original source text
        // (NativeFunction is reserved for builtins). Without this the JSFunction base
        // falls back to "function native() { [native code] }" — failing tests such as
        // `(class {}).toString() === "class {}"`. AstNode.Code spans the `class`
        // keyword through the closing `}`, so parentheses around the expression are
        // already excluded.
        var classSource = @class.Code.Value ?? string.Empty;
        var _new = JSClassBuilder.New(null, superVar, hasSuperClass, className, classSource);

        if (prototypeElements.Any())
            staticElements.Add(new BMemberElementInit(JSFunctionBuilder._prototype, prototypeElements));

        BExpression retVal = staticElements.Any() ? BExpression.MemberInit(_new, staticElements) : _new;

        stmts.Add(BExpression.Assign(retValue, retVal));

        // A key's value names the class here, before the static fields and blocks. A static method, getter or setter called
        // `name` is in place by now, and keeps the property.
        if (nameKey != null)
            stmts.Add(NameByKey(retValue, nameKey));

        // Fill the home-object boxes now that the class object exists. Member function
        // objects created above captured these boxes; their super references read the
        // current value here at call time. Done before static field initializers and
        // static blocks run (which may themselves use super).
        stmts.Add(BExpression.Assign(JSVariable.ValueExpression(homeConstructorVar), retValue));
        stmts.Add(BExpression.Assign(JSVariable.ValueExpression(homePrototypeVar), JSFunctionBuilder.Prototype(retValue)));

        if (innerNameVar != null)
        {
            // Initialize the inner class-name binding to the class object, then
            // lock it so a write from within the body throws a TypeError.
            stmts.Add(BExpression.Assign(innerNameVar.Expression, retValue));
            stmts.Add(JSVariableBuilder.SetReadOnly(innerNameVar.Variable, true));
        }

        // Static field initializers and static blocks run on the constructor now that its
        // name binding is set, in textual class-body order (a private static field uses
        // PrivateFieldAdd so a self-sealed constructor — preventExtensions in an earlier
        // initializer — throws).
        foreach (var (fieldName, fieldValue, fieldIsPrivate, staticBlock) in staticInits)
        {
            if (staticBlock != null)
            {
                // A class static initialization block always runs with `this`
                // bound to the (already-constructed) class constructor — it is
                // passed as the receiver below. Unlike a derived constructor /
                // instance field initializer, there is no super() call that
                // initializes `this`, so it is NEVER in the temporal dead zone,
                // even when the class has a superclass. `super.x` inside the
                // block reads that `this`, so leaving it uninitialized here threw
                // "Cannot access 'this' before initialization".
                var fx = CreateFunction(staticBlock, StaticSuper(), createPrototype: false, directEvalPrivateNames: directEvalPrivateNames,
                    thisIsUninitialized: false);
                stmts.Add(JSFunctionBuilder.InvokeFunction(fx, ArgumentsBuilder.NewEmpty(retValue)));
                continue;
            }

            stmts.Add(fieldIsPrivate
                ? JSObjectBuilder.PrivateFieldAdd(retValue, fieldName, fieldValue)
                : JSObjectBuilder.AddValue(retValue, fieldName, fieldValue, JSPropertyAttributes.EnumerableConfigurableValue));
        }

        // All member, constructor and static-block bodies (the only places that can
        // reference this class's private names) have been compiled; the minted-key
        // variables remain declared in classScopeVariables.
        if (privateNameScope != null)
            PopPrivateNameScope();

        // Pop the class scope and recreate the outer, mutable declaration binding
        // in the enclosing scope. Both bindings share the name but live in
        // different scopes: the inner const is what the body resolves to, the
        // outer one is what `class C {}` declares (and what `C = ...` after the
        // declaration targets). The class-scope locals (the inner binding) must be
        // declared in the emitted block and instantiated by its InitList before
        // any statement uses them.
        if (classNameScope != null)
        {
            classScopeVariables.AddRange(classNameScope.VariableParameters);
            var initList = new Sequence<BExpression>();
            initList.AddRange(classNameScope.InitList);
            initList.AddRange(stmts);
            stmts = initList;

            classNameScope.Dispose();

            // Only a ClassDeclaration binds its name in the enclosing scope. A
            // named ClassExpression keeps its name purely as the inner binding
            // above, so creating an outer binding here would leak it.
            if (@class.IsDeclaration)
            {
                var outer = this.scope.Top.CreateVariable(@class.Name.Value.Name);
                stmts.Add(BExpression.Assign(outer.Expression, retValue));
            }
        }

        stmts.Add(retValue);

        var result = BExpression.Block(classScopeVariables, stmts);
        scope.Dispose();
        return result;
    }

    private static string[] CombinePrivateNames(string[] outerPrivateNames, string[] ownPrivateNames)
    {
        if (outerPrivateNames == null || outerPrivateNames.Length == 0)
            return ownPrivateNames;

        if (ownPrivateNames == null || ownPrivateNames.Length == 0)
            return outerPrivateNames;

        var privateNames = new HashSet<string>(outerPrivateNames, StringComparer.Ordinal);
        foreach (var privateName in ownPrivateNames)
            privateNames.Add(privateName);

        return [.. privateNames];
    }

    // Conservative scan: does any class element's source contain the token "eval"?
    // A false positive only forgoes the per-evaluation-brand optimization for that
    // class (correctness is unaffected); a missed direct eval would, in contrast,
    // break private-name resolution inside the eval, so err toward detecting it.
    private bool ClassBodyMayDirectEval(Sequence<ElementUse> elements)
    {
        foreach (var element in elements)
        {
            var end = Math.Min(sourceText.Length, element.End);
            if (end > element.Start && sourceText.IndexOf("eval", element.Start, end - element.Start, StringComparison.Ordinal) >= 0)
                return true;
        }

        return false;
    }

    private static string[] CollectPrivateNames(Sequence<ElementUse> elements)
    {
        var privateNames = new List<string>();
        foreach (var element in elements)
        {
            if (element.IsPrivate)
                privateNames.Add(element.Key.Name.Value);
        }

        return privateNames.Count == 0 ? null : [.. privateNames];
    }
}
