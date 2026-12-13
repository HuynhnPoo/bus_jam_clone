using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseBtn : ButtonBase
{
    protected override void OnClick()
    {
        UIManager.Instance.hideResultsGame(() =>
        {
            UIManager.Instance.Second_UIGO.SetActive(false);
            GameManager.Instance.TogglePause();
        });
      
    }
}
