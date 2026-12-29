#!/bin/bash
# SessionStart hook for Broiler.JS
# Ensures a .NET SDK is available that can build the engine (10.0.400 or later) and
# that the git submodules are initialized.
set -euo pipefail

# Only run inside Claude Code on the web / remote execution environments.
if [ "${CLAUDE_CODE_REMOTE:-}" != "true" ]; then
  exit 0
fi

log() { echo "[session-start] $*" >&2; }

# Pick a privilege escalation command if we are not already root.
SUDO=""
if [ "$(id -u)" -ne 0 ]; then
  if command -v sudo >/dev/null 2>&1; then
    SUDO="sudo"
  fi
fi

have_dotnet10() {
  command -v dotnet >/dev/null 2>&1 && dotnet --list-sdks 2>/dev/null | grep -q '^10\.'
}

# ── 1. Ensure a .NET 10 SDK is present ──────────────────────────────────
if have_dotnet10; then
  log ".NET 10 SDK already present: $(dotnet --version)"
else
  log "Installing .NET 10 SDK via apt (dotnet-sdk-10.0)..."
  export DEBIAN_FRONTEND=noninteractive
  # Refresh package lists; tolerate failures from unrelated third-party PPAs
  # that may be blocked by the environment's network allowlist.
  $SUDO apt-get update >/dev/null 2>&1 || log "apt-get update reported errors (continuing)"
  $SUDO apt-get install -y dotnet-sdk-10.0

  if have_dotnet10; then
    log ".NET 10 SDK installed: $(dotnet --version)"
  else
    log "ERROR: failed to provide a .NET 10 SDK" >&2
    exit 1
  fi
fi

# ── 1b. Put a newer SDK beside it ───────────────────────────────────────
# The Ubuntu archive ships 10.0.1xx, and that cannot build the engine: the pinned
# Microsoft.Net.Compilers.Toolset 5.12.0 needs the MSBuild of 10.0.4xx or later. With an
# older SDK every build fails with MSB4062 or MSB4018, which reads like a broken build
# and is not one.
#
# The SDK comes from packages.microsoft.com, because the hosts dotnet-install.sh loads
# from are blocked under the default network access. That feed has it for Debian only, and
# apt cannot install the Debian package here, because it wants another ICU. So the hook
# only unpacks it: it holds the SDK alone, which then uses the runtime installed above.
#
# To take another version, look up its Filename and SHA256 in
# https://packages.microsoft.com/debian/13/prod/dists/trixie/main/binary-amd64/Packages.gz
# An SDK needs the runtime of its own release, so Ubuntu has to ship that one first.
SDK_VERSION="10.0.405"
SDK_PACKAGE="pool/main/d/dotnet-sdk-10.0/dotnet-sdk-10.0_10.0.405-1_amd64.deb"
SDK_SHA256="a8d5b03dc12e5bdea958d42d3bf2ed1cb6a257051e164fcc3ac4114b072476e8"

# Any SDK from 10.0.400 on will do.
newest="$(dotnet --list-sdks | sed 's/ .*//' | sort -V | tail -1)"
if ! printf '%s\n' "10.0.400" "$newest" | sort -V -C; then
  log "Installing the .NET SDK $SDK_VERSION beside $newest..."
  deb="$(mktemp --suffix=.deb)"
  root="$(dirname "$(readlink -f "$(command -v dotnet)")")"
  if curl -sSfL --connect-timeout 20 \
        "https://packages.microsoft.com/debian/13/prod/$SDK_PACKAGE" -o "$deb" \
     && echo "$SDK_SHA256  $deb" | sha256sum --check --status \
     && dpkg-deb --fsys-tarfile "$deb" \
        | $SUDO tar -x --skip-old-files -C "$root" --strip-components=4 ./usr/share/dotnet \
     && (cd / && dotnet --version >/dev/null 2>&1); then
    log ".NET SDK $SDK_VERSION installed."
  else
    # dotnet runs the newest SDK it finds. One that is incomplete or does not start would
    # hide the one that works.
    $SUDO rm -rf "$root/sdk/$SDK_VERSION"
    log "WARNING: could not install the .NET SDK $SDK_VERSION; the engine will not build (MSB4062)."
  fi
  rm -f "$deb"
fi

# Make the .NET CLI non-telemetry / first-run friendly for the session.
echo 'export DOTNET_CLI_TELEMETRY_OPTOUT=1' >> "${CLAUDE_ENV_FILE:-/dev/null}"
echo 'export DOTNET_NOLOGO=1' >> "${CLAUDE_ENV_FILE:-/dev/null}"

# ── 2. Ensure git submodules are initialized ────────────────────────────
# Broiler.ECMAScript, the shared libraries, is required to build the engine.
if [ -f "${CLAUDE_PROJECT_DIR:-.}/.gitmodules" ]; then
  log "Initializing git submodules..."
  git -C "${CLAUDE_PROJECT_DIR:-.}" submodule update --init --recursive || \
    log "WARNING: submodule update failed (continuing)"
fi

log "Done."
