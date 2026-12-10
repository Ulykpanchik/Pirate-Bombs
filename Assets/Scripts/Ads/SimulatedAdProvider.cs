using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Stand-in used until the Google Mobile Ads plugin is imported (no PB_ADMOB define).
/// It follows the same rules as AdMob: rewarded pays only after the full countdown
/// ("user earned reward"), closing early gives nothing. Clearly labelled TEST AD.
/// </summary>
public sealed class SimulatedAdProvider : IAdProvider
{
    const float RewardedSeconds = 5f, InterstitialCloseAfter = 2f;
    SimulatedAdView view;

    public string Name => "Simulated test ads";
    public bool RewardedReady => true;
    public bool InterstitialReady => true;

    public void Initialize()
    {
        var go = new GameObject("SimulatedAds");
        UnityEngine.Object.DontDestroyOnLoad(go);
        view = go.AddComponent<SimulatedAdView>();
    }

    public void ShowRewarded(Action onUserEarnedReward, Action onClosed) =>
        view.ShowFullScreen("ad.rewarded", RewardedSeconds, onUserEarnedReward, onClosed);

    public void ShowInterstitial(Action onClosed) =>
        view.ShowFullScreen("ad.interstitial", InterstitialCloseAfter, null, onClosed);

    public void SetBannerVisible(bool visible) => view.SetBanner(visible);
    public float BannerHeightFraction => view.BannerHeightFraction;
}

public sealed class SimulatedAdView : MonoBehaviour
{
    GameObject fullScreen, banner;
    Text title, countdown, bannerLabel;
    Button closeButton;
    Text closeLabel;
    string kindKey;
    double endsAt;
    bool rewardGiven, running;
    Action onReward, onClosed;

    void Awake()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // above the game UI, like a real full-screen ad
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        var font = FindAnyObjectByType<Text>()?.font ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        fullScreen = Panel("TestAd", transform, new Color(0.08f, 0.08f, 0.1f, 0.97f), Vector2.zero, Vector2.one);
        title = Label(fullScreen.transform, font, 64, new Vector2(0, 120));
        countdown = Label(fullScreen.transform, font, 40, new Vector2(0, -10));
        var close = Panel("Close", fullScreen.transform, new Color(1f, .78f, .3f), new Vector2(.5f, .5f), new Vector2(.5f, .5f));
        var rect = close.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(320, 90); rect.anchoredPosition = new Vector2(0, -170);
        closeButton = close.AddComponent<Button>();
        closeButton.onClick.AddListener(Close);
        closeLabel = Label(close.transform, font, 38, Vector2.zero); closeLabel.color = Color.black;
        fullScreen.SetActive(false);

        banner = Panel("TestBanner", transform, new Color(1f, 1f, 1f, 0.95f), new Vector2(.5f, 0), new Vector2(.5f, 0));
        var b = banner.GetComponent<RectTransform>(); b.pivot = new Vector2(.5f, 0); b.sizeDelta = new Vector2(640, 100); b.anchoredPosition = Vector2.zero;
        bannerLabel = Label(banner.transform, font, 30, Vector2.zero); bannerLabel.color = Color.black;
        banner.GetComponent<Image>().raycastTarget = false;
        banner.SetActive(false);
    }

    public void ShowFullScreen(string kind, float seconds, Action reward, Action closed)
    {
        kindKey = kind; onReward = reward; onClosed = closed; rewardGiven = false; running = true;
        endsAt = Time.realtimeSinceStartupAsDouble + seconds;
        fullScreen.SetActive(true);
        UpdateTexts();
    }

    public float BannerHeightFraction
    {
        get
        {
            if (!banner.activeSelf || Screen.height <= 0) return 0f;
            var canvas = GetComponent<Canvas>();
            return ((RectTransform)banner.transform).rect.height * canvas.scaleFactor / Screen.height;
        }
    }

    public void SetBanner(bool visible)
    {
        banner.SetActive(visible);
        if (visible) UpdateBannerText();
    }

    void OnEnable() { Loc.Changed += UpdateBannerText; }
    void OnDisable() { Loc.Changed -= UpdateBannerText; }
    void UpdateBannerText() { if (bannerLabel != null) bannerLabel.text = Loc.T("ad.test") + " · " + Loc.T("ad.banner"); }

    void Update()
    {
        if (!running) return;
        if (onReward != null && !rewardGiven && Time.realtimeSinceStartupAsDouble >= endsAt)
        {
            rewardGiven = true;
            var reward = onReward; onReward = null;
            reward(); // == AdMob's user-earned-reward callback
        }
        UpdateTexts();
    }

    void UpdateTexts()
    {
        double left = Math.Max(0, endsAt - Time.realtimeSinceStartupAsDouble);
        title.text = Loc.T("ad.test") + "\n" + Loc.T(kindKey);
        bool rewardedAd = kindKey == "ad.rewarded";
        countdown.text = rewardedAd && left > 0 ? Loc.F("ad.wait", Mathf.CeilToInt((float)left)) : "";
        // Interstitial: close appears after a short delay. Rewarded: can be closed any time (early = no reward).
        closeButton.gameObject.SetActive(rewardedAd || left <= 0);
        closeLabel.text = Loc.T("ad.close");
    }

    void Close()
    {
        if (!running) return;
        running = false;
        onReward = null; // closing early never pays
        fullScreen.SetActive(false);
        var closed = onClosed; onClosed = null;
        closed?.Invoke();
    }

    static GameObject Panel(string name, Transform parent, Color color, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>(); r.anchorMin = min; r.anchorMax = max; r.offsetMin = r.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return go;
    }

    static Text Label(Transform parent, Font font, int size, Vector2 position)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>(); r.sizeDelta = new Vector2(1400, 260); r.anchoredPosition = position;
        var t = go.GetComponent<Text>(); t.font = font; t.fontSize = size; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }
}
