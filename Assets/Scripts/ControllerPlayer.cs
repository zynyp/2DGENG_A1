using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControllerPlayer : MonoBehaviour
{
    private Rigidbody2D body;

    [SerializeField] private float forceThrust = 10.0f;
    [SerializeField] private float torqueTurn = 0.5f;

    [SerializeField] private float maxMagVel = 8.0f;
    [SerializeField] private float maxTurn = 64.0f;

    private InputMap mapInput;

    private float inputThrust = 0.0f;
    private float inputTurn = 0.0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        mapInput = new InputMap();

        mapInput.Player.Move.performed += (ctx) =>
        {
            Vector2 input = ctx.ReadValue<Vector2>();

            inputThrust = Mathf.Max(input.y, 0.0f);
            inputTurn   = -input.x;
        };

        mapInput.Player.Move.canceled += (ctx) =>
        {
            inputThrust = 0.0f;
            inputTurn   = 0.0f;
        };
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
        body.AddForce(inputThrust * forceThrust * transform.up, ForceMode2D.Force);
        body.AddTorque(inputTurn * torqueTurn, ForceMode2D.Force);

        if (body.linearVelocity.magnitude > maxMagVel) body.linearVelocity = Vector2.ClampMagnitude(body.linearVelocity, maxMagVel);
        body.angularVelocity = Mathf.Clamp(body.angularVelocity, -maxTurn, maxTurn);
    }
}
