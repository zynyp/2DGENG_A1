using UnityEngine;

public class CleanerBoulder : MonoBehaviour
{
    [SerializeField] private float distToDestroy = 32.0f;

    [SerializeField] private Transform target;
    [SerializeField] private Transform boulders;

    private void Update()
    {
        foreach (Transform boulder in boulders)
        {
            float distToTarget = Vector3.Distance(boulder.position, target.position);
            if (distToTarget > distToDestroy) Destroy(boulder.gameObject);
        }
    }
}
