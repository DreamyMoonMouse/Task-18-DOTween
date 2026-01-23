using UnityEngine;
using DG.Tweening;

public class Scaler : BaseTweenObject
{
    [SerializeField] private float minScale = 0.8f;
    [SerializeField] private float maxScale = 1.5f;

    protected override void CreateTween()
    {
        transform.localScale = Vector3.one * maxScale;

        transform
            .DOScale(Vector3.one * minScale, duration)
            .SetEase(Ease.InOutQuad)
            .SetLoops(-1, LoopType.Yoyo);
    }
}