using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Game sahnesinde boş bir "HelixTower" objesine ekle (Position 0,0,0). Kuleyi oyun başlayınca KOD kurar.
// Kontrol: fare/parmakla sağa-sola sürükle veya A/D, ok tuşları -> kule döner.
public class HelixTower : MonoBehaviour
{
    [Header("Tower")]
    [SerializeField] private int ringCount = 12;
    [SerializeField] private float ringSpacing = 3f;
    [SerializeField] private int segmentsPerRing = 12;
    [SerializeField] private int gapSize = 2;
    [SerializeField] private int maxDangerPerRing = 2;
    [SerializeField] private float innerRadius = 0.7f;
    [SerializeField] private float outerRadius = 2.5f;
    [SerializeField] private float segmentThickness = 0.3f;

    [Header("Colors (her level sıradaki tema)")]
    [SerializeField]
    private LevelTheme[] themes =
    {
        //            ad        arka plan   kule       güvenli    tehlike    hedef
        new LevelTheme("Coral",  "#FDE7DC", "#B9412D", "#F26A4B", "#2A2340", "#FFD23F"),
        new LevelTheme("Ocean",  "#0F2B3D", "#163E55", "#2EC4B6", "#FF8FAB", "#FFD23F"),
        new LevelTheme("Mint",   "#E3F6EE", "#2C8A68", "#3CC394", "#1C1A27", "#FFB703"),
        new LevelTheme("Sunset", "#2B1531", "#45213F", "#F7A23B", "#9BE3FF", "#FFFFFF"),
        new LevelTheme("Berry",  "#FFE3F1", "#8E2A6B", "#E85DA8", "#23163A", "#FFD23F"),
    };

    [Header("Difficulty (her level'da artar)")]
    [SerializeField] private int extraRingsPerLevel = 2;
    [SerializeField] private int maxRings = 30;

    private Color poleColor, safeColor, dangerColor, goalColor;

    public int Level { get; private set; }
    public LevelTheme Theme { get; private set; }

    [Header("Control")]
    [SerializeField] private float dragSensitivity = 0.4f;
    [SerializeField] private float keyboardSpeed = 180f;

    private readonly List<Transform> rings = new List<Transform>();
    private readonly List<float> ringHeights = new List<float>();

    public int RingCount => rings.Count;
    public float GetRingY(int index) => ringHeights[index];

    private void Awake()
    {
        ApplyLevel();
        BuildTower();
    }

    private void ApplyLevel()
    {
        Level = LevelProgress.Current;

        // Renkler: Level 1 = Coral, Level 2 = Ocean ... sonra başa döner
        Theme = themes[(Level - 1) % themes.Length];
        poleColor = Theme.pole;
        safeColor = Theme.safe;
        dangerColor = Theme.danger;
        goalColor = Theme.goal;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Theme.background;
        }

