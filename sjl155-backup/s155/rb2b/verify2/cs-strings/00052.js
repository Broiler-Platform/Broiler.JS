function lastArgFor(groups) {
    var result = ["a"];
    result.index = 0;
    result.length = 1;
    result.groups = groups;
    var fake = {
        exec: function () { if (this.done) return null; this.done = true; return result; },
        done: false,
        flags: "",
        global: false,
        lastIndex: 0
    };
    var captured;
    RegExp.prototype[Symbol.replace].call(fake, "a", function () {
        captured = arguments[arguments.length - 1];
        return "";
    });
    return captured;
}