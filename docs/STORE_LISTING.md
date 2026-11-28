# AutoSim — Play Store listing draft

_UNVERIFIED. Replace the privacy URL before upload. Category is set in Play Console, not in the APK._

## Listing

| Field | Limit | Text |
|---|---|---|
| App name | 30 | AutoSim: Rickshaw India |
| Short description | 80 | Drive an Indian auto rickshaw through traffic, rain, fares, and night markets. |
| Category | — | Game |
| Full description | 4000 | See below |

App name length: 23. Short description length: 78.

### Full description (English)

Drive an Indian auto rickshaw through city traffic. AutoSim is an original driving simulator: pick up passengers, watch the fare, and keep the rickshaw moving through rain, night markets, and crowded streets.

- Auto rickshaw handling, horns, and a small rear mirror
- Indian city traffic, pedestrians, and street life
- Fares, fuel, and a garage you pay for yourself
- Hindi and English text
- Day, night, and monsoon weather

Keywords: auto rickshaw, India, Indian driving simulator, city traffic, monsoon, fare, Hindi, night market.

No account is required. The game stores progress on the device.

### Full description (Hindi)

भारतीय ऑटो रिक्शा चलाएँ। AutoSim एक मूल ड्राइविंग सिम्युलेटर है: यात्री बिठाएँ, किराया देखें, और बारिश, रात के बाज़ार, और भीड़ भरी सड़कों से रिक्शा निकालें।

- ऑटो रिक्शा का नियंत्रण, हॉर्न, और छोटा पिछला शीशा
- भारतीय शहर का ट्रैफ़िक और पैदल यात्री
- किराया, ईंधन, और अपना गैरेज
- हिन्दी और अंग्रेज़ी पाठ
- दिन, रात, और मानसून

कीवर्ड: ऑटो रिक्शा, भारत, ड्राइविंग सिम्युलेटर, ट्रैफ़िक, मानसून, किराया, हिन्दी।

## Data safety draft

Answer from the **default build** (Null ad provider, Null purchase provider). Add the AdMob column only if `AUTOSIM_ADMOB` is turned on after `com.google.ads.mobile` is installed. Add the purchase row only if `AUTOSIM_IAP` is turned on after `com.unity.purchasing` is installed.

| Question | Default (Null providers) | If AdMob is compiled in | If Unity IAP is compiled in |
|---|---|---|---|
| Data collected by our code | None. Save, settings, and consent flags stay in app storage on the device | Same local save, plus the Google Mobile Ads SDK | Same local save. The app stores a `RemoveAds` flag only |
| Device IDs / advertising ID | Not collected | Yes. Declare **Device or other IDs** | Play Billing may use the account already on the device. We do not read it |
| Approximate location | Not collected by our code | Declare only if the AdMob console request includes it. Our scripts do not read GPS | Not collected by our code |
| App activity | Not sent off the device | Ad impressions and rewarded placements | Purchase of `remove_ads` only |
| Financial info / card data | Not collected | Not collected by our code | Not collected. Google Play handles payment |
| Photos | Only if the player saves a photo. The PNG is written on the device (and to the gallery if they confirm). Not uploaded | Same | Same |
| Analytics | Toggle exists and **defaults off**. No analytics SDK is in the project | The toggle is still local. Ads SDK diagnostics are separate | Same |
| Data shared | No | Yes, with Google (advertising) | Yes, with Google Play (the purchase) |
| Data encrypted in transit | Not applicable | Per the Google Mobile Ads SDK | Per Google Play Billing |
| Users can request deletion | Uninstall removes the local save | Also follow Google's ad-data process | The Play purchase remains on the Google account |
| Directed at children | No. The consent screen requires 18+ | No | No |

Personalised ads default **off**. The in-game age gate must be accepted before a rewarded placement can run.

## Assets still to capture

- Six 1920×1080 screenshots: **Tools → AutoSim → Release → Capture Store Screenshots**
- Adaptive icon: **Tools → AutoSim → Release → Generate Adaptive Icon Placeholders**
- Feature graphic (1024×500) is not generated yet
