#!/usr/bin/env bash
# Uso: ./build.sh <pasta Managed do jogo> [Assembly-CSharp.dll original]
# Requer: .NET SDK 8, mono (com System.Xml.Linq), curl e unzip.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")" && pwd)"
MANAGED="$(cd "${1:?informe a pasta Cuphead_Data/Managed}" && pwd)"
ORIGINAL="$(realpath "${2:-$MANAGED/Assembly-CSharp.dll}")"
B="$ROOT/build"; ILR="$ROOT/tools/ilrepack"
rm -rf "$B"; mkdir -p "$B/patched" "$B/out"

if [ ! -f "$ILR/tools/ILRepack.exe" ]; then
  mkdir -p "$ILR"
  curl -fsSL -o "$ILR/ilrepack.zip" https://api.nuget.org/v3-flatcontainer/ilrepack/2.0.34/ilrepack.2.0.34.nupkg
  unzip -oq "$ILR/ilrepack.zip" -d "$ILR"
fi

SDK="$(dotnet --list-sdks | tail -n1 | sed -E 's/^([^ ]+) \[(.*)\]$/\2\/\1/')"
dotnet "$SDK/Roslyn/bincore/csc.dll" -nologo -noconfig -nostdlib -optimize+ -debug- -t:library \
  -out:"$B/CupheadFps.dll" -r:"$MANAGED/mscorlib.dll" -r:"$MANAGED/System.Core.dll" \
  -r:"$MANAGED/UnityEngine.CoreModule.dll" -r:"$MANAGED/UnityEngine.UIModule.dll" \
  -r:"$ORIGINAL" "$ROOT/src/Helper/CupheadFps.cs"

dotnet run --project "$ROOT/src/Patcher" -- "$MANAGED" "$ORIGINAL" "$B/CupheadFps.dll" "$B/patched/Assembly-CSharp.dll"
mono "$ILR/tools/ILRepack.exe" /ndebug "/lib:$MANAGED" "/out:$B/out/Assembly-CSharp.dll" \
  "$B/patched/Assembly-CSharp.dll" "$B/CupheadFps.dll"
echo "Pronto: $B/out/Assembly-CSharp.dll"
