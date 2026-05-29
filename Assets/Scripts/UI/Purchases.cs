using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using TMPro;

public class Purchases : MonoBehaviour
{
    [SerializeField] private Transform tPlayer;
    private Player player;

    [SerializeField] private GameObject oBomb;
    [SerializeField] private GameObject oFactory;

    [SerializeField] private Transform gAllies;

    [SerializeField] private LayerMask lBombTargets;
    [SerializeField] private LayerMask lBombDamagables;

    [SerializeField] private LayerMask lFactoryTargets;

    [SerializeField] private Transform tBomb;
    [SerializeField] private Transform tFactory;

    [SerializeField] private Transform tCostBomb;

    [SerializeField] private Transform tCostIronFactory;
    [SerializeField] private Transform tCostGoldFactory;

    private Button btnBomb;
    private Button btnFactory;

    private CanvasGroup groupBomb;
    private CanvasGroup groupFactory;

    private TextMeshProUGUI costBomb;

    private TextMeshProUGUI costIronFactory;
    private TextMeshProUGUI costGoldFactory;

    private EventTrigger triggerBomb;
    private EventTrigger triggerFactory;

    [SerializeField] private uint amtCostBomb = 20;

    [SerializeField] private uint amtCostIronFactory = 30;
    [SerializeField] private uint amtCostGoldFactory = 30;

    private float offsetYTargetBomb;
    private float offsetYTargetFactory;

    private Vector2 velRelBomb;
    private Vector2 velRelFactory;

    private Vector2 posStartBomb;
    private Vector2 posStartFactory;

    private float velRelFadeBomb;
    private float velRelFadeFactory;

    [SerializeField] private float speedOffset = 12.0f;
    [SerializeField] private float speedFade = 6.0f;

    private InputMap inputMap;

    private void Awake()
    {
        player = tPlayer.GetComponent<Player>();

        btnBomb = tBomb.GetComponent<Button>();
        btnFactory = tFactory.GetComponent<Button>();

        groupBomb = tBomb.GetComponent<CanvasGroup>();
        groupFactory = tFactory.GetComponent<CanvasGroup>();

        costBomb = tCostBomb.GetComponentInChildren<TextMeshProUGUI>();
        costIronFactory = tCostIronFactory.GetComponentInChildren<TextMeshProUGUI>();
        costGoldFactory = tCostGoldFactory.GetComponentInChildren<TextMeshProUGUI>();

        triggerBomb = tBomb.GetComponent<EventTrigger>();
        triggerFactory = tFactory.GetComponent<EventTrigger>();

        offsetYTargetBomb = 0.0f;
        offsetYTargetFactory = 0.0f;

        velRelBomb = Vector2.zero;
        velRelFactory = Vector2.zero;

        posStartBomb = tBomb.localPosition;
        posStartFactory = tFactory.localPosition;

        inputMap = new InputMap();

        void onBombClick()
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (Counter.resources.TryGetValue(Resource.TYPE.IRON, out Counter.DataResource data) && data.Count >= amtCostBomb)
                {
                    data.Count -= amtCostBomb;
                    Counter.resources[Resource.TYPE.IRON] = data;
                }
                else return;
            }

