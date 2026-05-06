using UnityEngine;

public class SpawnerBoulder : MonoBehaviour
{
    [SerializeField] private GameObject boulder;

    [SerializeField] private float spawnStartSecs = 1.2f;

    [SerializeField] private float spawnIntervalMinSecs = 0.4f;
    [SerializeField] private float spawnIntervalMaxSecs = 1.8f;

    [SerializeField] private Transform origin;

    [SerializeField] private float radiusMin = 10.0f;
    [SerializeField] private float radiusMax = 16.0f;

    private void Awake()
    {
        Invoke(nameof(Spawn), spawnStartSecs);
    }

    private void Spawn()
    {
        Vector3 pos = ComputeRandomPos();

        GameObject obj = Instantiate(boulder);
        obj.transform.position = pos;

        obj.SetActive(true);

        float intervalSecs = Random.Range(spawnIntervalMinSecs, spawnIntervalMaxSecs);
        Invoke(nameof(Spawn), intervalSecs);
    }
        
    private Vector3 ComputeRandomPos()
    {
        float radius = Random.Range(radiusMin, radiusMax);
        float angRad = Random.Range(0.0f, Mathf.PI * 2);

        float x = Mathf.Cos(angRad);
        float y = Mathf.Sin(angRad);

        return new Vector3(x, y, 0.0f) * radius + origin.position;
    }
}
