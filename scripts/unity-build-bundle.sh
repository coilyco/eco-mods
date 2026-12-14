#!/usr/bin/env bash
# Build one scene's asset bundle headless, through AgentBundleBuild.BuildFromCommandLine.
# Usage: unity-build-bundle.sh <scene under unity/> <output under unity/> [BuildTarget]
# Walkthrough and preconditions: docs/agent-bundle-build.md.
set -euo pipefail

scene="${1:?scene path relative to unity/, e.g. Assets/Scenes/CarbonCapture.unity}"
out="${2:?output path relative to unity/, e.g. Builds/Mods/UserCode/X/Assets/X.unity3d}"
target="${3:-}"

project="$(cd "$(dirname "$0")/../unity" && pwd)"
version="$(sed -n 's/^m_EditorVersion: //p' "$project/ProjectSettings/ProjectVersion.txt")"

editor="${UNITY_EDITOR:-}"
if [ -z "$editor" ]; then
  for candidate in \
    "/c/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe" \
    "/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity" \
    "$HOME/Unity/Hub/Editor/$version/Editor/Unity"; do
    if [ -x "$candidate" ]; then editor="$candidate"; break; fi
  done
fi
if [ -z "$editor" ]; then
  echo "no Unity $version editor found. Set UNITY_EDITOR or install $version through Unity Hub." >&2
  exit 2
fi

# An open Editor holds Temp/UnityLockfile, and a second writer corrupts the Library.
if [ -e "$project/Temp/UnityLockfile" ]; then
  echo "unity/Temp/UnityLockfile exists: an Editor holds this project. Close it first." >&2
  exit 3
fi

log="$project/Logs/agent-bundle-build.log"
mkdir -p "$project/Logs"
args=(-batchmode -quit -nographics -projectPath "$project" -logFile "$log"
  -executeMethod AgentBundleBuild.BuildFromCommandLine -scene "$scene" -out "$out")
if [ -n "$target" ]; then args+=(-target "$target"); fi

status=0
"$editor" "${args[@]}" || status=$?
grep -E "AgentBundleBuild|error CS|Exception" "$log" | tail -40 || true
if [ "$status" -ne 0 ]; then
  echo "Unity exited $status. Full log: $log" >&2
  exit "$status"
fi
test -s "$project/$out"
echo "built $out"
