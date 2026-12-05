# Mobile build guide

This repository includes a manual GitHub Actions build workflow at **Actions → Mobile Build → Run workflow**.

## Required repository configuration

Add a GitHub Actions secret named `UNITY_LICENSE` containing a valid Unity license file/XML for the Unity Editor version used by this project. The workflow intentionally does not store license credentials in source control.

## Android APK

1. Select **Android** in the workflow input.
2. Start the workflow and wait for the Unity build job to finish.
3. Download the `REVO-Battle-Android-APK` artifact from the successful run.

The current build script generates a **main menu** followed by six compact **greybox/blockout** arena scenes. The arena scenes include a local player prototype, orbit camera, touch movement/look/fire/reload/jump/sprint/crouch/prone/aim controls, a live HUD, minimap, randomized shrinking safe zone, starter weapon/ammo pickups, and prototype map geometry. It exports an ARM64 APK. This remains a technical prototype, not a finished commercial game. Android signing for store distribution is not configured.

## iPhone / iOS

1. Select **iOS** in the workflow input.
2. The macOS runner exports an Xcode project as the `REVO-Battle-iOS-Xcode-Project` artifact.
3. Open that project in Xcode on macOS and configure an Apple Developer Team, signing, provisioning and any required capabilities before installing or distributing it.

Unity exports an Xcode project; this workflow does not create a signed IPA because Apple signing credentials and provisioning profiles are not configured.

## Important project limitations

- The generated arenas are greybox layouts with primitive geometry, not finished art maps.
- The current player object and gameplay systems are prototype foundations.
- Photon Fusion and Photon Voice adapters are abstract interfaces; the lobby UI layer exists, but live online multiplayer and voice are not implemented until the SDK and App ID are supplied and tested.
- The 20 character entries are data placeholders; finished character models, rigs, animation sets, portraits, polished Arabic RTL typography, final UI, final audio, server authority, anti-cheat and device QA remain production work.
- A successful APK build proves the Unity project compiled for Android; it does not prove the full online game is feature-complete or device-tested.
