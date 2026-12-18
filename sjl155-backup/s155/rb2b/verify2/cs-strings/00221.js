
            function withEval(n) { eval('var leaked = ' + n + ';'); return leaked; }
            function withoutEval() { return typeof leaked; }
            var ok = true;
            for (var i = 0; i < 2000; i++) {
                if (withEval(i) !== i) { ok = false; break; }
                // The next call reuses the frame the eval registered its binding on.
                if (withoutEval() !== 'undefined') { ok = false; break; }
            }
            String(ok);