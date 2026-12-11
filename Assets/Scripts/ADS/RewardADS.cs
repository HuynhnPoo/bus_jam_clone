using System;
using System.Collections;
using Unity.Services.LevelPlay;
using UnityEngine;

public class RewardADS
{
    private readonly string adUnitId;
    private LevelPlayRewardedAd rewardedVideoAd;
    public Action<string, int> OnRewardCompleted;

    private bool hasPendingReward;
    private string pendingRewardName;
    private int pendingRewardAmount;
    private string currentPlacement;
    private Coroutine waitRoutine;

    // thơi gima để khơi tao tiếp ads
    private bool isWaitingNextAd;
    private float nextTime = 0;
    private  float duration = 4;

    public RewardADS(string ID)
    {
        adUnitId = ID;
        rewardedVideoAd = new LevelPlayRewardedAd(ID);
    }

    public void ShowingAds(string placeName = null)
    {
        if (rewardedVideoAd != null && rewardedVideoAd.IsAdReady())
        {
            ResetPendingReward();
            currentPlacement = placeName;

            Debug.Log($"[LevelPlaySample] Showing Rewarded Video Ad | Placement: {currentPlacement}");

            if (!string.IsNullOrEmpty(placeName))
                rewardedVideoAd.ShowAd(placeName);
            else
                rewardedVideoAd.ShowAd();
        }
        else
        {
            Debug.LogWarning($"[LevelPlaySample] Rewarded Ad chưa sẵn sàng | Placement: {placeName}");
        }
    }

    public void Loading() => rewardedVideoAd?.LoadAd();
    public void DestoyAds()
    {
        if (rewardedVideoAd == null) return;

        rewardedVideoAd.OnAdLoaded -= RewardedVideoOnLoadedEvent;
        rewardedVideoAd.OnAdLoadFailed -= RewardedVideoOnAdLoadFailedEvent;
        rewardedVideoAd.OnAdDisplayed -= RewardedVideoOnAdDisplayedEvent;
        rewardedVideoAd.OnAdDisplayFailed -= RewardedVideoOnAdDisplayedFailedEvent;
        rewardedVideoAd.OnAdRewarded -= RewardedVideoOnAdRewardedEvent;
        rewardedVideoAd.OnAdClicked -= RewardedVideoOnAdClickedEvent;
        rewardedVideoAd.OnAdClosed -= RewardedVideoOnAdClosedEvent;
        rewardedVideoAd.OnAdInfoChanged -= RewardedVideoOnAdInfoChangedEvent;
        rewardedVideoAd.OnAdImpressionDataReady -= RewardedVideoOnAdImpressionDataReadyEvent;
        rewardedVideoAd?.DestroyAd();
        rewardedVideoAd = null;
    }

    public void Init()
    {
        if (rewardedVideoAd == null) return;

        rewardedVideoAd.OnAdLoaded += RewardedVideoOnLoadedEvent;
        rewardedVideoAd.OnAdLoadFailed += RewardedVideoOnAdLoadFailedEvent;
        rewardedVideoAd.OnAdDisplayed += RewardedVideoOnAdDisplayedEvent;
        rewardedVideoAd.OnAdDisplayFailed += RewardedVideoOnAdDisplayedFailedEvent;
        rewardedVideoAd.OnAdRewarded += RewardedVideoOnAdRewardedEvent;
        rewardedVideoAd.OnAdClicked += RewardedVideoOnAdClickedEvent;
        rewardedVideoAd.OnAdClosed += RewardedVideoOnAdClosedEvent;
        rewardedVideoAd.OnAdInfoChanged += RewardedVideoOnAdInfoChangedEvent;
        rewardedVideoAd.OnAdImpressionDataReady += RewardedVideoOnAdImpressionDataReadyEvent;
    }


    void NextRewardADS()
    {
        if (isWaitingNextAd) return;
       isWaitingNextAd = true;
      //  nextTime =Time.unscaledTime+duration;
        DestoyAds();
        //rewardedVideoAd = new LevelPlayRewardedAd(adUnitId);

        //Init();
        //Loading();
        waitRoutine = LevelPlaySample.Instance.StartCoroutine(CreateRewardRoutine());
    }

