using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [Header("Movement")] [SerializeField] private float thrustForce = 10.0f;
    [Header("Movement")] [SerializeField] private float maxSpeed = 8.0f;

    [Header("Rotation")] [SerializeField] private float rotationTorque = 0.5f;

    private Rigidbody2D body;

    private Vector3 inputMovement;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        inputMovement = InputSystem.actions["Move"].ReadValue<Vector2>();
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
