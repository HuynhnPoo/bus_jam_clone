using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class Board
{
    public int width, height;
    public float cellSize, spacing;

    public CellState[,] cells;
    public List<VehicleState> vehicles;

    // Hàng chờ người theo màu: colorKey -> danh sách nhóm còn lại
    private Dictionary<int, List<PersonGroupData>> queueByColor;

    // colorKey -> màu thật (random mỗi lần vào game)
    public Color[] colorMap;
    public Color GetColor(int colorKey) => colorMap[colorKey];

    public enum CellState { Empty, Vehicle }

    private static readonly Color[] AvailableColors =
    {
        new Color(1f, 0.2f, 0.2f),     // Red
        new Color(0.2f, 0.5f, 1f),     // Blue
        new Color(0.2f, 0.8f, 0.3f),   // Green
        new Color(1f, 0.8f, 0.1f),     // Yellow
        new Color(0.7f, 0.3f, 1f),     // Purple
        new Color(1f, 0.5f, 0.1f)      // Orange
    };

    public Color GetRandomColor() => AvailableColors[Random.Range(0, AvailableColors.Length)];

    public static Board FromLevelData(LevelData data)
    {
        Board b = new Board
        {
            width = data.width,
            height = data.height,
            cellSize = data.cellSize,
            spacing = data.spacing,
            cells = new CellState[data.width, data.height],
            vehicles = new List<VehicleState>()
        };

        // Số màu = colorKey lớn nhất + 1. Mỗi colorKey được 1 màu thật khác nhau.
        int colorCount = data.vehicles.Count > 0 ? data.vehicles.Max(v => v.colorKey) + 1 : 1;
        b.colorMap = GetRandomColors(colorCount).ToArray();

        for (int i = 0; i < data.vehicles.Count; i++)
        {
            var v = data.vehicles[i];
            var state = new VehicleState
            {
                id = v.vehicleId,
                colorKey = v.colorKey,
                color = b.colorMap[v.colorKey],
                capacity = v.capacity,
                currentOccupied = 0,
                length = v.length,
                position = v.gridPostion,
                direction = v.direction,
                isActive = true
            };
            b.vehicles.Add(state);

            foreach (var c in b.GetOccupiedCells(state))
            {
                if (!b.InBounds(c)) continue;

                if (b.cells[c.x, c.y] == CellState.Vehicle)
                    Debug.LogError($"[CẢNH BÁO OVERLAP] Xe ID: {state.id} bị ghi đè lên ô ({c.x}, {c.y}) đã có xe khác đứng!");

                b.cells[c.x, c.y] = CellState.Vehicle;
            }
        }

        // Hàng chờ người theo màu (copy ra để không làm hỏng LevelData)
        b.queueByColor = new Dictionary<int, List<PersonGroupData>>();
        foreach (var p in data.personGroups)
        {
            if (!b.queueByColor.TryGetValue(p.colorKey, out var list))
                b.queueByColor[p.colorKey] = list = new List<PersonGroupData>();

            list.Add(new PersonGroupData
            {
                groupPersonId = p.groupPersonId,
                Count = p.Count,
                colorKey = p.colorKey
            });
        }

        return b;
    }

    public static List<Color> GetRandomColors(int count)
    {
        List<Color> colors = new List<Color>(AvailableColors);
        Shuffle(colors);

        List<Color> result = new List<Color>();
        for (int i = 0; i < count; i++)
            result.Add(colors[i % colors.Count]);

        return result;
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // Dùng cho UI/debug: các nhóm người còn chờ của một màu
    public IReadOnlyList<PersonGroupData> GetQueue(int colorKey)
        => queueByColor.TryGetValue(colorKey, out var q) ? q : new List<PersonGroupData>();

    public Vector3 GetPositionWorld(float x, float y)
    {
        float step = cellSize + spacing;
        float offsetX = (width - 1) * step / 2f;
        float offsetY = (height - 1) * step / 2f;
        float flippedY = (height - 1) - y;

        return new Vector3(x * step - offsetX, flippedY * step - offsetY);
    }

    public Vector3 GetVehicleCenterWorld(VehicleState v)
    {
        Vector3Int back = -GameMechanics.ToDelta(v.direction);
        float k = (v.length - 1) * 0.5f;
        return GetPositionWorld(v.position.x + back.x * k,
                                v.position.y + back.y * k);
    }

    public bool CheckIfPathIsClear(VehicleState v)
    {
        Vector3Int dirDelta = GameMechanics.ToDelta(v.direction);
        int checkX = v.position.x + dirDelta.x;
        int checkY = v.position.y + dirDelta.y;

        while (checkX >= 0 && checkX < width && checkY >= 0 && checkY < height)
        {
            if (cells[checkX, checkY] == CellState.Vehicle) return false;
            checkX += dirDelta.x;
            checkY += dirDelta.y;
        }
        return true;
    }

    public void RemoveVehicleFromBoard(int vehicleId)
    {
        var v = vehicles.FirstOrDefault(x => x.id == vehicleId);
        if (v == null) return;

        foreach (var c in GetOccupiedCells(v))
            if (InBounds(c)) cells[c.x, c.y] = CellState.Empty;

        v.isActive = false;
    }

    private List<Vector3Int> GetOccupiedCells(VehicleState v)
    {
        var result = new List<Vector3Int>();
        Vector3Int backDelta = -GameMechanics.ToDelta(v.direction);
        for (int i = 0; i < v.length; i++)
            result.Add(v.position + backDelta * i);
        return result;
    }

    public bool TryMoveVehicle(int vehicleId, out int progress)
    {
        progress = 0;

        VehicleState v = vehicles.FirstOrDefault(x => x.id == vehicleId && x.isActive);
        if (v == null) return false;

        // Xe chỉ đi được khi đường phía trước thông thoáng
        if (!CheckIfPathIsClear(v)) return false;

        // Xóa vị trí cũ khỏi grid
        foreach (var c in GetOccupiedCells(v))
            if (InBounds(c)) cells[c.x, c.y] = CellState.Empty;

        // Chạy tới ô cuối cùng trong grid (sát cửa thoát)
        Vector3Int delta = GameMechanics.ToDelta(v.direction);
        Vector3Int cur = v.position;
        while (InBounds(cur + delta))
        {
            cur += delta;
            progress++;
        }
        v.position = cur;

        // Đón người CÙNG MÀU
        progress += BoardFromQueue(v);

        if (v.currentOccupied >= v.capacity)
        {
            v.isActive = false;     // đủ người, xe rời đi
            progress++;
        }
        else
        {
            // Chưa đủ người: xe đứng lại ở cuối đường
            foreach (var c in GetOccupiedCells(v))
                if (InBounds(c)) cells[c.x, c.y] = CellState.Vehicle;
        }

        return progress > 0;
    }

    // Lấy người từ hàng chờ cùng màu. Có thể lấy từ nhiều nhóm, hoặc một phần của nhóm.
    private int BoardFromQueue(VehicleState v)
    {
        if (!queueByColor.TryGetValue(v.colorKey, out var queue)) return 0;

        int boarded = 0;
        while (v.currentOccupied < v.capacity && queue.Count > 0)
        {
            var g = queue[0];
            int take = Mathf.Min(g.Count, v.capacity - v.currentOccupied);

            v.currentOccupied += take;
            g.Count -= take;
            boarded += take;

            if (g.Count <= 0) queue.RemoveAt(0);
        }
        return boarded;
    }

    public bool IsCleared() => vehicles.All(v => !v.isActive);

    private bool InBounds(Vector3Int p) => p.x >= 0 && p.x < width && p.y >= 0 && p.y < height;
}