using UnityEngine;

// Kulenin tek bir parçası. HelixTower otomatik ekler, elle eklemene gerek yok.
public class HelixSegment : MonoBehaviour
{
    public bool IsDanger; // kırmızı: değince can gider
    public bool IsGoal;   // yeşil en alttaki zemin: değince kazanırsın
}
