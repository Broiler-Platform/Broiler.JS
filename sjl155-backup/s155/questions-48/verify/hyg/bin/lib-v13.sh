# stub lib for the hygiene harness: hygiene constants copied verbatim from config-v13.sh
set -euo pipefail
H=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/questions-48/verify/hyg
MODEL_FAM='[Oo][Pp][Uu][Ss]|[Ss][Oo][Nn][Nn][Ee][Tt]|[Hh][Aa][Ii][Kk][Uu]|[Ff][Aa][Bb][Ll][Ee]'
MODEL_RE="(^|[^A-Za-z0-9])($MODEL_FAM)([^A-Za-z0-9]|\$)|[Cc][Ll][Aa][Uu][Dd][Ee][- ]?($MODEL_FAM)|[Cc][Ll][Aa][Uu][Dd][Ee]-[Ii][Nn][Ss][Tt][Aa][Nn][Tt]|(^|[^/A-Za-z0-9_.-])[Cc][Ll][Aa][Uu][Dd][Ee][- ]?[1-9][0-9]*([.-][0-9]+)*([^/A-Za-z0-9]|\$)"
EMAIL_RE='[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}'
BACKUP_MSG_RE='(^|/)(message-[A-Za-z0-9._-]+|backup-message|trailers)\.txt$'
REPO=/home/user/broiler.js
BACKUP_SRC=${HYG_SRC:?}; TRAILERS_FILE=$H/case/trailers.txt; BACKUP_REMOTE=none-no-push
die() { echo "$(basename "$0"): $*" >&2; exit 2; }
v13run() { local f=$1; shift; bash "$f" "$@"; }
