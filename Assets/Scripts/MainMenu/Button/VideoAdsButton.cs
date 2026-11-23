using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideoAdsButton : ButtonBase{
    protected override void OnClick()
    {
       LevelPlaySample.Instance.ShowRewardVideoAds();
    }

   
}
