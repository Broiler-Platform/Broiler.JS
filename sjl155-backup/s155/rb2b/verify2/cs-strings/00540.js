
            function dw(obj) {
                var f, r;
                with (obj) { f = function () { var a = 1; eval('a = 5'); return a; }; }
                r = f();
                return [r, obj.a].join(',');
            }
            dw({a: -1000})