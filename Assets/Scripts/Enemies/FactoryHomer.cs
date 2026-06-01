using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class FactoryHomer : MonoBehaviour
{
    [SerializeField] private GameObject oHomer;
    public Transform gHomers;

    [SerializeField] private LayerMask lObstacles;
    public LayerMask lTargets;

    public float health;
    public float maxHealth;

    [SerializeField] private float speedRotate = 18.0f;

    public float velMagHomer;

    private float productionCurrSecs;
    private float productionMaxSecs;

    public float productionLoopSecs;
    [SerializeField] private float productionStartSecs = 5.0f;

    public uint nHomers;

    [SerializeField] private float produceStaggerSecs = 0.1f;

    [SerializeField] private float distProduceFromCenter = 0.8f;
    [SerializeField] private float velMagProduceFromCenter = 2.0f;

    [SerializeField] private float rotationStartHomer = 8.0f;

    [SerializeField] private GameObject oRingHealth;
    private Image ringHealth;

    [SerializeField] private GameObject oRingCooldown;
    private Image ringCooldown;

    [SerializeField] private GameObject oBase;
    private SpriteRenderer @base;

    public Team team;

    private Canvas canvas;

    [SerializeField] private GameObject oParticlesDestroy;
    [SerializeField] private AudioClip clipExplosion;

    private Dictionary<GameObject, float> objectsCollided;
    [SerializeField] private float timeBetweenDamageSecs = 0.6f;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 28.0f;

    private bool playExplosion;

    private Rigidbody2D body;

    public Action OnFactoryDestroy { get; set; } = () => {};

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        ringHealth = oRingHealth.GetComponent<Image>();
        ringCooldown = oRingCooldown.GetComponent<Image>();

        @base = oBase.GetComponent<SpriteRenderer>();

        canvas = GetComponentInChildren<Canvas>();
    }

    private void Start()
    {
        health = maxHealth;

        productionMaxSecs = productionStartSecs;
        productionCurrSecs = productionMaxSecs;
        
        playExplosion = true;

        objectsCollided = new Dictionary<GameObject, float>();

        body.includeLayers = lTargets | lObstacles;
        body.excludeLayers = Physics.AllLayers ^ body.includeLayers;

        Invoke(nameof(SpawnLoop), productionStartSecs);
    }

    private void Update()
    {
        Vector3 posWorld = transform.position;

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);

        ringHealth.fillAmount = Mathf.SmoothStep(ringHealth.fillAmount, health / maxHealth, speedReduce * Time.deltaTime);
        ringCooldown.fillAmount = Mathf.SmoothStep(ringCooldown.fillAmount, productionCurrSecs / productionMaxSecs, speedReduce * Time.deltaTime);

        float alphaTarget = distToPointer > distFade ? 0.04f : 0.6f;

        Color colorHealth = ringHealth.color;
        colorHealth.a = Mathf.SmoothStep(colorHealth.a, alphaTarget, speedFade * Time.deltaTime);

        ringHealth.color = colorHealth;

        Color colorCooldown = ringCooldown.color;
        colorCooldown.a = Mathf.SmoothStep(colorCooldown.a, alphaTarget, speedFade * Time.deltaTime);

        ringCooldown.color = colorCooldown;

        @base.color = team == Team.PLAYER ? StoreColor.teamPlayer : StoreColor.teamEnemy;

        productionCurrSecs -= Time.deltaTime;

        if (health <= 0.0f)
        {
            GameObject particles = Instantiate(oParticlesDestroy);
            particles.transform.position = transform.position;

            particles.SetActive(true);

            if (playExplosion) SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);

            Destroy(this.gameObject);
        }
    }

    private void FixedUpdate()
    {
        body.angularVelocity = speedRotate;
    }

    private void OnDestroy()
    {
        OnFactoryDestroy();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject obj = collision.gameObject;

        if (objectsCollided.TryGetValue(obj, out float timeLastCollidedSecs))
        {
            objectsCollided[obj] = Time.time;
            if (Time.time - timeLastCollidedSecs < timeBetweenDamageSecs) return;
        }
        else objectsCollided.Add(obj, Time.time);

        float velMagSum = collision.rigidbody.linearVelocity.magnitude + collision.otherRigidbody.linearVelocity.magnitude;
        Vector2 damageDir = collision.contacts[0].normal;

        Hit(damageDir / 6.0f /* reduce the speed applied onto the factory */, velMagSum, 0.4f);

        if (
            health < 0.0f &&

            (
                obj.TryGetComponent<Bullet>(out Bullet _) ||
                obj.TryGetComponent<Homer>(out Homer _)
            )
        ) playExplosion = false; 
    }

    public void Hit(Vector2 direction, float magnitude, bool pushFactory = true, bool takeDamage = true)
    {
        float intensity = 1.0f - Mathf.Clamp01(Vector2.Dot(-body.linearVelocity.normalized, direction));
        Hit(direction, magnitude, intensity, pushFactory, takeDamage);
    }

    public void Hit(Vector2 direction, float magnitude, float intensity, bool pushFactory = true, bool takeDamage = true)
    {
        if (takeDamage) health -= magnitude * intensity;
        if (pushFactory) body.linearVelocity += intensity * magnitude * direction;
    }

    private void SpawnLoop()
    {
        float timeSecs = 0.0f;
        for (uint i = 0; i < nHomers; i++, timeSecs += produceStaggerSecs) Invoke(nameof(SpawnHomer), timeSecs);

        productionMaxSecs = productionLoopSecs;
        productionCurrSecs = productionMaxSecs;

        Invoke(nameof(SpawnLoop), productionLoopSecs);
    }

    private void SpawnHomer()
    {
        GameObject homer = Instantiate(oHomer, gHomers);

        float angRad = transform.rotation.eulerAngles.z * Mathf.Deg2Rad;
        if (Random.value > 0.5f) angRad += Mathf.PI;

        Vector2 direction = new(Mathf.Cos(angRad), Mathf.Sin(angRad));

        homer.transform.SetPositionAndRotation(
            (Vector2)transform.position + direction * distProduceFromCenter,
            Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f))
        );

        homer.layer = gameObject.layer;

        if (homer.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) 
        {
            body.linearVelocity = direction * velMagProduceFromCenter;
            body.angularVelocity = Random.value > 0.5f ? rotationStartHomer : -rotationStartHomer;
        }

        if (homer.TryGetComponent<Canvas>(out Canvas c)) c.worldCamera = canvas.worldCamera;

        if (homer.TryGetComponent<Homer>(out Homer h))
        {
            h.team = team;

            h.lTargets = lTargets;
            h.velMagToTarget = velMagHomer;
        }

        homer.SetActive(true);
    }
}
