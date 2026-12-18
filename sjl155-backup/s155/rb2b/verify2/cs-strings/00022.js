[
  eval("try { 'try-value' } finally { }"),
  eval("try { 'try-value' } finally { 'finally-value' }"),
  eval("try { let x = 1; } finally { }"),
  eval("try { let x = 1; } finally { 'finally-value' }")
].map(v => v === undefined ? 'undef' : String(v)).join('|');