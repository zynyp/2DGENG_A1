using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class BackgroundGrid : MonoBehaviour
{
    [SerializeField] private Transform target;
    private MeshFilter filter;

    private void Awake()
    {
        filter = GetComponent<MeshFilter>();
    }

    private void Update()
    {
        float height = Camera.main.orthographicSize * 2;
        float width = height * Camera.main.aspect;

        Vector2 size = filter.sharedMesh.bounds.size;

        transform.position = new Vector3(target.position.x, target.position.y, 0.0f);
        transform.localScale = new Vector3(
            width / size.x,
            width / size.y,
            1.0f
        );
    }
}
