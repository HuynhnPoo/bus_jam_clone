using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckInDailyController : MonoBehaviour
{
    [Header("Data & UI")]
    [SerializeField] private WeekRewardData weekData;
  //  [SerializeField] private List<DailyItemUI> daySlots; // Kéo 7 ô UI (Day 1 -> Day 7) vào đây theo đúng thứ tự
    [SerializeField] private Button claimButton;         // Nút CLAIM màu đỏ ở dưới cùng

    private const string PREF_CLAIMED_COUNT = "CheckIn_ClaimedCount"; // Số ngày đã nhận (0 -> 7)
    private const string PREF_LAST_DATE = "CheckIn_LastDate";         // Ngày cuối cùng bấm nhận (yyyy-MM-dd)

    private void OnEnable()
    {
        RefreshUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            PlayerPrefs.SetInt(PREF_CLAIMED_COUNT, 0);
            PlayerPrefs.DeleteKey(PREF_LAST_DATE);
        }
    }

    public void RefreshUI()
    {
        if (weekData == null) return;

        int claimedCount = PlayerPrefs.GetInt(PREF_CLAIMED_COUNT, 0);

        // Nếu đã nhận đủ 7 ngày và sang ngày mới -> Reset về tuần mới (0)
        if (claimedCount >= 7 && CanClaimToday())
        {
            claimedCount = 0;
            PlayerPrefs.SetInt(PREF_CLAIMED_COUNT, 0);
        }

        bool canClaimToday = CanClaimToday();
        int todayIndex = claimedCount + 1; // Ngày mục tiêu hôm nay (1 -> 7)

        // Cập nhật giao diện cho từng ô trong 7 ô
        //for (int i = 0; i < daySlots.Count; i++)
        //{
        //    if (i >= weekData.dailyReward.Count) break;

        //    RewardItem data = weekData.dailyReward[i];
        //    bool isClaimed = data.dayIndex <= claimedCount;
        //    bool isToday = (data.dayIndex == todayIndex) && canClaimToday;

        //    daySlots[i].Setup(data, isClaimed, isToday);
        //}

        // Bật/tắt nút CLAIM
        if (claimButton != null)
        {
            //claimButton.interactable = canClaimToday;
            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(OnClickClaim);
        }
    }

    // chuyể sang game mechniecs
    private bool CanClaimToday()
    {
        string lastDateStr = PlayerPrefs.GetString(PREF_LAST_DATE, "");
        if (string.IsNullOrEmpty(lastDateStr)) return true; // Chưa từng điểm danh bao giờ

        string todayStr = DateTime.Now.ToString("yyyy-MM-dd");
        return lastDateStr != todayStr; // Khác ngày hôm nay thì cho phép nhận
    }

    public void OnClickClaim()
    {
       // if (!CanClaimToday()) return;

        int claimedCount = PlayerPrefs.GetInt(PREF_CLAIMED_COUNT, 0);
        int targetIndex = claimedCount; // Index trong List (từ 0 -> 6)

        if (targetIndex < weekData.dailyReward.Count)
        {
            RewardItem reward = weekData.dailyReward[targetIndex];

            // 1. Cộng phần thưởng cho người chơi
            Debug.Log("hien thi day la"+ reward.dayIndex);
            GiveReward(reward);

            // 2. Lưu trạng thái đã nhận
            PlayerPrefs.SetInt(PREF_CLAIMED_COUNT, claimedCount + 1);
            PlayerPrefs.SetString(PREF_LAST_DATE, DateTime.Now.ToString("yyyy-MM-dd"));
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
                break;

            case BoostType.Hint:
                Debug.Log($"Nhận được {amount} Booster Hint!");
                // TODO: Cộng booster gợi ý
                break;

            case BoostType.Undo:
                Debug.Log($"Nhận được {amount} Booster Undo!");
                // TODO: Cộng booster hoàn tác
                break;
        }
    }
}