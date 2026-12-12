using DG.Tweening;
using UnityEngine;

// JUICE: Başlık yavaşça büyüyüp küçülür, "nefes alır" (DOScale + Yoyo).
// MainMenu'deki Title objesine ekle.
public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.06f;
    [SerializeField] private float duration = 1.2f;

    private void Start()
    {
        transform.DOScale(transform.localScale * scaleMultiplier, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
