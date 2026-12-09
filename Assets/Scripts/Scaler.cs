using DG.Tweening;
using UnityEngine;

public class Scaler : MonoBehaviour
{
    private void Start()
    {
        float duration = 5f;
        float scaleMultipleir = 2f;
        int repeats = -1;
        
        Vector3 angle = new Vector3(0f, 360f, 0f);

        transform.DOScale(scaleMultipleir, duration)
            .SetLoops(repeats, LoopType.Incremental)
            .SetEase(Ease.Linear);
    }
}
