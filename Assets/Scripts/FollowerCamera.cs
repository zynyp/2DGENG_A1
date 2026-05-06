using UnityEngine;

public class FollowerCamera : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float durationFollowSecs = 0.2f;

    [SerializeField] private float distToFollow = 1.8f;
    [SerializeField] private float distToSeparate = 0.6f;

    private bool followTarget = false;

    private Vector3 vel = Vector3.zero;

    private void LateUpdate()
    {
        float distToTarget = Vector2.Distance(transform.position, target.position);

        if (followTarget && distToTarget < distToSeparate) followTarget = false;
        else if (!followTarget && distToTarget > distToFollow) followTarget = true;

        Vector3 posTarget = new(target.position.x, target.position.y, transform.position.z);

        if (followTarget) transform.position = Vector3.SmoothDamp(transform.position, posTarget, ref vel, durationFollowSecs);
    }
}
