using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Text))]
public class TextAnimator : MonoBehaviour
{
    [SerializeField] private Text _uiText;
    [SerializeField] private string _firstWord = "Котики";
    [SerializeField] private string _secondWord = "спят"; 
    [SerializeField] private string _thirdWord = "потом";
    [SerializeField] private string _lastWord = "кодят!";
    [SerializeField] private float _interval = 0.5f;
    [SerializeField] private float _typeDuration = 0.5f;
    [SerializeField] private float _fadeDuration = 0.3f;
    [SerializeField] private float _colorDuration = 0.5f;

    private void Start()
    {
        if (_uiText == null)
            _uiText = GetComponent<Text>();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => _uiText.text = _firstWord);
        sequence.AppendInterval(_interval);
        sequence.AppendCallback(() => _uiText.text = "");
        sequence.Append(
            DOTween.To(
                () => 0,
                i => _uiText.text = _secondWord.Substring(0, i),
                _secondWord.Length,
                _typeDuration
            )
        );
        sequence.AppendInterval(_interval);
        sequence.AppendCallback(() => _uiText.text = _thirdWord);
        sequence.AppendInterval(_interval);
        sequence.Append(_uiText.DOFade(0f, _fadeDuration));
        sequence.AppendCallback(() => _uiText.text = _lastWord);
        sequence.Append(_uiText.DOFade(1f, _fadeDuration));
        sequence.Append(_uiText.DOColor(Color.yellow, _colorDuration));
        sequence.Append(_uiText.DOColor(Color.white, _colorDuration));
        sequence.SetLoops(-1, LoopType.Restart);
    }
}