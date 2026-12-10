using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>
/// Assignment 14–15 (Release Sprint): language row + Kazakh-capable font, rewarded/privacy buttons,
/// Android release settings and the PB_ADMOB define. Menu: Pirate Bombs > Assignment 14-15.
/// </summary>
[InitializeOnLoad]
public static class Assignment14Setup
{
    const string Scene = "Assets/Scenes/SampleScene.unity";
    const string FontPath = "Assets/Fonts/LiberationSans.ttf";
    const string AdMobDefine = "PB_ADMOB";
    const string Report = "Library/Assignment14-setup.txt";

    static Assignment14Setup()
    {
        EditorApplication.update += Poll;
        EditorApplication.delayCall += SyncAdMobDefine;
    }

    // Same file-command pattern as Assignment 12/13, so setup can be triggered while the Editor is open.
    static void Poll()
    {
        const string file = "Library/Assignment14-command.txt";
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(file)) return;
        string command = File.ReadAllText(file).Trim(); File.Delete(file);
        try
        {
            if (command == "setup") Configure();
            else if (command == "release") ConfigureRelease();
            else if (command == "refresh") AssetDatabase.Refresh();
            else if (command == "crop-shots") CropShots();
            else if (command == "style") Assignment14Style.Apply();
            else if (EditorApplication.isPlaying) PlayCheck(command);
            File.WriteAllText("Library/Assignment14-command-result.txt", "OK " + command);
        }
        catch (Exception e) { File.WriteAllText("Library/Assignment14-command-result.txt", e.ToString()); Debug.LogException(e); }
    }

    // Play-mode checks used while verifying the release sprint (screenshots go to Library/Assignment14Tests).
    static void PlayCheck(string command)
    {
        const string folder = "Library/Assignment14Tests";
        Directory.CreateDirectory(folder);
        var ui = Object.FindFirstObjectByType<AssignmentUI>();
        if (command.StartsWith("lang:")) Loc.Set(command == "lang:kk" ? Language.Kk : command == "lang:ru" ? Language.Ru : Language.En);
        else if (command.StartsWith("capture:")) ScreenCapture.CaptureScreenshot(folder + "/" + command.Substring(8) + ".png");
        else if (command.StartsWith("uishot:"))
        {
            // Works even when the Game view is not repainting: render the camera with the UI canvas attached to it.
            var canvas = ui.GetComponent<Canvas>();
            var mode = canvas.renderMode; var cam = canvas.worldCamera; float dist = canvas.planeDistance;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = Camera.main; canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            try { RenderCamera(folder + "/" + command.Substring(7) + ".png", Screen.width, Screen.height, Camera.main.transform.position, Camera.main.orthographicSize); }
            finally { canvas.renderMode = mode; canvas.worldCamera = cam; canvas.planeDistance = dist; }
        }
        else if (command == "win") { foreach (var e in Object.FindObjectsByType<EnemyHealth>()) e.TakeDamage(999, e.transform.position); }
        else if (command == "raycast")
        {
            // Which UI object is really on top at the centre of each visible button?
            Canvas.ForceUpdateCanvases(); // frames may not tick while the Editor is unfocused
            var sb = new StringBuilder();
            var es = UnityEngine.EventSystems.EventSystem.current;
            sb.AppendLine("eventSystem=" + (es ? es.name + " module=" + (es.currentInputModule ? es.currentInputModule.GetType().Name : "none") + " enabled=" + es.enabled : "NONE"));
            foreach (var b in Object.FindObjectsByType<Button>())
            {
                if (!b.gameObject.activeInHierarchy || b.GetComponent<MobileButton>()) continue;
                var canvas = b.GetComponentInParent<Canvas>().rootCanvas;
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, b.transform.position);
                var hits = new List<UnityEngine.EventSystems.RaycastResult>();
                if (es) es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = screen }, hits);
                sb.AppendLine(b.name + " interactable=" + b.IsInteractable() + " at " + screen + " top=" + string.Join(" > ", hits.Take(3).Select(h => h.gameObject.name)));
            }
            File.WriteAllText(folder + "/raycast.txt", sb.ToString());
        }
        else if (command == "showresult") { ui.ShowResult(true); ui.menuDim.SetActive(true); }
        else if (command == "dim")
        {
            var sb = new StringBuilder();
            sb.AppendLine("ui.menuDim=" + (ui.menuDim ? ui.menuDim.name + " active=" + ui.menuDim.activeSelf + " idx=" + ui.menuDim.transform.GetSiblingIndex() : "null"));
            foreach (Transform t in ui.menuPanel.transform.parent) sb.AppendLine("  " + t.GetSiblingIndex() + " " + t.name + " active=" + t.gameObject.activeSelf);
            foreach (var g in ui.resultPanel.GetComponentsInChildren<Graphic>(true).Concat(ui.menuPanel.GetComponentsInChildren<Graphic>(true).Take(3)).Concat(new[] { ui.menuDim.GetComponent<Graphic>() }))
                sb.AppendLine("  G " + g.name + " ray=" + g.raycastTarget + " depth=" + g.depth + " cull=" + g.canvasRenderer.cull + " active=" + g.isActiveAndEnabled + " scale=" + g.transform.lossyScale + " pos=" + g.transform.position + " canvas=" + (g.canvas ? g.canvas.name : "null") + " groups=" + string.Join(",", g.GetComponentsInParent<CanvasGroup>(true).Select(c => c.name + ":" + c.blocksRaycasts + "/" + c.interactable)));
            sb.AppendLine("menu=" + ui.menuPanel.activeSelf + " result=" + ui.resultPanel.activeSelf + " confirm=" + ui.confirmationPanel.activeSelf + " credits=" + (ui.creditsPanel && ui.creditsPanel.activeSelf) + " timeScale=" + Time.timeScale);
            File.WriteAllText(folder + "/dim.txt", sb.ToString());
        }
        else if (command == "damage") Object.FindFirstObjectByType<PlayerHealth>().TakeDamage(1);
        else if (command == "reward") ui.rewardButton.onClick.Invoke();
        else if (command == "interstitial") Ads.ShowInterstitialBetweenLevels(() => File.AppendAllText(folder + "/interstitial.txt", "continued at " + Time.realtimeSinceStartup + System.Environment.NewLine));
        else if (command == "icon") RenderCamera("Deliverables/Store/icon-512.png", 512, 512, Object.FindFirstObjectByType<PlayerHealth>().transform.position + Vector3.up * 0.3f, 1.4f);
        else if (command == "feature") RenderCamera("Deliverables/Store/feature-graphic-1024x500.png", 1024, 500, Camera.main.transform.position + Vector3.right * Camera.main.orthographicSize * 0.75f, Camera.main.orthographicSize * 0.7f);
        else if (command.StartsWith("shot:")) ShotCropped("Deliverables/Store/screenshots/" + command.Substring(5) + ".png");
        else if (command == "bomb")
        {
            var pb = Object.FindFirstObjectByType<PlayerBomb>();
            Object.Instantiate(pb.bombPrefab, pb.transform.position + Vector3.right * 1.2f, Quaternion.identity);
        }
        else if (command == "stats")
        {
            var p = Object.FindFirstObjectByType<PlayerHealth>();
            File.WriteAllText(folder + "/stats.txt", "lang=" + Loc.Current + " hp=" + (p ? p.CurrentHealth + "/" + p.maxHealth : "-") +
                " pool created=" + EffectPool.Created + " reused=" + EffectPool.Reused + " ads=" + Ads.ProviderName +
                " status='" + ui.saveStatus.text + "' hud='" + ui.hud.text.Replace("\n", " | ") + "'");
        }
    }

    // Store art drafts rendered from the real game camera (no UI).
    static void RenderCamera(string file, int width, int height, Vector3 center, float orthoSize)
    {
        var camera = Camera.main;
        var oldPos = camera.transform.position; float oldSize = camera.orthographicSize;
        var rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        try
        {
            camera.transform.position = new Vector3(center.x, center.y, oldPos.z);
            camera.orthographicSize = orthoSize;
            camera.aspect = (float)width / height;
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera, new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0); tex.Apply();
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file));
            File.WriteAllBytes(file, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
        finally
        {
            camera.transform.position = oldPos; camera.orthographicSize = oldSize; camera.ResetAspect();
            RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt);
        }
    }

    // Game view screenshot (with UI). Saved raw first (ScreenCapture writes at end of frame), then "crop-shots"
    // pads every raw shot to a ratio Google Play accepts (max 2:1).
    static void ShotCropped(string file) =>
        ScreenCapture.CaptureScreenshot("Library/Assignment14Tests/raw-" + System.IO.Path.GetFileName(file));

    static void CropShots()
    {
        Directory.CreateDirectory("Deliverables/Store/screenshots");
        foreach (var raw in Directory.GetFiles("Library/Assignment14Tests", "raw-*.png"))
        {
            var shot = new Texture2D(2, 2); shot.LoadImage(File.ReadAllBytes(raw));
            // Google Play: the long side may be at most 2x the short side. Pad (don't crop) so the HUD stays visible.
            int w = shot.width, h = shot.height, ph = Mathf.Max(h, Mathf.CeilToInt(w / 2f)), pw = Mathf.Max(w, Mathf.CeilToInt(h / 2f));
            var crop = new Texture2D(pw, ph, TextureFormat.RGB24, false);
            var fill = new Color32(38, 36, 46, 255); var pixels = new Color32[pw * ph];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = fill;
            crop.SetPixels32(pixels);
            crop.SetPixels((pw - w) / 2, (ph - h) / 2, w, h, shot.GetPixels()); crop.Apply();
            File.WriteAllBytes("Deliverables/Store/screenshots/" + System.IO.Path.GetFileName(raw).Substring(4), crop.EncodeToPNG());
            Object.DestroyImmediate(shot); Object.DestroyImmediate(crop);
        }
    }

    /// <summary>PB_ADMOB is on exactly when the Google Mobile Ads plugin is in the project.</summary>
    static void SyncAdMobDefine()
    {
        bool sdkPresent = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetType("GoogleMobileAds.Api.MobileAds", false) != null);
        foreach (var target in new[] { NamedBuildTarget.Android, NamedBuildTarget.Standalone })
        {
            var defines = PlayerSettings.GetScriptingDefineSymbols(target).Split(';').Where(d => d.Length > 0).ToList();
            bool has = defines.Contains(AdMobDefine);
            if (has == sdkPresent) continue;
            if (sdkPresent) defines.Add(AdMobDefine); else defines.Remove(AdMobDefine);
            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", defines));
            Debug.Log((sdkPresent ? "Google Mobile Ads found: added " : "Google Mobile Ads missing: removed ") + AdMobDefine + " for " + target.TargetName);
        }
    }

    [MenuItem("Pirate Bombs/Assignment 14-15/Configure UI (languages, font, ads buttons)")]
    public static void Configure()
    {
        if (EditorApplication.isPlaying) throw new Exception("Exit Play mode first.");
        var log = new StringBuilder();
        for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            if (EditorSceneManager.GetSceneAt(i).isDirty) throw new Exception("Save the open scene first (File > Save); setup will not discard unsaved changes.");
        var scene = EditorSceneManager.OpenScene(Scene);

        // 1. Font with ә ғ қ ң ө ұ ү һ і (Liberation Sans, SIL OFL 1.1) for every legacy Text.
        if (!File.Exists(FontPath))
        {
            Directory.CreateDirectory("Assets/Fonts");
            AssetDatabase.CopyAsset("Assets/TextMesh Pro/Fonts/LiberationSans.ttf", FontPath);
            AssetDatabase.ImportAsset(FontPath);
        }
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) throw new Exception("Font missing: " + FontPath);

        var ui = Object.FindFirstObjectByType<AssignmentUI>(FindObjectsInactive.Include);
        var menu = ui.menuPanel.transform;

        // 2. Make room in the existing menu panel for two new rows (MenuPanelFitter still scales it to the screen).
        menu.GetComponent<RectTransform>().sizeDelta = new Vector2(650, 850);
        var layout = new (string name, float x, float y)[] {
            ("Title",0,377),("Progress",0,325),("Level1",0,270),("Level2",0,210),("Level3",0,150),
            ("VolumeLabel",0,105),("SoundVolume",0,70),("SfxVolumeLabel",0,30),("SfxVolume",0,-5),("Juice Effects",0,-62),
            ("ResetProgress",-140,-120),("Resume",140,-120),("MainMenu",0,-183),("SaveStatus",0,-234),("AudioCredits",0,-273)};
        foreach (var item in layout) Move(menu, item.name, item.x, item.y);

        // 3. Language row: each button is written in its own language.
        var template = ui.homeButton.gameObject;
        var langs = new (string name, string label, Language lang, float x)[] {
            ("LangKk","Қазақша",Language.Kk,-170), ("LangRu","Русский",Language.Ru,0), ("LangEn","English",Language.En,170)};
        foreach (var l in langs)
        {
            var b = FindOrClone(menu, l.name, template);
            Place(b, l.x, -335, 155, 46);
            var text = b.GetComponentInChildren<Text>(); text.text = l.label;
            RemoveLocalized(text);
            var lb = Get<LanguageButton>(b);
            lb.language = l.lang;
            b.SetActive(true);
        }

        // 4. Rewarded ad + privacy policy buttons.
        var reward = FindOrClone(menu, "RewardedAd", template);
        Place(reward, -155, -395, 290, 46); reward.SetActive(true);
        ui.rewardButton = reward.GetComponent<Button>();
        SetKey(reward.GetComponentInChildren<Text>(), "ad.reward.button");
        var privacy = FindOrClone(menu, "PrivacyPolicy", template);
        Place(privacy, 155, -395, 290, 46); privacy.SetActive(true);
        ui.privacyButton = privacy.GetComponent<Button>();
        SetKey(privacy.GetComponentInChildren<Text>(), "menu.privacy");

        // 5. Clean listeners copied from the Main Menu button (it opens the main menu).
        foreach (var go in new[] { reward, privacy }.Concat(langs.Select(l => menu.Find(l.name).gameObject)))
        {
            var button = go.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
        }

        // 6. Font + LocalizedText on every static label; dynamic labels are filled by AssignmentUI.
        var dynamic = new HashSet<Text> { ui.hud, ui.progress, ui.resultText, ui.saveStatus, ui.menuTitle, ui.resumeButton.GetComponentInChildren<Text>() };
        foreach (var b in ui.levelButtons) dynamic.Add(b.GetComponentInChildren<Text>());
        var fps = Object.FindFirstObjectByType<FpsCounter>(FindObjectsInactive.Include);
        if (fps != null) { dynamic.Add(fps.label); fps.label.rectTransform.sizeDelta = new Vector2(220, 56); }
        int localized = 0;
        foreach (var text in Object.FindObjectsByType<Text>(FindObjectsInactive.Include))
        {
            text.font = font;
            EditorUtility.SetDirty(text);
            if (dynamic.Contains(text) || (text.transform.parent != null && langs.Any(l => text.transform.parent.name == l.name))) { RemoveLocalized(text); continue; }
            var existing = text.GetComponent<LocalizedText>();
            string key = existing != null && Loc.HasKey(existing.key) ? existing.key : Loc.KeyForEnglish(text.text);
            if (key == null) { if (text.text.Length > 0) log.AppendLine("Not localized (no key): '" + text.text + "' on " + Path(text.transform)); continue; }
            SetKey(text, key);
            localized++;
        }
        log.AppendLine("Font set on all Text; LocalizedText on " + localized + " labels.");

        EditorUtility.SetDirty(ui);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        ConfigureRelease(log);
        Assignment14Style.Apply(); // keep the styled layout when setup is re-run
        File.WriteAllText(Report, log.ToString());
        Debug.Log("Assignment 14-15 UI configured.\n" + log);
    }

    [MenuItem("Pirate Bombs/Assignment 14-15/Configure Android Release Settings")]
    public static void ConfigureRelease() => ConfigureRelease(null);

    static void ConfigureRelease(StringBuilder log)
    {
        PlayerSettings.productName = "Pirate Bombs";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.ulykpanchik.piratebombs");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.bundleVersion = "1.0.0";
        if (PlayerSettings.Android.bundleVersionCode < 2) PlayerSettings.Android.bundleVersionCode = 2;
        EditorUserBuildSettings.buildAppBundle = true; // .aab for Google Play
        // Release build: no development / profiler flags (use Assignment 13 > Prepare Development Profiling for profiling builds).
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.connectProfiler = false;
        AssetDatabase.SaveAssets();
        log?.AppendLine("Android: com.ulykpanchik.piratebombs, IL2CPP, ARM64, version 1.0.0 (code " + PlayerSettings.Android.bundleVersionCode + "), App Bundle ON.");
        log?.AppendLine(string.IsNullOrEmpty(PlayerSettings.Android.keystoreName)
            ? "Keystore NOT set yet: Project Settings > Player > Android > Publishing Settings > Keystore Manager."
            : "Keystore: " + PlayerSettings.Android.keystoreName);
    }

    [MenuItem("Pirate Bombs/Assignment 14-15/Build Signed AAB")]
    public static void BuildAab()
    {
        if (string.IsNullOrEmpty(PlayerSettings.Android.keystoreName) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName))
            throw new Exception("Create/select the release keystore first (Publishing Settings > Keystore Manager). The AAB must be signed.");
        ConfigureRelease(null);
        Directory.CreateDirectory("Builds/Android");
        string path = "Builds/Android/PirateBombs-" + PlayerSettings.bundleVersion + "-" + PlayerSettings.Android.bundleVersionCode + ".aab";
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, target = BuildTarget.Android, locationPathName = path, options = BuildOptions.None });
        Debug.Log("AAB build: " + result.summary.result + " → " + path + " (" + result.summary.totalSize / (1024 * 1024) + " MB)");
    }

    [MenuItem("Pirate Bombs/Assignment 14-15/Capture Store Screenshot (Play mode)")]
    public static void CaptureScreenshot()
    {
        Directory.CreateDirectory("Deliverables/Store/screenshots");
        string file = "Deliverables/Store/screenshots/screenshot-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png";
        ScreenCapture.CaptureScreenshot(file);
        Debug.Log("Saved " + file + " (Game view resolution; use 1920x1080 for the store).");
    }

    // Unity returns a fake-null for missing components in the Editor, so no '??' here.
    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c != null ? c : go.AddComponent<T>(); }

    static GameObject FindOrClone(Transform parent, string name, GameObject template)
    {
        var existing = parent.Find(name);
        if (existing != null) return existing.gameObject;
        var go = Object.Instantiate(template, parent);
        go.name = name;
        return go;
    }

    static void Place(GameObject go, float x, float y, float w, float h)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(w, h);
        var t = go.GetComponentInChildren<Text>();
        if (t != null) { t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = 22; }
    }

    static void SetKey(Text text, string key)
    {
        var loc = Get<LocalizedText>(text.gameObject);
        loc.key = key;
        // Russian and Kazakh are longer than English: shrink instead of overflowing.
        if (!text.resizeTextForBestFit) { text.resizeTextMaxSize = text.fontSize; text.resizeTextMinSize = Mathf.Max(10, text.fontSize / 2); text.resizeTextForBestFit = true; }
        text.text = Loc.T(key);
    }

    static void RemoveLocalized(Text text)
    {
        var loc = text.GetComponent<LocalizedText>();
        if (loc != null) Object.DestroyImmediate(loc);
    }

    static void Move(Transform parent, string name, float x, float y)
    {
        var child = parent.Find(name);
        if (child != null) child.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
    }

    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
