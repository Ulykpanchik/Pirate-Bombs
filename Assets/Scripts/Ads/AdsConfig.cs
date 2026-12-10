/// <summary>
/// Ad unit IDs and ad rules in one place.
/// ONLY Google's public TEST IDs are used (developers.google.com/admob/unity/test-ads).
/// Never put a real ad unit ID here while testing.
/// </summary>
public static class AdsConfig
{
    // Google sample AdMob App ID for Android. Set the same value in Assets > Google Mobile Ads > Settings.
    public const string TestAppIdAndroid = "ca-app-pub-3940256099942544~3347511713";

    public const string BannerId       = "ca-app-pub-3940256099942544/6300978111"; // test banner
    public const string InterstitialId = "ca-app-pub-3940256099942544/1033173712"; // test interstitial
    public const string RewardedId     = "ca-app-pub-3940256099942544/5224354917"; // test rewarded

    /// <summary>Interstitials are shown only between levels and at least this many seconds apart.</summary>
    public const float InterstitialMinIntervalSeconds = 180f;

    /// <summary>Public privacy policy page (docs/privacy-policy.html published with GitHub Pages).</summary>
    public const string PrivacyPolicyUrl = "https://ulykpanchik.github.io/Pirate-Bombs/privacy-policy.html";
}
