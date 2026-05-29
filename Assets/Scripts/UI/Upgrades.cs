using System;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using TMPro;

public class Upgrades : MonoBehaviour
{
    [SerializeField] private Transform tPlayer;
    private Player player;

    [SerializeField] private Transform tHeal;
    [SerializeField] private Transform tAmmoCapacity;
    [SerializeField] private Transform tHealthUpgrade;

    [SerializeField] private Transform tQuantityHeal;
    [SerializeField] private Transform tQuantityAmmoCapacity;
    [SerializeField] private Transform tQuantityHealthUpgrade;

    [SerializeField] private Transform tCostHeal;
    [SerializeField] private Transform tCostAmmoCapacity;
    [SerializeField] private Transform tCostHealthUpgrade;

    private Button btnHeal;
    private Button btnAmmoCapacity;
    private Button btnHealthUpgrade;

    private CanvasGroup groupHeal;
    private CanvasGroup groupAmmoCapacity;
    private CanvasGroup groupHealthUpgrade;

    private TextMeshProUGUI quantityHeal;
    private TextMeshProUGUI quantityAmmoCapacity;
    private TextMeshProUGUI quantityHealthUpgrade;

    private TextMeshProUGUI costHeal;
    private TextMeshProUGUI costAmmoCapacity;
    private TextMeshProUGUI costHealthUpgrade;

    private EventTrigger triggerHeal;
    private EventTrigger triggerAmmoCapacity;
    private EventTrigger triggerHealthUpgrade;

    [SerializeField] private float amtHealIncrease = 0.4f;
    [SerializeField] private uint amtAmmoCapacityIncrease = 2;
    [SerializeField] private float amtHealthUpgradeIncrease = 6.0f;

    private uint costHealCurr;
    private uint costAmmoCapacityCurr;
    private uint costHealthUpgradeCurr;

    [SerializeField] private uint costHealStart = 20;
    [SerializeField] private uint costAmmoCapacityStart = 30;
    [SerializeField] private uint costHealthUpgradeStart = 24;

    [SerializeField] private uint costHealIncrease = 12;
    [SerializeField] private uint costAmmoCapacityIncrease = 20;
    [SerializeField] private uint costHealthUpgradeIncrease = 16;

    private float offsetYTargetHeal;
    private float offsetYTargetAmmoCapacity;
    private float offsetYTargetHealthUpgrade;

    private Vector2 velRelHeal;
    private Vector2 velRelAmmoCapacity;
    private Vector2 velRelHealthUpgrade;

    private Vector2 posStartHeal;
    private Vector2 posStartAmmoCapacity;
    private Vector2 posStartHealthUpgrade;

    private float velRelFadeHeal;
    private float velRelFadeAmmoCapacity;
    private float velRelFadeHealthUpgrade;

    [SerializeField] private float speedOffset = 12.0f;
    [SerializeField] private float speedFade = 6.0f;

    private InputMap inputMap;

    private void Awake()
    {
        player = tPlayer.GetComponent<Player>();

        btnHeal = tHeal.GetComponent<Button>();
        btnAmmoCapacity = tAmmoCapacity.GetComponent<Button>();
        btnHealthUpgrade = tHealthUpgrade.GetComponent<Button>();

        groupHeal = tHeal.GetComponent<CanvasGroup>();
        groupAmmoCapacity = tAmmoCapacity.GetComponent<CanvasGroup>();
        groupHealthUpgrade = tHealthUpgrade.GetComponent<CanvasGroup>();

        quantityHeal = tQuantityHeal.GetComponent<TextMeshProUGUI>();
        quantityAmmoCapacity = tQuantityAmmoCapacity.GetComponent<TextMeshProUGUI>();
        quantityHealthUpgrade = tQuantityHealthUpgrade.GetComponent<TextMeshProUGUI>();

        costHeal = tCostHeal.GetComponentInChildren<TextMeshProUGUI>();
        costAmmoCapacity = tCostAmmoCapacity.GetComponentInChildren<TextMeshProUGUI>();
        costHealthUpgrade = tCostHealthUpgrade.GetComponentInChildren<TextMeshProUGUI>();
        
        triggerHeal = tHeal.GetComponent<EventTrigger>();
        triggerAmmoCapacity = tAmmoCapacity.GetComponent<EventTrigger>();
        triggerHealthUpgrade = tHealthUpgrade.GetComponent<EventTrigger>();

        costHealCurr = costHealStart;
        costAmmoCapacityCurr = costAmmoCapacityStart;
        costHealthUpgradeCurr = costHealthUpgradeStart;

        offsetYTargetHeal = 0.0f;
        offsetYTargetAmmoCapacity = 0.0f;
        offsetYTargetHealthUpgrade = 0.0f;

        velRelHeal = Vector2.zero;
        velRelAmmoCapacity = Vector2.zero;
        velRelHealthUpgrade = Vector2.zero;

        posStartHeal = tHeal.localPosition;
        posStartAmmoCapacity = tAmmoCapacity.localPosition;
        posStartHealthUpgrade = tHealthUpgrade.localPosition;

        inputMap = new InputMap();

        void onHealClick()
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
        }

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

