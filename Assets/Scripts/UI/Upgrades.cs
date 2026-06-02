using System;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

using TMPro;

using Random = UnityEngine.Random;

public class Upgrades : MonoBehaviour
{
    [Serializable]
    private class Serializables
    {
        [SerializeField] protected internal Transform tRoot;

        [SerializeField] protected internal Transform tCost;
        [SerializeField] protected internal Transform tTextQuantity;

        [SerializeField] protected internal uint costStart;
        [SerializeField] protected internal uint costIncrease;

        [SerializeField] protected internal Resource.TYPE typeResource;
    }

    [Serializable]
    private class SerializablesDouble : Serializables
    {
        [SerializeField] protected internal Transform tCost2;

        [SerializeField] protected internal uint cost2Start;
        [SerializeField] protected internal uint cost2Increase;

        [SerializeField] protected internal Resource.TYPE typeResource2;
    }

    [Serializable]
    private class ExtendedButton<T> where T : Serializables
    {
        internal virtual void Setup(Upgrades upgrades, InputAction inputAction, Action cbClick, Func<string> toReadableQuantity)
        {
            this.u = upgrades;
            this.toReadableQuantity = toReadableQuantity;

            group = s.tRoot.GetComponent<CanvasGroup>();
            btn = s.tRoot.GetComponent<Button>();

            Image iconResource = s.tCost.GetComponentInChildren<Image>();

            Texture2D texture = s.typeResource switch
            {
                Resource.TYPE.IRON => StoreTexture.resourceIconIron,
                Resource.TYPE.GOLD => StoreTexture.resourceIconGold,
                Resource.TYPE.ULTRANIUM => StoreTexture.resourceIconUltranium,

                _ => StoreTexture.missing
            };

            Sprite sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            iconResource.sprite = sprite;

            textQuantity = s.tTextQuantity.GetComponent<TextMeshProUGUI>();
            textCost = s.tCost.GetComponentInChildren<TextMeshProUGUI>();

            EventTrigger trigger = s.tRoot.GetComponent<EventTrigger>();

            costCurr = s.costStart;

            posStart = s.tRoot.localPosition;
            offsetYTarget = 0.0f;

            void onClick()
            {
                if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
                {
                    if (Counter.resources.TryGetValue(s.typeResource, out Counter.DataResource data) && data.Count >= costCurr)
                    {
                        data.Count -= costCurr;
                        Counter.resources[s.typeResource] = data;
                    }
                    else return;
                }

                costCurr += s.costIncrease;

                SoundContainer.Play(u.clipButtonClick, u.tPlayer.position, SoundContainer.MixerGroup.BACKGROUND, 0.4f, 0.0f, false);
                cbClick();
            }

            btn.onClick.AddListener(onClick);

            inputAction.started += (ctx) =>
            {
                if (btn.interactable) offsetYTarget = 4.0f;
            };

            inputAction.canceled += (ctx) =>
            {
                if (!btn.interactable) return;

                offsetYTarget = 0.0f;
                onClick();
            };

            EventTrigger.Entry entryEnter = new();
            entryEnter.eventID = EventTriggerType.PointerEnter;
            entryEnter.callback.AddListener((data) =>
            {
                if (btn.interactable) offsetYTarget = 4.0f;
            });

            EventTrigger.Entry entryExit = new();
            entryExit.eventID = EventTriggerType.PointerExit;
            entryExit.callback.AddListener((data) =>
            {
                if (data is not PointerEventData dataPointer) return;

                GameObject obj = dataPointer.pointerCurrentRaycast.gameObject;
                if (obj == null || !obj.transform.IsChildOf(s.tRoot)) offsetYTarget = 0.0f;
            });

            trigger.triggers.Add(entryEnter);
            trigger.triggers.Add(entryExit);
        }

        internal virtual void Update()
        {
            if (Counter.resources.TryGetValue(s.typeResource, out Counter.DataResource data)) btn.interactable = OverlayDebug.IsEnabled && OverlayDebug.NoCosts || data.Count >= costCurr;

            group.alpha = Mathf.SmoothDamp(group.alpha, btn.interactable ? u.alphaInteractable : u.alphaDisabled, ref dampVelFade, u.speedFade * Time.deltaTime);

            textQuantity.text = toReadableQuantity();
            textCost.text = costCurr.ToString();

            s.tRoot.localPosition = Vector2.SmoothDamp(s.tRoot.localPosition, posStart + new Vector2(0.0f, offsetYTarget), ref dampVelPos, u.speedOffset * Time.deltaTime);
        }

        [SerializeField] protected T s;

