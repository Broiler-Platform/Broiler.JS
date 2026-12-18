
            var len = -1;
            var iterable = {
              [Symbol.iterator]() { return this; },
              next() { len = arguments.length; return { done: true }; }
            };
            new Map(iterable);
            String(len);
        