        void onAmmoCapacityClick()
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
        }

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

        void onHealthUpgradeClick()
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (Counter.resources.TryGetValue(Resource.TYPE.ULTRANIUM, out Counter.DataResource data) && data.Count >= costHealthUpgradeCurr)
                {
                    data.Count -= costHealthUpgradeCurr;
                    Counter.resources[Resource.TYPE.ULTRANIUM] = data;
                }
                else return;
            }

            player.MaxHealth += amtHealthUpgradeIncrease;
            player.Health += amtHealthUpgradeIncrease;

            costHealthUpgradeCurr += costHealthUpgradeIncrease;
        }

        btnHealthUpgrade.onClick.AddListener(onHealthUpgradeClick);
        inputMap.Upgrades.HealthUpgrade.started += (ctx) =>
        {
            if (btnHealthUpgrade.interactable) offsetYTargetHealthUpgrade = 4.0f;
        };

        inputMap.Upgrades.HealthUpgrade.canceled += (ctx) =>
        {
            if (!btnHealthUpgrade.interactable) return;

            offsetYTargetHealthUpgrade = 0.0f;
            onHealthUpgradeClick();
        };

        EventTrigger.Entry entryEnterHealthUpgrade = new();
        entryEnterHealthUpgrade.eventID = EventTriggerType.PointerEnter;
        entryEnterHealthUpgrade.callback.AddListener((data) =>
        {
            if (btnHealthUpgrade.interactable) offsetYTargetHealthUpgrade = 4.0f;
        });

        EventTrigger.Entry entryExitHealthUpgrade = new();
        entryExitHealthUpgrade.eventID = EventTriggerType.PointerExit;
        entryExitHealthUpgrade.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tHealthUpgrade)) offsetYTargetHealthUpgrade = 0.0f;
        });

        triggerHealthUpgrade.triggers.Add(entryEnterHealthUpgrade);
        triggerHealthUpgrade.triggers.Add(entryExitHealthUpgrade);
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
            bool isInDebugMode = OverlayDebug.IsEnabled && OverlayDebug.NoCosts;

            btnHeal.interactable = isInDebugMode || data.Count >= costHealCurr;
            btnAmmoCapacity.interactable = isInDebugMode || data.Count >= costAmmoCapacityCurr;
            btnHealthUpgrade.interactable = isInDebugMode || data.Count >= costHealthUpgradeCurr;
        }

        groupHeal.alpha = Mathf.SmoothDamp(groupHeal.alpha, btnHeal.interactable ? 0.9f : 0.4f, ref velRelFadeHeal, speedFade * Time.deltaTime);
        groupAmmoCapacity.alpha = Mathf.SmoothDamp(groupAmmoCapacity.alpha, btnAmmoCapacity.interactable ? 0.9f : 0.4f, ref velRelFadeAmmoCapacity, speedFade * Time.deltaTime);
        groupHealthUpgrade.alpha = Mathf.SmoothDamp(groupHealthUpgrade.alpha, btnHealthUpgrade.interactable ? 0.9f : 0.4f, ref velRelFadeHealthUpgrade, speedFade * Time.deltaTime);

        quantityHeal.text = $"{Math.Round(player.amtHealPerSecs / player.MaxHealth * 100.0f, 1)}%/s";
        quantityAmmoCapacity.text = $"{player.MaxBullets} bullets";
        quantityHealthUpgrade.text = $"{player.MaxHealth} pts";
        
        costHeal.text = costHealCurr.ToString();
        costAmmoCapacity.text = costAmmoCapacityCurr.ToString();
        costHealthUpgrade.text = costHealthUpgradeCurr.ToString();

        tHeal.localPosition = Vector2.SmoothDamp(tHeal.localPosition, posStartHeal + new Vector2(0.0f, offsetYTargetHeal), ref velRelHeal, speedOffset * Time.deltaTime);
        tAmmoCapacity.localPosition = Vector2.SmoothDamp(tAmmoCapacity.localPosition, posStartAmmoCapacity + new Vector2(0.0f, offsetYTargetAmmoCapacity), ref velRelAmmoCapacity, speedOffset * Time.deltaTime);
        tHealthUpgrade.localPosition = Vector2.SmoothDamp(tHealthUpgrade.localPosition, posStartHealthUpgrade + new Vector2(0.0f, offsetYTargetHealthUpgrade), ref velRelHealthUpgrade, speedOffset * Time.deltaTime);
    }
}
