
            var code =
              'var y = 5;' +
              'function act(action) {' +
              '  switch (action) {' +
              '    case "get": return y;' +
              '    case "set": y = 71; return;' +
              '    case "delete": return eval("delete y");' +
              '  }' +
              '}' +
              'act;';
            var f = eval(code);
            var deleted = f('delete');
            var read, typeOf;
            try { read = f('get'); } catch (e) { read = e.constructor.name; }
            typeOf = eval('typeof y');
            f('set');
            [read, typeOf, f('get')].join(',');