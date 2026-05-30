using System;
using System.Collections.Generic;

using UnityEngine;

using Random = UnityEngine.Random;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject oPlayer;
    private Player player;

    [SerializeField] private GameObject oBoulder;
    [SerializeField] private GameObject oResource;

    [SerializeField] private Transform gBoulder;
    [SerializeField] private Transform gResource;

    [SerializeField] private Transform gEnemy;

    [SerializeField] private Transform origin;

    [SerializeField] private GameObject oWaveBounds;
    private WaveBounds waveBounds;

    [SerializeField] private GameObject oWaveText;
    private WaveText waveText;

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

    [SerializeField] private int nMaxBoulders = 40;
    [SerializeField] private int nMaxResources = 5;

    public static float WaveCurrSecs { get; private set; }
    public static float WaveMaxSecs { get; private set; }

    [SerializeField] private float waveLoopMinSecs = 90.0f;
    [SerializeField] private float waveLoopMaxSecs = 210.0f;

    [SerializeField] private float waveStartSecs = 60.0f;

    public static float TimeCurrNextResourceSecs { get; private set; }
    public static float TimeStartNextResourceSecs { get; private set; }

    public static Resource.TYPE ResourceTypeNext { get; private set; }
    private static Queue<Resource.TYPE> typesResourcesFirst = new(new List<Resource.TYPE>(){
        Resource.TYPE.IRON,
        Resource.TYPE.GOLD,
        Resource.TYPE.ULTRANIUM
    });

    private void Awake()
    {
        player = oPlayer.GetComponent<Player>();

        waveBounds = oWaveBounds.GetComponent<WaveBounds>();
        waveBounds.isEnabled = false;

        waveText = oWaveText.GetComponent<WaveText>();
        waveText.Hide();

        Invoke(nameof(SpawnBoulder), boulderSpawnStartSecs);

        TimeStartNextResourceSecs = resourceSpawnStartSecs;
        TimeCurrNextResourceSecs = TimeStartNextResourceSecs;

        ResourceTypeNext = PopNextTypeResource();

        Invoke(nameof(SpawnResource), resourceSpawnStartSecs);

        WaveMaxSecs = waveStartSecs;
        WaveCurrSecs = WaveMaxSecs;
    }

    private void Update()
    {
        if (TimeCurrNextResourceSecs > 0.0f) TimeCurrNextResourceSecs -= Time.deltaTime;
        if (WaveCurrSecs > 0.0f) WaveCurrSecs -= Time.deltaTime;
    }

    private void OnEnable()
    {
        OverlayDebug.aOnCPressed += StartWave;
        OverlayDebug.aOnVPressed += EndWave;
    }

    private void OnDisable()
    {
        OverlayDebug.aOnCPressed -= StartWave;
        OverlayDebug.aOnVPressed -= EndWave;
    }                            

    public void StartWave()
    {
        if (OverlayDebug.IsEnabled) Debug.Log("Wave Started");

        waveBounds.isEnabled = true;

        waveBounds.offset = player.transform.position;
        waveBounds.distMax = 48.0f;

        waveText.nEnemies = 6;
        waveText.Show();
    }

    public void EndWave()
    {
        if (OverlayDebug.IsEnabled) Debug.Log("Wave Ended");

        waveBounds.isEnabled = false;

        WaveMaxSecs = Random.Range(waveLoopMinSecs, waveLoopMaxSecs);
        WaveCurrSecs = WaveMaxSecs;
    }

    private void SpawnBoulder()
    {
        float intervalSecs = Random.Range(boulderSpawnIntervalMinSecs, boulderSpawnIntervalMaxSecs);
        Invoke(nameof(SpawnBoulder), intervalSecs);

        if (gBoulder.childCount >= nMaxBoulders) return;

        GameObject obj = Instantiate(oBoulder, gBoulder);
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

        Resource.TYPE type = ResourceTypeNext;

        GameObject obj = Instantiate(oResource, gResource);

        obj.transform.position = origin.position + ComputeRandomDirection(Random.Range(resourceSpawnRadiusMin, resourceSpawnRadiusMax));

        if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
        {
            body.linearVelocity = ComputeRandomDirection(Random.Range(resourceStartMinLinVelMag, resourceStartMaxLinVelMag));
            body.angularVelocity = Random.Range(resourceStartMinAngVel, resourceStartMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
        }
        
        if (obj.TryGetComponent<Resource>(out Resource r)) r.Type = ResourceTypeNext;

        TimeStartNextResourceSecs = intervalSecs;
        TimeCurrNextResourceSecs = TimeStartNextResourceSecs;

        ResourceTypeNext = PopNextTypeResource();

        obj.SetActive(true);
    }

    private Vector3 ComputeRandomDirection(float magnitude)
    {
        float angRad = Random.Range(0.0f, Mathf.PI * 2);

        float x = Mathf.Cos(angRad);
        float y = Mathf.Sin(angRad);

        return new Vector3(x, y, 0.0f) * magnitude;
    }

    private Resource.TYPE PopNextTypeResource()
    {
        if (typesResourcesFirst.Count > 0) return typesResourcesFirst.Dequeue();

        Resource.TYPE[] types = (Resource.TYPE[])Enum.GetValues(typeof(Resource.TYPE));
        return types[Random.Range(0, types.Length)];
    }
}