    IEnumerator CreateRewardRoutine()
    {
        yield return new WaitForSecondsRealtime(duration);

        rewardedVideoAd = new LevelPlayRewardedAd(adUnitId);
        Init();
        Loading();

        isWaitingNextAd = false;
        waitRoutine = null;
    }


    private void ResetPendingReward()
    {
        hasPendingReward = false;
        pendingRewardName = null;
        pendingRewardAmount = 0;
    }

    #region Hàm khởi tạo reward

    void RewardedVideoOnLoadedEvent(LevelPlayAdInfo adInfo)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnLoadedEvent With AdInfo: {adInfo}");
    }

    void RewardedVideoOnAdLoadFailedEvent(LevelPlayAdError error)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdLoadFailedEvent With Error: {error}");
    }

    void RewardedVideoOnAdDisplayedEvent(LevelPlayAdInfo adInfo)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdDisplayedEvent With AdInfo: {adInfo}");
    }

    void RewardedVideoOnAdDisplayedFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdDisplayedFailedEvent With AdInfo: {adInfo} and Error: {error}");
        ResetPendingReward();
        NextRewardADS();
    }

    void RewardedVideoOnAdRewardedEvent(LevelPlayAdInfo adInfo, Unity.Services.LevelPlay.LevelPlayReward reward)
    {
        hasPendingReward = true;
        pendingRewardName = reward.Name;
        pendingRewardAmount = reward.Amount;
        Debug.Log($"[RewardADS] Đã nhận thưởng tại placement [{currentPlacement}]: {pendingRewardName} x{pendingRewardAmount}");
        //GameManager.Instance.totalCoin += reward.Amount;
    }

    void HandleReward(string rewardName, int amount)
    {
        Debug.Log($"[RewardADS] Xử lý thưởng -> Name: {rewardName}, Amount: {amount}, Placement: {currentPlacement}");

        switch (rewardName)
        {
            case "Coin":
                GameManager.Instance.totalCoin += amount;
                break;

            case "Unlock":
                if (GameManager.Instance != null)
                    GameManager.Instance.IsUnlockSlot = amount == 1;
                break;

            default:
                Debug.LogWarning($"[RewardADS] Chưa xử lý Reward Name: {rewardName}");
                break;
        }
    }

    void RewardedVideoOnAdClickedEvent(LevelPlayAdInfo adInfo)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdClickedEvent With AdInfo: {adInfo}");
    }

    void RewardedVideoOnAdClosedEvent(LevelPlayAdInfo adInfo)
    {

        if (hasPendingReward)
        {
            Debug.Log("hien thị ra thục hinee");
            string rewardName = pendingRewardName;
            int amount = pendingRewardAmount;
            GameMechanics.Add(amount);

            ResetPendingReward();

            LevelPlaySample.Instance.coinSpawner.Spawn(() =>
            {
                HandleReward(rewardName, amount);
                OnRewardCompleted?.Invoke(rewardName, amount);
            });

            //CoinSpawner spawner = LevelPlaySample.Instance != null ? LevelPlaySample.Instance.coinSpawner : null;

            //if (rewardName == "Coin" && spawner != null && spawner.gameObject.activeInHierarchy)
            //{

            //}
            //else
            //{
            //    HandleReward(rewardName, amount);
            //    OnRewardCompleted?.Invoke(rewardName, amount);
            //}
        }

        // Tự động load sẵn quảng cáo tiếp theo sau khi đóng ad
        NextRewardADS();
    }

    void RewardedVideoOnAdInfoChangedEvent(LevelPlayAdInfo adInfo)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdInfoChangedEvent With AdInfo {adInfo}");
    }

    void RewardedVideoOnAdImpressionDataReadyEvent(LevelPlayImpressionData impressionData)
    {
        // Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdImpressionDataReadyEvent With ImpressionData: {impressionData}");
    }

    #endregion
}