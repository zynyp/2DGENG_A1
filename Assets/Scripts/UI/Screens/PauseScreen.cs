using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PauseScreen : MonoBehaviour
{
    public static bool IsPaused { get; private set; }
    public static float PercentFade { get; private set; }

    private float fadeCurrSecs;
    [SerializeField] private float fadeDurationSecs = 0.7f;

    [SerializeField] private float sizeCamera = 3.6f;

    private float volumeStartBackground;
    private float pitchStartGlobal;

    private CanvasGroup group;

    private InputMap input;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        input = new();
    }

    private void Start()
    {
        IsPaused = false;
        PercentFade = 0.0f;

        volumeStartBackground = SoundContainer.GetVolume(SoundContainer.MixerGroup.BACKGROUND);
        pitchStartGlobal = SoundContainer.GetPitchGlobal();

        input.Misc.Pause.performed += (ctx) =>
        {
            if (DeathScreen.IsEnabled) return;

            IsPaused = !IsPaused;
            fadeCurrSecs = IsPaused ? 0.0f : fadeDurationSecs;
        };
    }

    private void Update()
    {
        fadeCurrSecs += Time.unscaledDeltaTime * (IsPaused ? 1.0f : -1.0f);

        float t = Mathf.Clamp01(fadeCurrSecs / fadeDurationSecs);
        PercentFade = t;

        group.alpha = t;

        if (!DeathScreen.IsEnabled) 
        {
            Time.timeScale = 1.0f - t;
            CameraMain.rangeCurr = IsPaused ? sizeCamera : CameraMain.RangeStart;
        }

        SoundContainer.SetVolume(SoundContainer.MixerGroup.BACKGROUND, Mathf.Lerp(volumeStartBackground, -80.0f, t));
        SoundContainer.SetPitchGlobal(fadeCurrSecs > fadeDurationSecs ? 0.0f : pitchStartGlobal);
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }
}
