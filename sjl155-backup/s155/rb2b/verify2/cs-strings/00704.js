var argc = -1;
assert.throws(function () {
    argc = arguments.length;
    throw 'boom';
}, undefined);
argc;