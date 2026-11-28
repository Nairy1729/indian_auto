# AutoSim privacy policy (template)

_Replace the bracketed fields before you publish this page. This file is a draft, not legal advice._

**Last updated:** 31 October 2026  
**App:** AutoSim: Rickshaw India  
**Contact:** [email]  
**Studio:** [legal name]

## What this app does

AutoSim is an offline-first driving game. You can play without an account. Progress (money, fuel, settings, tutorial step, consent choices) is stored on the device in the app's private save file. We do not run our own server for gameplay.

## Data stored on the device

- Game progress and settings
- Consent choices: analytics toggle (default **off**), personalised-ads toggle, age confirmation, and whether ads were removed
- Optional photos you choose to save, written under the app folder and, if you confirm, into the device gallery

Uninstalling the app deletes this local data.

## Analytics

The analytics toggle defaults to off. This project does not include an analytics SDK. Turning the toggle on only stores your choice until an analytics SDK is added in a later build.

## Advertising

The default build does **not** include an advertising SDK. Rewarded-ad calls use a null provider that shows nothing and collects nothing.

If a later build enables Google Mobile Ads (`com.google.ads.mobile`, scripting define `AUTOSIM_ADMOB`), that SDK can collect device identifiers, an advertising ID, and ad-interaction data as described by Google. Personalised ads stay off unless you opt in. A Google UMP consent form is requested only in that build, and only after the in-game 18+ gate. The privacy-policy URL inside the app must point at the published copy of this page.

Rewarded ads are not requested while a ride is active or while the vehicle is moving.

## Purchases

The default build does **not** include a billing SDK.

If a later build enables Unity In-App Purchasing (scripting define `AUTOSIM_IAP`), Google Play processes the `remove_ads` purchase. We do not receive your card number. The app stores a local flag so ads stay off. Restore uses the Play account already on the device.

## Children

AutoSim is not directed at children. The first-launch screen asks you to confirm you are 18 or older before you continue.

## SDKs in this repository today

| SDK | In the default compile? | Purpose |
|---|---|---|
| None for ads | Yes — null provider | No ad network |
| None for billing | Yes — null provider | No store billing |
| Google Mobile Ads + UMP | No — `#if AUTOSIM_ADMOB` | Rewarded ads only, if you add the package |
| Unity Purchasing | No — `#if AUTOSIM_IAP` | Non-consumable `remove_ads`, if you add the package |
| Unity engine modules | Yes | Game runtime |

## Contact

Questions about this policy: [email].
