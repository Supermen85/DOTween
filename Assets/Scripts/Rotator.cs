using DG.Tweening;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    private void Start()
    {
        float duration = 3f;
        int repeats = -1;
        Vector3 angle = new Vector3(0f, 360f, 0f);

        transform.DORotate(angle, duration, RotateMode.FastBeyond360)
            .SetLoops(repeats)
            .SetEase(Ease.Linear);
    }
}
