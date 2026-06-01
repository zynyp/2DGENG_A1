using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Homer : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    [SerializeField] private GameObject oParticlesBoulder;
    [SerializeField] private GameObject oParticlesEnemy;

    [SerializeField] private AudioClip clipExplosion;

    [SerializeField] private float rangeForTargets = 60.0f;

    public float velMagToTarget;

    public Team team;

    [SerializeField] private float speedMovement = 14.0f;

    private float bootUpCurrSecs;
    [SerializeField] private float bootUpStartSecs = 1.2f;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 18.0f;

    private Image ringCooldown;

    private Vector2 relVelDirection;

    private Rigidbody2D body;
    private new SpriteRenderer renderer;

    private void Awake()
    {
        ringCooldown = GetComponentInChildren<Image>();

        body = GetComponent<Rigidbody2D>();
        renderer = GetComponent<SpriteRenderer>();

        bootUpCurrSecs = bootUpStartSecs;
    }

    private void Start()
    {
        body.includeLayers = lTargets | lObstacles;
        body.excludeLayers = Physics.AllLayers ^ body.includeLayers;
    }

    private void Update()
    {
        Vector3 posWorld = transform.position;

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);
        
        float alphaTarget = 
            bootUpCurrSecs > 0.0f
                ? distToPointer > distFade
                    ? 0.04f
                    : 0.6f
                : 0.0f;

        if (bootUpCurrSecs > 0.0f) bootUpCurrSecs -= Time.deltaTime;
        
        ringCooldown.fillAmount = Mathf.SmoothStep(ringCooldown.fillAmount, bootUpCurrSecs / bootUpStartSecs, speedReduce * Time.deltaTime);

        Color color = ringCooldown.color;
        color.a = Mathf.SmoothStep(color.a, alphaTarget, speedFade * Time.deltaTime);

        ringCooldown.color = color;

        renderer.color = team == Team.PLAYER ? StoreColor.teamPlayer : StoreColor.teamEnemy;
    }

    private void FixedUpdate()
    {
        if (bootUpCurrSecs > 0.0f) return;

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

        if (target == null || target == transform)
        {
            body.linearVelocity = Vector2.Lerp(body.linearVelocity, Vector2.zero, speedMovement * Time.fixedDeltaTime);
            return;
        }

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

            bool isResource = obj.TryGetComponent<Resource>(out Resource r);
            if (isResource && team == Team.PLAYER)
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

                SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
            }

            if (obj.TryGetComponent<Resource>(out Resource _))
            {
                GameObject particles = Instantiate(oParticlesBoulder);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);

                SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
            }

            if (obj.TryGetComponent<Player>(out Player _))
            {
                GameObject particles = Instantiate(oParticlesEnemy);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);

                SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
            }

            if (obj.TryGetComponent<FactoryHomer>(out FactoryHomer f))
            {
                GameObject particles = Instantiate(oParticlesEnemy);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);

                SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
            }

            if (obj.TryGetComponent<Homer>(out Homer h))
            {
                GameObject particles = Instantiate(oParticlesEnemy);
                particles.transform.position = point;
                particles.transform.up = -direction;

                particles.SetActive(true);
            }
        }
    }
}
