using System;
using UnityEngine;

/// <summary>
/// Game-facing ad rules:
///  - Rewarded: the bonus is granted only in onUserEarnedReward.
///  - Interstitial: only from the between-levels result screen, at least 3 minutes apart.
///  - Banner: only while a menu is open (AssignmentUI calls SetBannerVisible).
/// </summary>
public static class Ads
{
    static IAdProvider provider;
    static float lastInterstitialTime = float.NegativeInfinity;
    static bool showingFullScreen;

    public static string ProviderName => Provider.Name;
    public static bool RewardedReady => !showingFullScreen && Provider.RewardedReady;

    static IAdProvider Provider
    {
        get
        {
            if (provider == null)
            {
#if PB_ADMOB
                provider = new AdMobAdProvider();
#else
                provider = new SimulatedAdProvider();
#endif
                provider.Initialize();
            }
            return provider;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { provider = null; lastInterstitialTime = float.NegativeInfinity; showingFullScreen = false; }

    // Start loading ads as soon as the game starts so they are ready when needed.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { _ = Provider; }

    public static void ShowRewarded(Action onUserEarnedReward, Action onClosed)
    {
        if (!RewardedReady) { onClosed?.Invoke(); return; }
        showingFullScreen = true;
        Provider.ShowRewarded(onUserEarnedReward, () => { showingFullScreen = false; onClosed?.Invoke(); });
    }

    /// <summary>Called by Next level / Replay level. Runs <paramref name="continueToLevel"/> after the ad, or at once.</summary>
    public static void ShowInterstitialBetweenLevels(Action continueToLevel)
    {
        float now = Time.realtimeSinceStartup;
        bool intervalOk = now - lastInterstitialTime >= AdsConfig.InterstitialMinIntervalSeconds;
        if (showingFullScreen || !intervalOk || !Provider.InterstitialReady) { continueToLevel?.Invoke(); return; }
        lastInterstitialTime = now;
        showingFullScreen = true;
        SetBannerVisible(false);
        Provider.ShowInterstitial(() => { showingFullScreen = false; continueToLevel?.Invoke(); });
    }

    public static float SecondsUntilNextInterstitial =>
        Mathf.Max(0f, AdsConfig.InterstitialMinIntervalSeconds - (Time.realtimeSinceStartup - lastInterstitialTime));

    public static float BannerHeightFraction => provider == null ? 0f : provider.BannerHeightFraction;

    public static void SetBannerVisible(bool visible) => Provider.SetBannerVisible(visible && !showingFullScreen);
}
