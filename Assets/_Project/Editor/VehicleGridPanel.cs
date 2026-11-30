using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using UnityEditor;
using System.Collections.Generic;

// Vẽ grid preview + thêm/sửa/xóa xe + tự gom người theo màu (colorKey).
// Dùng chung cho LevelDataEditor (Inspector) và LevelGeneratorWindow (EditorWindow).
public class VehicleGridPanel
{
    private const int MaxColorKey = 5;      // = số màu trong Board.AvailableColors - 1
    private const int MaxGroupSize = 20;

    public int selectedVehicleId = -1;
    public Vector3Int? pendingNewVehicleCell = null;

    public int newVehicleColorKey = 0;
    public int newVehicleLength = 2;
    public MoveDirection newVehicleDir = MoveDirection.Right;
    public int newVehicleCapacity = 4;

    // Nếu khác null: capacity tự tính từ length.
    // Nếu null: cho phép chọn capacity bằng slider.
    private readonly Func<int, int> autoCapacityFromLength;

    public event Action OnChanged;

    public VehicleGridPanel(Func<int, int> autoCapacityFromLength = null)
    {
        this.autoCapacityFromLength = autoCapacityFromLength;
        if (autoCapacityFromLength != null)
            newVehicleCapacity = autoCapacityFromLength(newVehicleLength);
    }

    public void DrawGridPreview(LevelData data, float visualMultiplier = 4f)
    {
        GUILayout.Label("Preview Grid (click ô để chọn/thêm xe)", EditorStyles.boldLabel);

        data.cellSize = EditorGUILayout.Slider("Cell Size", data.cellSize, 0f, 2f);
        data.spacing = EditorGUILayout.Slider("Spacing", data.spacing, 0f, 4f);
        EditorUtility.SetDirty(data);

        float safeCellSize = data.cellSize > 0 ? data.cellSize : 4f;
        float safeSpacing = data.spacing >= 0 ? data.spacing : 1f;

        float editorCellSize = safeCellSize * visualMultiplier;
        float editorSpacing = safeSpacing * visualMultiplier;

        EditorGUILayout.Space(4);

        Rect gridRect = GUILayoutUtility.GetRect(
            data.width * (editorCellSize + editorSpacing) + 20,
            data.height * (editorCellSize + editorSpacing) + 20
        );
        Event e = Event.current;

        for (int x = 0; x < data.width; x++)
        {
            for (int y = 0; y < data.height; y++)
            {
                Rect cellRect = new Rect(
                    gridRect.x + x * (editorCellSize + editorSpacing) + 10,
                    gridRect.y + y * (editorCellSize + editorSpacing) + 10,
                    editorCellSize, editorCellSize
                );

                var cell = new Vector3Int(x, y, 0);
                var vehicleHere = data.vehicles.FirstOrDefault(v => IsVehicleAtCell(v, cell));

                if (vehicleHere == null)
                {
                    EditorGUI.DrawRect(cellRect, new Color(1f, 1f, 1f, 0.06f));
                    DrawVehicleOutline(cellRect, new Color(1f, 1f, 1f, 0.2f), 1f);
                }
                else
                {
                    bool selected = vehicleHere.vehicleId == selectedVehicleId;
                    EditorGUI.DrawRect(cellRect, new Color(0.15f, 0.15f, 0.15f, 0.9f));
                    Color outlineColor = selected ? new Color(1f, 0.85f, 0f) : Color.white;
                    DrawVehicleOutline(cellRect, outlineColor, selected ? 4f : 2.5f);

                    if (vehicleHere.gridPostion == cell)
                    {
                        var idStyle = new GUIStyle(EditorStyles.miniBoldLabel) { normal = { textColor = Color.white } };
                        GUI.Label(new Rect(cellRect.x + 2, cellRect.y + 1, cellRect.width, 14),
                            $"#{vehicleHere.vehicleId} k{vehicleHere.colorKey}", idStyle);

                        DrawOutlinedArrow(
                            cellRect,
                            GameMechanics.ToSymbol(vehicleHere.direction),
                            Mathf.Max(14, (int)(cellRect.height * 0.6f)),
                            selected ? new Color(1f, 0.85f, 0f) : Color.white
                        );
                    }
                }

                if (e.type == EventType.MouseDown && e.button == 0 && cellRect.Contains(e.mousePosition))
                {
                    if (vehicleHere != null)
                    {
                        selectedVehicleId = vehicleHere.vehicleId;
                        pendingNewVehicleCell = null;
                    }
                    else
                    {
                        pendingNewVehicleCell = cell;
                        selectedVehicleId = -1;
                    }

                    e.Use();
                    OnChanged?.Invoke();
                }
            }
        }

        if (selectedVehicleId >= 0)
            DrawEditVehiclePanel(data);
        else if (pendingNewVehicleCell.HasValue)
            DrawAddVehiclePanel(data);

        DrawColorSummary(data);
    }

