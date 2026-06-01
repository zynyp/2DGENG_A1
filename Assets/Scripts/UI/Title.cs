using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class Title : MonoBehaviour
{
    [SerializeField] private float magRotateDeg = 7.2f;
    [SerializeField] private float freqRotate = 0.8f;

    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        rect.localRotation = Quaternion.Euler(0.0f, 0.0f, Mathf.Sin(Time.time * freqRotate) * magRotateDeg);
    }
}
