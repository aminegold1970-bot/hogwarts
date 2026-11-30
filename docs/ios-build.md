# Building OpenHogwarts for iOS

This fork adds a real Unity-to-iOS pipeline to the upstream [OpenHogwarts/hogwarts](https://github.com/OpenHogwarts/hogwarts) project. It builds the actual Unity scenes (`MainMenu` and `Hogwarts`) with the Unity Editor and packages the generated Xcode project into an IPA.

## Required: Unity license

Only the Unity Editor can produce a genuine Unity iOS build with `UnityFramework.framework`, so CI requires a license. Add one of these in **Settings → Secrets and variables → Actions**:

- `UNITY_LICENSE` — contents of your Unity Personal `.ulf` file ([activation guide](https://game.ci/docs/github/activation))
- `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` — Unity Pro

Without a license the workflow fails with an explicit error and publishes no substitute IPA.

## Optional: Apple signing

The pipeline always produces `OpenHogwarts-unity-unsigned.ipa`, usable on a jailbroken device with AppSync Unified / TrollStore. To also produce a signed IPA, add:

- `APPLE_CERTIFICATE_P12` — base64 of an Apple Distribution `.p12`
- `APPLE_CERTIFICATE_PASSWORD`
- `APPLE_PROVISIONING_PROFILE` — base64 of a matching Ad Hoc / App Store profile
- `APPLE_TEAM_ID`
- `APPLE_PROFILE_NAME` — the profile's Name field
- `APPLE_BUNDLE_ID` — optional, defaults to `com.openhogwarts.hogwarts`
- `IPA_EXPORT_METHOD` — optional, `ad-hoc` (default) or `app-store`

## Run

Push to `master` or use **Actions → Build OpenHogwarts for iOS → Run workflow**. The IPA is attached to the `openhogwarts-ios-<run>` Release and uploaded as an Actions artifact.

## Note

This is a third-party, unfinished game. Gameplay/compile issues in the upstream project are outside this iOS build setup; the workflow validates structure and requires Unity to succeed before packaging.
