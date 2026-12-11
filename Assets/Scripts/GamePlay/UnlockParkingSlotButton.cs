using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnlockParkingSlotButton : ButtonBase
{
    protected override void OnClick()
    {
        this.gameObject.SetActive(false);
        LevelPlaySample.Instance.Reward.ShowingAds();
        if (GameManager.Instance.IsUnlockSlot)
        {
            GameManager.Instance.gridManager.ActiveNextSlot();
        }
    }

}