        protected CanvasGroup group;
        protected Button btn;

        protected TextMeshProUGUI textQuantity;
        protected TextMeshProUGUI textCost;
         
        protected uint costCurr;
         
        protected Vector2 posStart;
        protected float offsetYTarget;

        protected Vector2 dampVelPos;

        protected float dampVelFade;

        protected Upgrades u;
        protected Func<string> toReadableQuantity;
    }

    [Serializable]
    private class ExtendedButtonDouble : ExtendedButton<SerializablesDouble>
    {
        protected TextMeshProUGUI textCost2;
        protected uint cost2Curr;

        internal override void Setup(Upgrades upgrades, InputAction inputAction, Action cbClick, Func<string> toReadableQuantity)
        {
            void cbClickDouble()
            {
                if (!OverlayDebug.IsEnabled || !OverlayDebug.NoCosts)
                {
                    if (Counter.resources.TryGetValue(s.typeResource2, out Counter.DataResource data) && data.Count >= cost2Curr)
                    {
                        data.Count -= cost2Curr;
                        Counter.resources[s.typeResource2] = data;
                    }
                    else return;
                }

                cost2Curr += s.cost2Increase;
                cbClick();
            }

            base.Setup(upgrades, inputAction, cbClickDouble, toReadableQuantity);

            textCost2 = s.tCost2.GetComponentInChildren<TextMeshProUGUI>();
            cost2Curr = s.cost2Start;
        }

        internal override void Update()
        {
            if (
                Counter.resources.TryGetValue(s.typeResource , out Counter.DataResource data ) &&
                Counter.resources.TryGetValue(s.typeResource2, out Counter.DataResource data2)
            ) btn.interactable = 
                OverlayDebug.IsEnabled && OverlayDebug.NoCosts ||
                
                data.Count >= costCurr &&
                data2.Count >= cost2Curr;
            
            group.alpha = Mathf.SmoothDamp(group.alpha, btn.interactable ? u.alphaInteractable : u.alphaDisabled, ref dampVelFade, u.speedFade * Time.deltaTime);

            textQuantity.text = toReadableQuantity();

            textCost.text = costCurr.ToString();
            textCost2.text = cost2Curr.ToString();

            s.tRoot.localPosition = Vector2.SmoothDamp(s.tRoot.localPosition, posStart + new Vector2(0.0f, offsetYTarget), ref dampVelPos, u.speedOffset * Time.deltaTime);
        }
    }

    [SerializeField] private Transform tPlayer;
    private Player player;

    [SerializeField] private GameObject oBomb;
    [SerializeField] private GameObject oFactory;

    [SerializeField] private Transform gAllies;

    [SerializeField] private LayerMask lBombTargets;
    [SerializeField] private LayerMask lBombDamagables;

    [SerializeField] private LayerMask lFactoryTargets;

    [SerializeField] private LayerMask lPlayer;

    [SerializeField] private ExtendedButton<Serializables> btnHeal;
    [SerializeField] private ExtendedButton<Serializables> btnAmmoCapacity;
    [SerializeField] private ExtendedButton<Serializables> btnHealthUpgrade;
                                           
    [SerializeField] private ExtendedButton<Serializables> btnBombPower;
    [SerializeField] private ExtendedButton<Serializables> btnBombCountdown;
    [SerializeField] private ExtendedButton<Serializables> btnFactoryProduction;
                                           
    [SerializeField] private ExtendedButton<Serializables> btnBomb;
    [SerializeField] private ExtendedButtonDouble btnFactory;

    [SerializeField] private float amtHealIncrease = 0.4f;
    [SerializeField] private uint amtAmmoCapacityIncrease = 2;
    [SerializeField] private float amtHealthUpgradeIncrease = 6.0f;

    private float magBombDamage;

    [SerializeField] private float magBombDamageStart = 1.0f;
    [SerializeField] private float magBombDamageIncrease = 0.12f;

    private float countdownBombSecs;
    [SerializeField] private float countdownBombStartSecs = 2.4f;
    [SerializeField] private float countdownBombFactor = 0.88f;

    private float distBombRange;

    [SerializeField] private float distBombRangeStart = 5.4f;
    [SerializeField] private float distBombRangeFactor = 1.16f;

    private float factoryHealth;

    [SerializeField] private float factoryHealthStart = 12.0f;
    [SerializeField] private float factoryHealthIncrease = 1.0f;

    private float homerSpeed;

    [SerializeField] private float homerSpeedStart = 4.0f;
    [SerializeField] private float homerSpeedIncrease = 0.3f;

