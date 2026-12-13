using System.Collections;
using Unity.Services.LevelPlay;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    public CoinSpawner coinSpawner { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        if (Instance != this) return;
        canLoadBanner = PlayerPrefs.GetInt(Constans.PREF_NO_ADS, 0) <= 0;

        // Debug.Log("[LevelPlay] Enabling adapter debug logs");
        //LevelPlay.SetAdaptersDebug(true);
        LevelPlay.ValidateIntegration();
        //Debug.Log("[LevelPlaySample] LevelPlay.ValidateIntegration");
        //Debug.Log($"[LevelPlaySample] Unity version {LevelPlay.UnityVersion}");

        //Debug.Log("[LevelPlaySample] Register initialization callbacks");

        //LevelPlay.SetMetaData("is_test_device", "true");
        //LevelPlay.SetMetaData("is_test_suite", "enable");

        LevelPlay.OnInitSuccess += SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed += SdkInitializationFailedEvent;


        LevelPlay.Init(AdConfig.AppKey);
        // SDK init
        //  Debug.Log("[LevelPlaySample] LevelPlay SDK initialization");


    }
    private void OnEnable()
    {
        //PlayerPrefs.DeleteKey(Constans.PREF_NO_ADS);
        if (Instance != this) return;
        SceneManager.sceneLoaded += OnLoadScene;
    }

    void OnLoadScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == UIManager.SceneType.MainMenu.ToString())
        {
            coinSpawner = FindFirstObjectByType<CoinSpawner>(FindObjectsInactive.Include);
        }

    }


    public void Start()
    {


    }

    void EnableAds()
    {
        // LevelPlay.OnImpressionDataReady += ImpressionDataReadyEvent;
        Banner = new BannerADS(AdConfig.BannerAdUnitId);
        Banner.Init();

        Reward = new RewardADS(AdConfig.RewardedVideoAdUnitId);
        Reward.Init();

        Interstitial = new InterstitialADS(AdConfig.InterstitalAdUnitId);
        Interstitial.Init();


    }


    void SdkInitializationCompletedEvent(LevelPlayConfiguration config)
    {
        if (isAdsEnabled) return;
        //Debug.Log($"[LevelPlaySample] Received SdkInitializationCompletedEvent with Config: {config}");
        EnableAds();

        // LevelPlay.LaunchTestSuite();

        Banner?.Loading();
        // load ads
        Interstitial?.Loading();
        Reward?.Loading();

        //if (canLoadBanner)

        // Banner?.Show();
        // Banner?.Show();
        isAdsEnabled = true;
    }


    void SdkInitializationFailedEvent(LevelPlayInitError error)
    {
        Debug.Log($"[LevelPlay] Received SdkInitializationFailedEvent with Error: {error}");
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnLoadScene;

        Banner?.DestoyAds();
        Interstitial?.DestoyAds();
        Reward?.DestoyAds();
        LevelPlay.OnInitSuccess -= SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed -= SdkInitializationFailedEvent;
    }

}
