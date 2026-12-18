set -uo pipefail; VFT=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/questions-48/verify/confine/err.tmp
S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155; V13=$S/v13; REF=$S/ref
CONFINE_ROOTS=("$S/b1" "$REF" "$REF-verify" "$V13/selftest")
confine() {
  local p=${1:-} what=${2:-path} r rr rl lex tail res
  if [[ "$p" != /* ]]; then echo "CONFINE-REFUSED $what '$p': not an absolute path" >&2; return 2; fi
  lex=$(realpath -m -s -- "$p"); res=$(realpath -m -- "$p")
  for r in "${CONFINE_ROOTS[@]}"; do
    rl=$(realpath -m -s -- "$r"); rr=$(realpath -m -- "$r")
    case "$lex" in "$rl"/?*) tail=${lex#"$rl"/} ;; *) continue ;; esac
    [ "$res" = "$rr/$tail" ] && return 0
    echo "CONFINE-REFUSED $what '$p': a symbolic link below $r (resolves to $res)" >&2; return 2
  done
  echo "CONFINE-REFUSED $what '$p': not under ${CONFINE_ROOTS[*]}" >&2; return 2
}
for p in /home/user/broiler.js/out /home/user/broiler.js/docs/evidence/x /home/user/broiler.js "$S/b1/../../../../../../../../home/user/broiler.js/x" /home/user/js-sjl155/x /home/user/Broiler.VM/y relative/out "$S/b1/c1/a" "$S/ref/a" "$S/ref-verify/a" "$V13/selftest/x"; do
  confine "$p" "<out>" 2>"$VFT" ; rc=$?; echo "sh rc=$rc $p :: $(cut -c1-60 "$VFT")"; done; rm -f "$VFT"
