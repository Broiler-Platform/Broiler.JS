(async function () {
    var out = [];
    L: { await null; out.push('a'); break L; out.push('x'); }
    M: try { await null; out.push('b'); break M; } finally { out.push('c'); }
    out.push(eval('1; L: var x = 2;'));
    return out.join();
})()