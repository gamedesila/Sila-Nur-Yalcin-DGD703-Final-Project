using UnityEngine;

// Hangi level'da olduğumuzu kaydeder. Bir objeye eklenmez, diğer script'ler kullanır.
public static class LevelProgress
{
    private const string Key = "CurrentLevel";

    public static int Current
    {
        get => Mathf.Max(1, PlayerPrefs.GetInt(Key, 1));
        set { PlayerPrefs.SetInt(Key, Mathf.Max(1, value)); PlayerPrefs.Save(); }
    }

    public static void Advance() => Current = Current + 1;
}
