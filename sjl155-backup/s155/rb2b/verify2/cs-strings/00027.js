(function () {
    function thrownCtor(fn) {
        try {
            fn();
            return 'no-throw';
        } catch (e) {
            return e.constructor.name;
        }
    }

    function target() {}
    var bound = target.bind(null);

    return [
        thrownCtor(function () { bound.caller = {}; }),
        thrownCtor(function () { bound.arguments = {}; })
    ].join('|');
})();