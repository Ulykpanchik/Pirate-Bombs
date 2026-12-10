# Assignment 11 - Data and Saves

## Level configuration
LevelData ScriptableObjects keep balance in editable assets. The existing map, artwork, player controls, bomb prefab and enemy behaviours are reused. The original Level_1 scene is an empty alternative, so all three rounds load SampleScene.

Assets/Data/Level1Data.asset, Level2Data.asset and Level3Data.asset are assigned to the LevelSession component on the Assignment11 GameObject. LevelSession selects the saved current level before other components run Awake. Player movement, health, throws, enemy health/AI, bombs and item explosion physics read the selected asset. Runtime fields are hidden in the Inspector to avoid two competing sources of balance.

Level 1 has two enemies with one health; level 2 has three enemies with two health; level 3 has four enemies with three health. Enemy speed also increases. Existing positions are reused, ordered from left to right. Defeating all active enemies completes the round. Player death shows a retry screen and does not unlock a level. There was no scoring system, so no artificial score system was added.

Gameplay tuning numbers, including attack reach tolerance, flee safety/rest and bomb kick forces, live in the assets. Direction signs, normalized fractions, raycast tolerances, animation/VFX offsets, UI layout and save-schema constants stay in code because they are not balance settings.

## JSON progress
ProgressStore uses Unity JsonUtility because the data is small and readable, with no extra package. The file is Application.persistentDataPath/progress.json. In this Windows Editor it resolves to:
C:/Users/ulikp/AppData/LocalLow/DefaultCompany/Pirate Bombs/progress.json

The JSON includes a format marker, schema version, highest unlocked level, current level, three completion flags and master sound volume. PlayerPrefs is not used.

A missing file creates defaults and writes them immediately. Empty, malformed, incomplete, incompatible and invalid data recover to defaults. Invalid files are preserved with an .invalid- timestamp suffix when storage allows. Range, format, version, array length and progression consistency are validated. Failed reads/writes are caught; gameplay can continue with in-memory progress. Writes use a temporary file followed by a same-volume replacement, with a .bak copy of the previous save.

## Automatic saving
Save occurs on completion, selecting/retrying a level, changing the sound slider, opening the pause menu, application pause, losing focus and application quit. Losing focus also pauses gameplay; resuming is explicit. Sound volume controls AudioListener.volume. Settings work even when there is no sound currently playing.

## Reset
Pause / Menu contains Reset Progress. It opens the in-game question "Reset all progress?" with "Yes, Reset" and "Cancel". Cancel only dismisses the panel. Confirm restores defaults, saves immediately and reloads level 1, updating the HUD, locked levels and volume. The menus are real, saved Unity UI GameObjects with serialized references; listeners are bound in Awake.

## Compatibility and verification
Implemented in Unity 6000.6.3f1 using existing packages and both existing keyboard and mobile controls. SampleScene is the enabled build scene. Existing Android ARM64/IL2CPP settings and input system are preserved; package id is com.piratebombs.assignment11 and minimum Android API is 23.

SafeAreaFitter now rejects an invalid stale Device Simulator safe area. Without this check, changing from Simulator to Game view could move both existing touch controls and new menus beyond the screen.

Use Pirate Bombs > Assignment 11 > Run Verification while out of Play mode. The tests use Library/Assignment11Tests, never the real player save. They cover JSON recovery, failed storage, level data application, actual explosion damage, three completions/unlocks, settings, pause/focus, reset confirm/cancel and persistence across Play mode domain reloads. See verification.txt for the actual results. Test-assisted completion changes bomb damage only temporarily and restores the asset immediately.

## Android and video status
The APK build command was executed, but Unity reported that Android Build Support is missing. SDK/NDK Tools and OpenJDK must be installed with that module through Unity Hub for version 6000.6.3f1. No APK was produced or claimed as tested. After installation, run Pirate Bombs > Assignment 11 > Build Android APK. The intended output is Builds/Android/PirateBombs-Assignment11.apk.

The Editor-only demonstration recorder captures the running game and uses an isolated demo save. Captions identify the accelerated bomb-damage completion tests. It is excluded from builds. The recording is supporting evidence, not a claim of a full manual Android playthrough.

Two pre-existing player animation calls were corrected to the actual controller state names Player_Ground and Player_Idle. No animation assets were redesigned.


## Assignment 12 — draft for student review (2026-11-23)

- Request: I asked the agent to integrate licensed sound effects, two music tracks, mixer snapshots and saved independent sliders into the existing game.
- Agent correction: the first integration test compared Windows paths with forward slashes and failed its isolation assertion; the assertion was corrected to normalize separators. No gameplay workaround was used.
- Implementation choice to review: existing version-1 saves migrate into version 2, and a separate MusicPause group keeps snapshot attenuation independent of the Music slider.
- Implementation choice to review: warnings play at Attack entry, death plays on lethal damage, and bomb sounds cover the absent pickup mechanic; existing attack timing and balance are preserved.
- Student review pending: confirm the sound choices and phone listening/device results personally; these lines are an AI-prepared draft, not claims that the student tested or changed the game.

Layout correction during verification: the taller two-slider menu overflowed a short Editor Game view. A small MenuPanelFitter now scales menu/credits/confirmation panels inside the existing safe area, without changing gameplay controls or the CanvasScaler. Student review pending.

## Assignment 13 — 2026-12-01
- 2026-12-01: Implemented the requested juice pass in SampleScene's existing three-round architecture, as confirmed by the user; no new boss scene or level system was created.
- 2026-12-01: Preserved explosion, running, jumping and landing sprite effects plus the existing shake, audio, controls and progression; added enemy-death particles as the fifth distinct event and deliberately excluded pickup, victory and extra hit particles.
- 2026-12-01: The checkout had no custom flash graph or enemy-death effect, so added a URP Sprite Lit HitFlash graph, shared material/property-block flash and a bounded twelve-particle death burst.
- 2026-12-01: Integrated juiceDisabled into the existing version-2 JSON data as an optional field (older saves default ON); hit-stop cancellation belongs to existing pause/result/reload paths to avoid stale time restoration.
- 2026-12-01: The first headless run did not complete Play mode checks; continued verification in the regular Unity Editor. Device FPS and iPhone Profiler evidence remain physical-device tasks rather than invented results.

## Assignment 14–15 — Release Sprint (DRAFT by the agent — rewrite in your own words)
- 2026-12-10  Asked the agent to add AdMob (test IDs), ObjectPool, kz/ru/en and store assets to my game. The AdMob plugin is not imported yet, so ads go through an IAdProvider with a simulated TEST AD provider; AdMobAdProvider compiles only with PB_ADMOB.
- 2026-12-10  Rewarded heart is given only in the user-earned-reward callback; closing the test ad early gives nothing. Interstitial only on Next/Replay, 180 s apart; banner only in menus.
- 2026-12-10  Pooled the effects (explosion, dust, enemy death) instead of bombs: bombs can stay on the map extinguished, so pooling them would change gameplay.
- 2026-12-10  Agent's first language buttons turned white and hid their text, and the banner covered the bottom of the menu. Fixed: orange highlight, MenuPanelFitter moves the menu above the banner.
- 2026-12-10  Liberation Sans already in the project covers ә ғ қ ң ө ұ ү һ і, so no new font download was needed.
