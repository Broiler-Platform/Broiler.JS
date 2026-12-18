
            var a = 9;
            function w(obj, s) { var f; with (obj) { f = function () { return eval(s); }; } return f(); }
            '' + w({a: -1000, eval: eval}, 'a')