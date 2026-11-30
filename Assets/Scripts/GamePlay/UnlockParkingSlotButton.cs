using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnlockParkingSlotButton : ButtonBase
{
    protected override void OnClick()
    {
       this.gameObject.SetActive(false);
        GameManager.Instance.gridManager.ActiveNextSlot();
    }

}
