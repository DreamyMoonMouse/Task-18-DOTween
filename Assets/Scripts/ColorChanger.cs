using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Renderer))]
public class ColorChanger : BaseTweenObject
{
    [SerializeField] private Color _startColor = Color.white;
    [SerializeField] private Color _targetColor = Color.red;

    private Renderer _renderer;

    protected override void Start()
    {
        _renderer = GetComponent<Renderer>();
        _renderer.material.color = _startColor;
        base.Start();
    }

    protected override void CreateTween()
    {
        _renderer.material
            .DOColor(_targetColor, _duration)
            .SetEase(_ease)
            .SetLoops(_loops, _loopType);
    }
}