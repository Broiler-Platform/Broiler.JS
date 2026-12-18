var y = 42;
              function globalY() { return y; }
              function f() { eval('var y = 5;'); return 0; }
              f();
              [y, globalY()].join(',')