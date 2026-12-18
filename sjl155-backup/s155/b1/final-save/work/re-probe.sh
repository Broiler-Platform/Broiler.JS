#!/usr/bin/env bash
# re-probe.sh: yes/no only, for ERE features Python's re does not share, in MODEL_RE and EMAIL_RE (sourced from
# config-v13.sh as backup-v13.sh gets them; their values are never printed), and whether Python compiles each. FINAL-SAVE.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
for n in MODEL_RE EMAIL_RE; do
  v=${!n}
  for s in '[:' '\<' '\>' '\`' "\\'" '\s' '\w' '\b' '\B' '(?' '\1'; do
    case "$v" in *"$s"*) printf '%s has %s: yes\n' "$n" "$s" ;; *) printf '%s has %s: no\n' "$n" "$s" ;; esac
  done
  P="$v" python3 -I -B -c 'import os,re,warnings; warnings.simplefilter("error"); re.compile(os.environ["P"].encode()); print("python compiles: yes")' || printf 'python compiles: no\n'
done
