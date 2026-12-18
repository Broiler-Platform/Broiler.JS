# v13 fix 3: exact replacements in README.md and spec-v13.md (each old text must occur once).
# python3 -I -B edit-docs.py <README.md> <spec-v13.md>
import sys
def edit(p, pairs):
    s = open(p).read()
    for old, new in pairs:
        assert s.count(old) == 1, (p, old[:90])
        s = s.replace(old, new)
    open(p, "w").write(s)
readme, spec = sys.argv[1:3]

FIX3_README = """**v13 fix 3 (2026-12-11, on fix 2's verifier's one problem).** Twelve direct python3 calls in `run-step-v13.sh` ran
with the session's whole environment, tokens included: `check-step-v13.py` (seven), two inline `python3 -c`, and the
code of a repository tree, `compare_parse_corpus.py` from the candidate tree and the pinned `classify_c.py` under
`$TREE/.partc`. The list `24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e` (kept as
`../work/list-24ef011f.txt`) is superseded. Set (spec 1.2 item 4):
- `lib-v13.sh` `clean_env <folder|-> [NAME=VALUE...] <command...>`: `dotnet_env`'s `env -i` without the dotnet
  settings, the proxy or the CA files. It passes `HOME`, `USER`, `LOGNAME` and `SHELL` when set, by name
  (`CLEAN_PASS_NAMES`), sets `PATH=/usr/local/bin:/usr/bin:/bin` and `TZ=UTC`, and with a folder (which must lie
  strictly under `$BUILD`, as for `dotnet_env`; made if missing) `TMPDIR`, `TMP` and `TEMP` all that folder; `-` sets
  none of the three. Nothing else passes. By hand: `bash lib-v13.sh clean-env <label|-> <command...>`.
- `run-step-v13.sh`: `pyclean()` (`clean_env "$DTMP"`, defined beside `DTMP`) runs every python3 call of the step:
  step a's `compare_parse_corpus.py`, step b's `classify_c.py` (four calls), the two inline `python3 -c`, and the seven
  `check-step-v13.py` calls. `run_test262.py` stays in `clean --node`. Only git runs outside both (it runs no code of a
  tree), with the step's exported `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`.
- The other v13 scripts' python3 calls run in `clean_env -` too: `lib-v13.sh`'s `listed_by` (an inline `python3 -c`),
  `live` and the machine record's process line; `prestart-v13.sh`'s two `check-step-v13.py` calls and its gate scan;
  `run-v13.sh`'s gate scans; `wrap-v13.sh`'s process-tree snapshot. The one exception is `run-v13.sh`'s
  `procs-v13.py measure`, which starts the step itself (wrap, run-step) and so passes on the step's interface (spec
  1.3); every python call inside the step is cleared on its own. None of these scripts reads a variable: checked by
  name, no `os.environ`, `getenv` or `tempfile` in `check-step-v13.py`, in `procs-v13.py`'s scans, or in
  `compare_parse_corpus.py` and `classify_c.py` at `PARTC_COMMIT` (their imports read with `git show`); everything they
  need is an argument, so no variable had to be passed by name.
- `selftest-v13.sh`: 2l takes `clean_env` by hand with a python recorder (allowlisted values, whether
  `FAKE_TEST_TOKEN` is set, a count of other names; a control call outside it) and its refusals; the fixture's fake
  `compare_parse_corpus.py` and `classify_c.py` add one line per call to `fake/planted.log` (whether `FAKE_TEST_TOKEN`
  is set, its name only) and 18o checks steps a and b ran them without it, with a by-hand control call of each that
  sees it; 20a counts their calls and excludes every control kind; section 21 reads the stage scripts and finds no
  python3 call outside `clean_env`, `pyclean` or `clean --node` but `procs-v13.py measure`, with a control copy that
  holds a bare call (spec 7 items 2, 18, 20 and the new 21).

Pre-fix copies under `../work/pre-fix-env3/`; the edit scripts under `../work/fix3-edit/`; the confined harness's
builder, transcript and README under `../work/fix3-harness/` (its run folder deleted after the run). The self-test is
taken again for the new list before RB-4 (87a).

Nothing here is hashed into a list. The session does that."""

