using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticlesBoulder;
    [SerializeField] private GameObject oParticlesEnemy;

    [SerializeField] private AudioClip clipExplosion;

    private Rigidbody2D body;

    [SerializeField] private float damageEnemy = 2.4f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {   
        body.includeLayers = lTargets | lObstacles;
        body.excludeLayers = Physics.AllLayers ^ body.includeLayers;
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

            Vector2 point = collision.GetContact(0).point;
            Vector3 direction = body.linearVelocity.normalized;

            if (obj.TryGetComponent<Boulder>(out Boulder b))
            {
                b.Split(point, direction);

                GameObject particles = Instantiate(oParticlesBoulder);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);
            }

            if (obj.TryGetComponent<Resource>(out Resource _))
            {
                GameObject particles = Instantiate(oParticlesBoulder);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);
            }

            if (obj.TryGetComponent<Homer>(out Homer _))
            {
                GameObject particles = Instantiate(oParticlesEnemy);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);

                Destroy(obj);
            }

            if (obj.TryGetComponent<FactoryHomer>(out FactoryHomer f))
            {
                GameObject particles = Instantiate(oParticlesEnemy);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);

                f.health -= damageEnemy;
            }

            SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
        }
    }
}
