using UnityEngine;
using DG.Tweening;

public abstract class BaseTweenObject : MonoBehaviour
{
    [SerializeField] protected float duration = 1f;
    [SerializeField] protected int loops = -1;
    
    protected LoopType loopType = LoopType.Yoyo;
    protected Ease ease = Ease.Linear;

    protected virtual void Start()
    {
        CreateTween();
    }

    protected abstract void CreateTween();
}