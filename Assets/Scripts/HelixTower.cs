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

    [Header("Colors")]
    [SerializeField] private Color poleColor = new Color(0.92f, 0.92f, 0.96f);
    [SerializeField] private Color safeColor = new Color(0.25f, 0.6f, 1f);
    [SerializeField] private Color dangerColor = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Color goalColor = new Color(0.3f, 0.9f, 0.45f);

    [Header("Control")]
    [SerializeField] private float dragSensitivity = 0.4f;
    [SerializeField] private float keyboardSpeed = 180f;

    private readonly List<Transform> rings = new List<Transform>();
    private readonly List<float> ringHeights = new List<float>();

    public int RingCount => rings.Count;
    public float GetRingY(int index) => ringHeights[index];

    private void Awake()
    {
        BuildTower();
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        float delta = GetDragDeltaX() * dragSensitivity + GetKeyboardAxis() * keyboardSpeed * Time.deltaTime;
        if (delta != 0f) transform.Rotate(0f, -delta, 0f);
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
        seg.transform.localScale = new Vector3(width, segmentThickness, outerRadius - innerRadius);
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
