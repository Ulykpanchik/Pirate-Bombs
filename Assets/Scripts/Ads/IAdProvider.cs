using System;

/// <summary>What the game needs from an ad network. AdMobAdProvider (real SDK, test IDs) or SimulatedAdProvider.</summary>
public interface IAdProvider
{
    string Name { get; }
    void Initialize();
    bool RewardedReady { get; }
    bool InterstitialReady { get; }
    /// <param name="onUserEarnedReward">Called only when the network reports the reward was earned.</param>
    /// <param name="onClosed">Always called once when the ad is gone (closed or failed to show).</param>
    void ShowRewarded(Action onUserEarnedReward, Action onClosed);
    void ShowInterstitial(Action onClosed);
    void SetBannerVisible(bool visible);
    /// <summary>Visible banner height as a fraction of the screen height (0 when hidden). Menus move up by this much.</summary>
    float BannerHeightFraction { get; }
}
