# AutoSim — Localization

English and Hindi strings live in one CSV and one ScriptableObject. UI labels ask `LocalizationService` for a key. They do not hard-code sentences.

## Files

| File | Role |
|---|---|
| `Assets/_Project/Localization/strings.csv` | Source. Columns: `key,en,hi`. Quote a field if it contains a comma. |
| `Assets/_Project/Localization/SO_Strings_Default.asset` | Generated `StringTable`. Created by the menu below. |
| `LocalizationService` | Reads the table, stores the locale on the save (0 English, 1 Hindi). |

## Menus

1. **Tools → AutoSim → UI → Generate Localization Tables From CSV**
2. **Tools → AutoSim → UI → Validate Localization** — every key needs English and Hindi; keys quoted in scripts must exist in the table.
3. **Tools → AutoSim → UI → Build All UI Prefabs** — also regenerates the table. One canvas per screen prefab. Running it again does not rebuild a prefab that already exists.

Put `LocalizationService` in the Boot scene and assign `SO_Strings_Default`. **Tools → AutoSim → UI → Wire M9 On Open Scene** assigns the table when that object is in the open scene.

Settings buttons call `OnClickLocaleEnglish` and `OnClickLocaleHindi`.

## Add a string

1. Add a row to `strings.csv`.
2. Run **Generate Localization Tables From CSV**.
3. On a `LocalizedLabel`, set `_key` to that row. Use TextMeshPro on the same object.

## Noto Sans Devanagari (TMP font)

The font file is not in the repo. Generate it once in the Editor. Noto Sans Devanagari is licensed under the SIL Open Font License.

1. Download **Noto Sans Devanagari** (TTF or OTF) from [Google Fonts](https://fonts.google.com/noto/specimen/Noto+Sans+Devanagari).
2. Copy the file to `Assets/_Project/Art/UI/Fonts/`. Do not commit a renamed commercial font.
3. **Window → TextMeshPro → Font Asset Creator**.
4. Source Font: the Noto file.
5. Sampling Point Size: 48. Padding: 5. Atlas 2048×2048 (drop to 1024 if the build is tight).
6. Character Set: **Unicode Range**. Include ASCII plus Devanagari:
   - `20-7E,900-97F,A8E0-A8FF`
   - That covers English punctuation, Devanagari letters, and Devanagari digits.
7. Render Mode: SDFAA. **Generate Font Atlas**, then **Save** as `Assets/_Project/Art/UI/Fonts/NotoSansDevanagari SDF.asset`.
8. Select the SDF asset. In Fallback Font Assets, add the default Liberation/TMP font if a rare glyph is missing.
9. Assign this SDF to each `LocalizedLabel._font`, or to the TMP settings default font (**Edit → Project Settings → TextMesh Pro → Settings**, Default Font Asset).

Hindi will show as boxes until this font asset is assigned. English still works with the built-in TMP font.

## Package

UI and Editor assemblies reference `Unity.TextMeshPro`. If the project manifest does not include `com.unity.textmeshpro`, add it in Package Manager (Unity 6 lists it under Unity Registry) before the first compile of M9.