        // Zorluk: her level'da daha çok halka ve tehlike
        ringCount = Mathf.Min(maxRings, ringCount + (Level - 1) * extraRingsPerLevel);
        maxDangerPerRing = Mathf.Min(4, maxDangerPerRing + (Level - 1) / 3);
    }

    [Header("Menu Demo (ana menüde arka planda kendi oynar)")]
    [SerializeField] private float demoRotateSpeed = 60f;
    [SerializeField] private float demoTurnEvery = 2.5f;

    private float demoDirection = 1f;
    private float demoTimer;

    // Sahnede GameManager yoksa (ana menü) kule kendi kendine döner
    public bool IsDemo => GameManager.Instance == null;

    private void Update()
    {
        if (IsDemo)
        {
            demoTimer += Time.deltaTime;
            if (demoTimer > demoTurnEvery)
            {
                demoTimer = 0f;
                demoDirection = Random.value < 0.5f ? -1f : 1f; // ara sıra yön değiştir, oynuyormuş gibi
            }
            transform.Rotate(0f, demoRotateSpeed * demoDirection * Time.deltaTime, 0f);
            return;
        }

        if (!GameManager.Instance.IsPlaying) return;

        // A = sola, D = sağa (klavye yönü ters olmasın diye eksi)
        float delta = GetDragDeltaX() * dragSensitivity - GetKeyboardAxis() * keyboardSpeed * Time.deltaTime;
        if (delta != 0f) transform.Rotate(0f, -delta, 0f);
    }

    // Demo bitince kuleyi baştan kurar
    public void Rebuild()
    {
        foreach (Transform child in transform)
        {
            child.DOKill();
            Destroy(child.gameObject);
        }
        rings.Clear();
        ringHeights.Clear();
        transform.rotation = Quaternion.identity;
        BuildTower();
    }

    // ---------- Kuleyi kur ----------

    private void BuildTower()
    {
        float totalHeight = ringCount * ringSpacing + 2f;

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Pole";
        pole.transform.SetParent(transform, false);
        pole.transform.localScale = new Vector3(innerRadius * 2f, totalHeight / 2f, innerRadius * 2f);
        pole.transform.localPosition = new Vector3(0f, -totalHeight / 2f + 1f, 0f);
        Destroy(pole.GetComponent<Collider>());
        SetColor(pole, poleColor);

        // Top, kameranın önünde (z eksi yönde, 270 derece) duruyor. İlk halkada o parça dolu ve güvenli olmalı.
        int ballIndex = Mathf.RoundToInt(270f / (360f / segmentsPerRing)) % segmentsPerRing;

        for (int r = 0; r < ringCount; r++)
        {
            float y = -r * ringSpacing;
            Transform ring = new GameObject("Ring_" + (r + 1)).transform;
            ring.SetParent(transform, false);
            ring.localPosition = new Vector3(0f, y, 0f);

            int gapStart;
            do { gapStart = Random.Range(0, segmentsPerRing); }
            while (r == 0 && IsInGap(ballIndex, gapStart));

            HashSet<int> dangers = new HashSet<int>();
            if (r > 0)
            {
                int count = Random.Range(1, maxDangerPerRing + 1);
                for (int k = 0; k < count * 3 && dangers.Count < count; k++)
                {
                    int d = Random.Range(0, segmentsPerRing);
                    if (!IsInGap(d, gapStart)) dangers.Add(d);
                }
            }

            for (int i = 0; i < segmentsPerRing; i++)
            {
                if (IsInGap(i, gapStart)) continue;
                bool danger = dangers.Contains(i);
                CreateSegment(ring, i, danger ? dangerColor : safeColor, danger, false);
            }

            rings.Add(ring);
            ringHeights.Add(y);
        }

        // En alttaki yeşil zemin: buraya inince kazanırsın
        Transform goal = new GameObject("GoalRing").transform;
        goal.SetParent(transform, false);
        goal.localPosition = new Vector3(0f, -ringCount * ringSpacing, 0f);
        for (int i = 0; i < segmentsPerRing; i++)
            CreateSegment(goal, i, goalColor, false, true);
    }

    private bool IsInGap(int index, int gapStart)
    {
        int diff = (index - gapStart + segmentsPerRing) % segmentsPerRing;
        return diff < gapSize;
    }

    private void CreateSegment(Transform ring, int index, Color color, bool danger, bool goal)
    {
        float angle = index * (360f / segmentsPerRing) * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        float midRadius = (innerRadius + outerRadius) / 2f;
        float width = 2f * Mathf.PI * midRadius / segmentsPerRing * 1.08f;

        GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seg.name = goal ? "GoalSegment" : (danger ? "DangerSegment" : "SafeSegment");
        seg.transform.SetParent(ring, false);
        seg.transform.localPosition = dir * midRadius;
        seg.transform.localRotation = Quaternion.LookRotation(dir);
        // Titreme (z-fighting) olmasın: üst üste binen komşu parçalar aynı yükseklikte olmasın.
        // Tehlikeli parçalar biraz daha kalın -> hem titremez hem daha belirgin görünür.
        float thickness = segmentThickness + (danger ? 0.06f : (index % 2) * 0.012f);
        seg.transform.localScale = new Vector3(width, thickness, outerRadius - innerRadius);
        SetColor(seg, color);

        HelixSegment helix = seg.AddComponent<HelixSegment>();
        helix.IsDanger = danger;
        helix.IsGoal = goal;
    }

    private void SetColor(GameObject obj, Color color)
    {
        obj.GetComponent<Renderer>().material.color = color;
    }

    // ---------- Halka kırma (top geçince) ----------

    public void BreakRing(int index)
    {
        Transform ring = rings[index];
        if (ring == null) return;

        foreach (Collider col in ring.GetComponentsInChildren<Collider>())
            col.enabled = false;

        // JUICE: halka genişleyip yassılaşarak kaybolur
        ring.DOScale(new Vector3(1.8f, 0.05f, 1.8f), 0.35f)
            .SetEase(Ease.InBack)
            .OnComplete(() => Destroy(ring.gameObject));
    }

    private void OnDestroy()
    {
        foreach (Transform ring in rings)
            if (ring != null) ring.DOKill();
    }

    // ---------- Input ----------

    private float GetDragDeltaX()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return 0f;
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null && Pointer.current.press.isPressed)
            return Pointer.current.delta.ReadValue().x;
        return 0f;
#else
        if (Input.touchCount > 0) return Input.GetTouch(0).deltaPosition.x;
        if (Input.GetMouseButton(0)) return Input.GetAxis("Mouse X") * 20f;
        return 0f;
#endif
    }

    private float GetKeyboardAxis()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return 0f;
        float h = 0f;
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) h -= 1f;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) h += 1f;
        return h;
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }
}
