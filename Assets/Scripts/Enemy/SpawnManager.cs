using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    #region Variables
    #region SpawnCharacteristics
    [System.Serializable]
    public struct SpawnIntervalClass
    {
        public float spawnInterval;
        public float spawnDistance;
        public int currentBudget;

        public float timeUntilDifficaltyIncreases;
        public float decreaseSpawnInterval;
        public int increaseBudget;
    }
    public SpawnIntervalClass sIClass;

    public float increaseMultiplier;

    private Vector2 GetDiagonalSpawnPosition()
    {
        Vector2 plrPos = PlayerStats.instance.transform.position;

        int[] directions = new int[] { -1, 1 };
        float dirX = directions[Random.Range(0, 2)];
        float dirY = directions[Random.Range(0, 2)];

        Vector2 diagonalDir = new Vector2(dirX, dirY).normalized;

        return plrPos + diagonalDir * sIClass.spawnDistance;
    }
    #endregion

    #region Enemy
    [System.Serializable]
    public struct WaveDifficult
    {
        public int startTime;
        public int endTime;
        public GameObject[] enemyPool;
    }
    [SerializeField] private WaveDifficult[] waves;

    [System.Serializable]
    public struct BossWave
    {
        public int startMinute;
        public GameObject[] bossPool;
        public bool isSpawned;
    }
    [SerializeField] private BossWave[] bosses;
    #endregion

    public float maxSpawnInterval;
    public int maxBudget;

    public int enemyLimit;
    public int enemyCount;

    public int maxCost;
    public int currentCost;

    [HideInInspector] public GameObject _enemy;
    [HideInInspector] public GameObject _boss;

    private float spawnTimer;
    private float increaseTimer;
    #endregion

    void Update()
    {
        #region Spawn Timer
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= sIClass.spawnInterval)
        {
            spawnTimer = 0;
            SpawnManage();
        }
        #endregion

        #region Increase Timer
        increaseTimer += Time.deltaTime;

        if (increaseTimer >= sIClass.timeUntilDifficaltyIncreases)
        {
            increaseTimer = 0;

            if (sIClass.spawnInterval > maxSpawnInterval)
            {
                sIClass.spawnInterval -= sIClass.decreaseSpawnInterval;

                if (sIClass.spawnInterval < maxSpawnInterval)
                {
                    sIClass.spawnInterval = maxSpawnInterval;
                }
            }

            if (sIClass.currentBudget < maxBudget)
            {
                sIClass.currentBudget += sIClass.increaseBudget;

                if (sIClass.currentBudget > maxBudget)
                {
                    sIClass.currentBudget = maxBudget;
                }
            }

            GlobalMultiplier.instance.multiplier += increaseMultiplier;
        }
        #endregion
    }

    #region Spawn
    private void SpawnManage()
    {
        if (enemyCount >= enemyLimit || currentCost >= maxCost)
        {
            return;
        }

        SpawnWave();
        SpawnBoss();
    }

    private void SpawnWave()
    {
        float currentTime = Time.time;
        WaveDifficult currentWave = waves[0];

        foreach (var wave in waves)
        {
            if (currentTime >= wave.startTime && currentTime <= wave.endTime)
            {
                currentWave = wave;
                break;
            }
        }

        int budgetLeft = sIClass.currentBudget;

        while (budgetLeft > 0)
        {
            GameObject randomPref = currentWave.enemyPool[Random.Range(0, currentWave.enemyPool.Length)];

            int cost = randomPref.GetComponent<EnemyStats>().another.spawnCost;

            if (cost > budgetLeft)
            {
                budgetLeft--;
                continue;
            }

            GameObject enemy = Instantiate(randomPref, GetDiagonalSpawnPosition(), Quaternion.identity);
            EnemyWithRandomCharacteristics.instance.RandomaizerCharacteristics(enemy);

            budgetLeft -= cost;
        }
    }

    private void SpawnBoss()
    {
        int currentMinute = PlayTime.instance.minutes;

        for (int i = 0; i < bosses.Length; i++)
        {
            if (currentMinute >= bosses[i].startMinute && !bosses[i].isSpawned)
            {
                bosses[i].isSpawned = true;
                _boss = Instantiate(bosses[i].bossPool[Random.Range(0, bosses[i].bossPool.Length)], GetDiagonalSpawnPosition(), transform.rotation);
                MusicSystem.instance.StartBossTrack(i);
                CamController.cameraShake?.Invoke(4f, 0.3f, 0.2f);
                break;
            }
        }
    }
    #endregion

    #region KOHCTAHT's
    void Start()
    {
        enemyLimit = EnemyCountSettings.maxEnemyCount;
    }

    public static SpawnManager instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
