using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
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
    [SerializeField] private bool scoreAsNumberOnly = true; // true: "12", false: "SCORE: 12"

    [Header("HUD - Level ilerleme çubuğu (opsiyonel)")]
    [SerializeField] private HelixTower tower;
    [SerializeField] private Image progressFill;          // Image Type = Filled, Horizontal
    [SerializeField] private TMP_Text currentLevelText;   // soldaki yuvarlak: "1"
    [SerializeField] private TMP_Text nextLevelText;      // sağdaki yuvarlak: "2"

    [Header("HUD - Kalpler (opsiyonel, livesText yerine)")]
    [SerializeField] private RectTransform[] hearts;      // 3 kalp Image'ı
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
    private int wonLevel; // kazanılan level (Restart'ta aynı leveli tekrar oynamak için)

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
        int level = LevelProgress.Current;
        SetScoreText();
        if (levelText != null) levelText.text = "LEVEL " + level;
        if (currentLevelText != null) currentLevelText.text = level.ToString();
        if (nextLevelText != null) nextLevelText.text = (level + 1).ToString();
        if (progressFill != null) progressFill.fillAmount = 0f;
        if (livesText != null) livesText.text = "LIVES: " + lives;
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
        SetScoreText();

        // JUICE: puan değişince yazı zıplar
        if (scoreText != null)
        {
            scoreText.transform.DOKill(true);
            scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6, 0.8f);
        }

        // JUICE: ilerleme çubuğu yumuşakça dolar
        if (progressFill != null && tower != null && tower.RingCount > 0)
        {
            progressFill.DOKill();
            progressFill.DOFillAmount(Mathf.Clamp01((float)score / tower.RingCount), 0.3f).SetEase(Ease.OutCubic);
        }
    }

    private void SetScoreText()
    {
        if (scoreText == null) return;
        scoreText.text = scoreAsNumberOnly ? score.ToString() : "SCORE: " + score;
    }

    public void LoseLife()
    {
        if (!IsPlaying) return;
        lives--;

        // JUICE: giden kalp önce sallanır, sonra dönerek aşağı düşer ve kaybolur
        if (hearts != null && lives >= 0 && lives < hearts.Length && hearts[lives] != null)
        {
            RectTransform heart = hearts[lives];
            Image heartImage = heart.GetComponent<Image>();
            heart.DOKill(true);

            // Layout Group kalbi yerinde tutmasın, serbestçe düşebilsin
            LayoutElement layout = heart.GetComponent<LayoutElement>();
            if (layout == null) layout = heart.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            Sequence fall = DOTween.Sequence();
            fall.Append(heart.DOShakeAnchorPos(0.25f, 10f, 20));
            fall.Append(heart.DOAnchorPosY(heart.anchoredPosition.y - 250f, 0.6f).SetEase(Ease.InQuad));
            fall.Join(heart.DORotate(new Vector3(0f, 0f, Random.Range(-200f, 200f)), 0.6f, RotateMode.FastBeyond360));
            if (heartImage != null) fall.Join(heartImage.DOFade(0f, 0.6f).SetEase(Ease.InQuad));
            fall.SetUpdate(true); // son can gidince oyun dursa da animasyon bitsin
            fall.OnComplete(() => heart.gameObject.SetActive(false));
        }

        // JUICE: can yazısı titrer ve kızarır
        if (livesText != null)
        {
            livesText.text = "LIVES: " + Mathf.Max(lives, 0);
            livesText.rectTransform.DOKill(true);
            livesText.DOKill(true);
            livesText.rectTransform.DOShakeAnchorPos(0.35f, 15f, 20);
            livesText.color = warningColor;
            livesText.DOColor(Color.white, 0.5f);
        }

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
        if (isGameOver) return;
        int finished = LevelProgress.Current;
        wonLevel = finished;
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
        // Win ekranından Restart: aynı leveli tekrar oyna (ilerleme geri alınır, Next ile tekrar açılır)
        if (wonLevel > 0) LevelProgress.Current = wonLevel;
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
