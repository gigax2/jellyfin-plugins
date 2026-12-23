#!/usr/bin/env bash
# build.sh <plugin> [version]   builds a plugin (the name of its folder) into <plugin>/dist/.
# Works with the .NET 8 SDK or newer; see the note in the project files.
set -euo pipefail
cd "$(dirname "$0")"
[ -d "${1:-}/src" ] || { echo "Usage: $0 <plugin> [version]   plugins: $(ls -d */src | sed 's,/src,,' | tr '\n' ' ')"; exit 1; }
rm -rf "$1/dist"
dotnet build "$1/src" -c Release -o "$1/dist" -nodeReuse:false -p:DebugType=none ${2:+-p:Version="$2"}
echo "Built $(ls "$1"/dist/Jellyfin.Plugin.*.dll)"
