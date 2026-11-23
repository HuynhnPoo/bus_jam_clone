using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum RewardType
{
    Coin,      // Tiền vàng
    Diamond,   // Kim cương
    Booster    // Vật phẩm hỗ trợ
}
[System.Serializable]
public struct RewardItem
{
    [Range(1,7)]
    public int dayIndex;
    public RewardType type;
    public BoostType boost;
    [Min(1)]
    public int amount;
    public Sprite rewardIcon;
}

[CreateAssetMenu(fileName ="list_Reward_Week",menuName ="Daily_login")]
public class WeekRewardData : ScriptableObject
{
    public List<RewardItem> dailyReward = new List<RewardItem>();

    private void OnValidate()
    {
        while (dailyReward.Count<7)
        {
            dailyReward.Add(new RewardItem() );
        }
        if (dailyReward.Count > 7)
        {
            dailyReward.RemoveRange(7,dailyReward.Count-7);
        }
        for(int i =0;i<dailyReward.Count; i++)
        {
            RewardItem item = dailyReward[i];
            item.dayIndex = i+1;
            dailyReward[i] = item;
        }
    }


}