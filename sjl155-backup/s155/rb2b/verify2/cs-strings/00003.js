(function () {
    function name(thunk) { try { thunk(); return 'ok'; } catch (e) { return e.constructor.name; } }

    var fnProp = name(function () { return new Function("super.x;"); });
    var fnBracket = name(function () { return new Function("super['x'];"); });
    var evalProp = name(function () { return eval("super.x"); });

    class Base { m() { return 5; } get g() { return 9; } }
    class Derived extends Base { m() { return super.m(); } get g() { return super.g; } }
    var d = new Derived();

    var proto = { v() { return 1; } };
    var obj = { __proto__: proto, v() { return super.v() + 1; } };

    return [fnProp, fnBracket, evalProp, d.m(), d.g, obj.v()].join('|');
})();