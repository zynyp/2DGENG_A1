using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Resource : MonoBehaviour
{
    public enum TYPE
    {
        IRON,
        GOLD,

        ULTRANIUM
    }

    private TYPE _type;
    public TYPE Type
    {
        get
        {
            return _type;
        }

        set
        {
            _type = value;

            Texture2D texture = _type switch
            {
                TYPE.IRON => StoreTexture.resourceIron,
                TYPE.GOLD => StoreTexture.resourceGold,
                TYPE.ULTRANIUM => StoreTexture.resourceUltranium,

                _ => StoreTexture.missing
            };
            
            renderer.material.mainTexture = texture;
        }
    }

    private new Renderer renderer;

    [SerializeField] private uint nMinStartCapacity = 48;
    [SerializeField] private uint nMaxStartCapacity = 64;

    [SerializeField] private uint nMinTakeCapacity = 5;
    [SerializeField] private uint nMaxTakeCapacity = 12;

    private uint nCapacity;

    [SerializeField] private GameObject oParticlesDestroy;

    private void Awake()
    {
        renderer = GetComponent<Renderer>();
        nCapacity = (uint)Random.Range(nMinStartCapacity, nMaxStartCapacity);
    }

    public uint TakeResource()
    {
        uint amtToTake = (uint)Random.Range(nMinTakeCapacity, nMaxTakeCapacity);

        if (amtToTake >= nCapacity)
        {
            amtToTake = nCapacity;

            GameObject particles = Instantiate(oParticlesDestroy);
            particles.transform.position = transform.position;

            particles.SetActive(true);

            Destroy(this.gameObject);
        }
        else nCapacity -= amtToTake;

        return amtToTake;
    }
}
