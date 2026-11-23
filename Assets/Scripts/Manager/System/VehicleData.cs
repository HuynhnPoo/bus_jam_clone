using UnityEngine;

public enum MoveDirection { Up, Down, Left, Right }

[System.Serializable]
public class VehicleData
{
    public int vehicleId;
    public int capacity;
    public int length;
    public int colorKey;              // số thứ tự màu (0,1,2...), KHÔNG phải màu thật
    public Vector3Int gridPostion;
    public MoveDirection direction;
}

[System.Serializable]
public class PersonGroupData
{
    public int groupPersonId;
    public int Count;                 // nhóm lớn 4..20
    public int colorKey;              // cùng colorKey thì cùng màu với xe
}