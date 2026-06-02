using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class WaveText : MonoBehaviour
{
    [SerializeField] private uint nStartFlashes = 3;

    private float timeElapsedSecs;

    [SerializeField] private float intervalFlashSecs = 0.4f;
    [SerializeField] private float delayUnfocusSecs = 1.2f;

    private float offsetYStart;
    [SerializeField] private float offsetYUnfocus = 8.0f;

    [SerializeField] private float sizeTextUnfocus = 6.0f;
    [SerializeField] private float sizeTextFocus = 10.0f;

    [SerializeField] private float speedUnfocus = 18.0f;

    [SerializeField] private float hideAfterUnfocusSecs = 5.6f;

    private float velUnfocusOffsetY;
    private float velUnfocusSize;

    private TextMeshProUGUI text;

    private void Awake()
    {
        timeElapsedSecs = 0.0f;
        offsetYStart = transform.localPosition.y;

        text = GetComponent<TextMeshProUGUI>();
        text.fontSize = sizeTextFocus;
    }

    private void Update()
    {
        float timeLastFlashSecs = nStartFlashes * intervalFlashSecs;
        float timeUnfocusSecs = timeLastFlashSecs + delayUnfocusSecs;

        if (timeElapsedSecs > timeUnfocusSecs + hideAfterUnfocusSecs)
        {
            if (ObjectSpawner.EnemiesRemainingCount > 0) text.text = $"{ObjectSpawner.EnemiesRemainingCount} enemies left";
            else
            {
                Color color = text.color;
                color.a = 0.0f;

                text.color = color;
            }
        }
        else if (timeElapsedSecs > timeUnfocusSecs)
        {
            transform.localPosition = new Vector2(transform.localPosition.x, Mathf.SmoothDamp(transform.localPosition.y, offsetYStart + offsetYUnfocus, ref velUnfocusOffsetY, speedUnfocus * Time.deltaTime));
            text.fontSize = Mathf.SmoothDamp(text.fontSize, sizeTextUnfocus, ref velUnfocusSize, speedUnfocus * Time.deltaTime);
        }
        else
        {
            Color color = text.color;
            color.a = timeElapsedSecs > timeLastFlashSecs || (timeElapsedSecs % intervalFlashSecs) < intervalFlashSecs / 2.0f ? 1.0f : 0.0f;

            text.color = color;

            text.text = $"{ObjectSpawner.EnemiesRemainingCount} enemies incoming";
        }

        timeElapsedSecs += Time.deltaTime;
    }

    public void Show()
    {
        timeElapsedSecs = 0.0f;

        transform.localPosition = new Vector2(transform.localPosition.x, offsetYStart);
        text.fontSize = sizeTextFocus;
    }

    public void Hide()
    {
        timeElapsedSecs = nStartFlashes * intervalFlashSecs + delayUnfocusSecs + hideAfterUnfocusSecs;
    }
}
