using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D body;
    private TrailRenderer trail;

    [SerializeField] private float forceThrust = 10.0f;
    [SerializeField] private float maxMagVel = 6.0f;

    [SerializeField] private float durationRotateSecs = 0.2f;

    [SerializeField] private AudioClip clipHurt;
    [SerializeField] private AudioClip clipShoot;

    [SerializeField] private AudioClip clipMusic;

    public bool IsDead { get; private set; }

    private InputMap mapInput;
    private float inputThrust = 0.0f;

    private Vector3 velRotation;

    private float nHealth;
    public float Health
    {
        get
        {
            return nHealth;
        }
        set
        {
            nHealth = Mathf.Min(value, MaxHealth);
        }
    }

    public float MaxHealth { get; set; } = 32.0f;

    private uint nBullets;
    public uint BulletCount
    {
        get
        {
            return nBullets;
        }
        set
        {
            nBullets = (uint)Mathf.Min(value, MaxBullets);
            delayReloadSecsCurr = delayReloadSecsStart;
        }
    }

    public uint MaxBullets { get; set; } = 8;

    private float delayReloadSecsCurr;

    [SerializeField] private float delayReloadSecsStart = 1.6f;
    [SerializeField] private float delayReloadSecsNext = 0.4f;

    [SerializeField] private float shootRadiusStart = 0.7f;

    [SerializeField] private float shootMinMag = 4.0f;
    [SerializeField] private float shootMaxMag = 10.0f;

    [SerializeField] private float shootMinRadius = 1.0f;
    [SerializeField] private float shootMaxRadius = 4.0f;

    private bool alreadyInvokedSpinRecovery;
    [SerializeField] private float delaySpinRecoverySecs = 1.2f;

    public float amtHealPerSecs;
    [SerializeField] private float amtHealStart = 0.7f;

    [SerializeField] private GameObject oBullet;
    [SerializeField] private Transform gBullet;

    [SerializeField] private LayerMask lTargets;

    [SerializeField] private Texture2D textureIndicator;
    [SerializeField] private Transform gIndicators;

    [SerializeField] private Transform gUI;

    [SerializeField] private GameObject oParticlesDestroy;
    [SerializeField] private AudioClip clipExplosion;

    [SerializeField] private float sizeIndicator = 0.6f;
    [SerializeField] private float distIndicator = 28.0f;

    private Dictionary<GameObject, float> objectsCollided;
    [SerializeField] private float timeBetweenDamageSecs = 0.6f;

    [SerializeField] private Color colorIndicator;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        trail = GetComponentInChildren<TrailRenderer>();

        nHealth = MaxHealth;
        nBullets = MaxBullets;

        delayReloadSecsCurr = -1.0f;
        alreadyInvokedSpinRecovery = false;

        amtHealPerSecs = amtHealStart;

        mapInput = new InputMap();
        mapInput.Player.Move.performed += (ctx) =>
        {
            if (IsDead) return;
            
            Vector2 input = ctx.ReadValue<Vector2>();
            inputThrust = Mathf.Max(input.y, 0.0f);
        };

        mapInput.Player.Move.canceled += (ctx) => inputThrust = 0.0f;
        mapInput.Player.Shoot.started += (ctx) =>
        {
            if (IsDead || PauseScreen.PercentFade > 0.9f) return;

            if (EventSystem.current.currentSelectedGameObject != null && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(gUI)) return; // exit if UI is clicked
               
            if (BulletCount == 0) return;
            BulletCount--;

            GameObject bullet = Instantiate(oBullet, gBullet);
            bullet.layer = gameObject.layer;

            Vector3 direction = transform.up;

            Vector2 position = transform.position + direction * shootRadiusStart;
            bullet.transform.position = position;

            Vector2 posPointerScreen = Mouse.current.position.ReadValue();
            Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

            float distToPointer = Vector2.Distance(transform.position, posPointerWorld);

            float shootRadiusRange = shootMaxRadius - shootMinRadius;

            Vector2 velocity = Mathf.Lerp(shootMinMag, shootMaxMag, Mathf.Clamp(distToPointer - shootMinRadius, 0.0f, shootRadiusRange) / shootRadiusRange) * direction;
            if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D bBody)) bBody.linearVelocity = body.linearVelocity + velocity;

            if (bullet.TryGetComponent<Bullet>(out Bullet b)) b.lTargets = lTargets;

            bullet.SetActive(true);

            SoundContainer.Play(clipShoot, transform.position, SoundContainer.MixerGroup.EFFECTS, 0.8f);
        };

        objectsCollided = new Dictionary<GameObject, float>();
    }

    private void Start()
    {
        IsDead = false;
        SoundContainer.Play(clipMusic, transform.position, SoundContainer.MixerGroup.BACKGROUND, 1.0f, 0.0f, false, true);
    }

    private void OnEnable()
    {
        mapInput.Enable();
    }

    private void OnDisable()
    {
        mapInput.Disable();
    }

    private void Update()
    {
        if (nHealth < MaxHealth) nHealth += amtHealPerSecs * Time.deltaTime;
        if (nHealth <= 0.0f)
        {
            if (!IsDead)
            {
                IsDead = true;

                transform.localScale = Vector2.zero;
                trail.transform.localScale = Vector2.zero;

                body.linearVelocity = Vector2.zero;

                DeathScreen.IsEnabled = true;

                GameObject particles = Instantiate(oParticlesDestroy);
                particles.transform.position = transform.position;

                particles.SetActive(true);

                SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);
            }
        }
    }

    private void FixedUpdate()
    {
        if (BulletCount < MaxBullets)
        {
            delayReloadSecsCurr -= Time.fixedDeltaTime;

            if (delayReloadSecsCurr < 0.0f)
            {
                BulletCount++;
                if (BulletCount < MaxBullets) delayReloadSecsCurr = delayReloadSecsNext;
            }
        }

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        Vector2 diffToMouse = posPointerWorld - (Vector2)transform.position;

        Quaternion rotationTarget = Quaternion.Euler(0.0f, 0.0f, Mathf.Atan2(diffToMouse.y, diffToMouse.x) * Mathf.Rad2Deg - 90.0f);
        transform.rotation = QuatUtils.SmoothDamp(transform.rotation, rotationTarget, ref velRotation, durationRotateSecs);

        body.AddForce(inputThrust * forceThrust * transform.up, ForceMode2D.Force);
        if (body.linearVelocity.magnitude > maxMagVel) body.linearVelocity = Vector2.ClampMagnitude(body.linearVelocity, maxMagVel);

        if (Mathf.Abs(body.angularVelocity) > 0.2f)
        {
            if (!alreadyInvokedSpinRecovery)
            {
                alreadyInvokedSpinRecovery = true;
                Invoke(nameof(RecoverFromSpin), delaySpinRecoverySecs);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (objectsCollided.TryGetValue(collision.gameObject, out float timeLastCollidedSecs))
        {
            objectsCollided[collision.gameObject] = Time.time;
            if (Time.time - timeLastCollidedSecs < timeBetweenDamageSecs) return;
        }
        else objectsCollided.Add(collision.gameObject, Time.time);

        float velMagSum = collision.rigidbody.linearVelocity.magnitude + collision.otherRigidbody.linearVelocity.magnitude;
        Vector2 damageDir = collision.contacts[0].normal;

        Hit(damageDir, velMagSum);
    }

    public void Hit(Vector2 direction, float magnitude, bool pushPlayer = true, bool takeDamage = true)
    {
        float intensity = 1.0f - Mathf.Clamp01(Vector2.Dot(-body.linearVelocity.normalized, direction));
        Hit(direction, magnitude, intensity, pushPlayer, takeDamage);
    }

    public void Hit(Vector2 direction, float magnitude, float intensity, bool pushPlayer = true, bool takeDamage = true)
    {
        if (pushPlayer) body.linearVelocity += intensity * magnitude * direction;
        if (!takeDamage) return;

        nHealth -= magnitude * intensity;
        SoundContainer.Play(clipHurt, transform.position, SoundContainer.MixerGroup.EFFECTS, 3.2f);

        GameObject indicator = new("Indicator", typeof(RectTransform));
        indicator.transform.SetParent(gIndicators);

        RectTransform rect = indicator.GetComponent<RectTransform>();
        rect.rotation = Quaternion.Euler(0.0f, 0.0f, (Mathf.Atan2(direction.y, direction.x) + Mathf.PI) * Mathf.Rad2Deg);
        rect.localPosition = direction * distIndicator;

        Image image = indicator.AddComponent<Image>();
        image.color = colorIndicator;
        
        Sprite sprite = Sprite.Create(textureIndicator, new Rect(0.0f, 0.0f, textureIndicator.width, textureIndicator.height), new Vector2(0.5f, 0.5f));
        image.sprite = sprite;

        image.SetNativeSize();

        Vector2 origSize = image.sprite.textureRect.size;

        float aspectRatio = origSize.x / origSize.y;
        rect.sizeDelta = new Vector2(sizeIndicator * aspectRatio, sizeIndicator);

        indicator.AddComponent<Indicator>();
        indicator.SetActive(true);
    }

    private void RecoverFromSpin()
    {
        alreadyInvokedSpinRecovery = false;
        body.angularVelocity = 0.0f;
    }
}
