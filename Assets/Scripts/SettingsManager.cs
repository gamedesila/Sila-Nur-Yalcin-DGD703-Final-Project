using UnityEngine;

// Ayarları (ses, müzik, kalite) kaydeder ve uygular. Müziği çalar, sahneler arası kaybolmaz.
// Splash sahnesinde boş bir "SettingsManager" objesine ekle + aynı objeye AudioSource ekle
// (AudioClip = müziğin, Play On Awake ve Loop açık) ve Music Source alanına sürükle.
public class SettingsManager : MonoBehaviour
{
    public const string VolumeKey = "Volume";
    public const string MusicKey = "Music";
    public const string QualityKey = "Quality";

    public static SettingsManager Instance;

    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplySavedSettings();
    }

    public static void ApplySavedSettings()
    {
        SetVolume(PlayerPrefs.GetFloat(VolumeKey, 1f));
        SetMusic(PlayerPrefs.GetInt(MusicKey, 1) == 1);
        if (PlayerPrefs.HasKey(QualityKey))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(QualityKey));
    }

    public static void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public static void SetMusic(bool on)
    {
        PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
        if (Instance != null && Instance.musicSource != null)
            Instance.musicSource.mute = !on;
    }

    public static void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt(QualityKey, index);
    }
}
