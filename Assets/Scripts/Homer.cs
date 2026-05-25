using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homer : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    [SerializeField] private float rangeForTargets = 60.0f;
    [SerializeField] private float velMagToTarget = 6.0f;

    private float velRelRotate;
    private Vector2 velRelMovement;

    [SerializeField] private float speedRotate = 9.0f;
    [SerializeField] private float speedMovement = 18.0f;
 
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Collider2D[] collidersWithinRange = Physics2D.OverlapCircleAll(transform.position, rangeForTargets, lTargets);

        bool collidersAvailable = collidersWithinRange.Length > 0;

        Vector2 diffToTarget = Vector2.zero;
        float distSqClosest = Mathf.Infinity;

        foreach (Collider2D collider in collidersWithinRange)
        {
            Vector2 diffToCollider = collider.transform.position - transform.position;

            float distSqToCollider = diffToCollider.sqrMagnitude;
            if (distSqToCollider < distSqClosest)
            {
                distSqClosest = distSqToCollider;
                diffToTarget = diffToCollider;
            }
        }

        Vector2 diffToTargetFinal = diffToTarget;

        float angTargetRad = collidersAvailable ? Mathf.Atan2(diffToTargetFinal.y, diffToTargetFinal.x) : transform.rotation.eulerAngles.z;
        Vector2 velTarget = collidersAvailable ? diffToTargetFinal.normalized * velMagToTarget : Vector2.zero;

        transform.rotation = Quaternion.Euler(0.0f, 0.0f, Mathf.SmoothDampAngle(transform.rotation.eulerAngles.z, angTargetRad * Mathf.Rad2Deg - 90 /* because arrow is pointing up */, ref velRelRotate, speedRotate * Time.deltaTime));
        body.linearVelocity = Vector2.SmoothDamp(body.linearVelocity, velTarget, ref velRelMovement, speedMovement * Time.deltaTime);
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
