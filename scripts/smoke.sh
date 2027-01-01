#!/usr/bin/env bash
# Build, test and probe the Blazor WebAssembly demo endpoints.
# Requires the .NET 8 SDK (see global.json). Usage: scripts/smoke.sh
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet build InfoSecMath.sln -c Release
dotnet test tests/InfoSecMath.Core.Tests -c Release

LOG=$(mktemp "${TMPDIR:-/tmp}/infosec-math-2021-smoke-XXXXXX")
ASPNETCORE_URLS=http://localhost:5080 dotnet run --no-launch-profile --project demo/InfoSecMath.Demo >"$LOG" 2>&1 &
SRV=$!
trap 'kill "$SRV" 2>/dev/null || true' EXIT

ready=0
for _ in $(seq 1 60); do
  if curl -fs http://localhost:5080/ >/dev/null 2>&1; then ready=1; break; fi
  sleep 1
done
[ "$ready" -eq 1 ] || { echo "server did not start; log: $LOG"; exit 1; }

for path in _framework/dotnet.js app.js vernam rsa; do
  curl -fs "http://localhost:5080/$path" -o /dev/null
done

echo "smoke OK"
