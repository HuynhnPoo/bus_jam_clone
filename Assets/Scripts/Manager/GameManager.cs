using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : SingletonBase<GameManager>
{
    public GridManager gridManager { get; private set; }
    public static bool CanPause { get; set; } = false;
    public static bool NewGame { get; set; } = true;

    public static bool isGameOver { get; set; } = false;
    public static bool isWon { get; set; } = false;
    public bool IsUnlockSlot { set; get; } = false;

    // public static bool NewGame { get; set; } = true;
    public int LevelIndex { set; get; } = 1;

    // [Header("system coin")]
    public int ReachedCoin { set; get; } = 0; //  sửa lí khi dat được khi kêt thúc game
    public int curentCoin { set; get; } = 0; //  hiển thị trong
    public int totalCoin { set; get; } = 0; // tông vôit
    public int curentLevel { set; get; } = 0;


    public string GameResutsStr = "";

    [Header("system")]
    public VehicleController CurrentLoadingVehicle;
    private static List<GameObject> linePperson = new List<GameObject>();
    private static List<GameObject> currentVehicle = new List<GameObject>();

    [Header("Setting Shake Camera")]
    [Range(10, 20)]
    [SerializeField] private int vibrato = 15; // tàn suất
    private int randomness = 90; //độ

    private Vector3 originalCameraPos;

    public List<GameObject> CurrentVehicle { get => currentVehicle; set => currentVehicle = value; }
    public List<GameObject> LinePperson { get => linePperson; set => linePperson = value; }
    // public int OnLoadScene { get; private set; }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;

        totalCoin = PlayerPrefs.GetInt(Constans.coinSaveKey, 0);
        // Debug.Log("toatl coin dduwojc luuw laf " + totalCoin);

        EventManager.Subscribe(EventGameType.GameOver, HanderResultStr);
        EventManager.Subscribe(EventGameType.GameWon, HanderResultStr);

    }



    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) Debug.Log("hien thi log" + LinePperson.Count + " " + LinePperson[0]);
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode sceneMode)
    {

        if (scene.name == UIManager.SceneType.GamePlay.ToString())
        {
            Time.timeScale = 1;

            InitDeafault();

             gridManager = FindFirstObjectByType<GridManager>();
        }

        originalCameraPos = Camera.main.transform.localPosition;

        //if () { }
    }

   public void InitDeafault()
    {
        CanPause = false;
        isGameOver = false;
        isWon = false;
        curentCoin = 0;
        IsUnlockSlot = false;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;

        EventManager.UnSubscribe(EventGameType.GameOver, HanderResultStr);
        EventManager.UnSubscribe(EventGameType.GameWon, HanderResultStr);
    }


    public void UpdateLinePerson()
    {
        for (int i = 0; i < linePperson.Count; i++)
        {
            Transform perTransform = linePperson[i].transform;
            perTransform.DOKill();
            Vector3 newPos = GameMechanics.CalculatePathPosition(i, gridManager.posFirtsPerson);
            linePperson[i].transform.DOMove(newPos, 0.5f).SetEase(Ease.OutQuad);
        }
    }

    public void NotifyVehicles()
    {
        foreach (GameObject slot in gridManager.slotOccupants) // kiem tra cac xe đã đến 
        {
            if (slot == null) continue;

            VehicleController controller = slot.GetComponent<VehicleController>();

            if (controller == null) continue;
            if (!controller.IsArrived) continue;
            // controller.CheckColorPerson();
            if (controller.CheckColorPerson()) break;
        }
    }

    public void ClearSlot(GameObject vehicle) // clear slot cho ô đỗ trông khi xe ra
    {
        for (int i = 0; i < GameManager.Instance.gridManager.slotOccupants.Length; i++)
        {
            if (GameManager.Instance.gridManager.slotOccupants[i] == vehicle)
            {
                GameManager.Instance.gridManager.slotOccupants[i] = null;
                Debug.Log("hien thi ra slot " + i);
                break;
            }
        }
    }

    public void CameraShaking(float duration, float strenght)
    {
        Camera.main.transform.DOComplete();
        Camera.main.transform.DOShakePosition(duration, strenght, vibrato, randomness)
            .OnComplete(() => Camera.main.transform.localPosition = originalCameraPos);

#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    public void TogglePause()
    {
        CanPause = !CanPause;
        Debug.Log("canpuae là" + CanPause);

        Time.timeScale = CanPause ? 0 : 1;
        if (CanPause) EventManager.Notify(EventGameType.Pause);
        else EventManager.Notify(EventGameType.Resume);
    }

    void HanderResultStr()
    {
        if (isWon && !isGameOver)
        {
            GameResutsStr = Constans.gameWonKey;
            ReachedCoin = 50;
        }
        else
        {
            GameResutsStr = Constans.gameOverKey;
            ReachedCoin = 20;
        }
    }

    public bool CheckGameOver()
    {
        int maxSlots = Mathf.Min(gridManager.DefaultSlotCout, gridManager.slotOccupants.Length);
        int occupiedSlots = 0;

        for (int i = 0; i < maxSlots; i++)
        {
            if (gridManager.slotOccupants[i] != null)
            {
                occupiedSlots++;
            }
        }

        bool hasWaitingPeople = GameManager.Instance.LinePperson.Count > 0;
        // Debug.Log(GameManager.Instance.LinePperson[0].);

        if (maxSlots <= occupiedSlots && hasWaitingPeople)
        {
            GameManager.isGameOver = true;
            return true;
        }
        return false;

    }
}
