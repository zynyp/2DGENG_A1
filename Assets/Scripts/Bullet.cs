using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    private Rigidbody2D body;

    private GameObject oTracker;
    private Tracker tracker;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        oTracker = GameObject.Find("HUD").transform.Find("Tracker").gameObject;
        tracker = oTracker.GetComponent<Tracker>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject obj = collision.gameObject;

        LayerMask layer = 1 << obj.layer;

        if (
            (layer & lObstacles) != 0 ||
            (layer & lTargets  ) != 0
        )
        {
            Destroy(this.gameObject);

            bool isResource = obj.TryGetComponent<Resource>(out Resource r);
            if (isResource)
            {
                uint amtTaken = r.TakeResource();
                if (tracker.resources.TryGetValue(r.Type, out Tracker.DataResource data))
                {
                    data.Count += amtTaken;
                    tracker.resources[r.Type] = data;
                }
            }

            Vector2 point = collision.GetContact(0).point;
            Vector3 direction = body.linearVelocity.normalized;

            if (obj.TryGetComponent<Boulder>(out Boulder b)) b.Split(point, direction);

            GameObject particles = Instantiate(oParticles);
            particles.transform.position = point;
            particles.transform.up = -direction;

            particles.SetActive(true);
        }
    }
}
