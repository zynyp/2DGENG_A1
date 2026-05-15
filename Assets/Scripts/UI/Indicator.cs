using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.CameraUI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
public class Indicator : MonoBehaviour
{
    public GameObject TargetResource
    {
        set
        {
            target = value.transform;
            resource = value.GetComponent<Resource>();

            Texture2D texture;
            switch (resource.Type)
            {
                case Resource.TYPE.IRON:
                {
                    texture = textureIron;
                    break;
                }

                case Resource.TYPE.GOLD:
                {
                    texture = textureGold;
                    break;
                }

                case Resource.TYPE.ULTRANIUM:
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

            Sprite sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            icon.sprite = sprite;
        }
    }

    private Transform target;
    private Resource resource;

    [SerializeField] private Texture2D textureIron;
    [SerializeField] private Texture2D textureGold;
    [SerializeField] private Texture2D textureUltranium;

    private Image icon;

    [SerializeField] private RectTransform pivotArrow;

    [SerializeField] private GameObject oArrow;
    private Image arrow;

    [SerializeField] private GameObject oText;
    private TMP_Text text;

    [SerializeField] private float margin = 1.2f;
    [SerializeField] private float marginBottom = 1.3f;

    [SerializeField] private float distToHide = 1.8f;

    [SerializeField] private float scaleUnit = 4.0f;

    private void Awake()
    {
        icon = GetComponent<Image>();

        arrow = oArrow.GetComponent<Image>();
        text = oText.GetComponent<TMP_Text>();

        icon.enabled = false;

        arrow.enabled = false;
        text.enabled = false;
    }

    private void Update()
    {
        Vector2 posScreen = Camera.main.WorldToScreenPoint(target.position);
        Vector2 posWorld = Camera.main.ScreenToWorldPoint(posScreen);

        Vector2 min = (Vector2)Camera.main.ScreenToWorldPoint(Vector2.zero) + new Vector2(margin, marginBottom);
        Vector2 max = (Vector2)Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)) - new Vector2(margin, margin);

        Vector2 posWorldClamped = VectorUtils.Clamp(posWorld, min, max);

        transform.position = posWorldClamped;

        bool doRendering = Vector2.Distance(posWorld, posWorldClamped) > distToHide;

        icon.enabled = doRendering;

        arrow.enabled = doRendering;
        text.enabled = doRendering;

        Vector2 diffToTarget = target.position - Camera.main.transform.position;

        float distToTarget = diffToTarget.magnitude;
        float angArrowRad = Mathf.Atan2(diffToTarget.y, diffToTarget.x);

        pivotArrow.transform.rotation = Quaternion.Euler(0.0f, 0.0f, angArrowRad * Mathf.Rad2Deg);
        text.text = $"{Math.Round(distToTarget * scaleUnit, 1)}m";
    }
}
