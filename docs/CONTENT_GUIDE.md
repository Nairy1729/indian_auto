# AutoSim — Content guide

Add these without writing code. After you change an asset, run Play and confirm the checklist in `docs/PROJECT_STATE.md`. Nothing is verified until you mark it.

Create the starter assets once with **Tools → AutoSim → Setup → Create Default Data (All)**.

## Passenger personality

1. In the Project window duplicate an asset under `Assets/_Project/Data/Passengers/`, or use **Create → AutoSim → Passenger → Personality**.
2. Set `Id` (unique, no spaces), `DisplayNameEn`, and `DisplayNameHi`.
3. Set boarding time, patience (0–1), tip chance, flat-offer multiplier (0.6–1.3), and scenic-route bonus (0–1, added as a fraction of the meter estimate).
4. Dialogue fields are localisation keys, not sentences. Use `dlg_<id>_greet`, `_mid`, `_arrive`, `_complain`. The offer card shows the greeting key. Put the English and Hindi lines in your localisation table under those keys when you add one.
5. `PreferredDestinationTags` should match labels on `PassengerSpot` destinations (`office`, `market`, `temple`, `college`, `hospital`, `landmark`). The catalog prefers a personality whose tag matches the request label.
6. Tick `BlocksRearView` only when this passenger should hide the mirror after they board (the market vendor does).
7. Add the asset to the `Personalities` array on `SO_Passenger_Catalog`. If it is not on the catalog, missions will not pick it.

## Radio station

1. **Create → AutoSim → World → Radio Station**, or duplicate `SO_Radio_TownFM`.
2. Set `StationName`. Assign `Clips` (songs) and an optional `Jingle` (plays once when the station is selected). Leave clips empty only for a user-folder station.
3. Leave `ScanUserMusicFolder` off for packaged stations.
4. Add the asset to the `RadioService` stations list in the gameplay scene (the M8.5 services menu assigns Town FM and My Music). Order in that list is next/previous order.
5. Town FM ships with a short silent placeholder at `Assets/_Project/Audio/Music/AUD_Radio_Placeholder.wav`. Replace it with your own `.ogg` clip.

### My Music (player files)

`SO_Radio_MyMusic` has `ScanUserMusicFolder` enabled. At launch the game creates and reads:

`Application.persistentDataPath/Music`

On a Windows Editor that folder is under the persistent data path for the project (Console logs the full path: `My Music loaded N file(s) from ...`). On an Android device it is the app's private files directory, `Music` subfolder.

The player copies `.ogg` or `.mp3` files into that folder, then restarts the game. Other extensions are ignored. The station plays those files in file-name order. Do not put music in `StreamingAssets`; the scan does not look there.

## Festival set

1. **Create → AutoSim → World → Festival Decoration Set**.
2. Set `Id`. Leave `Prefabs` empty until art exists. `EmissiveColour` is written to the shader global `_FestivalEmissive` while the set is active. `AmbienceOverride` replaces zone loops for the duration (optional).
3. On `SO_World_Settings`, add a `Festivals` entry: start month/day, end month/day, and the set. Months are 1–12. A window that passes New Year uses a start date after the end date (for example 12/20 through 1/5).
4. `FestivalService` in the scene reads that list from today's date. The shipped Diwali window is 18 October through 5 November and points at `SO_Festival_Diwali`, which has no prefabs. Drop prefabs onto that asset when you have them; no script change is required.

## Horn clips

Assign three clips on `SO_Vehicle_PlaceholderAuto` (`HornVariantA/B/C`). The garage button cycles the saved index. Placeholder silence lives in `Assets/_Project/Audio/Horns/`. Replacing a clip does not change the physics fields on that spec.
