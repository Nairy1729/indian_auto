# AutoSim — Android Build Pipeline (M0)

Unity 6 LTS · URP Mobile · reproducible via **Tools → AutoSim → Setup**.  
All steps below are **UNVERIFIED** until a human confirms them in the Editor / on device.

## Keystore (create, backup, never lose)

1. In Unity: **Edit → Project Settings → Player → Android → Publishing Settings**.
2. Enable **Custom Keystore** → **Keystore Manager…** (or create with JDK `keytool` outside Unity).
3. Create a keystore file (suggested relative path matches `ProjectConfig.keystoreRelativePath`, default `UserSettings/android.keystore`).
4. Create a key alias (default alias name in config: `autosim`).
5. Enter **keystore password** and **key alias password** only in the Editor Publishing Settings fields.
6. **Do not** put passwords in `SO_ProjectConfig`, git, chat, or CI logs.
7. **Backup** the `.keystore` / `.jks` file and both passwords offline (password manager + encrypted drive). Keep at least two copies in different places.

### Why losing the keystore is unrecoverable

Google Play (and most stores) require every update to be signed with the **same upload / app signing key** that first published the app. If you lose the keystore or its passwords, you **cannot** ship updates under the same listing. You would need a new package name and a new store listing. Treat the keystore as production-critical.

Never commit keystores under `Assets/` or the repo root. Prefer `UserSettings/` (often gitignored) or a secure vault path referenced by relative path only.

## Menu run order (human)

Run in Unity 6 with the Android module installed:

1. **Tools → AutoSim → Setup → Ensure Folder Structure**
2. **Tools → AutoSim → Setup → Create Stub Scenes (Boot/MainMenu/Garage/Town01)** (optional if already done; Create Build Profiles will call this)
3. Create / edit **`Assets/_Project/Settings/SO_ProjectConfig.asset`**  
   - Replace `packageName` so it no longer contains `yourstudio`  
   - Set `companyName`, `productName`, `versionName`, `bundleVersionCode`, keystore path, key alias  
   - Leave passwords out of the asset
4. **Tools → AutoSim → Setup → Configure Android Player Settings**  
   - Applies IL2CPP, ARM64, Vulkan→OpenGLES3, Linear, minSdk 26, targetSdk 36, store category Game (Play Console), ASTC, landscape, Incremental GC, stripping Medium, frame pacing, splash off if licence allows, keystore path/alias  
   - Console logs every value set  
   - **AAB** is not forced globally; it is applied on the **Android-Release** profile / release build menu
5. Enter keystore + key passwords in **Publishing Settings** (human).
6. **Tools → AutoSim → Setup → Create Build Profiles**  
   - Writes `Assets/Settings/Build Profiles/Android-Dev.asset` and `Android-Release.asset`  
   - Creates missing stub scenes so Validate can pass
7. **Tools → AutoSim → Setup → Validate Project** — fix any FAIL (especially `yourstudio` package name)
8. Dev install: **Tools → AutoSim → Setup → Build Android-Dev APK** → output under `Builds/Android-Dev/`
9. Release bundle: **Tools → AutoSim → Setup → Build Android-Release AAB** → `Builds/Android-Release/` (refuses if package still has `yourstudio`)

Also useful: **Setup → Apply M1 Time Settings** (`fixedDeltaTime` 0.02), **Setup → Create Default Data (All)**.

## adb install (Dev APK)

With USB debugging enabled and device authorized:

```bat
adb devices
adb install -r Builds\Android-Dev\AutoSim-Dev.apk
```

`-r` replaces an existing install. If the package name or signing key changed, uninstall first:

```bat
adb uninstall com.yourstudio.autosim
```

(Use your real package name after editing `ProjectConfig`.)

## Profiler → phone

1. Build with **Android-Dev** (Development Build + Autoconnect Profiler), or enable those in **File → Build Profiles** for the active Dev profile.
2. Phone and PC on the same network (or USB with appropriate Android player connection).
3. In Unity: **Window → Analysis → Profiler**.
4. In the Profiler target dropdown, select the running Android player (Autoconnect often attaches automatically after install/run).
5. If it does not connect: Development Build must be on; firewall must allow Unity; try USB + `adb` and rebuild with Autoconnect Profiler.

## Build Profile summary

| Profile | Output | Scenes | Notes |
|---|---|---|---|
| **Android-Dev** | APK | Boot, MainMenu, Test/DrivingTestTrack | Development, Autoconnect Profiler, `AUTOSIM_LOGS` |
| **Android-Release** | AAB | Boot, MainMenu, Garage, Gameplay/Town01_Main | No dev flags, LZ4HC on build menu, AAB when profile active |

## Related

- `docs/PROJECT_STATE.md` — M0 status
- `docs/ARCHITECTURE.md` — Tools/AutoSim conventions
- `Assets/_Project/Scripts/Core/ProjectConfig.cs` — identity SO (no passwords)
