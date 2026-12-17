using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// JUICE: Butonlar canlı tepki verir.
//  - Fare üstüne gelince: büyür (DOScale) + hafif sallanır
//  - Basılı tutunca: içeri basılır (squish)
//  - Basılınca koyulaşır, bırakınca rengi geri gelir (DOColor)
//  - Tıklayınca: güçlü zıplama (DOPunchScale)
// Her butona Add Component ile ekle. Ayar gerekmez.
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.1f;     // üstüne gelince büyüme
    [SerializeField] private float pressScale = 0.88f;    // basılı tutunca küçülme
    [SerializeField] private float clickPunch = 0.3f;     // tıklama zıplaması
    [SerializeField] private float clickDuration = 0.35f;
    [SerializeField] private float pressDarken = 0.75f;   // basılınca ne kadar koyulaşsın (1 = hiç)

    private Vector3 baseScale;
    private Image image;
    private Color baseColor;
    private bool hovering;

    private void Awake()
    {
        baseScale = transform.localScale;
        image = GetComponent<Image>();
        if (image != null) baseColor = image.color;
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        transform.DOKill();
        transform.DOScale(baseScale * hoverScale, 0.15f).SetEase(Ease.OutBack).SetUpdate(true);
        transform.DOPunchRotation(new Vector3(0f, 0f, 4f), 0.3f, 10, 1f).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
        transform.DOScale(baseScale, 0.15f).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
        transform.DOScale(baseScale * pressScale, 0.08f).SetEase(Ease.OutQuad).SetUpdate(true);
        if (image != null)
        {
            image.DOKill();
            Color dark = baseColor * pressDarken;
            dark.a = baseColor.a;
            image.DOColor(dark, 0.08f).SetUpdate(true);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(baseScale * (hovering ? hoverScale : 1f), 0.15f).SetEase(Ease.OutBack).SetUpdate(true);
        if (image != null) { image.DOKill(); image.DOColor(baseColor, 0.2f).SetUpdate(true); }
    }

    private void Punch()
    {
        Vector3 target = baseScale * (hovering ? hoverScale : 1f);
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
        transform.localScale = target;
        transform.DOPunchScale(Vector3.one * clickPunch, clickDuration, 6, 0.6f).SetUpdate(true);

    }

    private void OnDisable()
    {
        // Panel kapanınca buton büyük/eğik kalmasın
        transform.DOKill();
        transform.localScale = baseScale;
        transform.localRotation = Quaternion.identity;
        hovering = false;
        if (image != null) { image.DOKill(); image.color = baseColor; }
    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (image != null) image.DOKill();
    }
}
