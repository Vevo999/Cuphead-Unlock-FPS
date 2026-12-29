#!/usr/bin/env bash
# Runs an installer against a fake game folder made of the signature stubs, with no game files.
# The merge step must succeed and the patch step must then refuse the unknown game, leaving the folder untouched.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
GAME="$(mktemp -d)"
MANAGED="$GAME/Cuphead_Data/Managed"
mkdir -p "$MANAGED"
cp "$ROOT"/src/Helper/bin/Release/net35/{Assembly-CSharp,UnityEngine.CoreModule,UnityEngine.UIModule,UnityEngine.Physics2DModule}.dll "$MANAGED/"
cp "$HOME/.nuget/packages/microsoft.netframework.referenceassemblies.net35/1.0.3/build/.NETFramework/v3.5"/{mscorlib,System.Core}.dll "$MANAGED/"
before="$(cd "$MANAGED" && sha256sum -- *)"
folder="$GAME"
command -v cygpath >/dev/null && folder="$(cygpath -w "$GAME")"
code=0
"$@" --install "$folder" 2>"$GAME/log.txt" || code=$?
cat "$GAME/log.txt"
[ "$code" = 1 ]
grep -q "caps 0" "$GAME/log.txt"
[ "$before" = "$(cd "$MANAGED" && sha256sum -- *)" ]
code=0
"$@" --install "$folder/missing" 2>/dev/null || code=$?
[ "$code" = 1 ]
echo "smoke test passed"
