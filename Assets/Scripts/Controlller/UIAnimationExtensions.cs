using System;
using DG.Tweening;
using UnityEngine;

public static class UIAnimation
{
    // ================= CẤU HÌNH CHUNG =================
    public const float DefaultDuration = 0.3f;
    public const Ease DefaultEase = Ease.OutCubic;
    public const Ease PopupInEase = Ease.OutBack;
    public const Ease PopupOutEase = Ease.InBack;

    // ================= SCALE / POPUP =================

    public static Tween ShowPopup(this RectTransform rect, float duration = DefaultDuration, Ease ease = PopupInEase, Action onComplete = null)
    {
        rect.DOKill();
        rect.gameObject.SetActive(true);
        rect.localScale = Vector3.zero;

        return rect.DOScale(Vector3.one, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() => onComplete?.Invoke());
    }

    public static Tween HidePopup(this RectTransform rect, float duration = 0.2f, Ease ease = PopupOutEase, Action onComplete = null)
    {
        rect.DOKill();

        return rect.DOScale(Vector3.zero, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() =>
            {
               // rect.gameObject.SetActive(false);
                onComplete?.Invoke();
            });
    }

    // ================= MOVE =================

    public static Tween MoveUI(this RectTransform rect, Vector2 targetPos, float duration = DefaultDuration, Ease ease = DefaultEase)
    {
        rect.DOKill();
        return rect.DOAnchorPos(targetPos, duration).SetEase(ease).SetUpdate(true);
    }

    public static Tween MoveFromUI(this RectTransform rect, Vector2 startPos, Vector2 endPos, float duration = DefaultDuration, Ease ease = DefaultEase)
    {
        rect.DOKill();
        rect.anchoredPosition = startPos;
        return rect.DOAnchorPos(endPos, duration).SetEase(ease).SetUpdate(true);
    }

    // ================= FADE =================

    /// <summary>Fade in — tự thêm CanvasGroup nếu chưa có</summary>
    public static Tween FadeIn(this RectTransform rect, float duration = 0.2f, Ease ease = Ease.OutQuad, Action onComplete = null)
    {
        var cg = rect.GetOrAddCanvasGroup();
        rect.DOKill();
        rect.gameObject.SetActive(true);
        cg.alpha = 0f;

        return cg.DOFade(1f, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() => onComplete?.Invoke());
    }

    /// <summary>Fade out — tự tắt GameObject khi xong</summary>
    public static Tween FadeOut(this RectTransform rect, float duration = 0.15f, Ease ease = Ease.Linear, Action onComplete = null)
    {
        var cg = rect.GetOrAddCanvasGroup();
        rect.DOKill();

        return cg.DOFade(0f, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                rect.gameObject.SetActive(false);
                onComplete?.Invoke();
            });
    }

    // ================= SEQUENCE =================

    public static Sequence PlaySequence(this RectTransform rect, params Func<RectTransform, Tween>[] steps)
    {
        rect.DOKill();
        var seq = DOTween.Sequence().SetUpdate(true);

        foreach (var step in steps)
        {
            var tween = step(rect);
            if (tween != null) seq.Append(tween);
        }
        return seq;
    }

    public static Sequence PlayParallel(this RectTransform rect, params Func<RectTransform, Tween>[] steps)
    {
        rect.DOKill();
        var seq = DOTween.Sequence().SetUpdate(true);

        foreach (var step in steps)
        {
            var tween = step(rect);
            if (tween != null) seq.Join(tween);
        }
        return seq;
    }

    // ================= TIỆN ÍCH =================

    /// <summary>Dừng toàn bộ animation đang chạy trên rect này</summary>
    public static void StopAnimation(this RectTransform rect)
    {
        rect.DOKill();
    }

    /// <summary>Ping-pong: phóng to rồi thu về (dùng cho nút bấm)</summary>
    public static Tween Punch(this RectTransform rect, float scale = 1.15f, float duration = 0.15f, Ease ease = Ease.OutQuad)
    {
        rect.DOKill();
        return rect.DOScale(Vector3.one * scale, duration / 2f)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() =>
                rect.DOScale(Vector3.one, duration / 2f)
                    .SetEase(Ease.InQuad)
                    .SetUpdate(true));
    }

    private static CanvasGroup GetOrAddCanvasGroup(this RectTransform rect)
    {
        var cg = rect.GetComponent<CanvasGroup>();
        if (cg == null) cg = rect.gameObject.AddComponent<CanvasGroup>();
        return cg;
    }
}