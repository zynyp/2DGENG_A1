using UnityEngine;

public class BackgroundGrid : MonoBehaviour
{
    [SerializeField] private Transform target;

    private void Update()
    {
        transform.position = new Vector3(target.position.x, target.position.y, 0.0f);
    }
}
