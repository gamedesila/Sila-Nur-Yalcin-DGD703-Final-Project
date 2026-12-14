using DG.Tweening;
using UnityEngine;

// Top: Hierarchy -> 3D Object -> Sphere. Adını "Ball" yap.
// Position: (0, 1.5, -1.6) | Scale: (0.5, 0.5, 0.5) | Add Component -> Rigidbody + Ball
// Ball script'indeki Tower alanına HelixTower objesini, Camera Follow alanına Main Camera'yı sürükle.
// Kurallar: güvenli parçaya değince zıplar, kırmızıya değince can gider, yeşil zemine inince kazanırsın.
// Ana menüde (GameManager yokken) demo modunda çalışır: puan/can yok, en alta inince baştan başlar.
[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    [SerializeField] private HelixTower tower;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private float bounceSpeed = 6f;
    [SerializeField] private float hitCooldown = 0.5f;

    private Rigidbody rb;
    private int nextRing;
    private float lastHitTime = -10f;
    private Vector3 baseScale;
    private Vector3 startPosition;

    private bool IsDemo => GameManager.Instance == null;
    private bool CanPlay => IsDemo || GameManager.Instance.IsPlaying;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionX
                       | RigidbodyConstraints.FreezePositionZ
                       | RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        baseScale = transform.localScale;
        startPosition = transform.position;
    }

    private void Update()
    {
        if (!CanPlay) return;

        // Bir halkanın altına indiysek: halka kırılır (+ oyunda puan)
        while (nextRing < tower.RingCount && transform.position.y < tower.GetRingY(nextRing) - 0.4f)
        {
            tower.BreakRing(nextRing);
            if (!IsDemo) GameManager.Instance.AddScore(1);
            nextRing++;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!CanPlay) return;

        HelixSegment segment = collision.collider.GetComponent<HelixSegment>();
        if (segment == null) return;

        if (segment.IsGoal)
        {
            rb.linearVelocity = Vector3.zero;
            if (IsDemo) RestartDemo();
            else GameManager.Instance.WinGame();
            return;
        }

        if (!IsDemo && segment.IsDanger && Time.time - lastHitTime > hitCooldown)
        {
            lastHitTime = Time.time;
            GameManager.Instance.LoseLife();
        }

        rb.linearVelocity = new Vector3(0f, bounceSpeed, 0f);

        // JUICE: top zıplarken ezilir
        transform.DOKill(true);
        transform.localScale = baseScale;
        transform.DOPunchScale(new Vector3(0.2f, -0.2f, 0.2f), 0.25f, 5, 0.5f);
    }

    // Ana menü demosu: en alta inince kule yeniden kurulur, top ve kamera başa döner
    private void RestartDemo()
    {
        tower.Rebuild();
        nextRing = 0;
        rb.linearVelocity = Vector3.zero;
        rb.position = startPosition;
        transform.position = startPosition;
        if (cameraFollow != null) cameraFollow.Snap();
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
