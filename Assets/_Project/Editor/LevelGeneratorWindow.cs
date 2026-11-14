using UnityEngine;
using UnityEditor;
using static LevelData;

public class LevelGeneratorWindow : EditorWindow
{
    int gridWidth = 6;
    int gridHeight = 6;
    int vehicleCount = 8;

    int minVehicleLength = 1;
    int maxVehicleLength = 3;

    // --- ĐÃ THÊM: Biến chỉnh scale chung cho toàn bộ xe trong cửa sổ Generator ---
    float globalVehicleScale = 1.0f;

    public int levelIndex = 1;
    public int time = 60;
    public DifficultyType difficulty = DifficultyType.Easy;

    string savePath = "Assets/_Project/SO/Levels";

    LevelData previewData;
    bool isSolvable;

    VehicleGridPanel panel;

    [MenuItem("Tools/CarJam/Level Generator")]
    public static void ShowWindow()
    {
        GetWindow<LevelGeneratorWindow>("Car Jam Level Generator");
    }

    private void OnEnable()
    {
        panel = new VehicleGridPanel(VehicleCapacityRules.GetCapacity);
        panel.OnChanged += HandleChanged;
    }

    private void HandleChanged()
    {
        if (previewData == null) return;
        isSolvable = LevelSolver.Verify(previewData);
        Repaint();
    }

    void OnGUI()
    {
        GUILayout.Label("Cấu hình Level", EditorStyles.boldLabel);

        gridWidth = EditorGUILayout.IntField("Grid Width", gridWidth);
        gridHeight = EditorGUILayout.IntField("Grid Height", gridHeight);
        vehicleCount = EditorGUILayout.IntSlider("Vehicle Count", vehicleCount, 2, 30);

        EditorGUILayout.Space(5);
        GUILayout.Label("Kích thước xe (Vehicle Length)", EditorStyles.boldLabel);
        minVehicleLength = EditorGUILayout.IntSlider("Min Length", minVehicleLength, 1, 3);
        maxVehicleLength = EditorGUILayout.IntSlider("Max Length", maxVehicleLength, minVehicleLength, 3);

        // --- ĐÃ THÊM VỊ TRÍ NÀY: Thanh trượt Vehicle Scale trên giao diện cửa sổ Generator ---
        EditorGUILayout.Space(5);
        GUILayout.Label("Tỷ lệ Scale xe", EditorStyles.boldLabel);
        globalVehicleScale = EditorGUILayout.Slider("Vehicle Scale (X,Y,Z)", globalVehicleScale, 0.2f, 2.0f);

        EditorGUILayout.Space(10);
        GUILayout.Label("Thông tin file", EditorStyles.boldLabel);
        levelIndex = EditorGUILayout.IntField("Level Index", levelIndex);
        time = EditorGUILayout.IntField("Time (Giây)", time);
        savePath = EditorGUILayout.TextField("Save Folder", savePath);

        EditorGUILayout.Space(15);

        if (GUILayout.Button("🎲 Generate Preview", GUILayout.Height(30)))
            GeneratePreview();

        EditorGUILayout.Space(5);

        if (previewData != null)
        {
            EditorGUILayout.HelpBox(
                isSolvable ? "✅ Level giải được (Solvable)" : "❌ Level KHÔNG giải được — hãy generate lại hoặc sửa tay",
                isSolvable ? MessageType.Info : MessageType.Error
            );

            EditorGUILayout.LabelField($"Số xe: {previewData.vehicles.Count}");
            EditorGUILayout.LabelField($"Số nhóm người: {previewData.personGroups.Count}");

            EditorGUILayout.Space(10);
            panel.DrawGridPreview(previewData, visualMultiplier: 10f);
            EditorGUILayout.Space(10);

            GUI.enabled = isSolvable;
            if (GUILayout.Button("💾 Save Level Asset", GUILayout.Height(30)))
                SavePreview();
            GUI.enabled = true;

            if (GUILayout.Button("🔁 Generate Batch (10 levels)", GUILayout.Height(25)))
                GenerateBatch(10);
        }
    }

    void GeneratePreview()
    {
        var generator = new LevelGenerator();
        // Truyền globalVehicleScale vào Setup để gán vào asset được tạo ra
        generator.Setup(gridWidth, gridHeight, vehicleCount, minVehicleLength, maxVehicleLength, globalVehicleScale);

        int attempts = 0;
        LevelData data;
        bool solvable;

        do
        {
            data = generator.GenerateLevelData(levelIndex);
            solvable = LevelSolver.Verify(data);
            attempts++;
        }
        while (!solvable && attempts < 20);

        previewData = data;
        isSolvable = solvable;
        panel.selectedVehicleId = -1;
        panel.pendingNewVehicleCell = null;

        if (!solvable)
            Debug.LogWarning($"Không tạo được level giải được sau {attempts} lần thử. Thử giảm vehicleCount hoặc tăng grid size.");
    }

    void SavePreview()
    {
        if (previewData == null) return;

        EnsureFolderExists(savePath);
        string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{savePath}/Level_{levelIndex:000}.asset");

        AssetDatabase.CreateAsset(previewData, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ Đã lưu level tại: {assetPath}");
        EditorGUIUtility.PingObject(previewData);

        levelIndex++;
        previewData = null;
    }

    void GenerateBatch(int count)
    {
        var generator = new LevelGenerator();
        generator.Setup(gridWidth, gridHeight, vehicleCount, minVehicleLength, maxVehicleLength, globalVehicleScale);
        int savedCount = 0;

        for (int i = 0; i < count; i++)
        {
            int attempts = 0;
            LevelData data;
            bool solvable;

            do
            {
                data = generator.GenerateLevelData(levelIndex);
                solvable = LevelSolver.Verify(data);
                attempts++;
            }
            while (!solvable && attempts < 20);

            if (!solvable)
            {
                Debug.LogWarning($"Bỏ qua level {levelIndex}, không tìm được lời giải sau {attempts} lần thử.");
                continue;
            }

            EnsureFolderExists(savePath);
            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{savePath}/Level_{levelIndex:000}.asset");
            AssetDatabase.CreateAsset(data, assetPath);
            savedCount++;
            levelIndex++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"✅ Đã tạo hàng loạt {savedCount}/{count} level thành công.");
    }

    private static void EnsureFolderExists(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path);
        string folderName = System.IO.Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, folderName);
    }
}