(function () {
    function name(src) {
        try { eval(src); return 'ok'; }
        catch (e) { return e.constructor.name; }
    }
    return [
        name('class C { m() { with ({}) {} } }'),
        name('class C { m() { var x; delete x; } }'),
        name('class C { m(arg) { var public = 1; } }'),
        name('class eval {}'),
        name('({ m() { with ({}) {} } })'),   // object method: sloppy, allowed
        name('class C { m(a, b) { return a + b; } }') // valid strict method
    ].join('|');
})();