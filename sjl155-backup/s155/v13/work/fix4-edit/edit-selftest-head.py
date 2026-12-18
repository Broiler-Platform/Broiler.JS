"""v13 fix 4: selftest-v13.sh's header note, the fake dotnet's NU1015 emulation and the PARTC_COMMIT override (applied
before edit-selftest.py). Run once: python3 -I edit-selftest-head.py <selftest-v13.sh>."""
import sys
p = sys.argv[1]; s = open(p, encoding="utf-8").read()
def rep(old, new):
    global s
    assert s.count(old) == 1, old[:80]
    s = s.replace(old, new)
rep("""# call outside clean_env, pyclean or dotnet_env but procs-v13.py measure (with a control copy holding a bare call).
""", """# call outside clean_env, pyclean or dotnet_env but procs-v13.py measure (with a control copy holding a bare call).
# v13 fix 4 (RB-4's ref-b rc 5 and ref-c's 45 REFSTOP lines), section 22, from the real failing inputs copied as fixtures:
# the fake dotnet's build emulates MSBuild's import of the first Directory.Build.props above a project as far as NU1015
# needs it (a version-less PackageReference there, central versions off in the project); 22a-22e take step b with the
# real codes-aid.csproj and the real Directory.Build.props lines in the archived tree (a control build of the aid inside
# the tree gives ref-b's NU1015; run-step builds it outside, and refuses a parent folder holding such a file); 22f-22m
# take ref-c's copied trx results (theory cases sharing one cut name, keys with a backslash): every result passed reads as
# a pass, outcome lists compare as multisets, keys compare escaped, and a 35c overlay adds no twin key.
""")
rep("""  build) n=$(cat "$d/build-fails" 2>/dev/null || echo 0)
         if [ "$n" -gt 0 ]; then echo $((n - 1)) > "$d/build-fails"; echo "fake: build failed"; exit 1; fi
""", """  build) n=$(cat "$d/build-fails" 2>/dev/null || echo 0)
         if [ "$n" -gt 0 ]; then echo $((n - 1)) > "$d/build-fails"; echo "fake: build failed"; exit 1; fi
         # v13 fix 4: MSBuild imports the first Directory.Build.props found from the project's folder up to /; a
         # version-less PackageReference there in a project that turns central versions off is NU1015 at restore
         # (RB-4's ref-b: the codes aid inside the archived tree). Only that much of MSBuild is emulated.
         proj=""; shift
         while [ $# -gt 0 ]; do case "$1" in -c|-o|-f|--artifacts-path|--output|--framework) shift 2 ;; -*) shift ;; *) proj=$1; shift ;; esac; done
         [ -z "$proj" ] || [ ! -d "$proj" ] || proj=$(find "$proj" -maxdepth 1 -name '*.csproj' -print -quit)
         if [ -n "$proj" ] && [ -f "$proj" ] && grep -q '<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>' "$proj"; then
           pd=$(cd "$(dirname "$proj")" && pwd -P); pf=$pd/$(basename "$proj"); dbp=""
           while :; do if [ -f "$pd/Directory.Build.props" ]; then dbp=$pd/Directory.Build.props; break; fi; [ "$pd" != / ] || break; pd=$(dirname "$pd"); done
           nv=""; [ -z "$dbp" ] || nv=$(grep -oE '<PackageReference Include="[^"]+"[^>]*/>' "$dbp" | grep -v 'Version=' | sed -E 's/.*Include="([^"]+)".*/\\1/' | head -1)
           if [ -n "$nv" ]; then echo "$pf : error NU1015: The following PackageReference item(s) do not have a version specified: $nv"; echo "fake: Build FAILED"; exit 1; fi
         fi
""")
rep("""PARTC_COMMIT=$C1
""", """PARTC_COMMIT=\\${SELFTEST_PARTC_ENV:-$C1}
""")
open(p, "w", encoding="utf-8").write(s)
print("selftest head edited")
