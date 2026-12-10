using UnityEngine;
using UnityEngine.UI;

public sealed class AssignmentUI : MonoBehaviour
{
    public LevelSession session;
    int displayedRound=-1, displayedEnemies=-1;
    public Text hud, progress, resultText, saveStatus;
    public GameObject menuPanel, confirmationPanel, resultPanel;
    public Button pauseButton, resumeButton, resetButton, confirmButton, cancelButton, retryButton, nextButton, resultMenuButton;
    public Button[] levelButtons;
    public Slider volume; // Music slider; field retained for existing tooling.
    public Slider sfxVolume;
    public Toggle juiceToggle;
    public Button homeButton;
    public Text menuTitle;
    public Button creditsButton, closeCreditsButton;
    public GameObject creditsPanel;
    [Header("Release Sprint: ads + privacy")]
    public Button rewardButton;
    public Button privacyButton;
    [Header("Style")]
    public GameObject menuDim; // dark full-screen layer behind any open panel
    bool mainMenuShown, lastResultWon;
    string adMessage;

    void Awake()
    {
        if(juiceToggle != null) juiceToggle.onValueChanged.AddListener(JuiceSettings.SetEnabled);
        pauseButton.onClick.AddListener(() => session.SetPaused(true));
        resumeButton.onClick.AddListener(() => { if(session.InMainMenu) session.StartGame(); else session.SetPaused(false); });
        resetButton.onClick.AddListener(() => confirmationPanel.SetActive(true));
        cancelButton.onClick.AddListener(() => confirmationPanel.SetActive(false));
        confirmButton.onClick.AddListener(session.ConfirmReset);
        // Interstitials only here, between levels; Ads enforces the 3-minute gap.
        retryButton.onClick.AddListener(() => Ads.ShowInterstitialBetweenLevels(() => session.LoadLevel(LevelSession.ActiveData.levelNumber)));
        nextButton.onClick.AddListener(() => Ads.ShowInterstitialBetweenLevels(() => session.LoadLevel(LevelSession.ActiveData.levelNumber + 1)));
        if(rewardButton != null) rewardButton.onClick.AddListener(WatchRewardedAd);
        if(privacyButton != null) privacyButton.onClick.AddListener(() => Application.OpenURL(AdsConfig.PrivacyPolicyUrl));
        Loc.Changed += OnLanguageChanged;
        resultMenuButton.onClick.AddListener(() => session.SetPaused(true));
        for (int i = 0; i < levelButtons.Length; i++) {
            int level = i + 1;
            levelButtons[i].onClick.AddListener(() => session.LoadLevel(level));
        }
        volume.onValueChanged.AddListener(v => { LevelSession.Store.SetMusicVolume(v); Refresh(); });
        if(sfxVolume != null) sfxVolume.onValueChanged.AddListener(v => {LevelSession.Store.SetSfxVolume(v);Refresh();});
        if(homeButton != null) homeButton.onClick.AddListener(session.OpenMainMenu);
        if(creditsButton != null) creditsButton.onClick.AddListener(() => creditsPanel.SetActive(true));
        if(closeCreditsButton != null) closeCreditsButton.onClick.AddListener(() => creditsPanel.SetActive(false));
        if(creditsPanel != null) creditsPanel.SetActive(false);
        foreach(var button in GetComponentsInChildren<Button>(true)) button.onClick.AddListener(() => AudioManager.Play(SoundEvent.Click));
        menuPanel.SetActive(false);
        confirmationPanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    void OnDestroy() { Loc.Changed -= OnLanguageChanged; }

    void OnLanguageChanged()
    {
        displayedRound = -1; // force the HUD to rebuild in the new language
        ShowMainMenu(mainMenuShown, false);
        if (resultPanel.activeSelf) resultText.text = ResultMessage(lastResultWon);
        Refresh();
    }

    // Rewarded ad: the heart is given only inside the user-earned-reward callback,
    // never when the ad is merely closed.
    void WatchRewardedAd()
    {
        var player = FindFirstObjectByType<PlayerHealth>();
        if (player == null || player.IsDead) return;
        if (player.CurrentHealth >= player.maxHealth) { adMessage = Loc.T("ad.reward.full"); Refresh(); return; }
        if (!Ads.RewardedReady) { adMessage = Loc.T("ad.notready"); Refresh(); return; }
        bool rewarded = false;
        Ads.ShowRewarded(
            onUserEarnedReward: () => {
                rewarded = true;
                adMessage = Loc.T(player != null && player.Heal(1) ? "ad.reward.got" : "ad.reward.full");
                Refresh();
            },
            onClosed: () => { if (!rewarded) adMessage = Loc.T("ad.reward.none"); Refresh(); });
    }

    public void RefreshHUD()
    {
        var d = LevelSession.ActiveData;
        int remaining=session.RemainingEnemies;
        if(displayedRound==d.levelNumber && displayedEnemies==remaining) return;
        displayedRound=d.levelNumber; displayedEnemies=remaining;
        hud.text = Loc.F("hud", d.levelNumber, Loc.LevelName(d.levelNumber), remaining);
    }

    public void Refresh()
    {
        if (LevelSession.Store == null) return;
        Loc.EnsureInitialized();
        var d = LevelSession.Store.Data;
        if(juiceToggle != null) juiceToggle.SetIsOnWithoutNotify(!d.juiceDisabled);
        volume.SetValueWithoutNotify(d.musicVolume);
        if(sfxVolume != null) sfxVolume.SetValueWithoutNotify(d.sfxVolume);
        progress.text = Loc.F("progress", d.highestUnlockedLevel, System.Array.FindAll(d.completedLevels, value => value).Length);
        for (int i = 0; i < levelButtons.Length; i++) {
            levelButtons[i].interactable = i < d.highestUnlockedLevel;
            levelButtons[i].GetComponentInChildren<Text>().text = Loc.F("level.n", i + 1) +
                (d.completedLevels[i] ? Loc.T("level.done") : i >= d.highestUnlockedLevel ? Loc.T("level.locked") : "");
        }
        if (rewardButton != null) {
            // Rewarded ad only in the pause menu during a level, not in the main menu.
            rewardButton.gameObject.SetActive(!mainMenuShown);
            var player = FindFirstObjectByType<PlayerHealth>();
            rewardButton.interactable = player != null && !player.IsDead && !session.Completed && !session.Failed;
        }
        // Rows with a button hidden in the main menu: center the button that is left.
        if (privacyButton != null && rewardButton != null) CenterIfAlone(privacyButton.transform, rewardButton.gameObject.activeSelf, 115f);
        if (homeButton != null) CenterIfAlone(resetButton.transform, homeButton.gameObject.activeSelf, -115f);
        saveStatus.text = adMessage ?? Loc.T(LevelSession.Store.LastError == null ? "save.ok" : "save.fail");
        RefreshHUD();
    }

    public void ShowMainMenu(bool show) => ShowMainMenu(show, true);

    void ShowMainMenu(bool show, bool openPanels) {
        mainMenuShown = show;
        Loc.EnsureInitialized();
        if(menuTitle != null) menuTitle.text=Loc.T(show ? "menu.title" : "menu.title.pause");
        resumeButton.GetComponentInChildren<Text>().text=Loc.T(show ? "menu.play" : "menu.resume");
        if(homeButton != null) homeButton.gameObject.SetActive(!show);
        if(show && openPanels) {resultPanel.SetActive(false);menuPanel.SetActive(true);Ads.SetBannerVisible(true);}
        if(openPanels) Refresh(); // hides the rewarded button in the main menu
    }

    public void ShowMenu(bool show)
    {
        menuPanel.SetActive(show);
        adMessage = null;
        Ads.SetBannerVisible(show); // banner only while a menu is open, never during gameplay
        if(creditsPanel != null) creditsPanel.SetActive(false);
        confirmationPanel.SetActive(false);
        if (!show && (session.Completed || session.Failed)) Time.timeScale = 0f;
        Refresh();
    }

    public void ShowResult(bool won)
    {
        HitStop.Cancel();
        Ads.SetBannerVisible(false);
        resultPanel.SetActive(true);
        lastResultWon = won;
        resultText.text = ResultMessage(won);
        nextButton.gameObject.SetActive(won && LevelSession.ActiveData.levelNumber < 3);
        Time.timeScale = 0f;
        Refresh();
    }

    static void CenterIfAlone(Transform t, bool partnerVisible, float pairedX)
    {
        var r = (RectTransform)t;
        r.anchoredPosition = new Vector2(partnerVisible ? pairedX : 0f, r.anchoredPosition.y);
    }

    void LateUpdate()
    {
        if (menuDim == null) return;
        bool open = menuPanel.activeSelf || resultPanel.activeSelf || confirmationPanel.activeSelf || (creditsPanel != null && creditsPanel.activeSelf);
        if (menuDim.activeSelf != open) menuDim.SetActive(open);
    }

    string ResultMessage(bool won) =>
        Loc.T(won ? (LevelSession.ActiveData.levelNumber == 3 ? "result.all" : "result.win") : "result.lose");
}
