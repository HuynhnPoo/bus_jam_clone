using Unity.Services.LevelPlay;
using UnityEngine;

// This sample demonstrates how to use the LevelPlay SDK to load and show ads in a Unity game.
public class LevelPlaySample : SingletonBase<LevelPlaySample>
{
    [SerializeField]
    private Texture2D lpLogo;

    bool isAdsEnabled = false;
    bool canLoadBanner = true;

    public RewardADS Reward { get; private set; }
    public InterstitialADS Interstitial { get; private set; }
    public BannerADS Banner { get; private set; }

    private void OnEnable()
    {
        //PlayerPrefs.DeleteKey(Constans.PREF_NO_ADS);
    }
  /*  public void Start()
    {
        canLoadBanner = PlayerPrefs.GetInt(Constans.PREF_NO_ADS, 0) <= 0;

        LevelPlay.ValidateIntegration();
        Debug.Log("[LevelPlaySample] LevelPlay.ValidateIntegration");
        Debug.Log($"[LevelPlaySample] Unity version {LevelPlay.UnityVersion}");

        Debug.Log("[LevelPlaySample] Register initialization callbacks");

        //LevelPlay.SetMetaData("is_test_device", "true");
        //LevelPlay.SetMetaData("is_test_suite", "enable");
        
        LevelPlay.OnInitSuccess += SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed += SdkInitializationFailedEvent;
       

        LevelPlay.Init(AdConfig.AppKey);
        // SDK init
        Debug.Log("[LevelPlaySample] LevelPlay SDK initialization");

    }*/

    void EnableAds()
    {
        Reward = new RewardADS(AdConfig.RewardedVideoAdUnitId);
        Reward.Init();

        Interstitial = new InterstitialADS(AdConfig.InterstitalAdUnitId);
        Interstitial.Init();

        Banner = new BannerADS(AdConfig.BannerAdUnitId);
        Banner.Init();

    }



    void SdkInitializationCompletedEvent(LevelPlayConfiguration config)
    {

        Debug.Log($"[LevelPlaySample] Received SdkInitializationCompletedEvent with Config: {config}");
        EnableAds();

        LevelPlay.LaunchTestSuite();

        // load ads
        Interstitial?.Loading();
        Reward?.Loading();

        if (canLoadBanner)
            Banner?.Loading();

        isAdsEnabled = true;
    }

    void SdkInitializationFailedEvent(LevelPlayInitError error)
    {
        Debug.Log($"[LevelPlaySample] Received SdkInitializationFailedEvent with Error: {error}");
    }

    private void OnDisable()
    {
        Banner?.DestoyAds();
        Interstitial?.DestoyAds();
        Reward?.DestoyAds();
        LevelPlay.OnInitSuccess -= SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed -= SdkInitializationFailedEvent;
    }
}
