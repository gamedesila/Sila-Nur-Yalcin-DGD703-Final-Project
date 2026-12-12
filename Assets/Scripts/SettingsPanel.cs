using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Settings paneli: 3 kontrol (Volume slider, Music toggle, Quality dropdown) + Back butonu.
// SettingsPanel objesine UIPanel ile birlikte ekle. Slider, Toggle ve Dropdown'ı alanlara sürükle.
// Back butonu -> OnClick -> SettingsPanel.Close
// İpucu: Paneli Prefabs klasörüne prefab yap, hem MainMenu hem Game sahnesinde kullan.
[RequireComponent(typeof(UIPanel))]
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    private UIPanel panel;
    private bool initialized;

    public bool IsOpen => panel != null && panel.IsOpen;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        if (initialized) return;
        initialized = true;
        panel = GetComponent<UIPanel>();

        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SettingsManager.VolumeKey, 1f));
        volumeSlider.onValueChanged.AddListener(SettingsManager.SetVolume);

        musicToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(SettingsManager.MusicKey, 1) == 1);
        musicToggle.onValueChanged.AddListener(SettingsManager.SetMusic);

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        qualityDropdown.onValueChanged.AddListener(SettingsManager.SetQuality);
    }

    public void Open()
    {
        Init();
        panel.Show();
    }

    public void Close()
    {
        PlayerPrefs.Save();
        panel.Hide();
    }
}
