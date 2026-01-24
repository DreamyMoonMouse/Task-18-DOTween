using UnityEngine;
using DG.Tweening;

public class Rotator : BaseTweenObject
{
    [SerializeField] private Vector3 _rotationPerLoop = new Vector3(0, 360f, 0);

    protected override void CreateTween()
    {
        transform
            .DOLocalRotate(_rotationPerLoop, _duration, RotateMode.FastBeyond360)
            .SetRelative()
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }
}