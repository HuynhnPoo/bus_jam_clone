using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class CheckInDailyController : MonoBehaviour
{
    [Header("Data & UI")]
    [SerializeField] private WeekRewardData weekData;
    [SerializeField] private WeekRewardData[] weekDataList;
    [SerializeField] private List<DailyItemUI> daySlots; // Kéo 7 ô UI (Day 1 -> Day 7) vào đây theo đúng thứ tự
    [SerializeField] private Button claimButton;         // Nút CLAIM màu đỏ ở dưới cùng

    private const string PREF_WEEK_INDEX = "DAILY_CHECKIN_WEEK_INDEX";


    private void Awake()
    {
        weekDataList = Resources.LoadAll<WeekRewardData>("Weekend");
    }
    private void OnEnable()
    {
        RefreshUI();
    }

    public WeekRewardData GetCurrentWeekendReward()
    {
        int weekIndex = PlayerPrefs.GetInt(PREF_WEEK_INDEX, 0);

        int index = ((weekIndex % weekDataList.Length) + weekDataList.Length) % weekDataList.Length;
        return weekDataList[4];
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            PlayerPrefs.SetInt(Constans.PREF_CLAIMED_COUNT, 0);
            PlayerPrefs.DeleteKey(Constans.PREF_LAST_DATE);
            RefreshUI();
        }
    }

    public void RefreshUI()
    {
        
        if (weekData == null) weekData = GetCurrentWeekendReward();

        int claimedCount = PlayerPrefs.GetInt(Constans.PREF_CLAIMED_COUNT, 0);

        // Nếu đã nhận đủ 7 ngày và sang ngày mới -> Reset về tuần mới (0)
        if (claimedCount >= 7 && GameMechanics.CanClaimToday())
        // if (claimedCount >= 7 )
        {
            // int nextWeekendIndex = ;
            PlayerPrefs.SetInt(PREF_WEEK_INDEX, PlayerPrefs.GetInt(PREF_WEEK_INDEX) + 1);
            claimedCount = 0;
            PlayerPrefs.SetInt(Constans.PREF_CLAIMED_COUNT, 0);
            PlayerPrefs.Save();

            weekData = GetCurrentWeekendReward();
        }

        bool canClaimToday = GameMechanics.CanClaimToday();
        int todayIndex = claimedCount + 1; // Ngày mục tiêu hôm nay (1 -> 7)

        // Cập nhật giao diện cho từng ô trong 7 ô
        for (int i = 0; i < daySlots.Count; i++)
        {
            if (i >= weekData.dailyReward.Count) break;

            RewardItem data = weekData.dailyReward[i];
            Debug.Log(data);
            bool isClaimed = data.dayIndex <= claimedCount;
            bool isToday = (data.dayIndex == todayIndex) && canClaimToday;

            daySlots[i].Setup(data, isClaimed, isToday);
        }

        // Bật/tắt nút CLAIM
        if (claimButton != null)
        {
            claimButton.interactable = canClaimToday && claimedCount < 7;
            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(OnClickClaim);
        }
    }

    // chuyể sang game mechniecs


    public void OnClickClaim()
    {
        if (!GameMechanics.CanClaimToday()) return;
        weekData = GetCurrentWeekendReward();
        
        int claimedCount = PlayerPrefs.GetInt(Constans.PREF_CLAIMED_COUNT, 0);
        int targetIndex = claimedCount; // Index trong List (từ 0 -> 6)

        Debug.Log(targetIndex + " " + weekData.dailyReward.Count);
        if (targetIndex < weekData.dailyReward.Count)
        {
            RewardItem reward = weekData.dailyReward[targetIndex];

            // 1. Cộng phần thưởng cho người chơi
            Debug.Log("hien thi day la" + reward.dayIndex);
            GiveReward(reward);

            // 2. Lưu trạng thái đã nhận
            PlayerPrefs.SetInt(Constans.PREF_CLAIMED_COUNT, claimedCount + 1);
            PlayerPrefs.SetString(Constans.PREF_LAST_DATE, DateTime.Now.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();

            // 3. Cập nhật lại UI (ô vừa nhận sẽ tối lại và hiện lớp phủ)
            RefreshUI();
        }
    }

    private void GiveReward(RewardItem reward)
    {
        switch (reward.type)
        {
            case RewardType.Coin:
                Debug.Log($"Nhận được {reward.amount} Coin!");
                GameMechanics.Add(reward.amount);

                GameManager.Instance.totalCoin += reward.amount;
                PlayerPrefs.SetInt(Constans.coinSaveKey, GameManager.Instance.totalCoin);
                PlayerPrefs.Save();
                // TODO: Gọi hàm cộng tiền của bạn ở đây, VD: GameManager.Instance.AddCoin(reward.amount);
                break;

            case RewardType.Diamond:
                Debug.Log($"Nhận được {reward.amount} Diamond!");
                // TODO: Gọi hàm cộng kim cương của bạn ở đây
                break;

            case RewardType.Booster:
                CheckBoost(reward.boost, reward.amount);
                break;
        }
    }

    private void CheckBoost(BoostType boostType, int amount)
    {
        switch (boostType)
        {
            case BoostType.ColorChange:
                Debug.Log($"Nhận được {amount} Booster ColorChange!");
                // TODO: Cộng booster đổi màu nhân vật
                Add(BoostType.ColorChange, amount);
                break;

            case BoostType.Hint:
                Debug.Log($"Nhận được {amount} Booster Hint!");
                Add(BoostType.Hint, amount);
                // TODO: Cộng booster gợi ý
                break;

            case BoostType.Undo:
                Add(BoostType.Undo, amount);
                Debug.Log($"Nhận được {amount} Booster Undo!");
                // TODO: Cộng booster hoàn tác
                break;
        }
    }

    /// <summary> them boost khi nhận ở ddierm danh  </summary> 
    void Add(BoostType boostType, int amount)
    {
        int currentQuantityBoost = PlayerPrefs.GetInt(boostType.ToString(), 0);
        PlayerPrefs.SetInt(boostType.ToString(), +amount); //tăng số lượng
        PlayerPrefs.Save();
    }
}