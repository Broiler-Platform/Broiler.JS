(function () {
            function thrownCtor(fn) {
                try {
                    fn();
                    return 'no-throw';
                } catch (e) {
                    return e.constructor.name;
                }
            }

            return [
                thrownCtor(function () {
                    (function () {}).apply(null, true);
                }),
                (function () {
                    return (function () {
                        return (function (a, b) {
                            return a + ',' + b;
                        }).apply(null, arguments);
                    })('x', 'y');
                })(),
                (function () {
                    return (function (a, b) {
                        return a + ',' + b;
                    }).apply(null, { 0: 'x', 1: 'y', length: 2 });
                })(),
                thrownCtor(function () {
                    var f = function () {};
                    f.prototype = 1;
                    f[Symbol.hasInstance]({});
                }),
                thrownCtor(function () {
                    isFinite({
                        [Symbol.toPrimitive]() {
                            return {};
                        }
                    });
                }),
                thrownCtor(function () {
                    isNaN({
                        [Symbol.toPrimitive]() {
                            return Symbol.iterator;
                        }
                    });
                }),
                thrownCtor(function () {
                    Iterator.from(0);
                }),
                (function () {
                    let n = [0, 1, 2][Symbol.iterator]();
                    let iter = {
                        [Symbol.iterator]: null,
                        next() {
                            return n.next();
                        }
                    };
                    return Array.from(Iterator.from(iter)).join(',');
                })(),
                thrownCtor(function () {
                    Iterator.from({
                        [Symbol.iterator]: 0,
                        next() {
                            return { done: true };
                        }
                    });
                }),
                thrownCtor(function () {
                    Iterator.prototype.every.call({ next: 0 }, function () { return true; });
                }),
                thrownCtor(function () {
                    var iter = Iterator.prototype.drop.call({ next: 0 }, 1);
                    iter.next();
                }),
                thrownCtor(function () {
                    Iterator.concat({
                        [Symbol.iterator]() {
                            return {
                                next() {
                                    return null;
                                }
                            };
                        }
                    }).next();
                })
            ].join('|');
        })();