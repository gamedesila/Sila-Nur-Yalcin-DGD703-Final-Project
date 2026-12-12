using TMPro;
using UnityEngine;

// MainMenu sahnesinde Canvas'a ekle.
// Play -> PlayGame | Settings -> OpenSettings | Quit -> QuitGame
public class MainMenu : MonoBehaviour
{
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private TMP_Text bestScoreText; // opsiyonel
    [SerializeField] private string gameSceneName = "Game";

    private void Start()
    {
        Time.timeScale = 1f;
        if (bestScoreText != null)
            bestScoreText.text = "BEST: " + PlayerPrefs.GetInt(GameManager.BestScoreKey, 0);
    }

    public void PlayGame()
    {
        SceneLoader.Load(gameSceneName);
    }

    public void OpenSettings()
    {
        settingsPanel.Open();
    }

    public void QuitGame()
    {
        Debug.Log("Quit pressed"); // Editörde oyun kapanmaz, Console'da görünür
        Application.Quit();
    }
}
