using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ControllerPlayer : MonoBehaviour
{
    private Rigidbody2D body;

    [SerializeField] private float forceThrust = 10.0f;
    [SerializeField] private float maxMagVel = 6.0f;

    [SerializeField] private float durationRotateSecs = 0.2f;

    private InputMap mapInput;
    private float inputThrust = 0.0f;

    private Vector3 velRotation;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        mapInput = new InputMap();

        mapInput.Player.Move.performed += (ctx) =>
        {
            Vector2 input = ctx.ReadValue<Vector2>();
            inputThrust = Mathf.Max(input.y, 0.0f);
        };

        mapInput.Player.Move.canceled += (ctx) => inputThrust = 0.0f;
    }

    private void OnEnable()
    {
        mapInput.Enable();
    }

    private void OnDisable()
    {
        mapInput.Disable();
    }

    private void FixedUpdate()
    {
        Vector2 posPointerScreen = Mouse.current.position.ReadValue();
        Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

        Vector2 diffToMouse = posPointerWorld - (Vector2)transform.position;

        Quaternion rotationTarget = Quaternion.Euler(0.0f, 0.0f, Mathf.Atan2(diffToMouse.y, diffToMouse.x) * Mathf.Rad2Deg - 90.0f);
        transform.rotation = SmoothDampQuaternion(transform.rotation, rotationTarget, ref velRotation, durationRotateSecs);

        body.AddForce(inputThrust * forceThrust * transform.up, ForceMode2D.Force);
        if (body.linearVelocity.magnitude > maxMagVel) body.linearVelocity = Vector2.ClampMagnitude(body.linearVelocity, maxMagVel);
    }

    private Quaternion SmoothDampQuaternion(Quaternion current, Quaternion target, ref Vector3 currentVelocity, float smoothTime)
    {
        if (Time.deltaTime == 0) return current;
        if (smoothTime == 0) return target;

        Vector3 angCurrent = current.eulerAngles;
        Vector3 angTarget  = target .eulerAngles;

        return Quaternion.Euler
        (
            Mathf.SmoothDampAngle(angCurrent.x, angTarget.x, ref currentVelocity.x, smoothTime),
            Mathf.SmoothDampAngle(angCurrent.y, angTarget.y, ref currentVelocity.y, smoothTime),
            Mathf.SmoothDampAngle(angCurrent.z, angTarget.z, ref currentVelocity.z, smoothTime)
        );
    }
}
