# REVO BATTLE

A Unity-based cross-platform battle-royale project foundation for Android and iOS.

## Product targets
- 2–10 players per match.
- Six compact arenas designed around 5, 15, or 30 minute match presets.
- Third-person movement with optional first-person aiming.
- Touch-first mobile controls; keyboard/mouse support for editor testing.
- Arabic and English UI foundations.
- Modular gameplay systems: movement, weapons, health, inventory, loot, zone, match flow, and network adapter.

## Important status
This repository currently contains the **source foundation and gameplay systems**, not a finished commercial game. No Android APK or iOS IPA is included. The project has not been compiled or device-tested in this environment. Photon Fusion/Voice integration requires installing the SDKs and configuring valid App IDs. Character, weapon, animation, environment, and audio production assets must be added and licensed before release.

## Open
1. Install the Unity Editor version listed in `ProjectSettings/ProjectVersion.txt`.
2. Open this folder as a Unity project.
3. Allow package resolution.
4. Use **REVO > Create Demo Arenas** to generate six editable blockout scenes.
5. Open `Assets/Scenes/Arena_Desert.unity` and press Play.
6. Configure build profiles for Android and iOS.

## Architecture
- `Assets/REVO/Scripts/Core`: match state and shared configuration.
- `Assets/REVO/Scripts/Player`: player movement and camera.
- `Assets/REVO/Scripts/Combat`: weapon definitions, firing and health.
- `Assets/REVO/Scripts/Items`: inventory and loot.
- `Assets/REVO/Scripts/World`: shrinking zone and arena data.
- `Assets/REVO/Scripts/Online`: networking integration boundary.
- `Assets/REVO/Scripts/UI`: mobile input and localization.
- `Assets/Editor`: editor tools for creating arena blockouts.

## Arena plan
1. Dustline — compact desert settlement.
2. Green Hollow — dense forest and village.
3. Frostpoint — compact snow facility.
4. Quarry 9 — rocky quarry and industrial cover.
5. Old Harbor — coastal village and docks.
6. Relay Station — compact highland communications base.

All arenas are intended to be authored as compact combat spaces, not large open-world maps.

## Networking
The included network adapter is an integration boundary only. It deliberately does not pretend to provide online matchmaking. Install Photon Fusion and Photon Voice, implement the adapter against the SDK version selected for the project, configure App IDs, and test host migration/reconnect/voice behavior with real clients before enabling online release.

## Licensing
Only add assets whose licenses permit your intended commercial distribution. Keep a third-party asset/license inventory in the repository.
