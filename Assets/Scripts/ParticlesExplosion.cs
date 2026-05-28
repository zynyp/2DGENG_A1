using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticlesExplosion : MonoBehaviour
{
    private ParticleSystem system;

    [SerializeField] private Color colorMaterialMin;
    [SerializeField] private Color colorMaterialMax;

    [SerializeField] private Color colorBurnMin;
    [SerializeField] private Color colorBurnMax;

    [SerializeField] private float intensityBurnMin = 0.4f;
    [SerializeField] private float intensityBurnMax = 0.8f;

    [SerializeField] private float fadeStartSecs = 2.0f;
    [SerializeField] private float fadeDurationSecs = 0.5f;

    [SerializeField] private float coolStartSecs = 0.2f;
    [SerializeField] private float coolDurationSecs = 0.5f;

    private readonly static int cIdMaterialMin = Shader.PropertyToID("_ColorMaterialMin");
    private readonly static int cIdMaterialMax = Shader.PropertyToID("_ColorMaterialMax");
             
    private readonly static int cIdBurnMin = Shader.PropertyToID("_ColorBurnMin");
    private readonly static int cIdBurnMax = Shader.PropertyToID("_ColorBurnMax");
             
    private readonly static int fIdIntensityBurnMin = Shader.PropertyToID("_IntensityBurnMin");
    private readonly static int fIdIntensityBurnMax = Shader.PropertyToID("_IntensityBurnMax");
             
    private readonly static int fIdFadeStartSecs = Shader.PropertyToID("_FadeStartSecs");
    private readonly static int fIdFadeDurationSecs = Shader.PropertyToID("_FadeDurationSecs");
             
    private readonly static int fIdCoolStartSecs = Shader.PropertyToID("_CoolStartSecs");
    private readonly static int fIdCoolDurationSecs = Shader.PropertyToID("_CoolDurationSecs");
             
    private readonly static int fIdStartSecs = Shader.PropertyToID("_StartSecs");
    private readonly static int v2IdSeed = Shader.PropertyToID("_Seed");
             
    private void Awake()
    {
        system = GetComponent<ParticleSystem>();

        ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
        Material material = renderer.material;

        MaterialPropertyBlock block = new();

        renderer.GetPropertyBlock(block);

        block.SetColor(cIdMaterialMin, colorMaterialMin);
        block.SetColor(cIdMaterialMax, colorMaterialMax);

        block.SetColor(cIdBurnMin, colorBurnMin);
        block.SetColor(cIdBurnMax, colorBurnMax);

        block.SetFloat(fIdIntensityBurnMin, intensityBurnMin);
        block.SetFloat(fIdIntensityBurnMax, intensityBurnMax);

        block.SetFloat(fIdFadeStartSecs, fadeStartSecs);
        block.SetFloat(fIdFadeDurationSecs, fadeDurationSecs);

        block.SetFloat(fIdCoolStartSecs, coolStartSecs);
        block.SetFloat(fIdCoolDurationSecs, coolDurationSecs);

        block.SetFloat(fIdStartSecs, Time.time);
        block.SetVector(v2IdSeed, new Vector2(Random.value * 2.0f - 1.0f, Random.value * 2.0f - 1.0f));

        renderer.SetPropertyBlock(block);
    }
}
