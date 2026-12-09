using DG.Tweening;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] MeshRenderer _renderer;

    private void Start()
    {
        float duration = 3f;
        Color color = Color.black;

        _renderer.material.DOColor(color, duration);
    }
}
