using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    private Rigidbody2D body;

    [SerializeField] private float forceThrust = 10.0f;
    [SerializeField] private float maxMagVel = 6.0f;

    [SerializeField] private float durationRotateSecs = 0.2f;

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

    public float MaxHealth { get; private set; } = 40.0f;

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

    public uint MaxBullets { get; private set; } = 8;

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

    [SerializeField] private float amtHealPerSecs = 0.9f;

    [SerializeField] private GameObject oBullet;
    [SerializeField] private Transform gBullet;

    [SerializeField] private LayerMask lTargets;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        nHealth = MaxHealth;
        nBullets = MaxBullets;

        delayReloadSecsCurr = -1.0f;
        alreadyInvokedSpinRecovery = false;

        mapInput = new InputMap();
        mapInput.Player.Move.performed += (ctx) =>
        {
            Vector2 input = ctx.ReadValue<Vector2>();
            inputThrust = Mathf.Max(input.y, 0.0f);
        };

        mapInput.Player.Move.canceled += (ctx) => inputThrust = 0.0f;

        mapInput.Player.ClickLeft.started += (ctx) =>
        {
            if (BulletCount == 0) return;
            BulletCount--;

            GameObject bullet = Instantiate(oBullet, gBullet);

            Vector3 direction = transform.up;

            Vector2 position = transform.position + direction * shootRadiusStart;
            bullet.transform.position = position;

            Vector2 posPointerScreen = Mouse.current.position.ReadValue();
            Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

            float distToPointer = Vector2.Distance(transform.position, posPointerWorld);

            float shootRadiusRange = shootMaxRadius - shootMinRadius;

            Vector2 velocity = Mathf.Lerp(shootMinMag, shootMaxMag, Mathf.Clamp(distToPointer - shootMinRadius, 0.0f, shootRadiusRange) / shootRadiusRange) * direction;
            if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity = velocity;

            if (bullet.TryGetComponent<Bullet>(out Bullet b)) b.lTargets = lTargets;

            bullet.SetActive(true);
        };

        mapInput.Player.Debug1.started += (ctx) => nHealth *= 0.8f;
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

    private void RecoverFromSpin()
    {
        alreadyInvokedSpinRecovery = false;
        body.angularVelocity = 0.0f;
    }
}
