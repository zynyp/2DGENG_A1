using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class BulletAmmo : MonoBehaviour
{
    [SerializeField] private Transform target;

    private RectTransform element;
    private Canvas canvas;

    private void Awake()
    {
        element = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    private void LateUpdate()
    {
        Vector3 posScreen = Camera.main.WorldToScreenPoint(target.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, posScreen, canvas.worldCamera, out Vector2 posLocal);
        element.localPosition = posLocal;
    }
}
