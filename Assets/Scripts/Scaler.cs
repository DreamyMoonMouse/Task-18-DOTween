using UnityEngine;
using DG.Tweening;

public class Scaler : BaseTweenObject
{
    [SerializeField] private float _minScale = 0.8f;
    [SerializeField] private float _maxScale = 1.5f;

    protected override void CreateTween()
    {
        transform.localScale = Vector3.one * _maxScale;

        transform
            .DOScale(Vector3.one * _minScale, _duration)
            .SetEase(Ease.InOutQuad)
            .SetLoops(-1, LoopType.Yoyo);
    }
}