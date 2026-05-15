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
                    texture = textureIron;
                    break;
                }

                case TYPE.GOLD:
                {
                    texture = textureGold;
                    break;
                }

                case TYPE.ULTRANIUM:
                {
                    texture = textureUltranium;
                    break;
                }

                default:
                {
                    texture = TextureMissing.texture;
                    break;
                }
            }
            
            renderer.material.mainTexture = texture;
            indicator.TargetResource = this.gameObject;
        }
    }

    [SerializeField] private Texture2D textureIron;
    [SerializeField] private Texture2D textureGold;
    [SerializeField] private Texture2D textureUltranium;

    private new Renderer renderer;

    [SerializeField] private GameObject oIndicator;
    private Transform gIndicator;

    private Indicator indicator;

    private void Awake()
    {
        renderer = GetComponent<Renderer>();
        renderer.material.mainTexture = TextureMissing.texture;

        gIndicator = GameObject.Find("HUD").transform.Find("Indicators").transform;

        GameObject obj = Instantiate(oIndicator, gIndicator);
        obj.SetActive(true);

        indicator = obj.GetComponent<Indicator>();
        indicator.TargetResource = this.gameObject;
    }
}
