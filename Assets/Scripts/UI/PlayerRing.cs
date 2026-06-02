using System;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using TMPro;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class PlayerRing : MonoBehaviour
{
    private RectTransform element;

    private Canvas canvas;
    private CanvasGroup group;

    [SerializeField] private GameObject oRingHealth;
    private Image ringHealth;

    [SerializeField] private GameObject oRingAmmo;
    private Image ringAmmo;

    [SerializeField] private GameObject oTextHealth;
    private TMP_Text textHealth;

    [SerializeField] private GameObject oTextAmmo;
    private TMP_Text textAmmo;

    [SerializeField] private GameObject oOutline;
    private Image outline;

    [SerializeField] private Transform indicators;

    [SerializeField] private GameObject oPlayer;
    private Player player;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 28.0f;

    private void Awake()
    {
        element = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();
        group = GetComponent<CanvasGroup>();

        ringHealth = oRingHealth.GetComponent<Image>();
        ringAmmo = oRingAmmo.GetComponent<Image>();

        textHealth = oTextHealth.GetComponent<TMP_Text>();
        textAmmo = oTextAmmo.GetComponent<TMP_Text>();

        outline = oOutline.GetComponent<Image>();

        player = oPlayer.GetComponent<Player>();
    }

    private void LateUpdate()
    {
        group.alpha = player.IsDead ? 0.0f : 1.0f;

        Vector3 posWorld = player.transform.position;
        Vector3 posScreen = Camera.main.WorldToScreenPoint(posWorld);

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);

        ringHealth.fillAmount = Mathf.SmoothStep(ringHealth.fillAmount, player.Health / player.MaxHealth, speedReduce * Time.deltaTime);
        textHealth.text = $"health {Math.Round(player.Health / player.MaxHealth * 100.0f)}%";

        ringAmmo.fillAmount = Mathf.SmoothStep(ringAmmo.fillAmount, (float)player.BulletCount / (float)player.MaxBullets, speedReduce * Time.deltaTime);
        textAmmo.text = $"ammo {player.BulletCount}/{player.MaxBullets}";

        float alphaTarget = distToPointer > distFade ? 0.04f : 0.6f;

        Color colorHealth = ringHealth.color;
        colorHealth.a = Mathf.SmoothStep(colorHealth.a, alphaTarget, speedFade * Time.deltaTime);

        ringHealth.color = colorHealth;
        textHealth.color = colorHealth;

        Color colorAmmo = ringAmmo.color;
        colorAmmo.a = Mathf.SmoothStep(colorAmmo.a, alphaTarget, speedFade * Time.deltaTime);

        ringAmmo.color = colorAmmo;
        textAmmo.color = colorAmmo;

        outline.color = colorAmmo;

        foreach (Transform child in indicators)
        {
            if (child.TryGetComponent<Indicator>(out Indicator i))
            {
                i.alphaIntensity = i.hasSetAlpha ? Mathf.SmoothStep(i.alphaIntensity, alphaTarget * 2.4f, speedFade * Time.deltaTime) : alphaTarget * 2.4f;
                i.hasSetAlpha = true;
            }
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, posScreen, canvas.worldCamera, out Vector2 posLocal);
        
        element.localPosition = posLocal;
    }
}
