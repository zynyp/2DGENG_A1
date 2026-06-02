using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject oPlayer;
    private Player player;

    [SerializeField] private GameObject oBoulder;
    [SerializeField] private GameObject oResource;

    [SerializeField] private GameObject oEnemy;

    [SerializeField] private Transform gBoulder;
    [SerializeField] private Transform gResource;

    [SerializeField] private Transform gEnemy;

    [SerializeField] private LayerMask lEnemy;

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

    [SerializeField] private uint nResourcesStartMin = 3;
    [SerializeField] private uint nResourcesStartMax = 6;

    [SerializeField] private float resourceSpawnIntervalMinSecs = 30.0f;
    [SerializeField] private float resourceSpawnIntervalMaxSecs = 84.0f;

    [SerializeField] private float resourceSpawnRadiusMin = 30.0f;
    [SerializeField] private float resourceSpawnRadiusMax = 56.0f;

    [SerializeField] private float resourceStartMinLinVelMag = 0.2f;
    [SerializeField] private float resourceStartMaxLinVelMag = 0.4f;

    [SerializeField] private float resourceStartMinAngVel = 4.8f;
    [SerializeField] private float resourceStartMaxAngVel = 7.2f;

    [SerializeField] private int nMaxBoulders = 40;
    [SerializeField] private int nMaxResources = 12;

    public static float WaveCurrSecs { get; private set; }
    public static float WaveMaxSecs { get; private set; }

    [SerializeField] private float waveLoopMinSecs = 90.0f;
    [SerializeField] private float waveLoopMaxSecs = 210.0f;

    [SerializeField] private float waveStartSecs = 48.0f;

    public static float TimeCurrNextResourceSecs { get; private set; }
    public static float TimeStartNextResourceSecs { get; private set; }

    public static Resource.TYPE ResourceTypeNext { get; private set; }

    [SerializeField] private float percentResourceIron = 0.6f;
    [SerializeField] private float percentResourceGold = 0.24f;
    //[SerializeField] private float percentResourceUltranium = 0.16f;

    private bool awaitingNextResource;

    private bool isWaveOngoing;

    public static uint WavesPassedCount { get; private set; }

    private uint nEnemies;

    [SerializeField] private uint nEnemiesWaveIncrease = 2;
    [SerializeField] private uint nEnemiesWaveStart = 4;

    public static uint EnemiesKilledCount { get; private set; }

    public uint EnemiesRemainingCount { get; private set; }

    private float cooldownBombCurrSecs;
    private float cooldownBombMaxSecs;

    [SerializeField] private float cooldownBombMaxStartSecs = 30.0f;
    [SerializeField] private float cooldownBombFactor = 0.9f;

    [SerializeField] private float enemyStartMinLinVelMag = 0.2f;
    [SerializeField] private float enemyStartMaxLinVelMag = 0.8f;
                                   
    [SerializeField] private float enemyStartMinAngVel = 4.8f;
    [SerializeField] private float enemyStartMaxAngVel = 6.4f;

    private float enemyHealthCurr;

    [SerializeField] private float enemyHealthStart = 12.0f;
    [SerializeField] private float enemyHealthIncrease = 1.0f;

    private float enemyHomerVelCurr;

    [SerializeField] private float enemyHomerVelStart = 4.0f;
    [SerializeField] private float enemyHomerVelIncrease = 0.3f;

    private uint nEnemyHomers;

    [SerializeField] private uint nEnemyHomersStart = 2;
    [SerializeField] private uint nEnemyHomersIncrease = 1;

    [SerializeField] private uint nRoundsEnemyHomerIncrease = 3;

    private float enemyProductionCurr;

    [SerializeField] private float enemyProductionStartSecs = 30.0f;
    [SerializeField] private float enemyProductionFactor = 0.9f;

    [SerializeField] private AudioClip clipWaveStarting;

    private void Awake()
    {
        player = oPlayer.GetComponent<Player>();

        waveBounds = oWaveBounds.GetComponent<WaveBounds>();
        waveBounds.isEnabled = false;

        waveText = oWaveText.GetComponent<WaveText>();
        waveText.Hide();

        // switch to using timers and spawn them when negative time.

        Invoke(nameof(SpawnBoulder), boulderSpawnStartSecs);

        awaitingNextResource = false;

        uint nResources = (uint)Random.Range(nResourcesStartMin, nResourcesStartMax);
        for (uint i = 0; i < nResources; i++) 
        {
            ResourceTypeNext = ComputeNextResourceType();
            SpawnResource();
        }

        float intervalSecs = Random.Range(resourceSpawnIntervalMinSecs, resourceSpawnIntervalMaxSecs);
        Invoke(nameof(SpawnResourceLoop), intervalSecs);

        TimeStartNextResourceSecs = intervalSecs;
        TimeCurrNextResourceSecs = TimeStartNextResourceSecs;

        WaveMaxSecs = waveStartSecs;
        WaveCurrSecs = WaveMaxSecs;

        isWaveOngoing = false;

        WavesPassedCount = 0;

        nEnemies = nEnemiesWaveStart;

        cooldownBombMaxSecs = cooldownBombMaxStartSecs;
        cooldownBombCurrSecs = cooldownBombMaxSecs;

        EnemiesKilledCount = 0;
        EnemiesRemainingCount = 0;

        enemyHealthCurr = enemyHealthStart;

        enemyHomerVelCurr = enemyHomerVelStart;
        nEnemyHomers = nEnemyHomersStart;

        enemyProductionCurr = enemyProductionStartSecs;
    }

    private void Update()
    {
        if (TimeCurrNextResourceSecs > 0.0f) TimeCurrNextResourceSecs -= Time.deltaTime;
        else
        {
            if (awaitingNextResource && gResource.childCount < nMaxResources)
            {
                awaitingNextResource = false;

                float intervalSecs = Random.Range(resourceSpawnIntervalMinSecs, resourceSpawnIntervalMaxSecs);
                Invoke(nameof(SpawnResourceLoop), intervalSecs);
            }
        }

        if (WaveCurrSecs > 0.0f) WaveCurrSecs -= Time.deltaTime;
        else
        {
            if (isWaveOngoing)
            {
                if (EnemiesRemainingCount == 0)
                {
                    isWaveOngoing = false;
                    EndWave();
                }
            }
            else
            {
                isWaveOngoing = true;
                StartWave();
            }
        }

        if (cooldownBombCurrSecs > 0.0f) cooldownBombCurrSecs -= Time.deltaTime;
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

        waveBounds.offset = origin.position;
        waveBounds.distMax = 48.0f;

        waveText.nEnemies = nEnemies;
        waveText.Show();

        SoundContainer.Play(clipWaveStarting, player.transform.position, SoundContainer.MixerGroup.BACKGROUND, 1.0f, 0.0f, false);

        for (uint i = 0; i < nEnemies; i++)
        {
            GameObject enemy = Instantiate(oEnemy, gEnemy);

            float distFromPlayer = Random.Range(boulderSpawnRadiusMin, waveBounds.distMax);
            enemy.transform.position = origin.position + ComputeRandomDirection(distFromPlayer);

            enemy.layer = (int)Mathf.Log(lEnemy.value, 2);

            if (enemy.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
            {
                body.linearVelocity = ComputeRandomDirection(Random.Range(enemyStartMinLinVelMag, enemyStartMaxLinVelMag));
                body.angularVelocity = Random.Range(enemyStartMinAngVel, enemyStartMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
            }

            if (enemy.TryGetComponent<FactoryHomer>(out FactoryHomer f))
            {
                f.team = Team.ENEMY;

                f.gHomers = gEnemy;
                f.lTargets = 1 << player.gameObject.layer;

                f.maxHealth = enemyHealthCurr;

                f.velMagHomer = enemyHomerVelCurr;
                f.nHomers = nEnemyHomers;

                f.productionLoopSecs = enemyProductionCurr;

                f.OnFactoryDestroy = () =>
                {
                    EnemiesKilledCount++;
                    EnemiesRemainingCount--;
                };
            }

            enemy.SetActive(true);
        }

        EnemiesRemainingCount = nEnemies;
    }

    public void EndWave()
    {
        if (OverlayDebug.IsEnabled) Debug.Log("Wave Ended");

        waveBounds.isEnabled = false;

        WaveMaxSecs = Random.Range(waveLoopMinSecs, waveLoopMaxSecs);
        WaveCurrSecs = WaveMaxSecs;

        WavesPassedCount++;

        nEnemies += nEnemiesWaveIncrease;
        cooldownBombMaxSecs *= cooldownBombFactor;

        enemyHealthCurr += enemyHealthIncrease;
        enemyHomerVelCurr += enemyHomerVelIncrease;

        if (WavesPassedCount % nRoundsEnemyHomerIncrease == 0) nEnemyHomers += nEnemyHomersIncrease;

        enemyProductionCurr *= enemyProductionFactor;
    }

    private void SpawnResourceLoop()
    {
        if (gResource.childCount >= nMaxResources) return;

        SpawnResource();
        if (gResource.childCount >= nMaxResources) awaitingNextResource = true;

        float intervalSecs = Random.Range(resourceSpawnIntervalMinSecs, resourceSpawnIntervalMaxSecs);
        Invoke(nameof(SpawnResourceLoop), intervalSecs);

        TimeStartNextResourceSecs = intervalSecs;
        TimeCurrNextResourceSecs = TimeStartNextResourceSecs;

        ResourceTypeNext = ComputeNextResourceType();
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
        Resource.TYPE type = ResourceTypeNext;

        GameObject obj = Instantiate(oResource, gResource);

        obj.transform.position = origin.position + ComputeRandomDirection(Random.Range(resourceSpawnRadiusMin, resourceSpawnRadiusMax));

        if (obj.TryGetComponent<Rigidbody2D>(out Rigidbody2D body))
        {
            body.linearVelocity = ComputeRandomDirection(Random.Range(resourceStartMinLinVelMag, resourceStartMaxLinVelMag));
            body.angularVelocity = Random.Range(resourceStartMinAngVel, resourceStartMaxAngVel) * (Random.value < 0.5f ? -1.0f : 1.0f);
        }
        
        if (obj.TryGetComponent<Resource>(out Resource r)) r.Type = ResourceTypeNext;

        obj.SetActive(true);
    }

    private Vector3 ComputeRandomDirection(float magnitude)
    {
        float angRad = Random.Range(0.0f, Mathf.PI * 2);

        float x = Mathf.Cos(angRad);
        float y = Mathf.Sin(angRad);

        return new Vector3(x, y, 0.0f) * magnitude;
    }

    private Resource.TYPE ComputeNextResourceType()
    {
        float v = Random.value;

        v -= percentResourceIron;
        if (v < 0.0f) return Resource.TYPE.IRON;

        v -= percentResourceGold;
        if (v < 0.0f) return Resource.TYPE.GOLD;

        return Resource.TYPE.ULTRANIUM;
    }
}
