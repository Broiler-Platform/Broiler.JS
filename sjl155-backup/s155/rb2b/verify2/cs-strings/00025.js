
            var str = '';
            var completion = eval("for (var ind in (arr = [2,1,4,3])) str += arr[ind]");
            var ofParts = [];
            eval("for (var v of [7,8,9]) ofParts.push(v)");
            var indirectParts = [];
            (0, eval)("for (var w in {a:1,b:2}) indirectParts.push(w)");
            [str, completion, ofParts.join(','), indirectParts.join(',')].join('|');
        