# Production checklist

## Source foundation present
- [x] Unity project structure and package manifest
- [x] Player motor and orbit camera foundations
- [x] Health, weapon definition, hitscan weapon and reload foundations
- [x] Inventory and trigger pickup foundations
- [x] Match state and shrinking-zone foundations
- [x] Mobile input bridge and safe-area fitter
- [x] Arabic/English language state foundation
- [x] Network and voice adapter boundaries
- [x] Editor command to generate six arena blockouts

## Required before a playable online alpha
- [ ] Open and compile in the selected Unity 6 LTS editor; resolve package/API warnings.
- [ ] Build actual player prefab, camera rig, touch HUD, menus, lobby and results screens.
- [ ] Implement and test Photon Fusion room lifecycle, authority, replication, reconnect and host-loss behavior.
- [ ] Implement Photon Voice permissions, room voice, per-player mute and audio routing.
- [ ] Add server-authoritative damage, loot, zone and match state.
- [ ] Add complete weapon catalogue, ammo economy, attachments, armor, healing, grenades and melee.
- [ ] Add 20 finished character models, rigs, animations and cosmetics.
- [ ] Replace greybox scenes with six finished compact maps and validate spawn/loot/zone fairness.
- [ ] Add minimap, current/next zone visualization, safe-zone boundary and final-zone selection.
- [ ] Add Arabic/English localized UI, settings persistence, graphics presets and accessibility.
- [ ] Profile on representative low/mid/high Android devices; optimize CPU, GPU, memory, draw calls and thermal behavior.
- [ ] Configure Android signing and iOS Xcode build; test cross-platform sessions on real devices.
- [ ] Audit every third-party asset license and privacy/permission disclosure.

A checkbox is not complete merely because a placeholder or interface exists. Mark items only after implementation and verification.
