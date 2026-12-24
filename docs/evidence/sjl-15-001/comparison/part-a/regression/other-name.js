(( p = 1 ) => { function foo() {} })();
throw new Error('RES ' + ('foo' in globalThis ? 'GLOBAL ' + String(globalThis.foo) : 'none'));
