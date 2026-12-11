using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextLevelBtn : ButtonBase
{
    protected override void OnClick()
    {
        UIManager.Instance.hideResultsGame(() =>
        {
            //UIManager.Instance.ChangeScene(UIManager.SceneType.GamePlay);
            GameManager.Instance.gridManager.levelManager.NextLevel();
            UIManager.Instance.Second_UIGO.SetActive(false);
        });
    }
}
