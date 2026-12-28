#!/usr/bin/env bash
# Run after dotnet build Broiler.JS.slnx using the same configuration:
#   eng/run-tests.sh [Debug|Release] [dotnet test arguments...]
# The configuration defaults to CONFIGURATION, else Release. Arguments after it go to dotnet test as they are: CI's build
# job passes a --filter that leaves the engine corpus to its own job. The shared libraries' tests are not in the
# solution; their own repository, the submodule Broiler.ECMAScript/, runs them.
set -euo pipefail

configuration="${1:-${CONFIGURATION:-Release}}"
[ "$#" -eq 0 ] || shift
case "$configuration" in
  Debug|Release) ;;
  *) echo "Unknown configuration '$configuration'; use Debug or Release." >&2; exit 2 ;;
esac

dotnet test Broiler.JS.slnx -c "$configuration" --no-build "$@"
