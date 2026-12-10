using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>
/// Visual pass for the menus: rounded buttons with clear roles (primary / danger / link),
/// press feedback, proper slider track + fill + round knob, bigger touch targets,
/// a dimmed background behind open panels and a cleaner order of menu rows.
/// Menu: Pirate Bombs > Assignment 14-15 > Style Menus.
/// </summary>
public static class Assignment14Style
{
    enum Role { Normal, Primary, Danger, Link, Reward }

    static readonly Color Panel = new Color(0.07f, 0.11f, 0.16f, 0.97f);
    static readonly Color Gold = new Color(1f, 0.82f, 0.42f);
    static readonly Color Soft = new Color(0.82f, 0.88f, 0.94f);
    static readonly Color NormalBtn = new Color(0.17f, 0.34f, 0.47f);
    static readonly Color PrimaryBtn = new Color(0.93f, 0.53f, 0.14f);
    static readonly Color DangerBtn = new Color(0.66f, 0.23f, 0.21f);
    static readonly Color RewardBtn = new Color(0.20f, 0.56f, 0.33f);
    static readonly Color LinkBtn = new Color(1f, 1f, 1f, 0.06f);
    static readonly Color Track = new Color(0.20f, 0.27f, 0.34f);

    static Sprite rounded, panelSprite, knob;

