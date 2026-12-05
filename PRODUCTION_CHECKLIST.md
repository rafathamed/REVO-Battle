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
- [x] Editor generator for six differentiated compact greybox arenas, spawn points, basic cover/buildings, zone visuals, ammo pickups and starter weapon pickups
- [x] Generated local player prototype with orbit camera, health, inventory, weapon, elimination and mobile input bridge
- [x] Generated live match HUD for state, timer, alive count, health, ammo and zone radius
- [x] Generated mobile touch controls for movement, look, continuous fire, reload, jump, sprint, crouch, prone and aim
- [x] Generated main menu scene before the six arenas, with practice entry, language toggle and graphics presets
- [x] Generated Start Match button, EN/AR language toggle and one-player practice flow
- [x] Lobby UI coordinator for private room codes, join/leave, microphone permission, speaker and per-player mute (SDK adapter still required)
- [x] Final duel timeout and safe draw resolution
- [x] Preserve per-weapon magazine ammo when switching weapons
- [x] Arena design briefs and production checklist

## Required before a playable online alpha
- [ ] Open and compile in the selected Unity 6 LTS editor; resolve package/API warnings.
- [ ] Verify the exact Unity editor and URP/Input System package versions against the installed editor.
- [ ] Replace generated greybox player/camera/HUD/touch controls with production prefabs, final menus, lobby and results screens; visually test all screen ratios and safe areas.
- [ ] Implement and test Photon Fusion room lifecycle, authority, replication, reconnect and host-loss behavior.
- [ ] Implement Photon Voice permissions, room voice, per-player mute and audio routing.
- [ ] Make damage, loot, zone, inventory and match state server-authoritative and cheat-resistant.
- [ ] Implement weapon-specific ammo reserves, attachments, recoil patterns, armor tiers, healing inventory, grenades and melee.
- [ ] Add and test prone, vault/climb, animation controller, hit reactions and death/respawn/spectator behavior.
- [ ] Replace prototype procedural SFX with licensed production recordings; add per-weapon identity, surface-dependent footsteps, environmental ambience and optional music; test audio mixing on devices.
- [ ] Create 20 finished character models (10 male, 10 female), rigs, animations, portraits and cosmetics.
- [ ] Replace greybox scenes with six finished compact maps and validate spawn/loot/zone fairness.
- [x] Live minimap camera/render texture and safe-zone boundary/radius display
- [x] Randomized safe-zone center offset per match
- [ ] Add next-zone preview, final-zone center fairness validation and map-specific zone tuning.
- [ ] Complete Arabic font embedding, glyph shaping and RTL layout; add full settings screens, accessibility and final UI review.
- [ ] Profile on representative low/mid/high Android devices; optimize CPU, GPU, memory, draw calls and thermal behavior.
- [ ] Configure Android signing and iOS Xcode build; test cross-platform sessions on real devices.
- [ ] Audit every third-party asset license and privacy/permission disclosure.

A checkbox is not complete merely because a placeholder or interface exists. Mark items only after implementation and verification.