edit(readme, [
 ("""  the same `/usr/local/bin/python3` as before. run-step's own git, `check-step-v13.py`, `classify_c.py` and
  `compare_parse_corpus.py` calls run outside `clean()`, unchanged.
""", """  the same `/usr/local/bin/python3` as before. run-step's own git, `check-step-v13.py`, `classify_c.py` and
  `compare_parse_corpus.py` calls ran outside `clean()`, unchanged (fix 3 clears the python ones, below).
"""),
 ("""for the new list before RB-4 (87a).

Nothing here is hashed into a list. The session does that.""", "for the new list before RB-4 (87a).\n\n" + FIX3_README),
 ("""Rebuilt again by v13 fix 2; `1a4c754b` is superseded and
   kept as `../work/list-1a4c754b.txt`.)""", """Rebuilt again by v13 fix 2; `1a4c754b` is superseded and
   kept as `../work/list-1a4c754b.txt`. Rebuilt again by v13 fix 3; `24ef011f` is superseded and kept as
   `../work/list-24ef011f.txt`.)"""),
 ("""`dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4: `env -i` with an allowlist, `--node` for step e's runner), `machine_record`""",
  """`dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4: `env -i` with an allowlist, `--node` for step e's runner), `clean_env` (the cleared environment of every python3 call but `procs-v13.py measure`: `env -i`, `HOME`/`USER`/`LOGNAME`/`SHELL`, the system `PATH`, `TZ=UTC`, the label's folder or none), `machine_record`"""),
 ("""| 1.2.4 build, its environment (`lib-v13.sh` `dotnet_env`, every dotnet call), 35c""",
  """| 1.2.4 build, its environment (`lib-v13.sh` `dotnet_env`, every dotnet call; `clean_env`, every python3 call, run-step's `pyclean`), 35c"""),
 ("""| 7 self-test items 1-20 | `selftest-v13.sh` sections "== 1." to "== 20." (""", """| 7 self-test items 1-21 | `selftest-v13.sh` sections "== 1." to "== 21." ("""),
 ("""(2k: the planted `FAKE_TEST_TOKEN`, a control call); 16 and 18""", """(2k: the planted `FAKE_TEST_TOKEN`, a control call); 2l `clean_env` by hand, its refusals and a control call; 16 and 18"""),
 ("""18n at step e's runner), 16p-16r""", """18n at step e's runner; 18o the candidate tree's `compare_parse_corpus.py` and the pinned `classify_c.py` without the planted name, with control calls), 16p-16r"""),
 ("""20 no planted value in any recorded call or any file of the run folder)""", """20 no planted value in any recorded call or any file of the run folder; 21 no python3 call of the stage scripts outside the cleared environment but `procs-v13.py measure`, with a control copy)"""),
])

