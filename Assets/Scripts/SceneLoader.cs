using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Sahne değiştirmek için yardımcı. Butonun punch animasyonu görünsün diye kısa bir gecikmeyle yükler.
// Bir objeye eklenmez, diğer script'ler kullanır.
public static class SceneLoader
{
    private static bool isLoading;

    public static void Load(string sceneName, float delay = 0.25f)
    {
        if (isLoading) return;
        isLoading = true;

        DOVirtual.DelayedCall(delay, () =>
        {
            isLoading = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }).SetUpdate(true); // oyun durmuşken (timeScale = 0) de çalışsın
    }
}
