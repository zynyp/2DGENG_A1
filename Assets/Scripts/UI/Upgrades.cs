using System;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using TMPro;

public class Upgrades : MonoBehaviour
{
    [SerializeField] private Transform tPlayer;
    private Player player;

    [SerializeField] private Transform tSpawner;
    private ObjectSpawner spawner;

    [SerializeField] private Transform tHeal;
    [SerializeField] private Transform tAmmoCapacity;
    [SerializeField] private Transform tAmmoRate;

    [SerializeField] private Transform tQuantityHeal;
    [SerializeField] private Transform tQuantityAmmoCapacity;
    [SerializeField] private Transform tQuantityAmmoRate;

    [SerializeField] private Transform tCostHeal;
    [SerializeField] private Transform tCostAmmoCapacity;
    [SerializeField] private Transform tCostAmmoRate;

    private Button btnHeal;
    private Button btnAmmoCapacity;
    private Button btnAmmoRate;

    private TextMeshProUGUI quantityHeal;
    private TextMeshProUGUI quantityAmmoCapacity;
    private TextMeshProUGUI quantityAmmoRate;

    private TextMeshProUGUI costHeal;
    private TextMeshProUGUI costAmmoCapacity;
    private TextMeshProUGUI costAmmoRate;

    private EventTrigger triggerHeal;
    private EventTrigger triggerAmmoCapacity;
    private EventTrigger triggerAmmoRate;

    [SerializeField] private float amtHealIncrease = 0.4f;
    [SerializeField] private uint amtAmmoCapacityIncrease = 2;
    [SerializeField] private float amtAmmoRateIncrease = 0.2f;

    private uint costHealCurr;
    private uint costAmmoCapacityCurr;
    private uint costAmmoRateCurr;

    [SerializeField] private uint costHealStart = 20;
    [SerializeField] private uint costAmmoCapacityStart = 30;
    [SerializeField] private uint costAmmoRateStart = 24;

    [SerializeField] private uint costHealIncrease = 12;
    [SerializeField] private uint costAmmoCapacityIncrease = 20;
    [SerializeField] private uint costAmmoRateIncrease = 16;

    private float offsetYTargetHeal;
    private float offsetYTargetAmmoCapacity;
    private float offsetYTargetAmmoRate;

    private Vector2 velRelHeal;
    private Vector2 velRelAmmoCapacity;
    private Vector2 velRelAmmoRate;

    private Vector2 posStartHeal;
    private Vector2 posStartAmmoCapacity;
    private Vector2 posStartAmmoRate;

    [SerializeField] private float speedOffset = 36.0f;

