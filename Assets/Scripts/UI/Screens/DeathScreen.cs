using UnityEngine;
using UnityEngine.UI;

using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class DeathScreen : MonoBehaviour
{
    private static bool isEnabled;
    public static bool IsEnabled
    {
        get
        {
            return isEnabled;
        }

        set
        {
            isEnabled = value;
            fadeCurrSecs = isEnabled ? 0.0f : fadeMaxSecs;
        }
    }

    private static float fadeCurrSecs;
    private static float fadeMaxSecs;

    [SerializeField] private float fadeDurationSecs = 0.5f;

    [SerializeField] private float sizeCamera = 3.6f;

    private CanvasGroup group;

    private Button btnRestart;

    [SerializeField] private Transform oStats;
    private TextMeshProUGUI stats;

    private float timeStartSecs;
    private float timeCurrSecs;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();

        btnRestart = GetComponentInChildren<Button>();
        stats = oStats.GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        isEnabled = false;

        fadeCurrSecs = 0.0f;
        fadeMaxSecs = fadeDurationSecs;

        timeStartSecs = Time.time;
        timeCurrSecs = timeStartSecs;
    }

    private void Update()
    {
        group.interactable = isEnabled;
        group.blocksRaycasts = isEnabled;

        btnRestart.interactable = isEnabled;

        if (!isEnabled) timeCurrSecs = Time.time;

        fadeCurrSecs += Time.unscaledDeltaTime * (isEnabled ? 1.0f : -1.0f);

        float t = Mathf.Clamp01(fadeCurrSecs / fadeDurationSecs);

        group.alpha = t;

        if (!PauseScreen.IsPaused)
        {
            Time.timeScale = 1.0f - t;
            CameraMain.rangeCurr = isEnabled ? sizeCamera : CameraMain.RangeStart;
        }

        float timeDurationSecs = timeCurrSecs - timeStartSecs;

        uint nMins = (uint)(timeDurationSecs / 60.0f);
        uint nSecs = (uint)(timeDurationSecs % 60.0f);

        stats.text = $"time survived: {nMins}:{nSecs.ToString().PadLeft(2, '0')}\nenemies killed: {ObjectSpawner.EnemiesKilledCount}\nwaves survived: {ObjectSpawner.WavesPassedCount}";
    }
}
