
            function varInit() { var arguments = 'answer'; return arguments; }
            function varThenAssign() { var arguments; arguments = 7; return arguments; }
            function noInitKeepsObject() { var arguments; return arguments.length; }
            function mappedStillWorks(x) { arguments[0] = 42; return x; }
            [
                varInit(1, 2, 3),
                varThenAssign(1, 2, 3),
                noInitKeepsObject(1, 2, 3),
                mappedStillWorks(1)
            ].join('|');
        