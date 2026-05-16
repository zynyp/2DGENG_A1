using UnityEngine;

public class DistanceCuller : MonoBehaviour
{
    [SerializeField] private float distCullBoulder = 32.0f;
    [SerializeField] private float distCullResource = 180.0f;

    [SerializeField] private float distCullBullet = 96.0f;

    [SerializeField] private Transform target;

    [SerializeField] private Transform gBoulder;
    [SerializeField] private Transform gResource;

    [SerializeField] private Transform gBullet;

    private void Update()
    {
        foreach (Transform boulder in gBoulder)
        {
            float distToTarget = Vector3.Distance(boulder.position, target.position);
            if (distToTarget > distCullBoulder) Destroy(boulder.gameObject);
        }

        foreach (Transform resource in gResource)
        {
            float distToTarget = Vector3.Distance(resource.position, target.position);
            if (distToTarget > distCullResource) Destroy(resource.gameObject);
        }

        foreach (Transform bullet in gBullet)
        {
            float distToTarget = Vector3.Distance(bullet.position, target.position);
            if (distToTarget > distCullBullet) Destroy(bullet.gameObject);
        }
    }
}
