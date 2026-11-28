# AutoSim — Release checklist

_UNVERIFIED. Work top to bottom. Do not upload a build whose package name still contains `yourstudio`._

## Version

- [ ] Raise `versionName` and `bundleVersionCode` on `Assets/_Project/Settings/SO_ProjectConfig.asset`
- [ ] **Tools → AutoSim → Setup → Configure Android Player Settings**
- [ ] Console shows minSdk **26**, targetSdk **36**, category **Game**
- [ ] **Tools → AutoSim → Setup → Validate Project** has no FAIL on identity or SDK levels

## Keystore

- [ ] The upload keystore file is the one in `ProjectConfig.keystoreRelativePath`
- [ ] Passwords are only in Player Settings → Publishing Settings, not in the asset or git
- [ ] A second copy of the keystore and both passwords exists offline (see `docs/BUILD_PIPELINE.md`)
- [ ] You can open that backup on another disk before you ship the AAB

## Build

- [ ] `AUTOSIM_ADMOB` and `AUTOSIM_IAP` are **off** unless those packages are actually installed
- [ ] **Tools → AutoSim → Release → Audit M11** prints PASS
- [ ] **Tools → AutoSim → Setup → Build Android-Release AAB**
- [ ] `docs/build_report.md` was written and the AAB is under `Builds/Android-Release/`

## Store listing

- [ ] `docs/STORE_LISTING.md` name (30) and short description (80) pasted into Play Console
- [ ] English and Hindi full descriptions pasted
- [ ] Privacy policy URL is live and matches `SO_MonetisationSettings.privacyPolicyUrl`
- [ ] Data safety answers match the **default** column unless AdMob or IAP was compiled in
- [ ] Category **Game**
- [ ] Six 1920×1080 screenshots from **Release → Capture Store Screenshots**
- [ ] Adaptive icon foreground and background assigned. Legacy icons were not added

## Closed test

Play's production-access rule changes. Confirm the number in Play Console on the day you apply. The standing requirement for many personal accounts has been:

- [ ] Closed testing track created
- [ ] At least **12 testers** opted in
- [ ] The track has run for at least **14 consecutive days**
- [ ] Tester count and duration on the Console match the requirement shown there, not only this note

## Pre-launch report

- [ ] Open the pre-launch report for this AAB
- [ ] Crashes and ANRs reviewed
- [ ] Target API shows 36
- [ ] Any security or accessibility warning is written down in `docs/PROJECT_STATE.md` before you call the track done

M11 stays **UNVERIFIED** until a person checks these boxes.
