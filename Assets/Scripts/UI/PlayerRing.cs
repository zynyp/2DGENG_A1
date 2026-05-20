using System;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using TMPro;

[RequireComponent(typeof(RectTransform))]
public class BulletAmmo : MonoBehaviour
{
    private RectTransform element;
    private Canvas canvas;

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

    [SerializeField] private GameObject oPlayer;
    private Player player;

    [SerializeField] private float speedReduce = 20.0f;

    [SerializeField] private float distFade = 0.9f;
    [SerializeField] private float speedFade = 28.0f;

    private void Awake()
    {
        element = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        ringHealth = oRingHealth.GetComponent<Image>();
        ringAmmo = oRingAmmo.GetComponent<Image>();

        textHealth = oTextHealth.GetComponent<TMP_Text>();
        textAmmo = oTextAmmo.GetComponent<TMP_Text>();

        outline = oOutline.GetComponent<Image>();

        player = oPlayer.GetComponent<Player>();
    }

    private void LateUpdate()
    {
        Vector3 posWorld = player.transform.position;
        Vector3 posScreen = Camera.main.WorldToScreenPoint(posWorld);

        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        float distToPointer = Vector2.Distance(posPointerWorld, (Vector2)posWorld);

        ringHealth.fillAmount = Mathf.SmoothStep(ringHealth.fillAmount, (float)player.Health / (float)player.MaxHealth, speedReduce * Time.deltaTime);
        textHealth.text = $"health {Math.Round(((float)player.Health / (float)player.MaxHealth) * 100.0f)}%";

        ringAmmo.fillAmount = Mathf.SmoothStep(ringAmmo.fillAmount, (float)player.BulletCount / (float)player.MaxBullets, speedReduce * Time.deltaTime);
        textAmmo.text = $"ammo {player.BulletCount}/{player.MaxBullets}";

        Color colorHealth = ringHealth.color;
        colorHealth.a = Mathf.SmoothStep(colorHealth.a, distToPointer > distFade ? 0.04f : 0.6f, speedFade * Time.deltaTime);

        ringHealth.color = colorHealth;
        textHealth.color = colorHealth;

        Color colorAmmo = ringAmmo.color;
        colorAmmo.a = Mathf.SmoothStep(colorAmmo.a, distToPointer > distFade ? 0.04f : 0.6f, speedFade * Time.deltaTime);

        ringAmmo.color = colorAmmo;
        textAmmo.color = colorAmmo;

        outline.color = colorAmmo;

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, posScreen, canvas.worldCamera, out Vector2 posLocal);
        
        element.localPosition = posLocal;
    }
}
