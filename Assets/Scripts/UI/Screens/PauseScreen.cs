using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PauseScreen : MonoBehaviour
{
    private bool isPaused;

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
        isPaused = false;

        volumeStartBackground = SoundContainer.GetVolume(SoundContainer.MixerGroup.BACKGROUND);
        pitchStartGlobal = SoundContainer.GetPitchGlobal();

        input.Misc.Pause.performed += (ctx) =>
        {
            isPaused = !isPaused;
            fadeCurrSecs = isPaused ? 0.0f : fadeDurationSecs;
        };
    }

    private void Update()
    {
        fadeCurrSecs += Time.unscaledDeltaTime * (isPaused ? 1.0f : -1.0f);

        float t = Mathf.Clamp01(fadeCurrSecs / fadeDurationSecs);

        group.alpha = t;

        Time.timeScale = 1.0f - t;
        CameraMain.rangeCurr = isPaused ? sizeCamera : CameraMain.RangeStart;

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