    [MenuItem("Pirate Bombs/Assignment 14-15/Style Menus")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new Exception("Exit Play mode first.");
        rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        panelSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        var scene = EditorSceneManager.GetActiveScene();
        var ui = Object.FindFirstObjectByType<AssignmentUI>(FindObjectsInactive.Include);
        var menu = (RectTransform)ui.menuPanel.transform;

        // Panels
        foreach (var p in new[] { ui.menuPanel, ui.resultPanel, ui.confirmationPanel, ui.creditsPanel })
            if (p != null) StylePanel(p);

        // Menu layout: main action first, settings in the middle, rare/destructive actions at the bottom.
        menu.sizeDelta = new Vector2(640, 850);
        Place(menu, "Title", 0, 372, 600, 60);
        Place(menu, "Progress", 0, 322, 580, 36);
        Place(menu, "Resume", 0, 262, 440, 66);
        Place(menu, "Level1", 0, 192, 440, 50);
        Place(menu, "Level2", 0, 136, 440, 50);
        Place(menu, "Level3", 0, 80, 440, 50);
        Place(menu, "VolumeLabel", 0, 36, 440, 30);
        Place(menu, "SoundVolume", 0, 6, 440, 40);
        Place(menu, "SfxVolumeLabel", 0, -34, 440, 30);
        Place(menu, "SfxVolume", 0, -64, 440, 40);
        Place(menu, "Juice Effects", 0, -112, 440, 48);
        Place(menu, "LangKk", -150, -166, 140, 46);
        Place(menu, "LangRu", 0, -166, 140, 46);
        Place(menu, "LangEn", 150, -166, 140, 46);
        Place(menu, "RewardedAd", -115, -224, 220, 48);
        Place(menu, "PrivacyPolicy", 115, -224, 220, 48);
        Place(menu, "ResetProgress", -115, -284, 220, 50);
        Place(menu, "MainMenu", 115, -284, 220, 50);
        Place(menu, "SaveStatus", 0, -334, 580, 30);
        Place(menu, "AudioCredits", 0, -374, 260, 40);

        // Texts
        StyleText(ui.menuTitle, 40, Gold, true);
        ui.menuTitle.resizeTextForBestFit = true; ui.menuTitle.resizeTextMinSize = 20; ui.menuTitle.resizeTextMaxSize = 40; // long pause title in kk/ru
        AddShadow(ui.menuTitle.gameObject, new Color(0, 0, 0, 0.6f), new Vector2(2, -2));
        StyleText(ui.progress, 21, Soft, false);
        StyleText(ui.saveStatus, 17, new Color(Soft.r, Soft.g, Soft.b, 0.75f), false);
        foreach (var n in new[] { "VolumeLabel", "SfxVolumeLabel" }) { var t = menu.Find(n)?.GetComponent<Text>(); if (t) StyleText(t, 20, Soft, false); }
        StyleText(ui.resultText, 34, Gold, true);
        var confirmTitle = ui.confirmationPanel.transform.Find("ConfirmTitle")?.GetComponent<Text>(); if (confirmTitle) StyleText(confirmTitle, 32, Gold, true);
        var confirmText = ui.confirmationPanel.transform.Find("ConfirmExplanation")?.GetComponent<Text>(); if (confirmText) StyleText(confirmText, 21, Soft, false);

        // Buttons by role
        foreach (var b in ui.GetComponentsInChildren<Button>(true))
        {
            if (b.GetComponent<MobileButton>() != null) continue;
            Role role = Role.Normal;
            if (b == ui.resumeButton || b == ui.nextButton) role = Role.Primary;
            else if (b == ui.resetButton || b == ui.confirmButton) role = Role.Danger;
            else if (b == ui.creditsButton || b == ui.privacyButton) role = Role.Link;
            else if (b == ui.rewardButton) role = Role.Reward;
            StyleButton(b, role);
        }
        Size(ui.pauseButton, 210, 58);
        foreach (var b in new[] { ui.nextButton, ui.retryButton, ui.resultMenuButton }) Size(b, 440, 60);
        Place(ui.resultPanel.transform, "ResultText", 0, 112, 560, 60);
        Place(ui.resultPanel.transform, "NextLevel", 0, 38, 440, 60);
        Place(ui.resultPanel.transform, "Retry", 0, -32, 440, 60);
        Place(ui.resultPanel.transform, "ResultMenu", 0, -102, 440, 60);
        ((RectTransform)ui.resultPanel.transform).sizeDelta = new Vector2(600, 350);
        Size(ui.confirmButton, 250, 64); Size(ui.cancelButton, 250, 64);

        // Sliders and toggle
        foreach (var s in new[] { ui.volume, ui.sfxVolume }) if (s != null) StyleSlider(s);
        if (ui.juiceToggle != null) StyleToggle(ui.juiceToggle);

        // Dim layer behind panels
        var safeArea = ui.menuPanel.transform.parent;
        var dimT = safeArea.Find("MenuDim");
        GameObject dim = dimT != null ? dimT.gameObject : new GameObject("MenuDim", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(safeArea, false);
        var dr = (RectTransform)dim.transform; dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = new Vector2(-600, -600); dr.offsetMax = new Vector2(600, 600);
        var di = dim.GetComponent<Image>(); di.color = new Color(0.02f, 0.03f, 0.05f, 0.6f); di.raycastTarget = true;
        // Move the dim out of the way first, then put it directly below the lowest panel.
        // (Computing the index while the dim is still above would place it one slot too high on a re-run,
        // covering the result panel and blocking its buttons.)
        dim.transform.SetAsLastSibling();
        int first = new[] { ui.resultPanel, ui.menuPanel, ui.confirmationPanel, ui.creditsPanel }.Where(p => p != null).Min(p => p.transform.GetSiblingIndex());
        dim.transform.SetSiblingIndex(first);
        dim.SetActive(false);
        ui.menuDim = dim;

        EditorUtility.SetDirty(ui);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void StylePanel(GameObject panel)
    {
        var img = panel.GetComponent<Image>();
        img.sprite = panelSprite; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 0.35f; img.color = Panel;
        var outline = Get<Outline>(panel); outline.effectColor = new Color(Gold.r, Gold.g, Gold.b, 0.45f); outline.effectDistance = new Vector2(2, -2);
    }

    static void StyleButton(Button b, Role role)
    {
        var img = b.targetGraphic as Image;
        if (img == null) img = b.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = rounded; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 0.5f;
            if (b.GetComponent<LanguageButton>() == null) // language buttons keep their own highlight color
                img.color = role == Role.Primary ? PrimaryBtn : role == Role.Danger ? DangerBtn : role == Role.Reward ? RewardBtn : role == Role.Link ? LinkBtn : NormalBtn;
            else img.color = NormalBtn;
        }
        var c = b.colors;
        c.normalColor = Color.white;
        c.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        c.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
        c.selectedColor = Color.white; // no "stuck" highlight after a tap on phones
        c.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.55f);
        c.colorMultiplier = 1f; c.fadeDuration = 0.08f;
        b.colors = c;
        b.transition = Selectable.Transition.ColorTint;
        var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
        Get<ButtonFeedback>(b.gameObject);

        var label = b.GetComponentInChildren<Text>(true);
        if (label != null)
        {
            label.fontStyle = FontStyle.Bold;
            label.color = role == Role.Link ? Gold : Color.white;
            label.resizeTextForBestFit = true; label.resizeTextMinSize = 12; label.resizeTextMaxSize = role == Role.Primary ? 28 : 23;
            var r = label.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(10, 4); r.offsetMax = new Vector2(-10, -4);
            label.raycastTarget = false;
            AddShadow(label.gameObject, new Color(0, 0, 0, 0.45f), new Vector2(1.5f, -1.5f));
        }
    }

