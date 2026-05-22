using UnityEngine;
using UnityEngine.UI;

public class Indicator : MonoBehaviour
{
    private Image image;

    [SerializeField] private float startFadeSecs = 0.2f;
    [SerializeField] private float durationFadeSecs = 0.5f;

    private float currFadeSecs;

    public float alphaIntensity;
    public bool hasSetAlpha;

    private void Awake()
    {
        image = GetComponent<Image>();

        Invoke(nameof(FadeOut), startFadeSecs);
        currFadeSecs = -1.0f;

        alphaIntensity = 0.0f;
        hasSetAlpha = false;
    }

    private void Update()
    {
        Color color = image.color;

        if (currFadeSecs > 0.0f)
        {
            color.a = (currFadeSecs / durationFadeSecs) * alphaIntensity;

            currFadeSecs -= Time.deltaTime;
            if (currFadeSecs < 0.0f) Destroy(this.gameObject);
        }
        else color.a = alphaIntensity;

        image.color = color;
    }

    private void FadeOut()
    {
        currFadeSecs = durationFadeSecs;
    }
}
