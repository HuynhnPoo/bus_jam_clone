using System.Threading.Tasks;
using Unity.Services.LevelPlay;
using UnityEngine;

public class BannerADS
{
    private LevelPlayBannerAd bannerAd;

    private bool isRetrying;    // đang chờ retry thì không tạo thêm
    private bool isDestroyed;   // đã destroy thì dừng hết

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
        isDestroyed = true;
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
        Show();
    }

    private async void RetryLoadAfterDelay()
    {
        if (isRetrying || isDestroyed) return;   // đã có 1 lượt chờ rồi

        isRetrying = true;
        await Task.Delay(5000);
        isRetrying = false;

        if (isDestroyed) return;                 // trong lúc chờ bị destroy thì thôi
        Debug.Log("[Banner] Retry load banner...");
        Loading();
    }
    void BannerOnAdLoadFailedEvent(LevelPlayAdError error)
    {
        Debug.LogWarning($"[Banner] Load failed: {error}");
        RetryLoadAfterDelay();
    }

    void BannerOnAdClickedEvent(LevelPlayAdInfo adInfo) { }

    void BannerOnAdDisplayedEvent(LevelPlayAdInfo adInfo)
    {
    }

    void BannerOnAdDisplayFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"[LevelPlaySample] Received BannerOnAdDisplayFailedEvent With AdInfo: {adInfo} and Error: {error}");
         RetryLoadAfterDelay();
    }

    void BannerOnAdCollapsedEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdLeftApplicationEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdExpandedEvent(LevelPlayAdInfo adInfo) { }
    void BannerOnAdImpressionDataReadyEvent(LevelPlayImpressionData impressionData) { }
}