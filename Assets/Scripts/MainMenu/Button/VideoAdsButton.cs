using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideoAdsButton : ButtonBase
{
    [SerializeField] private  string plaecementName;
    protected override void OnClick()
    {
        LevelPlaySample.Instance.Reward.ShowingAds(plaecementName);
    }


}
