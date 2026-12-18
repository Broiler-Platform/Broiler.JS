(function () {
  let bad = 0;
  for (let cp = 0; cp < 0x10000; cp++) {
    const ch = String.fromCharCode(cp);
    const terminator = cp === 0x0A || cp === 0x0D || cp === 0x2028 || cp === 0x2029;
    let yy = 0;
    eval('//var ' + ch + 'yy = -1');
    if (terminator ? yy !== -1 : yy !== 0) bad++;
  }
  return bad;
})()