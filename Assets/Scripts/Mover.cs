using UnityEngine;
using DG.Tweening;

public class Mover : BaseTweenObject
{
    [SerializeField] private float moveX = 3f;

    protected override void CreateTween()
    {
        transform.DOLocalMoveX(moveX, duration)
            .SetEase(ease)
            .SetLoops(loops, loopType);
    }
}