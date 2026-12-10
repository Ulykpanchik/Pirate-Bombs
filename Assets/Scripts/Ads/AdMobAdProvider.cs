#if PB_ADMOB
using System;
using GoogleMobileAds.Api;
using UnityEngine;

/// <summary>
/// Google Mobile Ads (AdMob) with Google's TEST ad unit IDs from AdsConfig.
/// Compiled only when the scripting define PB_ADMOB is set (after importing the Google Mobile Ads Unity plugin).
/// </summary>
public sealed class AdMobAdProvider : IAdProvider
{
    RewardedAd rewarded;
    InterstitialAd interstitial;
    BannerView banner;
    bool bannerWanted;
    Action rewardedClosed, interstitialClosed;

    public string Name => "AdMob (test IDs)";
    public bool RewardedReady => rewarded != null && rewarded.CanShowAd();
    public bool InterstitialReady => interstitial != null && interstitial.CanShowAd();

    public void Initialize()
    {
        // Callbacks arrive on Unity's main thread, so UI code can run inside them.
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(_ => { LoadRewarded(); LoadInterstitial(); CreateBanner(); });
    }

    void LoadRewarded()
    {
        rewarded?.Destroy();
        rewarded = null;
        RewardedAd.Load(AdsConfig.RewardedId, new AdRequest(), (ad, error) => {
            if (error != null || ad == null) { Debug.LogWarning("Rewarded failed to load: " + error); return; }
            rewarded = ad;
            ad.OnAdFullScreenContentClosed += () => FinishRewarded();
            ad.OnAdFullScreenContentFailed += e => { Debug.LogWarning("Rewarded failed to show: " + e); FinishRewarded(); };
        });
    }

    void FinishRewarded()
    {
        var closed = rewardedClosed; rewardedClosed = null;
        closed?.Invoke();
        LoadRewarded(); // preload the next one
    }

    void LoadInterstitial()
    {
        interstitial?.Destroy();
        interstitial = null;
        InterstitialAd.Load(AdsConfig.InterstitialId, new AdRequest(), (ad, error) => {
            if (error != null || ad == null) { Debug.LogWarning("Interstitial failed to load: " + error); return; }
            interstitial = ad;
            ad.OnAdFullScreenContentClosed += () => FinishInterstitial();
            ad.OnAdFullScreenContentFailed += e => { Debug.LogWarning("Interstitial failed to show: " + e); FinishInterstitial(); };
        });
    }

    void FinishInterstitial()
    {
        var closed = interstitialClosed; interstitialClosed = null;
        closed?.Invoke();
        LoadInterstitial();
    }

    void CreateBanner()
    {
        banner = new BannerView(AdsConfig.BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.OnBannerAdLoadFailed += e => Debug.LogWarning("Banner failed to load: " + e);
        banner.LoadAd(new AdRequest());
        if (bannerWanted) banner.Show(); else banner.Hide();
    }

    public void ShowRewarded(Action onUserEarnedReward, Action onClosed)
    {
        if (!RewardedReady) { onClosed?.Invoke(); return; }
        rewardedClosed = onClosed;
        // The reward is given ONLY here: the user-earned-reward callback.
        rewarded.Show(reward => onUserEarnedReward?.Invoke());
    }

    public void ShowInterstitial(Action onClosed)
    {
        if (!InterstitialReady) { onClosed?.Invoke(); return; }
        interstitialClosed = onClosed;
        interstitial.Show();
    }

    public float BannerHeightFraction => bannerWanted && banner != null && Screen.height > 0 ? banner.GetHeightInPixels() / Screen.height : 0f;

    public void SetBannerVisible(bool visible)
    {
        bannerWanted = visible;
        if (banner == null) return;
        if (visible) banner.Show(); else banner.Hide();
    }
}
#endif
