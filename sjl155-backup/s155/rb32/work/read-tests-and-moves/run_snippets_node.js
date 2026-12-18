// RB-32 reader (tests-and-moves): run each named snippet under node as a Script (vm.runInThisContext in a
// fresh child process per snippet), with print = console.log, and print "<name>\t<stdout lines joined by \n>"
// (JSON-escaped) for comparison with the o3g step-d outputs. Usage: node run_snippets_node.js <snippet dir> <name>...
"use strict";
const { execFileSync } = require("child_process");
const path = require("path");
const dir = process.argv[2];
if (process.argv[3] === "--one") {
  const vm = require("vm");
  const fs = require("fs");
  const file = process.argv[4];
  globalThis.print = (...a) => console.log(a.map(String).join(" "));
  try {
    vm.runInThisContext(fs.readFileSync(file, "utf8"), { filename: file });
  } catch (e) {
    console.log("UNCAUGHT " + (e && e.name) + ": " + (e && e.message));
  }
  return;
}
for (const name of process.argv.slice(3)) {
  let out;
  try {
    out = execFileSync(process.execPath, [__filename, dir, "--one", path.join(dir, name + ".js")], { encoding: "utf8", timeout: 20000 });
  } catch (e) {
    out = "RUNFAIL " + String(e.message).split("\n")[0];
  }
  console.log(name + "\t" + JSON.stringify(out.replace(/\n$/, "")));
}
