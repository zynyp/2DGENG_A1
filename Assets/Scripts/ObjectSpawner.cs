using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boulder;
    [SerializeField] private GameObject bullet;

    [SerializeField] private Transform gBoulder;
    [SerializeField] private Transform gBullet;

    [SerializeField] private float spawnStartSecs = 1.2f;

    [SerializeField] private float spawnIntervalMinSecs = 0.4f;
    [SerializeField] private float spawnIntervalMaxSecs = 1.0f;

    [SerializeField] private Transform origin;

    [SerializeField] private float spawnRadiusMin = 10.0f;
    [SerializeField] private float spawnRadiusMax = 16.0f;

    [SerializeField] private float startMinLinVelMag = 0.6f;
    [SerializeField] private float startMaxLinVelMag = 3.0f;

    [SerializeField] private float startMinAngVel = 6.4f;
    [SerializeField] private float startMaxAngVel = 9.6f;

    [SerializeField] private float radiusStart = 0.7f;

    [SerializeField] private float shootMinMag = 4.0f;
    [SerializeField] private float shootMaxMag = 10.0f;

    [SerializeField] private float shootMinRadius = 1.0f;
    [SerializeField] private float shootMaxRadius = 4.0f;

    private InputMap mapInput;

    private void Awake()
    {
        mapInput = new InputMap();
        mapInput.Player.ClickLeft.started += (ctx) =>
        {
            GameObject obj = Instantiate(bullet, gBullet);

            Vector3 direction = origin.up;

            Vector2 position = origin.position + direction * radiusStart;
            obj.transform.position = position;

            Vector2 posPointerScreen = Mouse.current.position.ReadValue();
            Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

            float distToPointer = Vector2.Distance(origin.position, posPointerWorld);

            float shootRadiusRange = shootMaxRadius - shootMinRadius;

            Vector2 velocity = Mathf.Lerp(shootMinMag, shootMaxMag, Mathf.Clamp(distToPointer - shootMinRadius, 0.0f, shootRadiusRange) / shootRadiusRange) * direction;
            if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity = velocity;

            obj.SetActive(true);
        };

        Invoke(nameof(Spawn), spawnStartSecs);
    }

    private void OnEnable()
    {
        mapInput.Enable();
    }

    private void OnDisable()
    {
        mapInput.Disable();
    }

    private void Spawn()
    {
        GameObject obj = Instantiate(boulder, gBoulder);
        if (obj.TryGetComponent<Boulder>(out Boulder b)) b.Generate();

        obj.transform.position = origin.position + ComputeRandomDirection(Random.Range(spawnRadiusMin, spawnRadiusMax));

        if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
        {
            body.linearVelocity = ComputeRandomDirection(Random.Range(startMinLinVelMag, startMaxLinVelMag));
            body.angularVelocity = Random.Range(startMinAngVel, startMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
        }
        else Debug.LogError("Cannot find RigidBody2D for boulder!");

        obj.SetActive(true);

        float intervalSecs = Random.Range(spawnIntervalMinSecs, spawnIntervalMaxSecs);
        Invoke(nameof(Spawn), intervalSecs);
    }

    private Vector3 ComputeRandomDirection(float magnitude)
    {
        float angRad = Random.Range(0.0f, Mathf.PI * 2);

        float x = Mathf.Cos(angRad);
        float y = Mathf.Sin(angRad);

        return new Vector3(x, y, 0.0f) * magnitude;
    }
}
