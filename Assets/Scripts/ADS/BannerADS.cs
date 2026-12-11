using Unity.Services.LevelPlay;
using UnityEngine;

public class BannerADS
{
    private LevelPlayBannerAd bannerAd;

    public BannerADS(string adUnitId)
    {
//        var configBuilder = new LevelPlayBannerAd.Config.Builder()
//            .SetSize(LevelPlayAdSize.BANNER)
//            .SetPosition(LevelPlayBannerPosition.BottomCenter)
//            .SetDisplayOnLoad(true);
//#if UNITY_ANDROID
//        configBuilder.SetRespectSafeArea(true);
//#endif
        bannerAd = new LevelPlayBannerAd(adUnitId);
    }

    public void Init()
    {
        if (bannerAd == null) return;

        bannerAd.OnAdLoaded += BannerOnAdLoadedEvent;
        bannerAd.OnAdLoadFailed += BannerOnAdLoadFailedEvent;
        bannerAd.OnAdDisplayed += BannerOnAdDisplayedEvent;
        bannerAd.OnAdDisplayFailed += BannerOnAdDisplayFailedEvent;
        bannerAd.OnAdClicked += BannerOnAdClickedEvent;
        bannerAd.OnAdCollapsed += BannerOnAdCollapsedEvent;
        bannerAd.OnAdLeftApplication += BannerOnAdLeftApplicationEvent;
        bannerAd.OnAdExpanded += BannerOnAdExpandedEvent;
        bannerAd.OnAdImpressionDataReady += BannerOnAdImpressionDataReadyEvent;
    }

    public void Loading() => bannerAd?.LoadAd();
    public void Show() => bannerAd?.ShowAd();
    public void Hide() => bannerAd?.HideAd();

    public void DestoyAds()
    {
        if (bannerAd == null) return;

        bannerAd.OnAdLoaded -= BannerOnAdLoadedEvent;
        bannerAd.OnAdLoadFailed -= BannerOnAdLoadFailedEvent;
        bannerAd.OnAdDisplayed -= BannerOnAdDisplayedEvent;
        bannerAd.OnAdDisplayFailed -= BannerOnAdDisplayFailedEvent;
        bannerAd.OnAdClicked -= BannerOnAdClickedEvent;
        bannerAd.OnAdCollapsed -= BannerOnAdCollapsedEvent;
        bannerAd.OnAdLeftApplication -= BannerOnAdLeftApplicationEvent;
        bannerAd.OnAdExpanded -= BannerOnAdExpandedEvent;
        bannerAd.OnAdImpressionDataReady -= BannerOnAdImpressionDataReadyEvent;

        bannerAd.DestroyAd();
        bannerAd = null;
    }

    void BannerOnAdLoadedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received BannerOnAdLoadedEvent With AdInfo: {adInfo}");
        Show();
    }

    void BannerOnAdLoadFailedEvent(LevelPlayAdError error)
    {
        Debug.LogError($"[LevelPlaySample] Received BannerOnAdLoadFailedEvent With Error: {error}");
    }

    void BannerOnAdClickedEvent(LevelPlayAdInfo adInfo) { }

    void BannerOnAdDisplayedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received BannerOnAdDisplayedEvent With AdInfo: {adInfo}");
    }

    void BannerOnAdDisplayFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"[LevelPlaySample] Received BannerOnAdDisplayFailedEvent With AdInfo: {adInfo} and Error: {error}");
    }

    void BannerOnAdCollapsedEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdLeftApplicationEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdExpandedEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdImpressionDataReadyEvent(LevelPlayImpressionData impressionData) { }
}