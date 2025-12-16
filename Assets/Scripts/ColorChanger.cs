using UnityEngine;
using DG.Tweening;

public class ColorChanger : MonoBehaviour
{
    private Renderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<Renderer>();
        
        float duration = 1f;
        
        Sequence seq = DOTween.Sequence();
        seq.Append(meshRenderer.material.DOColor(Color.red, duration));
        seq.Append(meshRenderer.material.DOColor(Color.green, duration));
        seq.Append(meshRenderer.material.DOColor(Color.blue, duration));
        seq.Append(meshRenderer.material.DOColor(Color.yellow, duration));
        seq.SetLoops(-1, LoopType.Restart);
    }
}

