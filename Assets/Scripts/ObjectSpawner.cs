using System;

using UnityEngine;
using UnityEngine.InputSystem;

using Random = UnityEngine.Random;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boulder;
    [SerializeField] private GameObject resource;

    [SerializeField] private GameObject bullet;

    [SerializeField] private Transform gBoulder;
    [SerializeField] private Transform gResource;

    [SerializeField] private Transform gBullet;

    [SerializeField] private Transform origin;

    [SerializeField] private float boulderSpawnStartSecs = 1.2f;

    [SerializeField] private float boulderSpawnIntervalMinSecs = 0.4f;
    [SerializeField] private float boulderSpawnIntervalMaxSecs = 1.0f;

    [SerializeField] private float boulderSpawnRadiusMin = 14.0f;
    [SerializeField] private float boulderSpawnRadiusMax = 20.0f;

    [SerializeField] private float boulderStartMinLinVelMag = 0.6f;
    [SerializeField] private float boulderStartMaxLinVelMag = 3.0f;

    [SerializeField] private float boulderStartMinAngVel = 6.4f;
    [SerializeField] private float boulderStartMaxAngVel = 9.6f;

    [SerializeField] private float resourceSpawnStartSecs = 3.6f;

    [SerializeField] private float resourceSpawnIntervalMinSecs = 50.0f;
    [SerializeField] private float resourceSpawnIntervalMaxSecs = 120.0f;

    [SerializeField] private float resourceSpawnRadiusMin = 30.0f;
    [SerializeField] private float resourceSpawnRadiusMax = 56.0f;

    [SerializeField] private float resourceStartMinLinVelMag = 0.2f;
    [SerializeField] private float resourceStartMaxLinVelMag = 0.4f;

    [SerializeField] private float resourceStartMinAngVel = 4.8f;
    [SerializeField] private float resourceStartMaxAngVel = 7.2f;

    [SerializeField] private float shootRadiusStart = 0.7f;

    [SerializeField] private float shootMinMag = 4.0f;
    [SerializeField] private float shootMaxMag = 10.0f;

    [SerializeField] private float shootMinRadius = 1.0f;
    [SerializeField] private float shootMaxRadius = 4.0f;

    [SerializeField] private int nMaxBoulders = 40;
    [SerializeField] private int nMaxResources = 5;

    private InputMap mapInput;

    private void Awake()
    {
        Player player = GameObject.Find("Player").GetComponent<Player>();

        mapInput = new InputMap();
        mapInput.Player.ClickLeft.started += (ctx) =>
        {
            if (player.BulletCount == 0) return;
            player.BulletCount--;

            GameObject obj = Instantiate(bullet, gBullet);

            Vector3 direction = origin.up;

            Vector2 position = origin.position + direction * shootRadiusStart;
            obj.transform.position = position;

            Vector2 posPointerScreen = Mouse.current.position.ReadValue();
            Vector2 posPointerWorld = Camera.main.ScreenToWorldPoint(posPointerScreen);

            float distToPointer = Vector2.Distance(origin.position, posPointerWorld);

            float shootRadiusRange = shootMaxRadius - shootMinRadius;

            Vector2 velocity = Mathf.Lerp(shootMinMag, shootMaxMag, Mathf.Clamp(distToPointer - shootMinRadius, 0.0f, shootRadiusRange) / shootRadiusRange) * direction;
            if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity = velocity;

            obj.SetActive(true);
        };

        Invoke(nameof(SpawnBoulder), boulderSpawnStartSecs);
        Invoke(nameof(SpawnResource), resourceSpawnStartSecs);
    }

    private void OnEnable()
    {
        mapInput.Enable();
    }

    private void OnDisable()
    {
        mapInput.Disable();
    }

    private void SpawnBoulder()
    {
        float intervalSecs = Random.Range(boulderSpawnIntervalMinSecs, boulderSpawnIntervalMaxSecs);
        Invoke(nameof(SpawnBoulder), intervalSecs);

        if (gBoulder.childCount >= nMaxBoulders) return;

        GameObject obj = Instantiate(boulder, gBoulder);
        if (obj.TryGetComponent<Boulder>(out Boulder b)) b.Generate();

        obj.transform.position = origin.position + ComputeRandomDirection(Random.Range(boulderSpawnRadiusMin, boulderSpawnRadiusMax));

        if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
        {
            body.linearVelocity = ComputeRandomDirection(Random.Range(boulderStartMinLinVelMag, boulderStartMaxLinVelMag));
            body.angularVelocity = Random.Range(boulderStartMinAngVel, boulderStartMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
        }
        else Debug.LogError("Cannot find RigidBody2D for boulder!");

        obj.SetActive(true);
    }

    private void SpawnResource()
    {
        float intervalSecs = Random.Range(resourceSpawnIntervalMinSecs, resourceSpawnIntervalMaxSecs);
        Invoke(nameof(SpawnResource), intervalSecs);

        if (gResource.childCount >= nMaxResources) return;

        GameObject obj = Instantiate(resource, gResource);
        if (obj.TryGetComponent<Resource>(out Resource r))
        {
            Resource.TYPE[] listTypes = (Resource.TYPE[])Enum.GetValues(typeof(Resource.TYPE));
            r.Type = listTypes[(Random.Range(0, listTypes.Length))];
        }

        obj.transform.position = origin.position + ComputeRandomDirection(Random.Range(resourceSpawnRadiusMin, resourceSpawnRadiusMax));

        if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
        {
            body.linearVelocity = ComputeRandomDirection(Random.Range(resourceStartMinLinVelMag, resourceStartMaxLinVelMag));
            body.angularVelocity = Random.Range(resourceStartMinAngVel, resourceStartMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
        }
        else Debug.LogError("Cannot find RigidBody2D for boulder!");

        obj.SetActive(true);

    }

    private Vector3 ComputeRandomDirection(float magnitude)
    {
        float angRad = Random.Range(0.0f, Mathf.PI * 2);

        float x = Mathf.Cos(angRad);
        float y = Mathf.Sin(angRad);

        return new Vector3(x, y, 0.0f) * magnitude;
    }
}
