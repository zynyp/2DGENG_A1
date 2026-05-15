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

    [SerializeField] private GameObject oOutline;
    private Image outline;

    private TMP_Text text;

    [SerializeField] private GameObject oPlayer;
    private Player player;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 28.0f;

    private void Awake()
    {
        element = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        barRing = GetComponent<Image>();
        outline = oOutline.GetComponent<Image>();

        text = GetComponentInChildren<TMP_Text>();

        player = oPlayer.GetComponent<Player>();
    }

    private void LateUpdate()
    {
        Vector3 posWorld = player.transform.position;
        Vector3 posScreen = Camera.main.WorldToScreenPoint(posWorld);

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);

        text.text = $"ammo {player.BulletCount}/{player.MaxBullets}";

        barRing.fillAmount = Mathf.SmoothStep(barRing.fillAmount, (float)player.BulletCount / (float)player.MaxBullets, speedReduce * Time.deltaTime);

        Color color = barRing.color;
        color.a = Mathf.SmoothStep(color.a, distToPointer > distFade ? 0.04f : 0.6f, speedFade * Time.deltaTime);

        barRing.color = color;
        outline.color = color;

        text.color = color;

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, posScreen, canvas.worldCamera, out Vector2 posLocal);
        
        element.localPosition = posLocal;
    }
}
