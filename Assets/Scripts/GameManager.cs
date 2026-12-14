using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Game sahnesindeki boş "GameManager" objesine ekle.
// Kurallar: en alttaki yeşil zemine in = WIN | 3 can biter veya süre biter = GAME OVER.
// Geçilen her halka +1 puan.
// Butonlar:
//  HUD PauseButton -> PauseGame
//  PausePanel: ResumeButton -> ResumeGame | SettingsButton -> OpenSettings | MainMenuButton -> GoToMainMenu
//  GameOverPanel: RestartButton -> RestartGame | NextLevelButton -> NextLevel | MainMenuButton -> GoToMainMenu
public class GameManager : MonoBehaviour
{
    public const string BestScoreKey = "BestScore";
    public static GameManager Instance;

    [Header("Rules")]
    [SerializeField] private float gameDuration = 60f;
    [SerializeField] private int startLives = 3;

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text levelText;        // opsiyonel: "LEVEL 3"
    [SerializeField] private Color warningColor = new Color(1f, 0.35f, 0.35f);

    [Header("Panels")]
    [SerializeField] private UIPanel pausePanel;
    [SerializeField] private UIPanel gameOverPanel;
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Game Over / Win")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private GameObject nextLevelButton;  // sadece kazanınca görünür

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private int score;
    private int lives;
    private float timeLeft;
    private int lastShownSecond = -1;
    private bool isPaused;
    private bool isGameOver;

    public bool IsPlaying => !isPaused && !isGameOver;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        lives = startLives;
        timeLeft = gameDuration;
        scoreText.text = "SCORE: 0";
        if (levelText != null) levelText.text = "LEVEL " + LevelProgress.Current;
        livesText.text = "LIVES: " + lives;
        UpdateTimeText();
    }

    private void Update()
    {
        if (EscapePressed()) HandleEscape();
        if (!IsPlaying) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            UpdateTimeText();
            EndGame(false, "TIME'S UP!");
            return;
        }
        UpdateTimeText();
    }

    // ---------- HUD ----------

    public void AddScore(int amount)
    {
        if (!IsPlaying) return;
        score += amount;
        scoreText.text = "SCORE: " + score;

        // JUICE: puan değişince yazı zıplar
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6, 0.8f);
    }

    public void LoseLife()
    {
        if (!IsPlaying) return;
        lives--;
        livesText.text = "LIVES: " + Mathf.Max(lives, 0);

        // JUICE: can gidince yazı titrer ve kızarır
        livesText.rectTransform.DOKill(true);
        livesText.DOKill(true);
        livesText.rectTransform.DOShakeAnchorPos(0.35f, 15f, 20);
        livesText.color = warningColor;
        livesText.DOColor(Color.white, 0.5f);

        if (lives <= 0) EndGame(false, "GAME OVER");
    }

    private void UpdateTimeText()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        timeText.text = string.Format("{0}:{1:00}", seconds / 60, seconds % 60);

        // JUICE: son 10 saniyede her saniye kırmızı punch
        if (seconds != lastShownSecond)
        {
            lastShownSecond = seconds;
            if (seconds <= 10 && seconds > 0)
            {
                timeText.color = warningColor;
                timeText.transform.DOKill(true);
                timeText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 0.8f);
            }
        }
    }

    // ---------- Pause ----------

    private void HandleEscape()
    {
        if (isGameOver) return;
        if (settingsPanel != null && settingsPanel.IsOpen) settingsPanel.Close();
        else if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        if (isGameOver || isPaused) return;
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.Show();
    }

    public void ResumeGame()
    {
        if (!isPaused) return;
        if (settingsPanel != null && settingsPanel.IsOpen) settingsPanel.Close();
        pausePanel.Hide();
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        settingsPanel.Open();
    }

    // ---------- Game Over / Win ----------

    // Ball, yeşil zemine inince çağırır
    public void WinGame()
    {
        int finished = LevelProgress.Current;
        LevelProgress.Advance(); // sonraki oyunda bir üst level açılır
        EndGame(true, "LEVEL " + finished + " COMPLETE!");
    }

    private void EndGame(bool win, string title)
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        int best = PlayerPrefs.GetInt(BestScoreKey, 0);
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt(BestScoreKey, best);
            PlayerPrefs.Save();
        }

        resultTitleText.text = title;
        if (nextLevelButton != null) nextLevelButton.SetActive(win);
        finalScoreText.text = "SCORE: " + score;
        bestScoreText.text = "BEST: " + best;
        gameOverPanel.Show(); // JUICE: UIPanel ile scale + fade girişi

#if UNITY_ANDROID || UNITY_IOS
        if (!win) Handheld.Vibrate();
#endif
    }

    // Win ekranındaki NextLevelButton -> OnClick (level zaten arttı, sahneyi yeniden yüklemek yeterli)
    public void NextLevel()
    {
        SceneLoader.Load(SceneManager.GetActiveScene().name);
    }

    public void RestartGame()
    {
        SceneLoader.Load(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        SceneLoader.Load(mainMenuSceneName);
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
