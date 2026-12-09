using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOText("Ой, потерялся", 3f).SetDelay(2f));
        sequence.Append(_text.DOText(". Может найдется??", 3f).SetRelative().SetDelay(2f));
        sequence.Append(_text.DOText("Видимо нет ((", 3f, true, ScrambleMode.All).SetDelay(2f));
    }
}
