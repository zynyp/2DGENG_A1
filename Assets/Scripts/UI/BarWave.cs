using UnityEngine;
using UnityEngine.UI;

using TMPro;

public class BarWave : MonoBehaviour
{
    private float currTimeSecs;
    private float maxTimeSecs;

    [SerializeField] private float firstWaveSecs = 60.0f;

    [SerializeField] private GameObject oBar;

    [SerializeField] private GameObject oOutlineL;
    [SerializeField] private GameObject oOutlineR;

    private Image bar;

    private TMP_Text text;

    private Image outlineL;
    private Image outlineR;
    
    [SerializeField] private float speedFade = 14.0f;

    private float widthFirst;

    private void Awake()
    {
        currTimeSecs = firstWaveSecs;
        maxTimeSecs = firstWaveSecs;

        bar = oBar.GetComponent<Image>();

        text = GetComponentInChildren<TMP_Text>();

        outlineL = oOutlineL.GetComponent<Image>();
        outlineR = oOutlineR.GetComponent<Image>();

        widthFirst = bar.rectTransform.sizeDelta.x;
    }

    private void Update()
    {
        bar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, widthFirst * (currTimeSecs / maxTimeSecs));

        uint nMins = (uint)(currTimeSecs / 60.0f);
        uint nSeconds = (uint)(currTimeSecs % 60.0f);

        text.text = $"next wave  {nMins}:{nSeconds.ToString().PadLeft(2, '0')}";

        if (currTimeSecs > 0.0f) currTimeSecs -= Time.deltaTime;
        bool hasCompleted = currTimeSecs <= 0.0f;

        Color color = bar.color;
        color.a = Mathf.SmoothStep(color.a, hasCompleted ? 0.0f : 1.0f, speedFade * Time.deltaTime);

        bar.color = color;

        text.color = color;

        outlineL.color = color;
        outlineR.color = color;

        if (currTimeSecs < 0.0f) currTimeSecs = 0.0f;
    }
}
