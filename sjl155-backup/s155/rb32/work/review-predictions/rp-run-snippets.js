// RB-32 predictions reviewer: run each .js file of a snippet directory under node as a Script in a fresh
// child process (print = console.log), and print "<name>\t<JSON of stdout without the final newline>".
// Usage: node rp-run-snippets.js <dir>            (all *.js in <dir>, sorted)
//        node rp-run-snippets.js --one <file>     (internal)
"use strict";
const fs = require("fs");
const path = require("path");
const { spawnSync } = require("child_process");
if (process.argv[2] === "--one") {
  const vm = require("vm");
  const file = process.argv[3];
  globalThis.print = (...a) => console.log(a.map(String).join(" "));
  try {
    vm.runInThisContext(fs.readFileSync(file, "utf8"), { filename: file });
  } catch (e) {
    console.log("UNCAUGHT " + (e && e.name) + ": " + (e && e.message));
  }
} else {
  const dir = process.argv[2];
  const names = fs.readdirSync(dir).filter((n) => n.endsWith(".js")).sort();
  for (const n of names) {
    const r = spawnSync(process.execPath, [__filename, "--one", path.join(dir, n)], { encoding: "utf8", timeout: 20000 });
    let out = r.stdout || "";
    if (r.status !== 0) out += "RUNSTATUS " + r.status + " " + (r.signal || "");
    console.log(n.replace(/\.js$/, "") + "\t" + JSON.stringify(out.replace(/\n$/, "")));
  }
}
