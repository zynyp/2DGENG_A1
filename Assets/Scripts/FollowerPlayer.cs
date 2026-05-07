using UnityEngine;

public class FollowerCamera : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float durationFollowSecs = 0.2f;

    [SerializeField] private float distToFollow = 1.8f;
    [SerializeField] private float distToSeparate = 0.6f;

    [SerializeField] private float targetOffset = 0.3f;

    private bool followTarget = false;

    private Vector3 vel = Vector3.zero;

    private void LateUpdate()
    {
        Vector3 diffToTarget = target.position - transform.position;
        float distToTarget = diffToTarget.magnitude;

        if (followTarget && distToTarget < distToSeparate) followTarget = false;
        else if (!followTarget && distToTarget > distToFollow) followTarget = true;

        Vector3 posTarget = target.position - Vector3.ClampMagnitude(diffToTarget, targetOffset);
        posTarget.z = transform.position.z;

        if (followTarget) transform.position = Vector3.SmoothDamp(transform.position, posTarget, ref vel, durationFollowSecs);
    }
}
