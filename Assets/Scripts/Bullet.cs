using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    private Rigidbody2D body;

    private GameObject oCounter;
    private Counter counter;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        oCounter = GameObject.Find("HUD").transform.Find("Counter").gameObject;
        counter = oCounter.GetComponent<Counter>();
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
                if (counter.resources.TryGetValue(r.Type, out Counter.DataResource data))
                {
                    data.Count += amtTaken;
                    counter.resources[r.Type] = data;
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
