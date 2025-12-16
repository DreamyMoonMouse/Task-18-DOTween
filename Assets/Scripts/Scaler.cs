using UnityEngine;
using DG.Tweening;

public class Scaler : MonoBehaviour
{
    private void Start()
    {
        float scale = 1.5f;
        float duration = 1.5f;
        
        transform.DOScale(scale, duration)
            .SetEase(Ease.InOutQuad)
            .SetLoops(-1, LoopType.Yoyo);
    }
}