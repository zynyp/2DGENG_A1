using UnityEngine;

public class MovementController : MonoBehaviour
{
    [Header("Movement")] [SerializeField] private float thrustForce = 10.0f;
    [Header("Movement")] [SerializeField] private float maxSpeed = 8.0f;

    [Header("Rotation")] [SerializeField] private float rotationTorque = 0.5f;

    private Rigidbody2D body;

    private InputMap mapInput;
    private Vector2 inputMovement;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        mapInput = new InputMap();

        mapInput.Player.Move.performed += (ctx) => inputMovement = ctx.ReadValue<Vector2>();
        mapInput.Player.Move.canceled  += (ctx) => inputMovement = Vector2.zero;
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
        float inputRotation = -inputMovement.x;
        body.AddTorque(inputRotation * rotationTorque, ForceMode2D.Force);

        float inputThrust = inputMovement.y;
        body.AddForce(transform.up * inputThrust * thrustForce, ForceMode2D.Force);

        if (body.linearVelocity.magnitude > maxSpeed) body.linearVelocity = body.linearVelocity.normalized * maxSpeed;
    }
}
