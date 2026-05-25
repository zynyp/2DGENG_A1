using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(SpriteRenderer))]
public class Homer : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    [SerializeField] private float rangeForTargets = 60.0f;
    public float velMagToTarget;

    [SerializeField] private float speedMovement = 14.0f;

    private float bootUpCurrSecs;
    [SerializeField] private float bootUpStartSecs = 1.2f;

    [SerializeField] private Color colorFinal;
    [SerializeField] private float bootupColorIntensity = 0.6f;

    private Vector2 relVelDirection;

    private Rigidbody2D body;
    private new SpriteRenderer renderer;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        renderer = GetComponent<SpriteRenderer>();

        velMagToTarget = 4.0f; // change this in object spawner
        bootUpCurrSecs = bootUpStartSecs;

        renderer.color = colorFinal * bootupColorIntensity;
    }

    private void FixedUpdate()
    {
        if (bootUpCurrSecs > 0.0f) 
        {
            bootUpCurrSecs -= Time.deltaTime;

            Color colorNext = colorFinal * Mathf.Lerp(1.0f, bootupColorIntensity, bootUpCurrSecs / bootUpStartSecs);
            colorNext.a = 1.0f;

            renderer.color = colorNext;

            return;
        }

        Collider2D[] collidersWithinRange = Physics2D.OverlapCircleAll(transform.position, rangeForTargets, lTargets);

        Transform target = null;
        float distSqClosest = Mathf.Infinity;

        foreach (Collider2D collider in collidersWithinRange)
        {
            float distSqToCollider = (collider.transform.position - transform.position).sqrMagnitude;
            if (distSqToCollider < distSqClosest)
            {
                distSqClosest = distSqToCollider;
                target = collider.transform;
            }
        }

        if (target == null) return;

        Vector2 dirToTarget = ((Vector2)target.position - body.position).normalized;

        Vector2 dirNext = Vector2.SmoothDamp(body.linearVelocity.normalized, dirToTarget, ref relVelDirection, speedMovement * Time.fixedDeltaTime).normalized;
        body.linearVelocity = dirNext * velMagToTarget;

        float angNextDeg = Mathf.Atan2(dirNext.y, dirNext.x) * Mathf.Rad2Deg - 90.0f /* because arrow is pointing up */;

        body.MoveRotation(angNextDeg);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject obj = collision.gameObject;

        LayerMask layer = 1 << obj.layer;

        if (
            (layer & lObstacles) != 0 ||
            (layer & lTargets) != 0
        )
        {
            Destroy(this.gameObject);

            if (obj.TryGetComponent<Boulder>(out Boulder b))
            {
                Vector2 point = collision.GetContact(0).point;
                Vector3 direction = body.linearVelocity.normalized;

                b.Split(point, direction);

                GameObject particles = Instantiate(oParticles);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);
            }
        }
    }
}