    static void StyleSlider(Slider s)
    {
        var root = s.gameObject;
        var rootImg = root.GetComponent<Image>(); rootImg.sprite = null; rootImg.color = Color.clear; rootImg.raycastTarget = true; // tall invisible touch area
        var track = Child(root.transform, "Track", 0);
        Stretch(track, 14); var ti = Get<Image>(track.gameObject); ti.sprite = rounded; ti.type = Image.Type.Sliced; ti.pixelsPerUnitMultiplier = 0.5f; ti.color = Track; ti.raycastTarget = false;
        var area = Child(root.transform, "Fill Area", 1); Stretch(area, 14);
        var fill = Child(area, "Fill", 0);
        fill.anchorMin = Vector2.zero; fill.anchorMax = new Vector2(s.normalizedValue, 1); fill.offsetMin = fill.offsetMax = Vector2.zero;
        var fi = Get<Image>(fill.gameObject); fi.sprite = rounded; fi.type = Image.Type.Sliced; fi.pixelsPerUnitMultiplier = 0.5f; fi.color = PrimaryBtn; fi.raycastTarget = false;
        s.fillRect = fill;
        var handle = s.handleRect;
        handle.SetAsLastSibling();
        handle.anchorMin = new Vector2(handle.anchorMin.x, 0.5f); handle.anchorMax = new Vector2(handle.anchorMax.x, 0.5f);
        // Slider stretches the handle to the full slider height (anchors 0..1), so size it relative to that: 40 - 6 = 34 px.
        handle.sizeDelta = new Vector2(34, 34 - ((RectTransform)root.transform).sizeDelta.y); handle.anchoredPosition = Vector2.zero;
        var hi = handle.GetComponent<Image>(); hi.sprite = knob; hi.type = Image.Type.Simple; hi.color = Gold;
        AddShadow(handle.gameObject, new Color(0, 0, 0, 0.5f), new Vector2(0, -2));
        s.targetGraphic = hi;
        s.transition = Selectable.Transition.ColorTint;
        var c = s.colors; c.selectedColor = Color.white; c.highlightedColor = new Color(1.1f, 1.1f, 1.1f); c.pressedColor = new Color(0.85f, 0.85f, 0.85f); s.colors = c;
        var nav = s.navigation; nav.mode = Navigation.Mode.None; s.navigation = nav;
    }

    static void StyleToggle(Toggle t)
    {
        var box = t.targetGraphic as Image;
        if (box != null)
        {
            box.sprite = rounded; box.type = Image.Type.Sliced; box.pixelsPerUnitMultiplier = 0.5f; box.color = NormalBtn;
            box.rectTransform.sizeDelta = new Vector2(38, 38); box.rectTransform.anchoredPosition = new Vector2(-150, 0);
        }
        var mark = t.graphic as Image;
        // Builtin checkmark is dark grey (made for white boxes); a gold rounded fill reads clearly as ON.
        if (mark != null) { mark.sprite = rounded; mark.type = Image.Type.Sliced; mark.pixelsPerUnitMultiplier = 0.6f; mark.color = Gold; mark.rectTransform.sizeDelta = new Vector2(24, 24); }
        var label = t.GetComponentInChildren<Text>(true);
        if (label != null) { label.rectTransform.anchoredPosition = new Vector2(40, 0); label.rectTransform.sizeDelta = new Vector2(300, 44); label.color = Soft; label.fontSize = 22; }
        var nav = t.navigation; nav.mode = Navigation.Mode.None; t.navigation = nav;
        var c = t.colors; c.selectedColor = Color.white; t.colors = c;
        Get<ButtonFeedback>(t.gameObject).pressedScale = 0.97f;
    }

    static void StyleText(Text t, int size, Color color, bool bold)
    {
        if (t == null) return;
        t.fontSize = size; t.color = color; t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        if (t.resizeTextForBestFit) t.resizeTextMaxSize = size;
    }

    static void AddShadow(GameObject go, Color color, Vector2 distance)
    {
        var s = go.GetComponents<Shadow>().FirstOrDefault(x => x.GetType() == typeof(Shadow)) ?? go.AddComponent<Shadow>();
        s.effectColor = color; s.effectDistance = distance;
    }

    static RectTransform Child(Transform parent, string name, int index)
    {
        var t = parent.Find(name) as RectTransform;
        if (t == null) { t = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); t.SetParent(parent, false); }
        t.SetSiblingIndex(index);
        return t;
    }

    static void Stretch(RectTransform r, float height)
    {
        r.anchorMin = new Vector2(0, 0.5f); r.anchorMax = new Vector2(1, 0.5f);
        r.sizeDelta = new Vector2(0, height); r.anchoredPosition = Vector2.zero;
    }

    static void Place(Transform parent, string name, float x, float y, float w, float h)
    {
        var r = parent.Find(name) as RectTransform;
        if (r == null) return;
        r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h);
    }

    static void Size(Selectable s, float w, float h) { if (s != null) ((RectTransform)s.transform).sizeDelta = new Vector2(w, h); }

    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c != null ? c : go.AddComponent<T>(); }
}
