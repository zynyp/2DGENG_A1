using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;

using TMPro;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
public class BulletAmmo : MonoBehaviour
{
    private RectTransform element;
    private Canvas canvas;

    private Image barRing;
    private Image outline;

    private TMP_Text text;

    private Player player;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 120.0f;
    [SerializeField] private float speedFade = 28.0f;

    private void Awake()
    {
        element = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        barRing = GetComponent<Image>();
        outline = GetComponentInChildren<Image>();

        text = GetComponentInChildren<TMP_Text>(); 
        
        player = GameObject.Find("Player").GetComponent<Player>();
    }

    private void LateUpdate()
    {
        Vector3 posScreen = Camera.main.WorldToScreenPoint(player.transform.position);
        Vector2 posPointerScreen = Mouse.current.position.ReadValue();

        text.text = $"ammo {player.BulletCount}/{player.MaxBullets}";

        barRing.fillAmount = Mathf.SmoothStep(barRing.fillAmount, (float)player.BulletCount / (float)player.MaxBullets, speedReduce * Time.deltaTime);

        Color color = barRing.material.color;
        color.a = Mathf.SmoothStep(color.a, Vector3.Distance(posPointerScreen, posScreen) > distFade ? 0.04f : 0.6f, speedFade * Time.deltaTime);

        barRing.material.color = color;
        outline.material.color = color;

        text.color = color;

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, posScreen, canvas.worldCamera, out Vector2 posLocal);
        element.localPosition = posLocal;
    }
}
