using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Upgrades : MonoBehaviour
{
    [SerializeField] private Transform tHeal;
    [SerializeField] private Transform tAmmoCapacity;
    [SerializeField] private Transform tAmmoRate;

    private Button btnHeal;
    private Button btnAmmoCapacity;
    private Button btnAmmoRate;

    private EventTrigger triggerHeal;
    private EventTrigger triggerAmmoCapacity;
    private EventTrigger triggerAmmoRate;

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
        btnHeal = tHeal.GetComponent<Button>();
        btnAmmoCapacity = tAmmoCapacity.GetComponent<Button>();
        btnAmmoRate = tAmmoRate.GetComponent<Button>();
        
        triggerHeal = tHeal.GetComponent<EventTrigger>();
        triggerAmmoCapacity = tAmmoCapacity.GetComponent<EventTrigger>();
        triggerAmmoRate = tAmmoRate.GetComponent<EventTrigger>();

        offsetYTargetHeal = 0.0f;
        offsetYTargetAmmoCapacity = 0.0f;
        offsetYTargetAmmoRate = 0.0f;

        velRelHeal = Vector2.zero;
        velRelAmmoCapacity = Vector2.zero;
        velRelAmmoRate = Vector2.zero;

        posStartHeal = tHeal.localPosition;
        posStartAmmoCapacity = tAmmoCapacity.localPosition;
        posStartAmmoRate = tAmmoRate.localPosition;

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
        tHeal.localPosition = Vector2.SmoothDamp(tHeal.localPosition, posStartHeal + new Vector2(0.0f, offsetYTargetHeal), ref velRelHeal, speedOffset * Time.deltaTime);
        tAmmoCapacity.localPosition = Vector2.SmoothDamp(tAmmoCapacity.localPosition, posStartAmmoCapacity + new Vector2(0.0f, offsetYTargetAmmoCapacity), ref velRelAmmoCapacity, speedOffset * Time.deltaTime);
        tAmmoRate.localPosition = Vector2.SmoothDamp(tAmmoRate.localPosition, posStartAmmoRate + new Vector2(0.0f, offsetYTargetAmmoRate), ref velRelAmmoRate, speedOffset * Time.deltaTime);
    }
}
