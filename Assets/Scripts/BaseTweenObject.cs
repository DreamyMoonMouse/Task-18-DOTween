using UnityEngine;
using DG.Tweening;

public abstract class BaseTweenObject : MonoBehaviour
{
    [SerializeField] protected float _duration = 1f;
    [SerializeField] protected int _loops = -1;
    
    protected LoopType _loopType = LoopType.Yoyo;
    protected Ease _ease = Ease.Linear;

    protected virtual void Start()
    {
        CreateTween();
    }

    protected abstract void CreateTween();
}