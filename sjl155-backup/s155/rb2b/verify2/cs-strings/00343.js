
                var typeofInside;
                (function() {
                  (0,eval)("'use strict'; function fun(){}");
                  typeofInside = typeof fun;
                }());
                typeofInside + '|' + (typeof fun);