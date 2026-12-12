using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// JUICE: Butona tıklanınca zıplar (DOPunchScale).
// Her butona Add Component ile ekle. Ayar gerekmez.
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchAmount = 0.15f;
    [SerializeField] private float duration = 0.25f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    private void Punch()
    {
        transform.DOKill(true);
        transform.localScale = baseScale;
        transform.DOPunchScale(Vector3.one * punchAmount, duration, 8, 0.8f).SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
