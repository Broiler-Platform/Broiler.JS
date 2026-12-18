(function () {
            var source = /\u{1d306}/u.source;
            var recreated = eval('/' + source + '/u');
            return [source, recreated.test('\ud834\udf06'), recreated.test('𝌆')].join('|');
        })();