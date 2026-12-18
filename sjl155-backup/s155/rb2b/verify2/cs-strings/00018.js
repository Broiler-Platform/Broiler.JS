
            function strict1() { 'use strict'; return arguments; }
            function strict2() { 'use strict'; return arguments; }
            function nonSimple(a, b = 0) { return arguments; }
            var d1 = Object.getOwnPropertyDescriptor(strict1(), 'callee');
            var d2 = Object.getOwnPropertyDescriptor(strict2(), 'callee');
            var d3 = Object.getOwnPropertyDescriptor(nonSimple(1), 'callee');
            [
                d1.get === d1.set,
                d1.get === d2.get,
                d1.get === d2.set,
                d1.get === d3.get,
                typeof d1.get === 'function'
            ].join('|');
        