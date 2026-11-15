using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyDisplayUI : MonoBehaviour
{
    public int indexDay = 0;
    [SerializeField] private WeekRewardData weekData;

    [Header("setting display")]
    [SerializeField] private TextMeshProUGUI textDay;
    [SerializeField] private TextMeshProUGUI textAmount;
    [SerializeField] private Image spriteIcon;

    private RewardType rewardType;
    private BoostType boardType;
    private void Awake()
    {
        RewardItem reward = weekData.dailyReward[indexDay];
        textDay = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        textAmount = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        spriteIcon = transform.GetChild(2).GetComponent<Image>();

        textDay.SetText("Day " + reward.dayIndex.ToString());
        textAmount.SetText(reward.amount.ToString());
        spriteIcon.sprite = reward.rewardIcon;

        // rewardType =reward.
    }
    private void OnValidate()
    {

    }

    void Init()
    {

        // Start is called before the first frame update
       
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
