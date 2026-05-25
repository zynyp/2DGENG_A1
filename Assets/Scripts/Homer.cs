using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homer : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    [SerializeField] private float rangeForTargets = 60.0f;
    [SerializeField] private float velMagToTarget = 6.0f;

    [SerializeField] private float speedMovement = 18.0f;
 
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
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

        Vector2 dirNext = Vector2.Lerp(body.linearVelocity.normalized, dirToTarget, speedMovement * Time.fixedDeltaTime).normalized;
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
