using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoADSButton : ButtonBase
{
    protected override void OnClick()
    {
        PlayerPrefs.SetInt(Constans.PREF_NO_ADS,1);
        LevelPlaySample.Instance.Banner.DestoyAds();
    }
}
