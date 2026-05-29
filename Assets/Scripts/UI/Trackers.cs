using System;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class Trackers : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [SerializeField] private Transform gResources;

    private Dictionary<Resource.TYPE, TextMeshProUGUI> texts;

    [SerializeField] private float textSize = 5.0f;
    [SerializeField] private TMP_FontAsset textFont;

    [SerializeField] private float textStepY = -5.6f;

    [SerializeField] private float unitInMeters = 4.0f;

    private void Awake()
    {
        texts = new();

        float textCurrY = 0.0f;

        Resource.TYPE[] types = (Resource.TYPE[])Enum.GetValues(typeof(Resource.TYPE));
        Array.Reverse(types);

        foreach (Resource.TYPE type in types)
        {
            GameObject obj = new(type.ToString());
            obj.transform.SetParent(transform);
            obj.transform.localPosition = new Vector2(0.0f, textCurrY);
            obj.transform.localScale = Vector2.one;

            TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
            text.font = textFont;
            text.fontSize = textSize;

            text.horizontalAlignment = HorizontalAlignmentOptions.Left;
            text.verticalAlignment = VerticalAlignmentOptions.Top;

            switch (type)
            {
                case Resource.TYPE.IRON:
                {
                    text.color = StoreColor.resourceIron;
                    break;
                }

                case Resource.TYPE.GOLD:
                {
                    text.color = StoreColor.resourceGold;
                    break;
                }

                case Resource.TYPE.ULTRANIUM:
                {
                    text.color = StoreColor.resourceUltranium;
                    break;
                }
            }

            texts.Add(type, text);
            obj.SetActive(true);

            textCurrY += textStepY;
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

        foreach (var pair in texts)
        {
            Resource.TYPE type = pair.Key;

            if (distances.TryGetValue(type, out float dist))
            {
                float angRad = anglesRad[type];
                string strDir = true switch
                {
                    // compare from largest due to conditions getting more lax the further down you go
                    bool _ when angRad > 15.0f * Mathf.PI / 8.0f => "E",
                    bool _ when angRad > 13.0f * Mathf.PI / 8.0f => "SE",
                    bool _ when angRad > 11.0f * Mathf.PI / 8.0f => "S",
                    bool _ when angRad > 9.0f * Mathf.PI / 8.0f => "SW",
                    bool _ when angRad > 7.0f * Mathf.PI / 8.0f => "W",
                    bool _ when angRad > 5.0f * Mathf.PI / 8.0f => "NW",
                    bool _ when angRad > 3.0f * Mathf.PI / 8.0f => "N",
                    bool _ when angRad > 1.0f * Mathf.PI / 8.0f => "NE",
                    _ => "E"
                };

                pair.Value.text = $"{strDir} {Math.Round(dist * unitInMeters, 1)}m  nearest {type.ToString().ToLower()}";
            }
            else pair.Value.text = $"XX ---.-m  nearest {type.ToString().ToLower()}";
        }
    }
}
