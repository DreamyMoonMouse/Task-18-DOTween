using UnityEngine;
using DG.Tweening;

public class Rotator : MonoBehaviour
{
    private void Start()
    {
        Vector3 rotation = new Vector3(0, 360, 0);
        float duration = 3f;
        
        transform.DOLocalRotate(rotation, duration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }
}

