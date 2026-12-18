    let x = 'outside';
    var nonStrict, strict;
    {
      let x = 'inside';
      nonStrict = (0, eval)('x;');
      strict = (0, eval)('"use strict"; x;');
    }
    nonStrict + ',' + strict;