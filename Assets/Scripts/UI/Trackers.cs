using System;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class Trackers : MonoBehaviour
{
    [SerializeField] private Transform tPlayer;
    [SerializeField] private Transform gResources;

    private Dictionary<Resource.TYPE, TMP_Text> texts;

    [SerializeField] private float unitInMeters = 4.0f;

    private void Awake()
    {
        texts = new();
        foreach (Resource.TYPE type in Enum.GetValues(typeof(Resource.TYPE))) texts.Add(type, transform.Find(Enum.GetName(typeof(Resource.TYPE), type)).GetComponent<TMP_Text>());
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

                Vector2 diffToChild = child.transform.position - tPlayer.position;
                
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

                pair.Value.text = $"{strDir} {Math.Round(dist * unitInMeters, 1)}m {type.ToString()[0]}";
            }
            else pair.Value.text = $"XX ---.-m {type.ToString()[0]}";
        }
    }
}
