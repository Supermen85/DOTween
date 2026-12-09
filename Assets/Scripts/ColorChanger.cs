using DG.Tweening;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] MeshRenderer _renderer;

    private void Start()
    {
        float duration = 2f;
        float _delay = 1f;
        
        int repeats = -1;

        Color defaultColor = _renderer.material.color;
        Color color = Color.black;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(_renderer.material.DOColor(color, duration).SetDelay(_delay));
        sequence.Append(_renderer.material.DOColor(defaultColor, duration).SetDelay(_delay));
        sequence.SetLoops(repeats);
    }
}
