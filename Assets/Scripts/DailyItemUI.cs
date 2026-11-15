using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DailyItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text dayText;
    [SerializeField] private Text amountText;
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject claimedOverlay; // Tấm màn đen mờ + dấu tích (✓)
    [SerializeField] private Outline highlightOutline;  // Viền sáng cho ngày hôm nay

    private RewardItem itemData;
    private Sequence idleSequence;

    public void Setup(RewardItem data, bool isClaimed, bool isToday)
    {
        itemData = data;

        if (dayText != null) dayText.text = $"DAY {data.dayIndex}";
        if (amountText != null) amountText.text = $"x{data.amount}";
        if (iconImage != null && data.rewardIcon != null) iconImage.sprite = data.rewardIcon;

        // 1. Trạng thái đã nhận: Bật lớp phủ tối
        if (claimedOverlay != null)
            claimedOverlay.SetActive(isClaimed);

        // 2. Trạng thái hôm nay: Bật viền Outline + phóng to nhẹ + hiệu ứng lắc định kỳ
        if (highlightOutline != null)
            highlightOutline.enabled = isToday;

        if (isToday)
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
        if (iconImage == null) return;

        Transform iconTrans = iconImage.transform;
        idleSequence = DOTween.Sequence()
            .AppendInterval(2.5f)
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
        if (iconImage != null)
        {
            iconImage.transform.localScale = Vector3.one;
            iconImage.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnDisable() => StopJuiceAnimation();
}