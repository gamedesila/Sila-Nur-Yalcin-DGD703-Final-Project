using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

// Top: Hierarchy -> 3D Object -> Sphere. Adını "Ball" yap.
// Position: (0, 1.5, -1.6) | Scale: (0.5, 0.5, 0.5) | Add Component -> Rigidbody + Ball
// Ball script'indeki Tower alanına HelixTower objesini sürükle.
// Kurallar: güvenli parçaya değince zıplar, kırmızıya değince can gider, yeşil zemine inince kazanırsın.
[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    [SerializeField] private HelixTower tower;
    [SerializeField] private float bounceSpeed = 6f;
    [SerializeField] private float hitCooldown = 0.5f;

    private Rigidbody rb;
    private int nextRing;
    private float lastHitTime = -10f;
    private Vector3 baseScale;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionX
                       | RigidbodyConstraints.FreezePositionZ
                       | RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        baseScale = transform.localScale;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        // Bir halkanın altına indiysek: puan + halka kırılır
        while (nextRing < tower.RingCount && transform.position.y < tower.GetRingY(nextRing) - 0.4f)
        {
            tower.BreakRing(nextRing);
            GameManager.Instance.AddScore(1);
            nextRing++;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!GameManager.Instance.IsPlaying) return;

        HelixSegment segment = collision.collider.GetComponent<HelixSegment>();
        if (segment == null) return;

        if (segment.IsGoal)
        {
            rb.linearVelocity = Vector3.zero;
            GameManager.Instance.WinGame();
            return;
        }

        if (segment.IsDanger && Time.time - lastHitTime > hitCooldown)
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

    private void OnDestroy()
    {
        transform.DOKill();
    }
}