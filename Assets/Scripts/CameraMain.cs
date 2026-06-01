using UnityEngine;

public class CameraMain : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float durationFollowSecs = 0.2f;

    [SerializeField] private float distToFollow = 1.8f;
    [SerializeField] private float distToSeparate = 0.6f;

    [SerializeField] private float targetOffset = 0.3f;

    public static float rangeCurr;
    public static float RangeStart { get; private set; }

    [SerializeField] private float rangeStart = 5.4f;

    [SerializeField] private float speedRangeGrow = 20.0f;
    private float velRangeGrow;

    private bool followTarget = false;

    private Vector3 vel = Vector3.zero;

    private void Awake()
    {
        rangeCurr = rangeStart;
        RangeStart = rangeStart;

        Camera.main.orthographicSize = rangeCurr;
    }

    private void LateUpdate()
    {
        Vector3 diffToTarget = target.position - transform.position;
        float distToTarget = diffToTarget.magnitude;

        if (followTarget && distToTarget < distToSeparate) followTarget = false;
        else if (!followTarget && distToTarget > distToFollow) followTarget = true;

        Vector3 posTarget = target.position - Vector3.ClampMagnitude(diffToTarget, targetOffset);
        posTarget.z = transform.position.z;

        if (followTarget) transform.position = Vector3.SmoothDamp(transform.position, posTarget, ref vel, durationFollowSecs);

        Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize, rangeCurr, ref velRangeGrow, speedRangeGrow * Time.unscaledDeltaTime /* make it not be affected by time scale */, Mathf.Infinity, Time.unscaledDeltaTime);
    }
}
