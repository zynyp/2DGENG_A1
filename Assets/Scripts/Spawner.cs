using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject obj;

    [SerializeField] private float startSecs = 0.0f;
    [SerializeField] private float intervalSecs = 3.0f;

    [SerializeField] Vector2 boundsMin = new(-9.0f, -5.0f);
    [SerializeField] Vector2 boundsMax = new( 9.0f,  5.0f);

    void Start()
    {
        InvokeRepeating(nameof(SpawnNewObj), startSecs, intervalSecs);
    }

    public void SpawnNewObj()
    {
        var pos = ComputeRandomPos();

        var newObj = Instantiate(obj);
        newObj.transform.position = pos;
        newObj.SetActive(true);
    }

    private Vector2 ComputeRandomPos()
    {
        float x = Random.Range(boundsMin.x, boundsMax.x);
        float y = Random.Range(boundsMin.y, boundsMax.y);

        return new Vector2(x, y);
    }
}
