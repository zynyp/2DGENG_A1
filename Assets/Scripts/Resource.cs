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

            Texture2D texture;
            switch (_type)
            {
                case TYPE.IRON:
                {
                    texture = StoreTexture.resourceIron;
                    break;
                }

                case TYPE.GOLD:
                {
                    texture = StoreTexture.resourceGold;
                    break;
                }

                case TYPE.ULTRANIUM:
                {
                    texture = StoreTexture.resourceUltranium;
                    break;
                }

                default:
                {
                    texture = StoreTexture.missing;
                    break;
                }
            }
            
            renderer.material.mainTexture = texture;
        }
    }

    private new Renderer renderer;

    [SerializeField] private uint nMinStartCapacity = 48;
    [SerializeField] private uint nMaxStartCapacity = 64;

    [SerializeField] private uint nMinTakeCapacity = 5;
    [SerializeField] private uint nMaxTakeCapacity = 12;

    private uint nCapacity;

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
            Destroy(this.gameObject);
        }
        else nCapacity -= amtToTake;

        return amtToTake;
    }
}
