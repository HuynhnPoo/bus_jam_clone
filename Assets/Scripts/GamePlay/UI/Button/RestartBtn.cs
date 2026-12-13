using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestartBtn : ButtonBase
{
    protected override void OnClick()
    {
        StartCoroutine(DelayCoroutine());
    }

    IEnumerator DelayCoroutine()
    {
        GameManager.Instance.TogglePause();
        yield return new WaitUntil(() => !UIManager.Instance.FirstUIGO.activeSelf);
        UIManager.Instance.ChangeScene(UIManager.SceneType.GamePlay);
    }
}
