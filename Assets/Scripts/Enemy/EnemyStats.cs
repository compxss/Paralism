using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    #region Control
    [System.Serializable]
    public struct ControlV
    {
        public float offset;
        public float rotateSpeed;

        public float speed;
        public float startStopTime;
        public bool isStunned;
    }
    public ControlV control;
    #endregion

    #region Health
    [System.Serializable]
    public struct HealthV
    {
        public float health;
        public float maxHealth;
        public bool oneShot;

        public bool anotherHealth;
    }
    public HealthV health;
    #endregion

    #region Attack
    [System.Serializable]
    public struct AttackV
    {
        public float damage;
        public float delay;
    }
    public AttackV attack;
    #endregion

    #region Multiplier
    [System.Serializable]
    public class MultiplierV
    {
        public float multiplierDMG = 1f;
        public float multiplierSP = 1f;
    }
    public MultiplierV multiplier;
    #endregion

    #region Another
    [System.Serializable]
    public struct AnotherV
    {
        public int spawnCost;

        public int experiencePoints;

        public bool isBoss;
    }
    public AnotherV another;
    #endregion

    private SpawnManager sm;

    void Start()
    {
        sm = SpawnManager.instance;

        sm.enemyCount++;
        sm.currentCost += another.spawnCost;

    }

    private void OnDestroy()
    {
        sm.enemyCount--;
        sm.currentCost -= another.spawnCost;

        if (another.isBoss)
        {
            MusicSystem.instance.isBossTrack = false;
        }
    }
}
