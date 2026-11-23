using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class VehicleCapacityRules
{
    public static int GetCapacity(int length)
    {
        switch (length)
        {
            case 1: return 4;
            case 2: return 6;
            case 3: return 8;
            default: return 4;
        }
    }
}

public static class LevelSolver
{
    public static bool Verify(LevelData data)
    {
        if (!ValidateData(data)) return false;

        Board board = Board.FromLevelData(data);
        int safety = 0;

        while (!board.IsCleared() && safety < 500)
        {
            safety++;
            bool progressed = false;

            foreach (var v in board.vehicles.Where(x => x.isActive).ToList())
            {
                if (board.TryMoveVehicle(v.id, out int progress) && progress > 0)
                    progressed = true;
            }

            if (!progressed) return false;
        }

        return board.IsCleared();
    }

    private static bool ValidateData(LevelData data)
    {
        if (data == null || data.vehicles == null || data.personGroups == null ||
            data.vehicles.Count == 0 || data.width <= 0 || data.height <= 0)
            return false;

        var ids = new HashSet<int>();
        var occupied = new bool[data.width, data.height];
        var seats = new Dictionary<int, int>();    // colorKey -> tổng chỗ ngồi
        var people = new Dictionary<int, int>();   // colorKey -> tổng người

        // 1. Kiểm tra xe
        foreach (var v in data.vehicles)
        {
            if (!ids.Add(v.vehicleId))
            {
                Debug.LogError($"Trùng Vehicle ID: {v.vehicleId}");
                return false;
            }
            if (v.length < 1 || v.length > 3)
            {
                Debug.LogError($"Xe {v.vehicleId}: length không hợp lệ ({v.length}).");
                return false;
            }
            if (v.capacity != VehicleCapacityRules.GetCapacity(v.length))
            {
                Debug.LogError($"Xe {v.vehicleId}: capacity={v.capacity} sai với length={v.length}.");
                return false;
            }
            if (v.colorKey < 0 || v.colorKey >= 6)
            {
                Debug.LogError($"Xe {v.vehicleId}: colorKey={v.colorKey} không hợp lệ (0..5).");
                return false;
            }

            Vector3Int back = -GameMechanics.ToDelta(v.direction);
            for (int i = 0; i < v.length; i++)
            {
                Vector3Int c = v.gridPostion + back * i;
                if (c.x < 0 || c.x >= data.width || c.y < 0 || c.y >= data.height)
                {
                    Debug.LogError($"Xe {v.vehicleId} nằm ngoài grid tại {c}");
                    return false;
                }
                if (occupied[c.x, c.y])
                {
                    Debug.LogError($"Xe {v.vehicleId} overlap tại {c}");
                    return false;
                }
                occupied[c.x, c.y] = true;
            }

            seats[v.colorKey] = (seats.TryGetValue(v.colorKey, out int s) ? s : 0) + v.capacity;
        }

        // 2. Kiểm tra nhóm người
        foreach (var p in data.personGroups)
        {
            if (p.Count < 4 || p.Count > 20)
            {
                Debug.LogError($"Nhóm {p.groupPersonId}: Count={p.Count}, phải trong 4..20");
                return false;
            }
            people[p.colorKey] = (people.TryGetValue(p.colorKey, out int c) ? c : 0) + p.Count;
        }

        // 3. Mỗi màu: người == chỗ ngồi (không thừa không thiếu)
        foreach (var kv in seats)
        {
            people.TryGetValue(kv.Key, out int total);
            if (total != kv.Value)
            {
                Debug.LogError($"Màu {kv.Key}: người={total}, chỗ ngồi={kv.Value}");
                return false;
            }
        }
        foreach (var key in people.Keys)
        {
            if (!seats.ContainsKey(key))
            {
                Debug.LogError($"Có người màu {key} nhưng không có xe màu {key}.");
                return false;
            }
        }

        return true;
    }
}