using System;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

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

    private CanvasGroup groupHeal;
    private CanvasGroup groupAmmoCapacity;
    private CanvasGroup groupAmmoRate;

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

    private float velRelFadeHeal;
    private float velRelFadeAmmoCapacity;
    private float velRelFadeAmmoRate;

    [SerializeField] private float speedOffset = 12.0f;
    [SerializeField] private float speedFade = 6.0f;

    private InputMap inputMap;

    private void Awake()
    {
        player = tPlayer.GetComponent<Player>();
        spawner = tSpawner.GetComponent<ObjectSpawner>();

        btnHeal = tHeal.GetComponent<Button>();
        btnAmmoCapacity = tAmmoCapacity.GetComponent<Button>();
        btnAmmoRate = tAmmoRate.GetComponent<Button>();

        groupHeal = tHeal.GetComponent<CanvasGroup>();
        groupAmmoCapacity = tAmmoCapacity.GetComponent<CanvasGroup>();
        groupAmmoRate = tAmmoRate.GetComponent<CanvasGroup>();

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

        inputMap = new InputMap();

        UnityAction onHealClick = () =>
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (Counter.resources.TryGetValue(Resource.TYPE.ULTRANIUM, out Counter.DataResource data) && data.Count >= costHealCurr)
                {
                    data.Count -= costHealCurr;
                    Counter.resources[Resource.TYPE.ULTRANIUM] = data;
                }
                else return;
            }

            player.amtHealPerSecs += amtHealIncrease;
            costHealCurr += costHealIncrease;
        };

        btnHeal.onClick.AddListener(onHealClick);
        inputMap.Upgrades.Heal.started += (ctx) =>
        {
            if (btnHeal.interactable) offsetYTargetHeal = 4.0f;
        };

        inputMap.Upgrades.Heal.canceled += (ctx) =>
        {
            if (!btnHeal.interactable) return;
            
            offsetYTargetHeal = 0.0f;
            onHealClick();
        };

        EventTrigger.Entry entryEnterHeal = new();
        entryEnterHeal.eventID = EventTriggerType.PointerEnter;
        entryEnterHeal.callback.AddListener((data) =>
        {
            if (btnHeal.interactable) offsetYTargetHeal = 4.0f;
        });

        EventTrigger.Entry entryExitHeal = new();
        entryExitHeal.eventID = EventTriggerType.PointerExit;
        entryExitHeal.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tHeal)) offsetYTargetHeal = 0.0f;
        });

        triggerHeal.triggers.Add(entryEnterHeal);
        triggerHeal.triggers.Add(entryExitHeal);

        UnityAction onAmmoCapacityClick = () =>
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (Counter.resources.TryGetValue(Resource.TYPE.ULTRANIUM, out Counter.DataResource data) && data.Count >= costAmmoCapacityCurr)
                {
                    data.Count -= costAmmoCapacityCurr;
                    Counter.resources[Resource.TYPE.ULTRANIUM] = data;
                }
                else return;
            }

            player.MaxBullets += amtAmmoCapacityIncrease;
            player.BulletCount += amtAmmoCapacityIncrease;

            costAmmoCapacityCurr += costAmmoCapacityIncrease;
        };

        btnAmmoCapacity.onClick.AddListener(onAmmoCapacityClick);
        inputMap.Upgrades.AmmoCapacity.started += (ctx) =>
        {
            if (btnAmmoCapacity.interactable) offsetYTargetAmmoCapacity = 4.0f;
        };

        inputMap.Upgrades.AmmoCapacity.canceled += (ctx) =>
        {
            if (!btnAmmoCapacity.interactable) return;

            offsetYTargetAmmoCapacity = 0.0f;
            onAmmoCapacityClick();
        };

        EventTrigger.Entry entryEnterAmmoCapacity = new();
        entryEnterAmmoCapacity.eventID = EventTriggerType.PointerEnter;
        entryEnterAmmoCapacity.callback.AddListener((data) =>
        {
            if (btnAmmoCapacity.interactable) offsetYTargetAmmoCapacity = 4.0f;
        });

        EventTrigger.Entry entryExitAmmoCapacity = new();
        entryExitAmmoCapacity.eventID = EventTriggerType.PointerExit;
        entryExitAmmoCapacity.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tAmmoCapacity)) offsetYTargetAmmoCapacity = 0.0f;
        });

        triggerAmmoCapacity.triggers.Add(entryEnterAmmoCapacity);
        triggerAmmoCapacity.triggers.Add(entryExitAmmoCapacity);

        UnityAction onAmmoRateClick = () =>
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (Counter.resources.TryGetValue(Resource.TYPE.ULTRANIUM, out Counter.DataResource data) && data.Count >= costAmmoRateCurr)
                {
                    data.Count -= costAmmoRateCurr;
                    Counter.resources[Resource.TYPE.ULTRANIUM] = data;
                }
                else return;
            }

            spawner.ammoRateIntensity += amtAmmoRateIncrease;
            costAmmoRateCurr += costAmmoRateIncrease;
        };

        btnAmmoRate.onClick.AddListener(onAmmoRateClick);
        inputMap.Upgrades.AmmoRate.started += (ctx) =>
        {
            if (btnAmmoRate.interactable) offsetYTargetAmmoRate = 4.0f;
        };

        inputMap.Upgrades.AmmoRate.canceled += (ctx) =>
        {
            if (!btnAmmoRate.interactable) return;

            offsetYTargetAmmoRate = 0.0f;
            onAmmoRateClick();
        };

        EventTrigger.Entry entryEnterAmmoRate = new();
        entryEnterAmmoRate.eventID = EventTriggerType.PointerEnter;
        entryEnterAmmoRate.callback.AddListener((data) =>
        {
            if (btnAmmoRate.interactable) offsetYTargetAmmoRate = 4.0f;
        });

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

    private void OnEnable()
    {
        inputMap.Enable();
    }

    private void OnDisable()
    {
        inputMap.Disable();
    }

    private void Update()
    {
        if (Counter.resources.TryGetValue(Resource.TYPE.ULTRANIUM, out Counter.DataResource data))
        {
            btnHeal.interactable = (OverlayDebug.IsEnabled && OverlayDebug.NoCosts) || data.Count >= costHealCurr;
            btnAmmoCapacity.interactable = (OverlayDebug.IsEnabled && OverlayDebug.NoCosts) || data.Count >= costAmmoCapacityCurr;
            btnAmmoRate.interactable = (OverlayDebug.IsEnabled && OverlayDebug.NoCosts) || data.Count >= costAmmoRateCurr;
        }

        groupHeal.alpha = Mathf.SmoothDamp(groupHeal.alpha, btnHeal.interactable ? 0.9f : 0.4f, ref velRelFadeHeal, speedFade * Time.deltaTime);
        groupAmmoCapacity.alpha = Mathf.SmoothDamp(groupAmmoCapacity.alpha, btnAmmoCapacity.interactable ? 0.9f : 0.4f, ref velRelFadeAmmoCapacity, speedFade * Time.deltaTime);
        groupAmmoRate.alpha = Mathf.SmoothDamp(groupAmmoRate.alpha, btnAmmoRate.interactable ? 0.9f : 0.4f, ref velRelFadeAmmoRate, speedFade * Time.deltaTime);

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
