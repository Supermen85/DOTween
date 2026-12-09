using DG.Tweening;
using UnityEngine;

public class Mover : MonoBehaviour
{
    private void Start()
    {
        float duration = 1f;
        int repeats = -1;

        transform.DOMove(transform.position + transform.up, duration)
            .SetLoops(repeats, LoopType.Incremental)
            .SetEase(Ease.Linear);
    }
}
