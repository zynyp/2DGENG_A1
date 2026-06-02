using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Bomb : MonoBehaviour
{
    public LayerMask lTargets;
    public LayerMask lDamagables;

    [SerializeField] private Transform gBoulders;

    private float countdownCurrSecs;
    public float countdownStartSecs;

    [SerializeField] private GameObject oRingRange;
    private MaterialRing ringRange;

    [SerializeField] private GameObject oRingCountdown;
    private Image ringCountdown;

    [SerializeField] private GameObject oSignal;
    private SpriteRenderer rendererSignal;

    [SerializeField] private GameObject oOutline;
    private SpriteRenderer rendererOutline;

    [SerializeField] private GameObject oParticles;

    [SerializeField] private AudioClip clipBeep;
    [SerializeField] private AudioClip clipExplosion;

    private bool hasExploded;
    private GameObject soundPlaying;

    public Team team;

    public bool showRingRange;

    public float damageMag;

    [SerializeField] private float damageVelStartMin = 0.4f;
    [SerializeField] private float damageVelStartMax = 8.0f;

    public float distRange;
    
    [SerializeField] private Color colorSignalOn = new (
        (float)0xff / (float)0xff,
        (float)0xeb / (float)0xff,
        (float)0x86 / (float)0xff
    );

    [SerializeField] private Color colorSignalOff = new (
        (float)0x2c / (float)0xff,
        (float)0x3b / (float)0xff,
        (float)0x61 / (float)0xff
    );

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 28.0f;

    [SerializeField] private float speedFlash = 2.0f;
    private Vector4 velColorFlash;

    private void Awake()
    {
        ringRange = oRingRange.GetComponent<MaterialRing>();
        ringCountdown = oRingCountdown.GetComponent<Image>();

        rendererSignal = oSignal.GetComponent<SpriteRenderer>();
        rendererOutline = oOutline.GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        countdownCurrSecs = countdownStartSecs;

        hasExploded = false;
        soundPlaying = null;
    }

    private void Update()
    {
        ringRange.transform.localScale = new Vector3(distRange, distRange, 1.0f);

        Vector3 posWorld = transform.position;

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);

        ringCountdown.fillAmount = Mathf.SmoothStep(ringCountdown.fillAmount, countdownCurrSecs / countdownStartSecs, speedReduce * Time.deltaTime);

        float alphaCountdownTarget = 
            OverlayDebug.ShowBombRings
                ? distToPointer > distFade
                    ? 0.04f
                    : 0.6f
                : 0.0f;

        Color colorCountdown = ringCountdown.color;
        colorCountdown.a = Mathf.SmoothStep(colorCountdown.a, alphaCountdownTarget, speedFade * Time.deltaTime);

        ringCountdown.color = colorCountdown;

        float alphaRangeTarget =
            OverlayDebug.ShowBombRings || showRingRange
                ? distToPointer > distFade
                    ? 0.04f
                    : 0.6f
                : 0.0f;

        ringRange.color.a = Mathf.SmoothStep(ringRange.color.a, alphaRangeTarget, speedFade * Time.deltaTime);

        bool showLight;
        if (countdownCurrSecs < 1.6f)
        {
            float intervalSecs = countdownCurrSecs switch
            {
                < 0.5f => 0.05f,
                < 1.0f => 0.1f,
                _ => 0.2f
            };

            showLight = (countdownCurrSecs % (intervalSecs * 2.0f)) < intervalSecs;
        }
        else
        {
            float diffCountdown = countdownStartSecs - countdownCurrSecs;
            showLight = (diffCountdown % 2.0f) < 1.0f;
        }

        if (showLight)
        {
            if (soundPlaying == null) soundPlaying = SoundContainer.Play(clipBeep, transform.position, SoundContainer.MixerGroup.EFFECTS, 0.3f, 0.0f);
        }
        else
        {
            if (soundPlaying != null) 
            {
                Destroy(soundPlaying);
                soundPlaying = null;
            }
        }

        rendererSignal.color = (Color)VectorUtils.SmoothDamp((Vector4)rendererSignal.color, (Vector4)(showLight ? colorSignalOn : colorSignalOff), ref velColorFlash, speedFlash * Time.deltaTime);
        rendererOutline.color = team == Team.PLAYER ? StoreColor.teamPlayer : StoreColor.teamEnemy;

        countdownCurrSecs -= Time.deltaTime;
        if (!hasExploded && countdownCurrSecs < 0.0f)
        {
            hasExploded = true;
            Explode();
        }
    }

    private void Explode()
    {
        Collider2D[] collidersWithinRange = Physics2D.OverlapCircleAll(transform.position, distRange, lTargets | lDamagables);

        foreach (Collider2D collider in collidersWithinRange)
        {
            GameObject obj = collider.gameObject;
            if (obj == this.gameObject) continue;

            Vector2 diffToObj = obj.transform.position - transform.position;

            float distToObj = diffToObj.magnitude;
            Vector2 dirToObj = diffToObj.normalized;

            float intensity = 1.0f - distToObj / distRange;
            float magnitude = Mathf.Lerp(damageVelStartMin, damageVelStartMax, intensity) * damageMag;

            bool isDamagable = ((1 << obj.layer) & lDamagables) != 0;

            if (obj.TryGetComponent<Player>(out Player p)) p.Hit(dirToObj, magnitude, 1.0f, true, isDamagable);

            if (obj.TryGetComponent<FactoryHomer>(out FactoryHomer f)) f.Hit(dirToObj, magnitude, 1.0f, true, isDamagable);
            if (obj.TryGetComponent<Homer>(out Homer _))
            {
                if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity += magnitude * dirToObj;
                if (!isDamagable) Destroy(obj);
            }

            if (obj.TryGetComponent<Boulder>(out Boulder b))
            {
                Vector2 point = transform.position;

                b.Split(point, dirToObj);
                if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity += magnitude * dirToObj;
            }
        }

        GameObject particles = Instantiate(oParticles);
        particles.transform.position = transform.position;
        particles.SetActive(true);

        SoundContainer.Play(clipExplosion, transform.position, SoundContainer.MixerGroup.EFFECTS);

        Destroy(this.gameObject);
    }
}
