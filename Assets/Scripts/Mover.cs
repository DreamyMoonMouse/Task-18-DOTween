using UnityEngine;
using DG.Tweening;

public class Mover : MonoBehaviour
{
    private void Start()
    {
        float moveX = 3f;
        float duration = 2f;
        
       transform.DOLocalMoveX(moveX, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}

