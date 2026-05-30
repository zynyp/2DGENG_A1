using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;

public class Trackers : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [SerializeField] private Transform gResources;

    private Dictionary<Resource.TYPE, ValueTuple<Image, TextMeshProUGUI>> arrowsAndTexts;

    [SerializeField] private Texture2D textureNone;
    [SerializeField] private Texture2D textureArrow;

    [SerializeField] private float textSize = 5.0f;
    [SerializeField] private TMP_FontAsset textFont;

    [SerializeField] private float arrowSize = 10.8f;

    [SerializeField] private float textOffsetX = 14.4f;

    [SerializeField] private float textStepX = -4.8f;
    [SerializeField] private float textStepY = 9.6f;

    [SerializeField] private float unitInMeters = 4.0f;

    private void Awake()
    {
        arrowsAndTexts = new();

        Vector2 textPosCurr = Vector2.zero;

        Resource.TYPE[] types = (Resource.TYPE[])Enum.GetValues(typeof(Resource.TYPE));
        Array.Reverse(types);

        foreach (Resource.TYPE type in types)
        {
            GameObject obj = new(type.ToString());
            obj.transform.SetParent(transform);
            obj.transform.localPosition = textPosCurr;
            obj.transform.localScale = Vector2.one;

            Color color = type switch
            {
                Resource.TYPE.IRON => StoreColor.resourceIron,
                Resource.TYPE.GOLD => StoreColor.resourceGold,
                Resource.TYPE.ULTRANIUM => StoreColor.resourceUltranium,

                _ => Color.white
            };

            GameObject oText = new("Text");
            oText.transform.SetParent(obj.transform);
            oText.transform.localPosition = new Vector2(textOffsetX, 0.0f);
            oText.transform.localScale = Vector2.one;

            TextMeshProUGUI text = oText.AddComponent<TextMeshProUGUI>();

            text.font = textFont;
            text.fontSize = textSize;

            text.horizontalAlignment = HorizontalAlignmentOptions.Left;
            text.verticalAlignment = VerticalAlignmentOptions.Top;

            text.color = color;

            GameObject oArrow = new("Arrow");
            oArrow.transform.SetParent(obj.transform);
            oArrow.transform.localPosition = text.rectTransform.sizeDelta * new Vector2(-1.0f, 1.0f) / 2.0f + new Vector2(textOffsetX, (-arrowSize - textSize) / 2.0f) / 2.0f;
            oArrow.transform.localScale = Vector2.one;

            Image arrow = oArrow.AddComponent<Image>();
            arrow.rectTransform.sizeDelta = new(arrowSize, arrowSize);

            Sprite sprite = Sprite.Create(textureNone, new Rect(0.0f, 0.0f, textureNone.width, textureNone.height), new Vector2(0.5f, 0.5f));
            arrow.sprite = sprite;
            arrow.color = color;

            arrowsAndTexts.Add(type, (arrow, text));
            obj.SetActive(true);

            textPosCurr.x += textStepX;
            textPosCurr.y += textStepY;
        }
    }

    private void Update()
    {
        Dictionary<Resource.TYPE, float> distances = new();
        Dictionary<Resource.TYPE, float> anglesRad = new();

        foreach (Transform child in gResources) 
        {
            if (child.TryGetComponent<Resource>(out Resource r))
            {
                Resource.TYPE type = r.Type;

                Vector2 diffToChild = child.transform.position - origin.position;
                
                float distToChild = diffToChild.magnitude;

                float angToChildRad = Mathf.Atan2(diffToChild.y, diffToChild.x);
                if (angToChildRad < 0.0f) angToChildRad += Mathf.PI * 2.0f; // if computed angle is negative, make it positive for easy comparison

                if (distances.TryGetValue(type, out float dist))
                {
                    if (dist > distToChild)
                    {
                        distances[type] = distToChild;
                        anglesRad[type] = angToChildRad;
                    }
                }
                else
                {
                    distances.Add(r.Type, distToChild);
                    anglesRad.Add(r.Type, angToChildRad);
                }
            }
        }

        foreach (var pair in arrowsAndTexts)
        {
            Resource.TYPE type = pair.Key;

            if (distances.TryGetValue(type, out float dist))
            {
                float angRad = anglesRad[type];

                pair.Value.Item1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, angRad * Mathf.Rad2Deg);
                
                Sprite sprite = Sprite.Create(textureArrow, new Rect(0.0f, 0.0f, textureArrow.width, textureArrow.height), new Vector2(0.5f, 0.5f));
                pair.Value.Item1.sprite = sprite;

                pair.Value.Item2.text = $"{Math.Round(dist * unitInMeters, 1)}m  {type.ToString().ToLower()}";
            }
            else
            {
                Sprite sprite = Sprite.Create(textureNone, new Rect(0.0f, 0.0f, textureNone.width, textureNone.height), new Vector2(0.5f, 0.5f));
                pair.Value.Item1.sprite = sprite;

                pair.Value.Item2.text = $"---.-m  {type.ToString().ToLower()}";
            }
        }
    }
}

