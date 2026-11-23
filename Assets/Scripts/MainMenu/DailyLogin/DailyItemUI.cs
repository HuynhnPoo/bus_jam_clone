using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class DailyItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI textDay;
    [SerializeField] private TextMeshProUGUI textAmount;
    [SerializeField] private Image spriteIcon;

    [SerializeField] private GameObject claimedOverlay; // Tấm màn đen mờ + dấu tích (✓)
    [SerializeField] private Outline highlightOutline;  // Viền sáng cho ngày hôm nay

    private Sequence idleSequence;
  
    public void Setup(RewardItem data, bool isClaimed, bool isToday)
    {
       
        // 1. Gán dữ liệu từ Data lên UI
        if (textDay != null) textDay.SetText("Day " + data.dayIndex.ToString());
        if (textAmount != null) textAmount.SetText("x" + data.amount.ToString());
        if (spriteIcon != null) spriteIcon.sprite = data.rewardIcon;

        // 2. Trạng thái đã nhận (Claimed): Bật lớp phủ tối, tắt hiệu ứng
        if (claimedOverlay != null)
            claimedOverlay.SetActive(isClaimed);

        // 3. Trạng thái viền sáng (Outline) chỉ bật khi đúng ngày và CHƯA nhận
        bool showHighlight = isToday && !isClaimed;
        if (highlightOutline != null)
            highlightOutline.enabled = showHighlight;

        // 4. Xử lý hiệu ứng Juice (phóng to & lắc lư)
        // Điều kiện: Phải là ngày hôm nay VÀ chưa nhận quà thì mới chạy animation.
        // Khi đã bấm nhận rồi (isClaimed = true), hiệu ứng sẽ lập tức dừng lại và reset về mặc định!
        if (showHighlight)
        {
            transform.localScale = Vector3.one * 1.06f;
            StartJuiceAnimation();
        }
        else
        {
            StopJuiceAnimation();
            transform.localScale = Vector3.one;
        }
    }
    private void StartJuiceAnimation()
    {
        StopJuiceAnimation();
        if (spriteIcon == null) return;

        Transform iconTrans = spriteIcon.transform;
        idleSequence = DOTween.Sequence()
            .AppendInterval(2.5f) // Đứng yên 2.5 giây rồi mới lắc
            .Append(iconTrans.DOScale(1.18f, 0.15f).SetEase(Ease.OutQuad))
            .Append(iconTrans.DOScale(1f, 0.15f).SetEase(Ease.InQuad))
            .Append(iconTrans.DORotate(new Vector3(0, 0, 10f), 0.1f))
            .Append(iconTrans.DORotate(new Vector3(0, 0, -10f), 0.1f))
            .Append(iconTrans.DORotate(Vector3.zero, 0.1f))
            .SetLoops(-1)
            .SetUpdate(true);
    }

    private void StopJuiceAnimation()
    {
        idleSequence?.Kill();
        if (spriteIcon != null)
        {
            spriteIcon.transform.localScale = Vector3.one;
            spriteIcon.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnDisable() => StopJuiceAnimation();

}