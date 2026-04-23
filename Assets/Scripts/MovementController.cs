using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [SerializeField] private float translateSpeed = 8.0f;
    [SerializeField] private float rotationSpeed = 80.0f;

    private void Update()
    {
        Vector3 dirInput = InputSystem.actions["Move"].ReadValue<Vector2>();

        float angRotateRad = -dirInput.x * rotationSpeed * Time.deltaTime;
        transform.Rotate(0.0f, 0.0f, angRotateRad, Space.Self);

        Vector3 movement = transform.up * dirInput.y * translateSpeed * Time.deltaTime;

        transform.Translate(movement, Space.World);
    }
}
