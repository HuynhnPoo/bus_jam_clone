using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewGameBtn : ButtonBase
{
   
    private void OnEnable()
    {
       // PlayerPrefs.DeleteKey(Constans.newGameKey);
        bool hasPlayedBefore = PlayerPrefs.GetInt(Constans.newGameKey, 0) == 1;
        GameManager.NewGame = hasPlayedBefore;

        if (UIManager.Instance != null && UIManager.Instance.FirstUIGO != null)
        {
        Debug.Log(GameManager.NewGame+" "+ hasPlayedBefore);
            // Lần đầu chưa chơi -> bật FirstUIGO; đã chơi rồi -> tắt FirstUIGO
            UIManager.Instance.FirstUIGO.SetActive(hasPlayedBefore);
        }
    }

    protected override void OnClick()
    {
        PlayerPrefs.SetInt(Constans.newGameKey, 1);
        PlayerPrefs.Save();
        GameManager.NewGame = false;

        if (UIManager.Instance != null && UIManager.Instance.FirstUIGO != null)
        {
            UIManager.Instance.FirstUIGO.SetActive(false);
        }

        UIManager.Instance.ChangeScene(UIManager.SceneType.GamePlay);
    }

}

