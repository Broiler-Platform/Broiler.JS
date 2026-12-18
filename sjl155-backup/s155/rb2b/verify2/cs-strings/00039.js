var error = null;
try { (0, eval)('var \\n'); } catch(e) { error = e; }
error instanceof SyntaxError;