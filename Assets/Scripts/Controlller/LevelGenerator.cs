using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LevelGenerator
{
    private const int MaxColors = 6;         // = số màu trong AvailableColors của Board
    private const int MaxGroupSize = 20;

    private int width, height;
    private int minVehicleLength = 1, maxVehicleLength = 3;
    private float targetScale = 1.0f;
    public const int PaletteSize = 6;

    private class Seg
    {
        public List<Vector3Int> cells = new List<Vector3Int>();
        public bool horizontal;
        public bool removed;
    }

    private List<Seg> segs;
    private int[,] owner;                    // -1 = ô trống
    private List<VehicleData> vehicles;
    private List<PersonGroupData> personGroups;

    public void Setup(int gridWidth, int gridHeight, int vCount, int minLen, int maxLen, float globalScale)
    {
        width = Mathf.Max(2, gridWidth);
        height = Mathf.Max(2, gridHeight);
        minVehicleLength = Mathf.Clamp(minLen, 1, 3);
        maxVehicleLength = Mathf.Clamp(maxLen, minVehicleLength, 3);
        targetScale = globalScale;
    }
    private void GenerateBalancedPeople()
    {
        personGroups = new List<PersonGroupData>();
        RebuildColorsAndPeople(vehicles, personGroups);
    }

    // Hàm static: LevelGenerator, GridManager và Editor đều gọi được
    // 1. Gán colorKey theo thứ tự xe (i % 6), giống cách cũ của bạn
    // 2. Gộp người cùng màu thành nhóm lớn 4..20, tổng người = tổng chỗ ngồi
    public static void RebuildColorsAndPeople(List<VehicleData> vehicles, List<PersonGroupData> personGroups)
    {
        for (int i = 0; i < vehicles.Count; i++)
            vehicles[i].colorKey = i % PaletteSize;

        personGroups.Clear();

        foreach (var g in vehicles.GroupBy(v => v.colorKey))
        {
            int seats = g.Sum(v => v.capacity);               // chẵn, >= 4
            int n = Mathf.CeilToInt(seats / (float)MaxGroupSize);
            int baseSize = (seats / n) / 2 * 2;               // chẵn
            int extra = seats - baseSize * n;                 // chẵn

            for (int i = 0; i < n; i++)
            {
                int count = baseSize + (extra > 0 ? 2 : 0);
                if (extra > 0) extra -= 2;
                personGroups.Add(new PersonGroupData { colorKey = g.Key, Count = count });
            }
        }

        // Xáo trộn để các màu đan xen, rồi đánh lại id
        var shuffled = personGroups.OrderBy(_ => Random.value).ToList();
        personGroups.Clear();
        personGroups.AddRange(shuffled);
        for (int i = 0; i < personGroups.Count; i++)
            personGroups[i].groupPersonId = i;
    }

    public LevelData GenerateLevelData(int levelIndex)
    {
        vehicles = new List<VehicleData>();
        personGroups = new List<PersonGroupData>();

        TileGrid();
        PeelAndAssignDirections();
        GenerateBalancedPeople();

        var data = ScriptableObject.CreateInstance<LevelData>();
        data.width = width;
        data.height = height;
        data.levelIndex = levelIndex;
        data.vehicleScale = targetScale;
        data.vehicles = vehicles;
        data.personGroups = personGroups;
        data.cellSize = 28f;
        data.spacing = 1;
        return data;
    }

    // ===== BƯỚC 1: lát kín lưới bằng các đoạn xe =====
    private void TileGrid()
    {
        segs = new List<Seg>();
        owner = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                owner[x, y] = -1;

        var allCells = Enumerable.Range(0, width)
            .SelectMany(x => Enumerable.Range(0, height).Select(y => new Vector3Int(x, y, 0)))
            .OrderBy(_ => Random.value)
            .ToList();

        foreach (var start in allCells)
        {
            if (owner[start.x, start.y] != -1) continue;

            bool horizontal = Random.value < 0.5f;
            int wantLen = Random.Range(minVehicleLength, maxVehicleLength + 1);
            Vector3Int step = horizontal ? Vector3Int.right : Vector3Int.up;

            var s = new Seg { horizontal = horizontal };
            int idx = segs.Count;

            for (int i = 0; i < wantLen; i++)
            {
                Vector3Int c = start + step * i;
                if (!InBounds(c) || owner[c.x, c.y] != -1) break;
                s.cells.Add(c);
                owner[c.x, c.y] = idx;
            }

            if (s.cells.Count > 0) segs.Add(s);
        }
    }

    // ===== BƯỚC 2: gỡ từng xe ra, gán hướng (đảm bảo lưới giải được) =====
    private void PeelAndAssignDirections()
    {
        int idCounter = 0;

        while (segs.Any(x => !x.removed))
        {
            var validOptions = (from i in Enumerable.Range(0, segs.Count)
                                let seg = segs[i]
                                where !seg.removed
                                from dir in GetAllowedDirs(seg)
                                where CanExit(i, dir)
                                select new { segIndex = i, dir }).ToList();

            if (validOptions.Count == 0)
            {
                if (!SplitRandomLongSegment()) break;
                continue;
            }

            var pick = validOptions[Random.Range(0, validOptions.Count)];
            Seg s = segs[pick.segIndex];
            int len = s.cells.Count;

            vehicles.Add(new VehicleData
            {
                vehicleId = idCounter,
                capacity = VehicleCapacityRules.GetCapacity(len),
                length = len,
                gridPostion = GetHead(s, pick.dir),
                direction = pick.dir
            });

            foreach (var c in s.cells) owner[c.x, c.y] = -1;
            s.removed = true;
            idCounter++;
        }
    }

    private List<MoveDirection> GetAllowedDirs(Seg s)
    {
        if (s.cells.Count == 1)
            return new List<MoveDirection> { MoveDirection.Left, MoveDirection.Right, MoveDirection.Up, MoveDirection.Down };

        return s.horizontal
            ? new List<MoveDirection> { MoveDirection.Left, MoveDirection.Right }
            : new List<MoveDirection> { MoveDirection.Up, MoveDirection.Down };
    }

    private Vector3Int GetHead(Seg s, MoveDirection dir)
    {
        Vector3Int d = GameMechanics.ToDelta(dir);
        return s.cells.OrderByDescending(c => c.x * d.x + c.y * d.y).First();
    }

    private bool CanExit(int segIndex, MoveDirection dir)
    {
        Vector3Int d = GameMechanics.ToDelta(dir);
        Vector3Int c = GetHead(segs[segIndex], dir) + d;

        while (InBounds(c))
        {
            int o = owner[c.x, c.y];
            if (o != -1 && o != segIndex) return false;
            c += d;
        }
        return true;
    }

    private bool SplitRandomLongSegment()
    {
        var longOnes = segs.Where(s => !s.removed && s.cells.Count > 1).ToList();
        if (longOnes.Count == 0) return false;

        Seg old = longOnes[Random.Range(0, longOnes.Count)];
        old.removed = true;
        foreach (var c in old.cells) owner[c.x, c.y] = -1;

        foreach (var c in old.cells)
        {
            var single = new Seg { horizontal = old.horizontal };
            single.cells.Add(c);
            owner[c.x, c.y] = segs.Count;
            segs.Add(single);
        }
        return true;
    }

    // ===== BƯỚC 3: gán colorKey cho xe, rồi gộp người cùng màu thành nhóm lớn 4..20 =====
  

    private bool InBounds(Vector3Int c) => c.x >= 0 && c.x < width && c.y >= 0 && c.y < height;
}