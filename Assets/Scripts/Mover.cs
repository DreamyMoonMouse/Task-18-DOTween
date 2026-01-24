using UnityEngine;
using DG.Tweening;

public class Mover : BaseTweenObject
{
    [SerializeField] private float _targetLocalX = 3f;

    protected override void CreateTween()
    {
        transform.DOLocalMoveX(_targetLocalX, _duration)
            .SetEase(_ease)
            .SetLoops(_loops, _loopType);
    }
}