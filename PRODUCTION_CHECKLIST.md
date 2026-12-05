# Production checklist

## Source foundations now present (not yet Unity-compiled)
- [x] Unity project structure and package manifest
- [x] Player motor, orbit camera, touch joystick and look-area foundations
- [x] Health, armor mitigation, weapon definitions, hitscan fire and reload foundations
- [x] Inventory, ammo pickup, generic loot pickup, weighted loot table and loot spawn points
- [x] Healing item and timed grenade projectile foundations
- [x] Match state, player roster and elimination foundations
- [x] Shrinking-zone and outside-zone damage foundations
- [x] Runtime procedural audio manager with spatial weapon, footstep, reload, grenade, hit and zone-warning effects
- [x] Gameplay sound hooks connected to movement, jump/landing, weapons, damage, elimination, grenades and zone phases
- [x] Mobile input bridge, touch controls and safe-area fitter
- [x] Arabic/English language state and persistent graphics/sensitivity/volume settings
- [x] Character definition/catalog schema with validation for a 10+10 roster
- [x] Network and voice adapter boundaries plus room-code utility
- [x] Editor command to generate six compact arena blockout scenes
- [x] Arena design briefs and production checklist

## Required before a playable online alpha
- [ ] Open and compile in the selected Unity 6 LTS editor; resolve package/API warnings.
- [ ] Verify the exact Unity editor and URP/Input System package versions against the installed editor.
- [ ] Build actual player prefab, camera rig, complete touch HUD, menus, lobby and results screens.
- [ ] Implement and test Photon Fusion room lifecycle, authority, replication, reconnect and host-loss behavior.
- [ ] Implement Photon Voice permissions, room voice, per-player mute and audio routing.
- [ ] Make damage, loot, zone, inventory and match state server-authoritative and cheat-resistant.
- [ ] Implement weapon-specific ammo reserves, attachments, recoil patterns, armor tiers, healing inventory, grenades and melee.
- [ ] Add and test prone, vault/climb, animation controller, hit reactions and death/respawn/spectator behavior.
- [ ] Replace prototype procedural SFX with licensed production recordings; add per-weapon identity, surface-dependent footsteps, environmental ambience and optional music; test audio mixing on devices.
- [ ] Create 20 finished character models (10 male, 10 female), rigs, animations, portraits and cosmetics.
- [ ] Replace greybox scenes with six finished compact maps and validate spawn/loot/zone fairness.
- [ ] Add minimap, current/next zone visualization, safe-zone boundary and final-zone selection.
- [ ] Add full Arabic/English localized UI, RTL layout, settings screens and accessibility.
- [ ] Profile on representative low/mid/high Android devices; optimize CPU, GPU, memory, draw calls and thermal behavior.
- [ ] Configure Android signing and iOS Xcode build; test cross-platform sessions on real devices.
- [ ] Audit every third-party asset license and privacy/permission disclosure.

A checkbox is not complete merely because a placeholder or interface exists. Mark items only after implementation and verification.
