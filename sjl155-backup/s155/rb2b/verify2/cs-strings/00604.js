
            (function () {
              var log = '';
              function f() {
                log += g();
                function g() { return 'outer-g'; }
                var o = { g: function () { return 'with-g'; } };
                with (o) { eval('{ function g() { return "eval-g"; } }'); }
                log += g();
                log += o.g();
              }
              f();
              return log;
            })()