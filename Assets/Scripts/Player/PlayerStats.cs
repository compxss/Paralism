using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    #region Move Variables
    [System.Serializable]
    public class MoveVariables
    {
        public float speed;

        public bool isMoving => PlayerMovement.instance.moveInputMagnitude > 0.001f;
    }
    public MoveVariables movementVariables;
    #endregion

    #region Zones Variables
    [System.Serializable]
    public class ZonesVariables
    {
        public float visionRadius;

        public float radiusEC;
    }
    public ZonesVariables zonesVariables;
    #endregion

    #region Health Variables
    [System.Serializable]
    public class HealthVariables
    {
        public float maxHealth;
        public float health;

        public bool isInvulnerable;
    }
    public HealthVariables healthVariables;
    #endregion

    #region Experience Variables
    [System.Serializable]
    public class ExperienceVariables
    {
        public float exp;
        public float amountOfExpToLevelUp;
        public int level;

        public float expSZ;
        public float expSP;
    }
    public ExperienceVariables experienceVariables;
    #endregion

    #region Attack Variables
    [System.Serializable]
    public class AttackVariables
    {
        public float damage;
        public float fireRate;

        public float accuracy;

        public int throughs;

        public float criticalDamage = 1f;
        public float criticalDamageChance;

        public int numberOfBursts;
        public float timeBetweenBursts;

        public int attackPerShot;

        public float attackSpeed;
        public float attackLifetime;
        public Vector2 attackSize;

        public bool isAutoAttack;

        public bool mayAttack = true;

        public bool isAttackingNow;

        public bool isPeacefulTime = true;
    }
    public AttackVariables attackVariables;
    #endregion

    #region Multiplier Vriables
    [System.Serializable]
    public class MultiplierVariables
    {
        public float multiplierSP = 1f;

        public float multiplierVR = 1f;
        public float multiplierREC = 1f;

        public float diminisherTD = 1f;

        public float multiplierEXP = 1f;

        public float multiplierDMG = 1f;
        public float multiplierFR = 1f;

        public float multiplierASP = 1f;
        public float multiplierASZ = 1f;
    }
    public MultiplierVariables multiplierVariables;
    #endregion

    #region Another Variables
    [System.Serializable]
    public class AnotherVariables
    {
        public int countOfEnemyOnScreen;

        public int allowedNumberOfRicochets;

        public AudioClip hitSound;
    }
    public AnotherVariables anotherVariables;
    #endregion

    #region Scores Variables
    [System.Serializable]
    public class ScoresVariables
    {
        public int kills = 1;
        public int minibossesKills = 1;
        public int bossesKills = 1;
        public int levels = 1;
    }
    public ScoresVariables scoresVariables;
    #endregion

    #region On Start
    public static PlayerStats instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        healthVariables.health = healthVariables.maxHealth;
    }
    #endregion
}