            GameObject bomb = Instantiate(oBomb, gAllies);
            bomb.transform.SetPositionAndRotation(
                player.transform.position,
                Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f))
            );

            if (bomb.TryGetComponent<Bomb>(out Bomb b))
            {
                b.team = Team.PLAYER;

                b.lTargets = lBombTargets;
                b.lDamagables = lBombDamagables;

                b.showRingRange = true;
            }

            bomb.SetActive(true);
        }

        btnBomb.onClick.AddListener(onBombClick);
        inputMap.Purchases.Bomb.started += (ctx) =>
        {
            if (btnBomb.interactable) offsetYTargetBomb = 4.0f;
        };

        inputMap.Purchases.Bomb.canceled += (ctx) =>
        {
            if (!btnBomb.interactable) return;

            offsetYTargetBomb = 0.0f;
            onBombClick();
        };

        EventTrigger.Entry entryEnterBomb = new();
        entryEnterBomb.eventID = EventTriggerType.PointerEnter;
        entryEnterBomb.callback.AddListener((data) =>
        {
            if (btnBomb.interactable) offsetYTargetBomb = 4.0f;
        });

        EventTrigger.Entry entryExitBomb = new();
        entryExitBomb.eventID = EventTriggerType.PointerExit;
        entryExitBomb.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tBomb)) offsetYTargetBomb = 0.0f;
        });

        triggerBomb.triggers.Add(entryEnterBomb);
        triggerBomb.triggers.Add(entryExitBomb);

        void onFactoryClick()
        {
            if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
            {
                if (
                    Counter.resources.TryGetValue(Resource.TYPE.IRON, out Counter.DataResource dataIron) && dataIron.Count >= amtCostIronFactory &&
                    Counter.resources.TryGetValue(Resource.TYPE.GOLD, out Counter.DataResource dataGold) && dataIron.Count >= amtCostGoldFactory
                )
                {
                    dataIron.Count -= amtCostIronFactory;
                    dataGold.Count -= amtCostGoldFactory;

                    Counter.resources[Resource.TYPE.IRON] = dataIron;
                    Counter.resources[Resource.TYPE.GOLD] = dataGold;
                }
                else return;
            }

            GameObject factory = Instantiate(oFactory, gAllies);
            factory.transform.SetPositionAndRotation(
                player.transform.position,
                Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f))
            );

            if (factory.TryGetComponent<FactoryHomer>(out FactoryHomer f))
            {
                f.team = Team.PLAYER;

                f.gHomers = gAllies;
                f.lTargets = lFactoryTargets;
            }

            factory.SetActive(true);
        }

        btnFactory.onClick.AddListener(onFactoryClick);
        inputMap.Purchases.Factory.started += (ctx) =>
        {
            if (btnFactory.interactable) offsetYTargetFactory = 4.0f;
        };

        inputMap.Purchases.Factory.canceled += (ctx) =>
        {
            if (!btnFactory.interactable) return;

            offsetYTargetFactory = 0.0f;
            onFactoryClick();
        };

        EventTrigger.Entry entryEnterFactory = new();
        entryEnterFactory.eventID = EventTriggerType.PointerEnter;
        entryEnterFactory.callback.AddListener((data) =>
        {
            if (btnFactory.interactable) offsetYTargetFactory = 4.0f;
        });

        EventTrigger.Entry entryExitFactory = new();
        entryExitFactory.eventID = EventTriggerType.PointerExit;
        entryExitFactory.callback.AddListener((data) =>
        {
            GameObject obj = ((PointerEventData)data).pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(tFactory)) offsetYTargetFactory = 0.0f;
        });

        triggerFactory.triggers.Add(entryEnterFactory);
        triggerFactory.triggers.Add(entryExitFactory);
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
        if (
            Counter.resources.TryGetValue(Resource.TYPE.IRON, out Counter.DataResource dataIron) &&
            Counter.resources.TryGetValue(Resource.TYPE.GOLD, out Counter.DataResource dataGold)
        )
        {
            bool isInDebugMode = OverlayDebug.IsEnabled && OverlayDebug.NoCosts;

            btnBomb.interactable = isInDebugMode || dataIron.Count >= amtCostBomb;

            btnFactory.interactable = isInDebugMode || dataIron.Count >= amtCostIronFactory;
            btnFactory.interactable = isInDebugMode || dataGold.Count >= amtCostGoldFactory;
        }

        groupBomb.alpha = Mathf.SmoothDamp(groupBomb.alpha, btnBomb.interactable ? 0.9f : 0.4f, ref velRelFadeBomb, speedFade * Time.deltaTime);
        groupFactory.alpha = Mathf.SmoothDamp(groupFactory.alpha, btnFactory.interactable ? 0.9f : 0.4f, ref velRelFadeFactory, speedFade * Time.deltaTime);

        costBomb.text = amtCostBomb.ToString();

        costIronFactory.text = amtCostIronFactory.ToString();
        costGoldFactory.text = amtCostGoldFactory.ToString();

        tBomb.localPosition = Vector2.SmoothDamp(tBomb.localPosition, posStartBomb + new Vector2(0.0f, offsetYTargetBomb), ref velRelBomb, speedOffset * Time.deltaTime);
        tFactory.localPosition = Vector2.SmoothDamp(tFactory.localPosition, posStartFactory + new Vector2(0.0f, offsetYTargetFactory), ref velRelFactory, speedOffset * Time.deltaTime);
    }
}
