using DG.Tweening;
using UnityEngine;

// JUICE: Paneli animasyonla açar/kapatır (DOFade + DOScale, OutBack).
// Settings, Pause ve GameOver panellerine ekle. CanvasGroup otomatik eklenir.
// Window: içteki kutu (pencere). Boş bırakırsan panelin kendisi büyür.
[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private float openDuration = 0.3f;
    [SerializeField] private float closeDuration = 0.15f; // kapanış daha hızlı
    [SerializeField] private bool startHidden = true;

    private CanvasGroup group;

    public bool IsOpen { get; private set; }

    private void Setup()
    {
        if (group == null) group = GetComponent<CanvasGroup>();
        if (window == null) window = (RectTransform)transform;
    }

    private void Start()
    {
        if (startHidden && !IsOpen) gameObject.SetActive(false);
    }

    public void Show()
    {
        Setup();
        IsOpen = true;
        gameObject.SetActive(true);

        group.DOKill();
        window.DOKill();
        group.alpha = 0f;
        group.interactable = true;
        group.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.8f;

        group.DOFade(1f, openDuration).SetUpdate(true);
        window.DOScale(1f, openDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Hide()
    {
        if (!gameObject.activeSelf) return;
        Setup();
        IsOpen = false;

        group.DOKill();
        window.DOKill();
        group.interactable = false;
        group.blocksRaycasts = false;

        group.DOFade(0f, closeDuration).SetUpdate(true);
        window.DOScale(0.9f, closeDuration).SetEase(Ease.InBack).SetUpdate(true)
            .OnComplete(() => gameObject.SetActive(false));
    }

    private void OnDestroy()
    {
        if (group != null) group.DOKill();
        if (window != null) window.DOKill();
    }
}
