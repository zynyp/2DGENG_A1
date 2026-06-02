using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

using TMPro;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(EventTrigger))]
public class ButtonPlay : MonoBehaviour
{
    [SerializeField] private float scaleTextOnHover ;
    [SerializeField] private float scaleOutlineOnHover;

    [SerializeField] private float paceScale;

    private bool doFade;

    private float fadeCurrSecs;
    [SerializeField] private float fadeStartSecs;

    [SerializeField] private string nameSceneOnClick;

    [SerializeField] private AudioClip clipEnterScene;
    [SerializeField] private float volumeClip;

    private Button btn;

    private TextMeshProUGUI text;
    private Image outline;

    private CanvasGroup group;

    private EventTrigger trigger;

    private bool isOnHover;

    private float velScaleText;
    private float velScaleOutline;

    private void Awake()
    {
        btn = GetComponent<Button>();

        text = GetComponentInChildren<TextMeshProUGUI>();
        outline = GetComponentInChildren<Image>();

        group = GetComponentInParent<CanvasGroup>();

        trigger = GetComponent<EventTrigger>();
    }

    private void Start()
    {
        isOnHover = false;

        doFade = false;
        fadeCurrSecs = fadeStartSecs;

        btn.onClick.AddListener(() =>
        {
            doFade = true;

            if (DeathScreen.IsEnabled) DeathScreen.IsEnabled = false;

            SoundContainer.Play(clipEnterScene, Vector2.zero, SoundContainer.MixerGroup.BACKGROUND, volumeClip, 0.0f, false);
            Invoke(nameof(GoToScene), fadeStartSecs);
        });

        EventTrigger.Entry entryEnter = new();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => isOnHover = true);

        EventTrigger.Entry entryExit = new();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) =>
        {
            if (data is not PointerEventData dataPointer) return;

            GameObject obj = dataPointer.pointerCurrentRaycast.gameObject;
            if (obj == null || !obj.transform.IsChildOf(transform)) isOnHover = false;
        });

        trigger.triggers.Add(entryEnter);
        trigger.triggers.Add(entryExit);
    }

    private void Update()
    {
        if (doFade)
        {
            fadeCurrSecs -= Time.unscaledDeltaTime;
            group.alpha = fadeCurrSecs / fadeStartSecs;
        }

        float scaleText = Mathf.SmoothDamp(text.transform.localScale.x, isOnHover ? scaleTextOnHover : 1.0f, ref velScaleText, paceScale * Time.unscaledDeltaTime);
        float scaleOutline = Mathf.SmoothDamp(outline.transform.localScale.x, isOnHover ? scaleOutlineOnHover : 1.0f, ref velScaleOutline, paceScale * Time.unscaledDeltaTime);

        text.transform.localScale = Vector2.one * scaleText;
        outline.transform.localScale = Vector2.one * scaleOutline;
    }

    private void GoToScene()
    {
        SceneManager.LoadScene(nameSceneOnClick);
    }
}
