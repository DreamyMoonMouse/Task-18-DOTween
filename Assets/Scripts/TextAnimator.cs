using UnityEngine;
using DG.Tweening;
using TMPro;

public class TextAnimator : MonoBehaviour
{
    private TextMeshProUGUI textUI; 

    private void Start()
    {
        textUI = GetComponent<TextMeshProUGUI>();
        
        float fadeDuration = 0.3f;
        float colorDuration = 0.5f;
        float interval = 0.5f;
        float typeDuration = 0.5f;
        
        string firstWord = "Котики";
        string secondWord = "спят";
        string thirdWord = "потом";
        string lastWord = "кодят!";
        
        Sequence seq = DOTween.Sequence();
        seq.AppendCallback(() => textUI.text = firstWord);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => textUI.text = "");
        seq.Append(DOTween.To(() => 0, x => {
            int charCount = Mathf.RoundToInt(x);
            textUI.text = secondWord.Substring(0, charCount);
        }, secondWord.Length, typeDuration));
        seq.AppendInterval(interval);
        seq.AppendCallback(() => textUI.text = thirdWord);
        seq.AppendInterval(interval);
        seq.Append(textUI.DOFade(0, fadeDuration));
        seq.AppendCallback(() => textUI.text = lastWord);
        seq.Append(textUI.DOFade(1, fadeDuration));
        seq.Append(textUI.DOColor(Color.yellow, colorDuration));
        seq.Append(textUI.DOColor(Color.white, colorDuration));
        seq.SetLoops(-1, LoopType.Restart);
    }
}