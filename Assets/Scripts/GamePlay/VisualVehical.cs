using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleState
{
    public int id;
    public Color color;
    public int capacity;        // số người xe có thể chứa
    public int currentOccupied; // số người đã lên xe
    public int colorKey;
    public int length;
    public Vector3Int position;
    public MoveDirection direction;
    public bool isActive;

    public bool IsFull => currentOccupied >= capacity;
    public int AvailableSeats => capacity - currentOccupied;

    public void GotOnBus()
    {
        if (currentOccupied < capacity)
            currentOccupied++;
    }
}

public class VisualVehical : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderers;
    MaterialPropertyBlock propertyBlock;
    private Vector3 _startScale;
    private Vector3 _startPos;

    private Vector3 _targetScale;
    private Vector3 _targetPos;
    int _duration = 1;

    private  Sequence _sequence;

    public void SetupVehicle(Color color)
    {
        if (propertyBlock == null) return;

        meshRenderers.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor(Constans.colorURPRenderer, color);
        meshRenderers.SetPropertyBlock(propertyBlock);
    }

    private void Awake()
    {
        meshRenderers = GetComponent<MeshRenderer>();
        propertyBlock = new MaterialPropertyBlock(); // khoi tạo 

        _startPos = transform.localPosition;
        _startScale = transform.localScale;
    }
    private void OnEnable()
    {
        _sequence?.Kill();
        _targetPos = _startPos + Vector3.up *0.1f;
        
        _targetScale= _startScale *1.05f;
        _sequence = DOTween.Sequence();
        _sequence.Append(this.transform.DOScale(_targetScale, _duration))
            .Join(this.transform.DOLocalMove(_targetPos, _duration))
            .SetLoops(-1,LoopType.Yoyo);
    }

    private void OnDisable()
    {
        _sequence?.Kill();
        _sequence = null;
        transform.localScale = _startScale;
            transform.position = _startPos;

    }
}
