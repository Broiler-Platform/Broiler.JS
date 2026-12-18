var initial = "unset";
var postAssignment = "unset";
(function () {
  eval('initial = localValue; localValue = 4; postAssignment = localValue; var localValue;');
}());
[
  String(initial),
  String(postAssignment),
  typeof localValue
].join('|')