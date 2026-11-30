using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Reference Resolution (thiết kế gốc)")]
    [SerializeField] private float referenceWidth = 1080f;
    [SerializeField] private float referenceHeight = 1920f;

    [Header("Camera")]
    [SerializeField] private float referenceFOV = 110f;

    [Header("Vertical Anchor")]
    [Tooltip("0 = giữa (dư chia đều). " +
             "1 = neo cạnh TRÊN (camera dịch XUỐNG, dư dồn xuống dưới). " +
             "-1 = neo cạnh DƯỚI (camera dịch LÊN, dư dồn lên trên).")]
    [Range(-1f, 1f)]
    [SerializeField] private float anchorVertical = 1f;

    [Tooltip("Khoảng cách (world units) từ camera tới mặt phẳng gameplay. Dùng để quy đổi tỉ lệ màn hình ↔ world.")]
    [SerializeField] private float referenceDistance = 10f;

    private Camera cam;
    private float appliedOffset; // offset đã áp lần trước (để hoàn tác)

    private void Awake()
    {
        cam = GetComponent<Camera>();
        AdjustCamera();
    }

    private void OnValidate()
    {
        if (cam != null) AdjustCamera(); // xem trước trong Editor
    }

    //private void LateUpdate()
    //{
    //    // LateUpdate để nếu có script camera-follow khác, nó chạy trước.
    //    // Nếu camera tĩnh, chỉ cần gọi trong Awake là đủ.
    //    AdjustCamera();
    //}

    private void AdjustCamera()
    {
        if (Screen.height <= 0 || referenceHeight <= 0) return;

        // ===== Ratio (đây là "tỉ lệ" bạn cần — KHÔNG dùng pixel) =====
        float refAspect = referenceWidth / referenceHeight;      // 0.5625
        float curAspect = (float)Screen.width / Screen.height;  // 0.45

        float refHalfFOV = referenceFOV * 0.5f * Mathf.Deg2Rad;
        float curHalfFOV = Mathf.Atan(Mathf.Tan(refHalfFOV) * (refAspect / curAspect));
        cam.fieldOfView = curHalfFOV * 2f * Mathf.Rad2Deg;

        // Tính view height (world units) tại referenceDistance cho cả 2 FOV
        float refViewHeight = 2f * referenceDistance * Mathf.Tan(refHalfFOV);
        float curViewHeight = 2f * referenceDistance * Mathf.Tan(curHalfFOV);
        float extraHeight = curViewHeight - refViewHeight;   // phần dư (world units)

        float newOffset = extraHeight * 0.5f * anchorVertical;

        // Hoàn tác offset cũ rồi áp offset mới (an toàn khi có script khác di chuyển camera)
        transform.position += transform.up * appliedOffset;
        transform.position -= transform.up * newOffset;
        appliedOffset = newOffset;
    }

}