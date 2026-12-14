# Pilot

Mods staged outside `Mods/UserCode/` on purpose. The C# here is type-checked
by `just build-mods` like any other mod. But eco-ops `mods-sync` installs only
`mods/Mods/`, so nothing here reaches a server. A world object stays here until
its Unity bundle exists. Without the bundle the server would offer an object the
client can't draw. It moves to `Mods/UserCode/` in the same pull request as
its bundle.

- `TrafficCone/` - the COI-4994 agent-built asset pilot.
