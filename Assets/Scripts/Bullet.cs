using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticles;

    private Rigidbody2D body;

    [SerializeField] private float damageEnemy = 2.4f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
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
                if (Counter.resources.TryGetValue(r.Type, out Counter.DataResource data))
                {
                    data.Count += amtTaken;
                    Counter.resources[r.Type] = data;
                }
            }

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

            if (obj.TryGetComponent<Homer>(out Homer _)) Destroy(obj);
            if (obj.TryGetComponent<FactoryHomer>(out FactoryHomer f)) f.health -= damageEnemy;
        }
    }
}