edit(spec, [
 ("""run folder (7 items 2, 16, 18 and the new 20). A new v13 list follows (6.1); the list `1a4c754b` is superseded.*
""", """run folder (7 items 2, 16, 18 and the new 20). A new v13 list follows (6.1); the list `1a4c754b` is superseded.*

*Fixed again on 2026-12-11 by v13 fix 3 (on the verifier's one problem in `s155/v13-fix2-report.md`), before RB-4;
pre-fix text `work/pre-fix-env3/spec-v13.md`. Twelve python3 calls of `run-step-v13.sh` still ran with the session's
whole environment, tokens included, among them the code of a repository tree (`compare_parse_corpus.py` from the
candidate tree, the pinned `classify_c.py`). Changed: one cleared environment, `lib-v13.sh` `clean_env`, for every
python3 call of the scripts but `procs-v13.py measure`, which starts the step itself (1.2 item 4); the self-test's fake
`compare_parse_corpus.py` and `classify_c.py` record whether the planted name is set, and the stage scripts are read for
a python3 call outside the cleared environment (7 items 2, 18, 20 and the new 21). A new v13 list follows (6.1); the
list `24ef011f` is superseded.*
"""),
 ("""   `PROBE_SECONDS`). The folder is `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one
   not strictly under `$BUILD`; the step's other tools (git, `check-step-v13.py`, `classify_c.py`,
   `compare_parse_corpus.py`), which run outside it, get the same `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`. So dotnet, MSBuild and NuGet write no scratch under
   `/tmp`, queue no telemetry and write no first-run files; NuGet's restore keeps its own folders (7.1).""",
  """   `PROBE_SECONDS`). The folder is `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one
   not strictly under `$BUILD`. So dotnet, MSBuild and NuGet write no scratch under `/tmp`, queue no telemetry and
   write no first-run files; NuGet's restore keeps its own folders (7.1).

   **The python environment** [v13 fix 3]: every python3 call of the scripts runs through `lib-v13.sh`
   `clean_env <folder|->`, the same `env -i` without the dotnet settings, the proxy or the CA files: `HOME`, `USER`,
   `LOGNAME` and `SHELL` passed when set, by name; `PATH=/usr/local/bin:/usr/bin:/bin`; `TZ=UTC`; with a folder (strictly
   under `$BUILD`, refused otherwise, rc 2) `TMPDIR`, `TMP` and `TEMP` all that folder, with `-` none of them; nothing
   else. In `run-step-v13.sh` it is `pyclean()`, `clean_env $BUILD/.tmp-<label>`, and runs the code of a repository
   tree, step a's `compare_parse_corpus.py` from the candidate tree and step b's pinned `classify_c.py` under
   `$TREE/.partc` (step e's `run_test262.py` runs in `dotnet_env --node`, as cleared), and v13's own: the seven
   `check-step-v13.py` calls and the two inline `python3 -c`. The other scripts' python3 calls run in `clean_env -`:
   `listed_by`'s inline `python3 -c`, `live()`, the machine record's process line, prestart's two `check-step-v13.py`
   calls and gate scan, the gate's scans in `run-v13.sh`, wrap's process-tree snapshot. The one exception is
   `run-v13.sh`'s `procs-v13.py measure`, which starts the step itself and so passes on its environment interface
   (1.3); every python call inside the step is cleared on its own. None of these programs reads a variable (checked by
   name: no `os.environ`, `getenv` or `tempfile` use in `check-step-v13.py`, `procs-v13.py`'s scans, or
   `compare_parse_corpus.py` and `classify_c.py` at `PARTC_COMMIT`); all they need is an argument, so no variable is
   passed beyond the four. So no token, key, credential, address, proxy or session variable reaches python. git, which
   runs no code of a tree, runs outside both with the step's exported `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`."""),
 ("""calls, the runner's among them, and none saw it (20a); `grep -rlF` of the planted value over the run folder finds
    no file, and finds the one scratch file it is written to as a control, removed at once (20b).
""", """calls, the runner's among them, and none saw it (20a); `grep -rlF` of the planted value over the run folder finds
    no file, and finds the one scratch file it is written to as a control, removed at once (20b). [v13 fix 3:] the fake
    `compare_parse_corpus.py` and `classify_c.py` add their lines too, and 20a leaves out every control kind.
21. **Every python3 call in the cleared environment** [v13 fix 3]: the stage scripts (every `.sh` but the self-test)
    are read: a python3 call (`python3` and a flag, on a line that is not a comment) must follow `clean_env <folder|->`,
    `pyclean` or `clean --node` on its line, `procs-v13.py measure` excepted: at least 20 calls, none outside them;
    run-step's `compare_parse_corpus.py` and `classify_c.py` calls through `pyclean`; and a copy of run-step with a bare
    call planted gives one finding (the control).
"""),
])
print("ok")
