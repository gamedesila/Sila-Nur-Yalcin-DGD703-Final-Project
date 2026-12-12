using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Splash sahnesi: logo büyüyerek gelir -> yükleme çubuğu dolar -> "done" punch -> ekran kararır -> MainMenu.
// Canvas'a ekle. Alanlar:
//  Screen Group: Canvas'ın altındaki her şeyi tutan objedeki CanvasGroup
//  Logo + Logo Group: logo objesi ve üstündeki CanvasGroup
//  Loading Bar: çubuğun dış kutusu
//  Loading Bar Fill: dolan Image (Image Type = Filled, Fill Method = Horizontal)
public class SplashScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup screenGroup;
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private float loadDuration = 2.5f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        screenGroup.alpha = 1f;
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.one * 0.5f;
        loadingBarFill.fillAmount = 0f;

        Sequence splash = DOTween.Sequence();
        splash.Append(logo.DOScale(1f, 0.6f).SetEase(Ease.OutBack));                 // logo büyür
        splash.Join(logoGroup.DOFade(1f, 0.6f));                                      // ve belirir
        splash.Append(loadingBarFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutQuad)); // çubuk dolar
        splash.Append(loadingBar.DOPunchScale(Vector3.one * 0.15f, 0.35f));           // "done" punch
        splash.Join(logo.DOPunchScale(Vector3.one * 0.2f, 0.35f));
        splash.AppendInterval(0.3f);
        splash.Append(screenGroup.DOFade(0f, 0.5f));                                  // ekran kararır
        splash.OnComplete(() => SceneManager.LoadScene(nextSceneName));
    }
}
