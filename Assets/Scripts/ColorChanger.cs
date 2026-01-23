using UnityEngine;
using DG.Tweening;

public class ColorChanger : BaseTweenObject
{
    [SerializeField] private Color startColor = Color.white;
    [SerializeField] private Color targetColor = Color.red;

    private Renderer meshRenderer;

    protected override void Start()
    {
        meshRenderer = GetComponent<Renderer>();
        meshRenderer.material.color = startColor;
        base.Start();
    }

    protected override void CreateTween()
    {
        meshRenderer.material
            .DOColor(targetColor, duration)
            .SetEase(ease)
            .SetLoops(loops, loopType);
    }
}