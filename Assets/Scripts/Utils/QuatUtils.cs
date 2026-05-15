using UnityEngine;

public static class QuatUtils
{
    public static Quaternion SmoothDamp(Quaternion current, Quaternion target, ref Vector3 currentVelocity, float smoothTime)
    {
        if (Time.deltaTime == 0) return current;
        if (smoothTime == 0) return target;

        Vector3 angCurrent = current.eulerAngles;
        Vector3 angTarget = target.eulerAngles;

        return Quaternion.Euler
        (
            Mathf.SmoothDampAngle(angCurrent.x, angTarget.x, ref currentVelocity.x, smoothTime),
            Mathf.SmoothDampAngle(angCurrent.y, angTarget.y, ref currentVelocity.y, smoothTime),
            Mathf.SmoothDampAngle(angCurrent.z, angTarget.z, ref currentVelocity.z, smoothTime)
        );
    }
}
