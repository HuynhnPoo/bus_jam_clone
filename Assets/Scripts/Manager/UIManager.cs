using DG.Tweening;
using DG.Tweening.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : SingletonBase<UIManager>
{
    [SerializeField] private GameObject firstUIGO;
    [SerializeField] private GameObject second_UIGO;
    [SerializeField] private GameObject thirdUI_GO;
    [SerializeField] private GameObject fourUI_GO;
    public GameObject FirstUIGO => firstUIGO;
    public GameObject Second_UIGO => second_UIGO;
    public GameObject ThirdUI_GO => thirdUI_GO;
    public GameObject FourUI_GO => fourUI_GO;

    [SerializeField] private GameObject playGame;

    [Header("tranform ui tween")]
    private RectTransform firstRectTrans;
    private RectTransform secondRectTrans;
    private RectTransform thirdRectTrans;
    private RectTransform fourRectTrans;

    public enum SceneType
    {
        MainMenu,
        GamePlay,
        LevelMenu,
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;

        EventManager.Subscribe(EventGameType.Pause, Pause); // dang ki event pause
        EventManager.Subscribe(EventGameType.Resume, Resume); // dang ki event reumse

        EventManager.Subscribe(EventGameType.GameOver, ShowResultGame); // dang ki event pause
        EventManager.Subscribe(EventGameType.GameWon, ShowResultGame); // dang ki event reumse

        EventManager.Subscribe(EventGameType.GameWon, ActiveNextLevel); // dang ki event reumse
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        //    Debug.Log("load sscen thanh cong");
        if (scene.name == SceneType.GamePlay.ToString())
        {
            firstRectTrans = firstUIGO.transform.GetChild(0).GetComponent<RectTransform>();
            secondRectTrans = second_UIGO.transform.GetChild(0).GetComponent<RectTransform>();
        } 
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
        EventManager.UnSubscribe(EventGameType.Pause, Pause); // huy dang ki event pause
        EventManager.UnSubscribe(EventGameType.Resume, Resume); //  huy dang ki event reumse

        EventManager.UnSubscribe(EventGameType.GameOver, ShowResultGame); // dang ki event pause
        EventManager.UnSubscribe(EventGameType.GameWon, ShowResultGame); // dang ki event reumse

        EventManager.UnSubscribe(EventGameType.GameWon, ActiveNextLevel); // dang ki event reumse
    }


    private void Update()
    {
    }
    public void Setup(GameObject pausePanelGO = null, 
        GameObject statusPanelGO = null,
        GameObject thirdUI_GO = null,
        GameObject fourUI_GO = null)
    {
        this.firstUIGO = pausePanelGO;
        this.second_UIGO = statusPanelGO;
        this.thirdUI_GO = thirdUI_GO;
        this.fourUI_GO = fourUI_GO;
    }

    public void ChangeScene(SceneType sceneType)
    {
        SceneManager.LoadScene(sceneType.ToString());
    }

    public void Pause()
    {
        firstUIGO.SetActive(true);
        firstRectTrans?.ShowPopup(0.5f, Ease.Unset); // thực hiên di chuyên an
    }


    public void Resume()
    {
        firstRectTrans?.HidePopup(0.5f, Ease.OutBounce, () =>
        {
            firstUIGO.SetActive(false);
        });
    }

    public void ShowResultGame()
    {
        second_UIGO.SetActive(true);
        secondRectTrans?.ShowPopup(0.5f, Ease.Unset);
    }

    public void hideResultsGame(Action onComplete)
    {
        secondRectTrans?.HidePopup(0.25f, Ease.Unset, onComplete);
    }

    

    public void ActiveNextLevel()
    { if (GameManager.isWon) this.thirdUI_GO.SetActive(true); }

}
