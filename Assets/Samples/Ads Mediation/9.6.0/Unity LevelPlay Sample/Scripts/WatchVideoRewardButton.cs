using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WatchVideoRewardButton : ButtonBase
{
    [SerializeField] private string placementNameID;

    protected override void OnClick()
    {
       LevelPlaySample.Instance.Reward.ShowingAds(placementNameID);
    }
}