    private uint nHomersFactory;

    [SerializeField] private uint nHomersFactoryStart = 2;
    [SerializeField] private uint nHomersFactoryIncrease = 1;

    private float factoryProductionSecs;

    [SerializeField] private float factoryProductionStartSecs = 30.0f;
    [SerializeField] private float factoryProductionFactor = 0.9f;

    private uint nFactoryUpgrades;
    [SerializeField] private uint nUpgradesHomerIncrease = 3;

    [SerializeField] private float speedOffset = 12.0f;
    [SerializeField] private float speedFade = 6.0f;

    [SerializeField] private float alphaInteractable = 0.9f;
    [SerializeField] private float alphaDisabled = 0.4f;

    [SerializeField] private AudioClip clipButtonClick;

    private InputMap inputMap;

    private void Awake()
    {
        player = tPlayer.GetComponent<Player>();

        inputMap = new InputMap();

        countdownBombSecs = countdownBombStartSecs;

        magBombDamage = magBombDamageStart;
        distBombRange = distBombRangeStart;

        nFactoryUpgrades = 0;

        factoryHealth = factoryHealthStart;

        homerSpeed = homerSpeedStart;
        nHomersFactory = nHomersFactoryStart;

        factoryProductionSecs = factoryProductionStartSecs;

        btnHeal.Setup(this, inputMap.Upgrades.Heal, () => player.amtHealPerSecs += amtHealIncrease, () => $"{Math.Round(player.amtHealPerSecs / player.MaxHealth * 100.0f, 1)}%/s");
        btnAmmoCapacity.Setup(this, inputMap.Upgrades.AmmoCapacity, () =>
        {
            player.MaxBullets += amtAmmoCapacityIncrease;
            player.BulletCount += amtAmmoCapacityIncrease;
        }, () => $"{player.MaxBullets} bullets");

        btnHealthUpgrade.Setup(this, inputMap.Upgrades.HealthUpgrade, () =>
        {
            player.MaxHealth += amtHealthUpgradeIncrease;
            player.Health += amtHealthUpgradeIncrease;
        }, () => $"{player.MaxHealth} pts");

        btnBombPower.Setup(this, inputMap.Upgrades.BombPower, () =>
        {
            magBombDamage += magBombDamageIncrease;
            distBombRange *= distBombRangeFactor;
        }, () => $"x{Math.Round(magBombDamage, 1)}");
        
        btnBombCountdown.Setup(this, inputMap.Upgrades.BombCountdown, () => countdownBombSecs *= countdownBombFactor, () => $"{Math.Round(countdownBombSecs, 2)}s");
        btnFactoryProduction.Setup(this, inputMap.Upgrades.FactoryProduction, () =>
        {
            nFactoryUpgrades++;

            factoryHealth += factoryHealthIncrease;

            homerSpeed += homerSpeedIncrease;
            if (nFactoryUpgrades % nUpgradesHomerIncrease == 0) nHomersFactory += nHomersFactoryIncrease;

            factoryProductionSecs *= factoryProductionFactor;
        }, () => $"{Math.Round(factoryProductionSecs, 1)}s");

        btnBomb.Setup(this, inputMap.Upgrades.Bomb, () =>
        {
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

                b.countdownStartSecs = countdownBombSecs;

                b.showRingRange = true;

                b.damageMag = magBombDamage;
                b.distRange = distBombRange;
            }

            bomb.SetActive(true);
        }, () => "");

        btnFactory.Setup(this, inputMap.Upgrades.Factory, () =>
        {
            GameObject factory = Instantiate(oFactory, gAllies);
            factory.transform.SetPositionAndRotation(
                player.transform.position,
                Quaternion.Euler(0.0f, 0.0f, Random.Range(-180.0f, 180.0f))
            );

            factory.layer = (int)Mathf.Log(lPlayer.value, 2);

            if (factory.TryGetComponent<FactoryHomer>(out FactoryHomer f))
            {
                f.team = Team.PLAYER;

                f.gHomers = gAllies;
                f.lTargets = lFactoryTargets;

                f.maxHealth = factoryHealth;

                f.velMagHomer = homerSpeed;
                f.nHomers = nHomersFactory;

                f.productionLoopSecs = factoryProductionSecs;
            }

            factory.SetActive(true);
        }, () => "");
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
        btnHeal.Update();
        btnAmmoCapacity.Update();
        btnHealthUpgrade.Update();

        btnBombPower.Update();
        btnBombCountdown.Update();
        btnFactoryProduction.Update();

        btnBomb.Update();
        btnFactory.Update();
    }
}
