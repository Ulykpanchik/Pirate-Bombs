# Assignment 14–15 — Release Sprint

Branch `assignment-14-15-release-sprint`. Everything up to the Publish button; nothing is published.

## What is in the project

| Part | Where | Status |
|---|---|---|
| A · Rewarded ad (+1 heart) | Pause menu → `AssignmentUI.WatchRewardedAd` → `Ads.ShowRewarded` | Heart given **only** in `onUserEarnedReward`; closing early gives nothing |
| A · Interstitial | Result screen → *Next level* / *Replay level* → `Ads.ShowInterstitialBetweenLevels` | Only between levels, `AdsConfig.InterstitialMinIntervalSeconds = 180` |
| A · Banner | `AssignmentUI.ShowMenu/ShowMainMenu` → `Ads.SetBannerVisible` | Only while a menu is open; hidden in gameplay and on the result screen. `MenuPanelFitter` moves the menu above it |
| A · Test IDs | `Assets/Scripts/Ads/AdsConfig.cs` | Google sample IDs only (`ca-app-pub-3940256099942544/...`) |
| A · Privacy policy | `docs/privacy-policy.html` (kk/ru/en), button *Privacy Policy* in the menu | Needs GitHub Pages turned on (see below) |
| B · ObjectPool | `Assets/Scripts/VFX/EffectPool.cs` (`UnityEngine.Pool.ObjectPool<GameObject>`) | Explosion, run/jump/landing dust and enemy-death particles are reused, not `Instantiate`/`Destroy`. FPS label shows `FX pool created/reused` |
| B · Release settings | *Pirate Bombs › Assignment 14-15 › Configure Android Release Settings* | IL2CPP, ARM64, App Bundle ON, version 1.0.0 code 2, id `com.ulykpanchik.piratebombs` |
| B · Signed AAB | *Pirate Bombs › Assignment 14-15 › Build Signed AAB* | Refuses to build until a keystore is selected. `*.keystore`/`*.jks` are in `.gitignore` |
| C · Languages | `Assets/Scripts/Localization/Loc.cs` (table), `LocalizedText`, `LanguageButton` | Қазақша / Русский / English buttons in the menu, choice saved in `progress.json` (`language`) |
| C · Font | `Assets/Fonts/LiberationSans.ttf` (SIL OFL 1.1) on every UI Text | Has ә ғ қ ң ө ұ ү һ і (checked) |
| C · Store page | `Deliverables/Store/` — `PirateBombs-store-page-draft.pdf`, icon 512, feature 1024×500, 4 screenshots | Drafts rendered from the game; replace screenshots with phone captures if you can |

## Script map (for the video)

```
LevelSession ──owns──► ProgressStore (progress.json: levels, volumes, juice, language)
     │                        ▲
     ▼                        │ Loc.Set saves "language"
AssignmentUI ──text──► Loc.T / Loc.F ◄── LocalizedText (static labels), LanguageButton
     │
     ├─ pause menu ──► Ads.ShowRewarded ──► onUserEarnedReward ──► PlayerHealth.Heal(1) ──► HeartUI
     ├─ Next/Replay ──► Ads.ShowInterstitialBetweenLevels (≥180 s) ──► LevelSession.LoadLevel
     └─ menu open/close ──► Ads.SetBannerVisible ──► MenuPanelFitter keeps menu above banner
Ads ──► IAdProvider: AdMobAdProvider (#if PB_ADMOB, test IDs) | SimulatedAdProvider (Editor stand-in)

Bomb.Explode ──► EffectPool.Spawn(explosion) ──► ExplosionEffect ──► EffectPool.Release
CharacterDust ──► EffectPool.Spawn(dust) ──► after animation ──► EffectPool.Release
EnemyDeathEffect ──► EffectPool.Spawn(particles) ──► RealtimeEffectLifetime ──► EffectPool.Release
```

## Steps left for you (in this order)

1. **Google Mobile Ads plugin.** Download the latest `GoogleMobileAds-*.unitypackage` from
   github.com/googleads/googleads-mobile-unity/releases and import it (Assets › Import Package).
   Then *Assets › Google Mobile Ads › Settings* → Android App ID = `ca-app-pub-3940256099942544~3347511713` (test).
   `PB_ADMOB` is added automatically when the plugin is detected; until then the game uses the
   built-in *TEST AD* screens, which follow the same rules.
2. **Keystore.** *Project Settings › Player › Android › Publishing Settings › Keystore Manager* → create a new
   keystore **outside** the project folder (e.g. `C:\Users\<you>\keys\piratebombs.keystore`), set an alias and passwords.
   Do not commit it.
3. **Build.** *Pirate Bombs › Assignment 14-15 › Build Signed AAB*. For a test APK, untick *Build App Bundle* and build once.
4. **Phones.** Install on your phone and a friend's; record the FPS label (30+), the three ad types, the language switch.
5. **Profiler.** Development build + Profiler: record *GC Alloc* while bombing with the pool (now) and on the
   previous commit (`assignment-13-juice-pass`) for the "before" screenshot.
6. **Privacy policy URL.** Merge this branch to `main`, then GitHub repo › Settings › Pages → *Deploy from branch* `main`, folder `/docs`.
   The URL becomes `https://ulykpanchik.github.io/Pirate-Bombs/privacy-policy.html` (already in `AdsConfig.PrivacyPolicyUrl`). The repository must be public.
7. **DECISIONS.md** — rewrite the draft lines below in your own words.
8. **Video 2–3 min (English, your voice):** game on the phone → script map above.

## Verification done in the Editor (10 Dec 2026)

- Scripts compile with no errors (Unity 6000.6.3f1).
- Play mode: main menu in en/ru/kk, pause menu, rewarded ad after damage → health 2/3 → 3/3 and "+1 heart" message;
  rewarded button refuses when health is full; interstitial overlay shown; banner shown only in menus.
- Pool counters moved (created/reused) after dust and explosions.
- Not verified: real AdMob SDK (plugin not imported), Android build, phone FPS.
