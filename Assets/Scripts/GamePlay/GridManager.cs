using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int Width { get; set; }
    public int Height { get; set; }

    [Header("Holder")]
    [SerializeField] private Transform holderSLotParking;
    [SerializeField] private Transform holderVehical;
    [SerializeField] private Transform holderPerson;
    public Transform HolderPerson => holderPerson;

    [Header("Prefabs")]
    [SerializeField] private GameObject[] tilePrefab;       // Prefab xe theo length
    [SerializeField] private GameObject personPrefab;

    [SerializeField] private LevelData levelData;
    [SerializeField] private RedoBoost redoBoost;

    public Board Board { get; private set; }
    public RedoBoost RedoBoost => redoBoost;


    [Header("system slot")]
    private int defaultSlotCout = 4;
    public int DefaultSlotCout => defaultSlotCout;
    [SerializeField] private Transform[] whiteSlots = new Transform[5];
    public Transform[] WhiteSlots => whiteSlots;
    public GameObject[] slotOccupants { private set; get; }
    public LevelManager levelManager { set; get; }

    public Vector3 posFirtsPerson;

    private void Awake()
    {
        if (holderVehical != null) return;
        holderVehical = transform.GetChild(0);

        whiteSlots = holderSLotParking.GetComponentsInChildren<Transform>()
            .Where(t => t != holderSLotParking)
            .ToArray();
        levelManager = GetComponent<LevelManager>();

        slotOccupants = new GameObject[whiteSlots.Length];
        posFirtsPerson = holderPerson.transform.position;
    }
    public void ActiveNextSlot()
    {
        defaultSlotCout++;
    }

    public void Spawn(LevelData levelData)
    {
        ClearLevel();
        this.levelData = levelData;

        Width = levelData.width;
        Height = levelData.height;

        // 1. Tạo logic Board (màu thật được random ở bước này)
        LevelGenerator.RebuildColorsAndPeople(levelData.vehicles, levelData.personGroups);
        Board = Board.FromLevelData(levelData);

        defaultSlotCout = 4;
        // 2. Sinh xe
        SpawnGrid();

        // 3. Sinh người
        SpawnPersonGroup();

        GameManager.Instance.curentLevel = levelData.levelIndex;
    }

    private Vector3 GetWorldPosition(int x, int y)
    {
        float step = levelData.cellSize + levelData.spacing;
        float offsetX = (Width - 1) * step / 2f;
        float offsetY = (Height - 1) * step / 2f;

        return new Vector3(x * step - offsetX, 0, y * step - offsetY);
    }

    private void SpawnGrid()
    {
        if (tilePrefab == null) return;
        float scale = levelData != null ? levelData.vehicleScale : 1;

        foreach (var vehical in Board.vehicles)
        {
            Vector3 posSpawn = Board.GetVehicleCenterWorld(vehical);
            Quaternion quaternion = GameMechanics.GetRotationWorld(vehical.direction);

            GameObject obj = Instantiate(tilePrefab[vehical.length - 1], posSpawn, quaternion);
            obj.name = $"vehical {vehical.id}";
            obj.transform.localScale = new Vector3(scale, scale, scale);
            obj.transform.SetParent(holderVehical);

            VisualVehical visualVehical = obj.GetComponentInChildren<VisualVehical>();

            VehicleController controller = obj.GetComponent<VehicleController>();
            if (controller == null)
                controller = obj.AddComponent<VehicleController>();
            controller.Setup(vehical);

            visualVehical.SetupVehicle(vehical.color);
            GameManager.Instance.CurrentVehicle.Add(obj);
        }
    }

    void SpawnPersonGroup()
    {

        GameManager.Instance.LinePperson.Clear();
        int totalsGroupPerson = 0;

        foreach (var personGroup in levelData.personGroups)
        {
            // Màu người lấy từ cùng bảng màu với xe (cùng colorKey = cùng màu)
            Color personColor = Board.GetColor(personGroup.colorKey);

            for (int i = 0; i < personGroup.Count; i++)
            {
                Vector3 posPerson = GameMechanics.CalculatePathPosition(totalsGroupPerson, holderPerson.position);

                GameObject personObj = Instantiate(personPrefab, posPerson, Quaternion.identity, holderPerson);
                personObj.name = $"Person_{personGroup.groupPersonId}_{i}";

                PersonVisual personVisual = personObj.GetComponentInChildren<PersonVisual>();
                if (personVisual != null)
                    personVisual.Setup(personColor, personGroup.groupPersonId);

                totalsGroupPerson++;

                GameManager.Instance.LinePperson.Add(personObj);
            }
        }
    }

    void ClearLevel()
    {
        if (holderVehical == null) return;
        for (int i = holderVehical.childCount-1; i >= 0; i--)
        {
            Destroy(holderVehical.GetChild(i).gameObject);
        }

        if (HolderPerson == null) return;
        for (int i = holderPerson.childCount-1; i >= 0; i--)
        {
            Destroy(holderPerson.GetChild(i).gameObject);
        }

        GameManager.Instance.CurrentVehicle.Clear();
        GameManager.Instance.LinePperson.Clear();
        Board = null;
    }
}