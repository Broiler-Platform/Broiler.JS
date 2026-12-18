var y = 42;
              function f() {
                var act = eval("var y = 5; (function (what) { return what === 'get' ? y : eval('delete y'); })");
                return [act('get'), act('delete')].join(',');
              }
              f()