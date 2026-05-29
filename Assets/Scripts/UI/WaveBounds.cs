using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class WaveBounds : MonoBehaviour
{
    [SerializeField] private GameObject oPlayer;
    private Player player;

    public bool isEnabled;

    public Vector2 offset;
    public float distMax;

    [SerializeField] private float distPadding = 2.0f;
    [SerializeField] private float factorDamage = 0.06f;

    [SerializeField] private float intervalDamageSecs = 1.0f;

    private bool hasInvokedDamage;

    [SerializeField] private float thickness = 0.2f;

    [SerializeField] private Color colorOutside = new(
        (float)0xe0 / (float)0xff,
        (float)0x2d / (float)0xff,
        (float)0x21 / (float)0xff,
        0.16f
    );

    [SerializeField] private Color colorOutline = new (
        (float)0xee / (float)0xff,
        (float)0x4c / (float)0xff,
        (float)0x30 / (float)0xff,
        0.04f
    );

    private MeshFilter filter;
    private new MeshRenderer renderer;

    private MaterialPropertyBlock block;

    private readonly static int v2IdOffset = Shader.PropertyToID("_Offset");
    private readonly static int fIdDistance = Shader.PropertyToID("_Distance");

    private readonly static int fIdThickness = Shader.PropertyToID("_Thickness");

    private readonly static int cIdColorOutside = Shader.PropertyToID("_ColorOutside");
    private readonly static int cIdColorOutline = Shader.PropertyToID("_ColorOutline");

    private void Awake()
    {
        player = oPlayer.GetComponent<Player>();

        filter = GetComponent<MeshFilter>();
        renderer = GetComponent<MeshRenderer>();

        block = new();

        hasInvokedDamage = false;

        UpdateMaterial();
    }

    private void Update()
    {
        if (isEnabled)
        {
            if (!hasInvokedDamage)
            {
                float distToPlayer = Vector2.Distance((Vector2)player.transform.position, offset);
                if (distToPlayer > distMax + distPadding)
                {
                    hasInvokedDamage = true;
                    Invoke(nameof(DamagePlayer), intervalDamageSecs);
                }
            }

            float height = Camera.main.orthographicSize * 2;
            float width = height * Camera.main.aspect;

            Vector2 size = filter.sharedMesh.bounds.size;

            transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0.0f);
            transform.localScale = new Vector3(
                width / size.x,
                width / size.y,
                1.0f
            );
        }
            
        UpdateMaterial();
    }

    private void DamagePlayer()
    {
        float distToPlayer = Vector2.Distance((Vector2)player.transform.position, offset);
        if (distToPlayer > distMax + distPadding)
        {
            float amtDamage = player.MaxHealth * factorDamage;
            player.Health -= amtDamage;

            Invoke(nameof(DamagePlayer), intervalDamageSecs);
        }
        else hasInvokedDamage = false;
    }

    private void UpdateMaterial()
    {
        renderer.GetPropertyBlock(block);

        block.SetVector(v2IdOffset, offset);
        block.SetFloat(fIdDistance, distMax);

        block.SetFloat(fIdThickness, thickness);

        block.SetColor(cIdColorOutside, isEnabled ? colorOutside : Color.clear);
        block.SetColor(cIdColorOutline, isEnabled ? colorOutline : Color.clear);

        renderer.SetPropertyBlock(block);
    }
}
