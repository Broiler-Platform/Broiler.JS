var y = 42;
              function globalY() { return y; }
              function f() { return eval('var y = 5; globalY()'); }
              String(f())