var y = 42;
              function globalY() { return y; }
              function f() { eval('var y = 5;'); return [y, globalY()].join(','); }
              f()