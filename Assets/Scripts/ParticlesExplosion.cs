using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticlesExplosion : MonoBehaviour
{
    private ParticleSystem system;

    private static int bIdStartSecs = Shader.PropertyToID("_StartSecs");
    private static int bIdSeed = Shader.PropertyToID("_Seed");

    private void Awake()
    {
        system = GetComponent<ParticleSystem>();

        ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
        Material material = renderer.material;

        MaterialPropertyBlock block = new();

        renderer.GetPropertyBlock(block);

        block.SetFloat(bIdStartSecs, Time.time);
        block.SetVector(bIdSeed, (Vector2)transform.position);

        renderer.SetPropertyBlock(block);
    }
}
