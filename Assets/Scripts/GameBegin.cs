using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public enum UIAnimType { Slide, Popup, Fade, SlideAndFade }
public enum SlideFrom { Left, Right, Top, Bottom }

[Serializable]
public class UIAnimItem
{
    public RectTransform target;
    public UIAnimType type = UIAnimType.Slide;
    public SlideFrom from = SlideFrom.Left;
    public float duration = 0.6f;
    public float delay = 0f;
    public Ease ease = Ease.OutQuart;

    [HideInInspector] public Vector2 originalPos;
    [HideInInspector] public Vector3 originalScale;
    [HideInInspector] public CanvasGroup canvasGroup;
}

public class GameBegin : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;

    [SerializeField] private UIAnimItem[] items;
    [SerializeField] private bool ignoreTimeScale = true;
    [SerializeField] private UnityEvent onAllCompleted;

    private Sequence sequence;

    [SerializeField] private GameObject blockRaycastPanel;
    private void Awake()
    {
        // Tự động nhận RectTransform của chính object mang script (hoặc Canvas cha) nếu chưa gán
        if (canvasRect == null)
        {
            canvasRect = GetComponent<RectTransform>();
        }

        // Lưu trạng thái gốc và thiết lập trạng thái ẩn NGAY LẬP TỨC ở Awake 
        // để tránh bị chớp hình (glitch) ở frame đầu tiên khi bật Scene/Canvas
        foreach (var item in items)
        {
            if (item.target == null) continue;

            item.originalPos = item.target.anchoredPosition;
            item.originalScale = item.target.localScale;

            if (item.type == UIAnimType.Fade || item.type == UIAnimType.SlideAndFade)
            {
                item.canvasGroup = item.target.GetComponent<CanvasGroup>();
                if (item.canvasGroup == null)
                    item.canvasGroup = item.target.gameObject.AddComponent<CanvasGroup>();
            }

            // Ẩn sẵn object trước khi animation bắt đầu chạy
            PrepareHiddenState(item);
        }
    }

    private void OnEnable() => Play();

    private void OnDisable()
    {
        sequence?.Kill();
        ResetToOriginal();
    }

    public void Play()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence().SetUpdate(ignoreTimeScale);
        // Đảm bảo tắt tấm chắn nếu object bị disable giữa chừng
        if (blockRaycastPanel != null)
        {
            blockRaycastPanel.SetActive(true);
        }

        foreach (var item in items)
        {
            if (item.target == null) continue;

            // Đảm bảo đưa về trạng thái ẩn trước khi chạy tween
            PrepareHiddenState(item);
            sequence.Insert(item.delay, BuildTween(item));
        }

        sequence.OnComplete(() =>
        {
            if (blockRaycastPanel != null)
            {
                blockRaycastPanel.SetActive(false);
            }
            onAllCompleted?.Invoke();
        });
    }

    private void PrepareHiddenState(UIAnimItem item)
    {
        switch (item.type)
        {
            case UIAnimType.Popup:
                item.target.localScale = Vector3.zero;
                break;
            case UIAnimType.Fade:
                if (item.canvasGroup != null) item.canvasGroup.alpha = 0f;
                break;
            case UIAnimType.SlideAndFade:
                if (item.canvasGroup != null) item.canvasGroup.alpha = 0f;
                item.target.anchoredPosition = item.originalPos + GetOffset(item.from);
                break;
            case UIAnimType.Slide:
            default:
                item.target.anchoredPosition = item.originalPos + GetOffset(item.from);
                break;
        }
    }

    private Tween BuildTween(UIAnimItem item)
    {
        switch (item.type)
        {
            case UIAnimType.Popup:
                return item.target
                    .DOScale(item.originalScale, item.duration)
                    .SetEase(Ease.OutBack);

            case UIAnimType.Fade:
                return item.canvasGroup.DOFade(1f, item.duration).SetEase(item.ease);

            case UIAnimType.SlideAndFade:
                return DOTween.Sequence()
                    .Join(item.target.DOAnchorPos(item.originalPos, item.duration).SetEase(item.ease))
                    .Join(item.canvasGroup.DOFade(1f, item.duration));

            case UIAnimType.Slide:
            default:
                return item.target
                    .DOAnchorPos(item.originalPos, item.duration)
                    .SetEase(item.ease);
        }
    }

    private Vector2 GetOffset(SlideFrom from)
    {
        if (canvasRect == null) return Vector2.zero;

        // Lấy kích thước chuẩn của Canvas/Panel cha để tính khoảng cách bay từ ngoài vào
        float w = canvasRect.rect.width;
        float h = canvasRect.rect.height;

        switch (from)
        {
            case SlideFrom.Left: return new Vector2(-w, 0);
            case SlideFrom.Right: return new Vector2(w, 0);
            case SlideFrom.Top: return new Vector2(0, h);
            case SlideFrom.Bottom: return new Vector2(0, -h);
            default: return Vector2.zero;
        }
    }

    private void ResetToOriginal()
    {
        foreach (var item in items)
        {
            if (item.target == null) continue;

            item.target.anchoredPosition = item.originalPos;
            item.target.localScale = item.originalScale;
            if (item.canvasGroup != null) item.canvasGroup.alpha = 1f;
        }

        // Đảm bảo tắt tấm chắn nếu object bị disable giữa chừng
        if (blockRaycastPanel != null)
        {
            blockRaycastPanel.SetActive(false);
        }
    }
}