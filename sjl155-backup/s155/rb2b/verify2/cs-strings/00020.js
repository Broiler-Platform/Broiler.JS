try {
  Function('eval', '"use strict";');
  'no error';
} catch (e) {
  e.name;
}