    private void Awake()
    {
        player = tPlayer.GetComponent<Player>();
        spawner = tSpawner.GetComponent<ObjectSpawner>();

        btnHeal = tHeal.GetComponent<Button>();
        btnAmmoCapacity = tAmmoCapacity.GetComponent<Button>();
        btnAmmoRate = tAmmoRate.GetComponent<Button>();

        quantityHeal = tQuantityHeal.GetComponent<TextMeshProUGUI>();
        quantityAmmoCapacity = tQuantityAmmoCapacity.GetComponent<TextMeshProUGUI>();
        quantityAmmoRate = tQuantityAmmoRate.GetComponent<TextMeshProUGUI>();

        costHeal = tCostHeal.GetComponentInChildren<TextMeshProUGUI>();
        costAmmoCapacity = tCostAmmoCapacity.GetComponentInChildren<TextMeshProUGUI>();
        costAmmoRate = tCostAmmoRate.GetComponentInChildren<TextMeshProUGUI>();
        
        triggerHeal = tHeal.GetComponent<EventTrigger>();
        triggerAmmoCapacity = tAmmoCapacity.GetComponent<EventTrigger>();
        triggerAmmoRate = tAmmoRate.GetComponent<EventTrigger>();

        costHealCurr = costHealStart;
        costAmmoCapacityCurr = costAmmoCapacityStart;
        costAmmoRateCurr = costAmmoRateStart;

        offsetYTargetHeal = 0.0f;
        offsetYTargetAmmoCapacity = 0.0f;
        offsetYTargetAmmoRate = 0.0f;

        velRelHeal = Vector2.zero;
        velRelAmmoCapacity = Vector2.zero;
        velRelAmmoRate = Vector2.zero;

        posStartHeal = tHeal.localPosition;
        posStartAmmoCapacity = tAmmoCapacity.localPosition;
        posStartAmmoRate = tAmmoRate.localPosition;

        btnHeal.onClick.AddListener(() =>
        {
            player.amtHealPerSecs += amtHealIncrease;
            costHealCurr += costHealIncrease;
        });

        EventTrigger.Entry entryEnterHeal = new();
        entryEnterHeal.eventID = EventTriggerType.PointerEnter;
        entryEnterHeal.callback.AddListener((data) => offsetYTargetHeal = 4.0f);

        EventTrigger.Entry entryExitHeal = new();
        entryExitHeal.eventID = EventTriggerType.PointerExit;
        entryExitHeal.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tHeal)) offsetYTargetHeal = 0.0f;
        });

        triggerHeal.triggers.Add(entryEnterHeal);
        triggerHeal.triggers.Add(entryExitHeal);

        btnAmmoCapacity.onClick.AddListener(() =>
        {
            player.MaxBullets += amtAmmoCapacityIncrease;
            costAmmoCapacityCurr += costAmmoCapacityIncrease;
        });

        EventTrigger.Entry entryEnterAmmoCapacity = new();
        entryEnterAmmoCapacity.eventID = EventTriggerType.PointerEnter;
        entryEnterAmmoCapacity.callback.AddListener((data) => offsetYTargetAmmoCapacity = 4.0f);

        EventTrigger.Entry entryExitAmmoCapacity = new();
        entryExitAmmoCapacity.eventID = EventTriggerType.PointerExit;
        entryExitAmmoCapacity.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tAmmoCapacity)) offsetYTargetAmmoCapacity = 0.0f;
        });

        triggerAmmoCapacity.triggers.Add(entryEnterAmmoCapacity);
        triggerAmmoCapacity.triggers.Add(entryExitAmmoCapacity);

        btnAmmoRate.onClick.AddListener(() =>
        {
            spawner.ammoRateIntensity += amtAmmoRateIncrease;
            costAmmoRateCurr += costAmmoRateIncrease;
        });

        EventTrigger.Entry entryEnterAmmoRate = new();
        entryEnterAmmoRate.eventID = EventTriggerType.PointerEnter;
        entryEnterAmmoRate.callback.AddListener((data) => offsetYTargetAmmoRate = 4.0f);

        EventTrigger.Entry entryExitAmmoRate = new();
        entryExitAmmoRate.eventID = EventTriggerType.PointerExit;
        entryExitAmmoRate.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tAmmoRate)) offsetYTargetAmmoRate = 0.0f;
        });

        triggerAmmoRate.triggers.Add(entryEnterAmmoRate);
        triggerAmmoRate.triggers.Add(entryExitAmmoRate);
    }

    private void Update()
    {
        quantityHeal.text = $"{Math.Round(player.amtHealPerSecs / player.MaxHealth * 100.0f, 1)}%/s";
        quantityAmmoCapacity.text = $"{player.MaxBullets} bullets";
        quantityAmmoRate.text = $"x{Math.Round(spawner.ammoRateIntensity, 1)}";
        
        costHeal.text = costHealCurr.ToString();
        costAmmoCapacity.text = costAmmoCapacityCurr.ToString();
        costAmmoRate.text = costAmmoRateCurr.ToString();

        tHeal.localPosition = Vector2.SmoothDamp(tHeal.localPosition, posStartHeal + new Vector2(0.0f, offsetYTargetHeal), ref velRelHeal, speedOffset * Time.deltaTime);
        tAmmoCapacity.localPosition = Vector2.SmoothDamp(tAmmoCapacity.localPosition, posStartAmmoCapacity + new Vector2(0.0f, offsetYTargetAmmoCapacity), ref velRelAmmoCapacity, speedOffset * Time.deltaTime);
        tAmmoRate.localPosition = Vector2.SmoothDamp(tAmmoRate.localPosition, posStartAmmoRate + new Vector2(0.0f, offsetYTargetAmmoRate), ref velRelAmmoRate, speedOffset * Time.deltaTime);
    }
}
