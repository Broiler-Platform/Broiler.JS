(function () {
    function name(thunk) { try { thunk(); return 'ok'; } catch (e) { return e.constructor.name; } }

    var fromFunction = name(function () { return new Function("super();"); });
    var fromEval = name(function () { return eval("super()"); });

    class Base { constructor() { this.x = 1; } get tag() { return 'b'; } }
    class Derived extends Base {
        constructor() { super(); }
        get tag() { return super.tag + 'd'; }
    }
    var d = new Derived();
    var validSuper = d.x + ',' + d.tag;

    return fromFunction + '|' + fromEval + '|' + validSuper;
})();