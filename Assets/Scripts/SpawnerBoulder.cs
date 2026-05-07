using UnityEngine;

public class SpawnerBoulder : MonoBehaviour
{
    [SerializeField] private GameObject boulder;
    [SerializeField] private Transform group;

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

    private void Awake()
    {
        Invoke(nameof(Spawn), spawnStartSecs);
    }

    private void Spawn()
    {
        GameObject obj = Instantiate(boulder, group);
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