    // ===== Bảng tóm tắt: mỗi màu có bao nhiêu chỗ ngồi / người / nhóm =====
    private void DrawColorSummary(LevelData data)
    {
        if (data.vehicles.Count == 0) return;

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Tóm tắt theo màu (colorKey)", EditorStyles.boldLabel);

        foreach (var key in data.vehicles.Select(v => v.colorKey).Distinct().OrderBy(k => k))
        {
            int seats = data.vehicles.Where(v => v.colorKey == key).Sum(v => v.capacity);
            var groups = data.personGroups.Where(p => p.colorKey == key).ToList();
            int people = groups.Sum(p => p.Count);
            string detail = string.Join(", ", groups.Select(g => g.Count));
            string status = seats == people ? "OK" : "LỆCH!";

            EditorGUILayout.LabelField($"k{key}: chỗ={seats}, người={people} [{detail}] {status}");
        }
    }

    private void DrawOutlinedArrow(Rect rect, string symbol, int fontSize, Color textColor)
    {
        var baseStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = fontSize,
            fontStyle = FontStyle.Bold
        };

        var outlineStyle = new GUIStyle(baseStyle) { normal = { textColor = Color.black } };
        Vector2[] offsets = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) };
        foreach (var off in offsets)
        {
            Rect r = new Rect(rect.x + off.x, rect.y + off.y, rect.width, rect.height);
            GUI.Label(r, symbol, outlineStyle);
        }

        var fillStyle = new GUIStyle(baseStyle) { normal = { textColor = textColor } };
        GUI.Label(rect, symbol, fillStyle);
    }

    private void DrawVehicleOutline(Rect rect, Color color, float thickness)
    {
        EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
        EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
        EditorGUI.DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
        EditorGUI.DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
    }

    private void DrawAddVehiclePanel(LevelData data)
    {
        var cell = pendingNewVehicleCell.Value;
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField($"Thêm xe tại ô ({cell.x},{cell.y})", EditorStyles.boldLabel);

        newVehicleColorKey = EditorGUILayout.IntSlider("Màu (colorKey)", newVehicleColorKey, 0, MaxColorKey);
        newVehicleLength = EditorGUILayout.IntSlider("Độ dài xe", newVehicleLength, 1, 3);

        if (autoCapacityFromLength != null)
        {
            newVehicleCapacity = autoCapacityFromLength(newVehicleLength);
            EditorGUILayout.LabelField($"Sức chứa: {newVehicleCapacity}");
        }
        else
        {
            newVehicleCapacity = EditorGUILayout.IntSlider("Sức chứa", newVehicleCapacity, 5, 20);
        }

        newVehicleDir = (MoveDirection)EditorGUILayout.EnumPopup("Hướng", newVehicleDir);

        bool wantAdd = false, wantCancel = false;
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("➕ Thêm xe")) wantAdd = true;
            if (GUILayout.Button("Hủy")) wantCancel = true;
        }

        if (wantAdd)
        {
            int newId = data.vehicles.Count > 0 ? data.vehicles.Max(v => v.vehicleId) + 1 : 0;

            data.vehicles.Add(new VehicleData
            {
                vehicleId = newId,
                capacity = newVehicleCapacity,
                length = newVehicleLength,
                colorKey = newVehicleColorKey,
                gridPostion = cell,
                direction = newVehicleDir
            });

            pendingNewVehicleCell = null;
            SyncPeople(data);
            OnChanged?.Invoke();
        }
        else if (wantCancel)
        {
            pendingNewVehicleCell = null;
        }
    }

    private void DrawEditVehiclePanel(LevelData data)
    {
        var v = data.vehicles.FirstOrDefault(x => x.vehicleId == selectedVehicleId);
        if (v == null) { selectedVehicleId = -1; return; }

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField($"Đang sửa xe #{v.vehicleId}", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();

        v.colorKey = EditorGUILayout.IntSlider("Màu (colorKey)", v.colorKey, 0, MaxColorKey);
        v.length = EditorGUILayout.IntSlider("Độ dài xe", v.length, 1, 3);
        v.direction = (MoveDirection)EditorGUILayout.EnumPopup("Hướng", v.direction);

        if (autoCapacityFromLength != null)
        {
            v.capacity = autoCapacityFromLength(v.length);
            EditorGUILayout.LabelField($"Sức chứa: {v.capacity}");
        }
        else
        {
            v.capacity = EditorGUILayout.IntSlider("Sức chứa", v.capacity, 5, 20);
        }

        Vector2Int pos2D = new Vector2Int(v.gridPostion.x, v.gridPostion.y);
        pos2D = EditorGUILayout.Vector2IntField("Vị trí đầu xe", pos2D);
        v.gridPostion = new Vector3Int(pos2D.x, pos2D.y, 0);

        // Có thay đổi thì tự gom lại người cho khớp chỗ ngồi
        if (EditorGUI.EndChangeCheck())
        {
            SyncPeople(data);
            OnChanged?.Invoke();
        }

        EditorGUILayout.Space(6);

        bool wantDelete = false, wantRecheck = false;
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("🗑 Xóa xe này")) wantDelete = true;
            if (GUILayout.Button("✅ Re-check Solvable")) wantRecheck = true;
        }

        if (GUILayout.Button("🔄 Đồng bộ lại người theo màu"))
        {
            SyncPeople(data);
            OnChanged?.Invoke();
        }

        if (GUILayout.Button("Đóng panel"))
            selectedVehicleId = -1;

        if (wantDelete)
        {
            data.vehicles.Remove(v);
            selectedVehicleId = -1;
            SyncPeople(data);
            OnChanged?.Invoke();
        }
        else if (wantRecheck)
        {
            OnChanged?.Invoke();
        }
    }

    private bool IsVehicleAtCell(VehicleData v, Vector3Int cell)
    {
        Vector3Int backDelta = -GameMechanics.ToDelta(v.direction);
        for (int i = 0; i < v.length; i++)
            if (v.gridPostion + backDelta * i == cell) return true;
        return false;
    }

    // ===== Sinh người theo màu: tổng người mỗi màu = tổng chỗ ngồi của xe màu đó =====
    private void SyncPeople(LevelData data)
    {
        LevelGenerator.RebuildColorsAndPeople(data.vehicles, data.personGroups);
        EditorUtility.SetDirty(data);
    }

    // Dùng cho nút "Rebuild toàn bộ"
    public void RebuildAllPersonGroups(LevelData data)
    {
        SyncPeople(data);

        int totalSeats = data.vehicles.Sum(v => v.capacity);
        int totalPeople = data.personGroups.Sum(p => p.Count);
        Debug.Log(
            $"✅ Rebuild thành công!\nXe: {data.vehicles.Count}\nTổng chỗ: {totalSeats}\n" +
            $"Tổng người: {totalPeople}\nSố nhóm người: {data.personGroups.Count}");
    }
}