using UnityEngine;

// Bir level'ın renk paleti. HelixTower'da liste olarak durur, Inspector'dan değiştirilebilir.
[System.Serializable]
public class LevelTheme
{
    public string name = "Coral";
    public Color background = Color.white;
    public Color pole = Color.gray;
    public Color safe = Color.cyan;
    public Color danger = Color.black;
    public Color goal = Color.yellow;

    public LevelTheme() { }

    public LevelTheme(string name, string background, string pole, string safe, string danger, string goal)
    {
        this.name = name;
        this.background = Hex(background);
        this.pole = Hex(pole);
        this.safe = Hex(safe);
        this.danger = Hex(danger);
        this.goal = Hex(goal);
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
