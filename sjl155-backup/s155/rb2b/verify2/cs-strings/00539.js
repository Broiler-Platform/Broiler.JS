
            function g(obj, s) { var a = 1; with (obj) { return eval(s); } }
            '' + g({a: -7, eval: eval}, 'a')