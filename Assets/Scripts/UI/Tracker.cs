using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;

public class Tracker : MonoBehaviour
{
    [Serializable]
    public struct DataResource
    {
        private uint count;
        public uint Count
        { 
            get
            {
                return count;
            }

            set
            {
                count = value;
                text.text = count.ToString();
            }
        }

        internal GameObject oRoot;

        internal GameObject oIcon;
        internal GameObject oText;

        internal Image icon;
        internal TextMeshProUGUI text;

        public DataResource(Resource.TYPE type, uint count = 0) : this()
        {
            oRoot = new(type.ToString());

            Texture2D texture;
            switch (type)
            {
                case Resource.TYPE.IRON:
                {
                    texture = StoreTexture.resourceIconIron;
                    break;
                }

                case Resource.TYPE.GOLD:
                {
                    texture = StoreTexture.resourceIconGold;
                    break;
                }

                case Resource.TYPE.ULTRANIUM:
                {
                    texture = StoreTexture.resourceIconUltranium;
                    break;
                }

                default:
                {
                    texture = StoreTexture.missing;
                    break;
                }
            }

            oIcon = new("Icon");
            oIcon.transform.SetParent(oRoot.transform, false);

            icon = oIcon.AddComponent<Image>();

            Sprite sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), unitInPixels);
            icon.sprite = sprite;

            oText = new("Text");
            oText.transform.SetParent(oRoot.transform, false);

            text = oText.AddComponent<TextMeshProUGUI>();

            Count = count;
        }
    }

    public Dictionary<Resource.TYPE, DataResource> resources;

    [SerializeField] private Vector2 sizeIcon = new(10.0f, 10.0f);
    [SerializeField] private float sizeText = 40.0f;

    [SerializeField] private float amtOffsetX = 1.6f;

    [SerializeField] private float amtShiftTextX = 1.6f;
    [SerializeField] private float amtShiftIconX = 2.4f;

    [SerializeField] private float marginX = 1.2f;
    [SerializeField] private float marginY = 0.8f;

    [SerializeField] private TMP_FontAsset font;

    private static float unitInPixels = 4.0f;

    private void Awake()
    {
        Resource.TYPE[] listTypes = (Resource.TYPE[])Enum.GetValues(typeof(Resource.TYPE));
        Array.Sort(listTypes, (a, b) => b - a);

        Vector2 posCurr = Vector2.zero;

        resources = new Dictionary<Resource.TYPE, DataResource>();
        foreach (Resource.TYPE type in listTypes)
        {
            DataResource data = new(type);
            data.oRoot.transform.SetParent(this.transform, false);
            data.oRoot.transform.localPosition = posCurr;

            data.oIcon.transform.localPosition = new(-amtShiftTextX - amtOffsetX, 0.0f, 0.0f);

            Vector2 sizeSprite = data.icon.sprite.bounds.size;
            data.oIcon.transform.localScale = new(
                sizeIcon.x / sizeSprite.x,
                sizeIcon.y / sizeSprite.y,
                1.0f
            );

            data.oText.transform.localPosition = new(-amtOffsetX, 0.0f, 0.0f);
            data.oText.transform.localScale = Vector3.one * 0.1f;

            data.text.font = font;
            data.text.fontSize = sizeText;
            data.text.horizontalAlignment = HorizontalAlignmentOptions.Right;
            data.text.verticalAlignment = VerticalAlignmentOptions.Middle;

            resources.Add(type, data);

            posCurr.x -= amtShiftTextX + amtShiftIconX * unitInPixels + sizeIcon.x;
        }
    }

    private void Update()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 1000.0f));
        Vector3 offset = new(marginX, marginY, 0.0f);

        transform.position = position - offset;
    }
}
