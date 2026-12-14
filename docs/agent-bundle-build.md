# Agent bundle build

`just build-bundle <scene> <out> [target]` builds one scene's asset bundle with
no Editor window, paths relative to `unity/`, for example
`just build-bundle Assets/Scenes/CarbonCapture.unity Builds/Mods/UserCode/DirectCarbonCapture/Assets/CarbonCapture.unity3d StandaloneWindows64`.

## Why a twin and not a wrapper

ModKit's `Build Current Bundle` (`ModExporter.BuildSceneBundle` in
`unity/Assets/EcoModKit/Scripts/Editor/ModKitTools.cs`) asks for its output
path with `SaveFilePanel` and reports errors with `DisplayDialog`. Under
`-batchmode` both return empty, so calling it from `-executeMethod` exits 0
having built nothing. `unity/Assets/AgentTools/Editor/AgentBundleBuild.cs`
repeats its steps with the path from the command line: keep mesh tangents,
open the scene, deactivate its roots, tag the scene with the bundle name, build
with chunk compression, copy the one bundle out, restore the roots. Re-vendoring
EcoModKit means re-reading it against this twin.

The twin sits in its own Editor-only assembly (`Editor.AgentTools`), because
`Assets/Eco.Client.asmdef` would otherwise pull it into a runtime assembly.

## Preconditions

- Unity at the version in `unity/ProjectSettings/ProjectVersion.txt`, through
  `UNITY_EDITOR` or the default Hub path, with an activated licence.
- No Editor open on the project. The script refuses while
  `unity/Temp/UnityLockfile` exists.
- The first run on a checkout generates `.meta` files for `Assets/AgentTools/`.
  Commit them from that run, since Unity owns them.

Like the menu item, a build tags the scene's importer, so the scene's `.meta`
can change. Commit it with the bundle. Without `target` the build uses the
active target, as the menu item does. Which targets the Eco client needs is an
open question for the pilot (COI-4994).

CI is not wired. A hosted runner needs a Unity Personal activation from Kai's
account held as secrets, which is her call (COI-4992).
