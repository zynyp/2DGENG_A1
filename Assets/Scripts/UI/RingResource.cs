using UnityEngine;
using UnityEngine.UI;

using TMPro;

public class RingResource : MonoBehaviour
{
    [SerializeField] private GameObject oIcon;
    private Image icon;

    [SerializeField] private GameObject oRing;
    private Image ring;

    private TextMeshProUGUI text;

    private void Awake()
    {
        icon = oIcon.GetComponent<Image>();
        ring = oRing.GetComponent<Image>();

        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        Resource.TYPE type = ObjectSpawner.ResourceTypeNext;

        Texture2D texture;
        switch (type)
        {
            case Resource.TYPE.IRON:
            {
                texture = StoreTexture.resourceIconIron;
                ring.color = StoreColor.resourceIron;

                break;
            }

            case Resource.TYPE.GOLD:
            {
                texture = StoreTexture.resourceIconGold;
                ring.color = StoreColor.resourceGold;

                break;
            }

            case Resource.TYPE.ULTRANIUM:
            {
                texture = StoreTexture.resourceIconUltranium;
                ring.color = StoreColor.resourceUltranium;

                break;
            }

            default:
            {
                texture = StoreTexture.missing;
                ring.color = Color.white;

                break;
            }
        }

        Sprite sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        icon.sprite = sprite;

        float currTimeSecs = ObjectSpawner.TimeCurrNextResourceSecs;
        float startTimeSecs = ObjectSpawner.TimeStartNextResourceSecs;

        ring.fillAmount = currTimeSecs / startTimeSecs;

        uint nMins = (uint)(currTimeSecs / 60.0f);
        uint nSeconds = (uint)(currTimeSecs % 60.0f);

        text.text = $"next resource\n{(currTimeSecs < 0.0f ? "-:--" : $"{nMins}:{nSeconds.ToString().PadLeft(2, '0')}")}";
    }
}
