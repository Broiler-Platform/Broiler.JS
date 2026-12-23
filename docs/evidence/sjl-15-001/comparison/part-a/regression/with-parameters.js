(( p = 1 ) => { function arguments() {} })();
throw new Error('RES ' + ('arguments' in globalThis ? 'GLOBAL ' + String(globalThis.arguments) : 'none'));
