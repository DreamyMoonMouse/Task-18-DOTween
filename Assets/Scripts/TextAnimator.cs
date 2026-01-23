using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TextAnimator : MonoBehaviour
{
    [SerializeField] private Text uiText;
    [SerializeField] private string firstWord = "Котики";
    [SerializeField] private string secondWord = "спят";
    [SerializeField] private string thirdWord = "потом";
    [SerializeField] private string lastWord = "кодят!";
    [SerializeField] private float interval = 0.5f;
    [SerializeField] private float typeDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float colorDuration = 0.5f;

    private void Start()
    {
        if (uiText == null)
            uiText = GetComponent<Text>();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => uiText.text = firstWord);
        sequence.AppendInterval(interval);
        sequence.AppendCallback(() => uiText.text = "");
        sequence.Append(
            DOTween.To(
                () => 0,
                i => uiText.text = secondWord.Substring(0, i),
                secondWord.Length,
                typeDuration
            )
        );
        sequence.AppendInterval(interval);
        sequence.AppendCallback(() => uiText.text = thirdWord);
        sequence.AppendInterval(interval);
        sequence.Append(uiText.DOFade(0f, fadeDuration));
        sequence.AppendCallback(() => uiText.text = lastWord);
        sequence.Append(uiText.DOFade(1f, fadeDuration));
        sequence.Append(uiText.DOColor(Color.yellow, colorDuration));
        sequence.Append(uiText.DOColor(Color.white, colorDuration));
        sequence.SetLoops(-1, LoopType.Restart);
    }
}