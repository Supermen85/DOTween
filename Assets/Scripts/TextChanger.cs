using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Start()
    {
        string defaultText = "Очень важный текст";
        string changeText = "Ой, потерялся";
        string appendText = ". Может найдется??";
        string hackText = "Видимо нет ((";

        float duration = 1f;
        float delay = 1f;
        
        int repeats = -1;

        _text.DOText(defaultText, 0);

        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOText(changeText, duration).SetDelay(delay));
        sequence.Append(_text.DOText(appendText, duration).SetRelative().SetDelay(delay));
        sequence.Append(_text.DOText(hackText, duration, true, ScrambleMode.All).SetDelay(delay));
        sequence.Append(_text.DOText(defaultText, duration).SetDelay(delay));
        
        sequence.SetLoops(repeats);
    }
}
