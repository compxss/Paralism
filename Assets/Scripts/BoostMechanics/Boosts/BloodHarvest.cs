using UnityEngine;

public class BloodHarvest : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public bool activated;
    }

    [System.Serializable]
    public class Tier21
    {
        public bool activated;

        public float hPThreshold;

        public bool isWork;

        public GameObject effect;

        public float increaseMDMG;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public float dMGThreshold;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float multiplierDMG;
        public float duration;

        public GameObject markPref;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int incraeseCrtDMG;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public float multiplierSP;

        public float increaseMDMG;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float hPThreshold;

        public float radius;

        public float force;
        public float duration;

        public LayerMask enemyLayer;

        public bool isUsed;

        public GameObject wavePref;
        public Color waveColor;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public float damage;

        public int maxStacks;
        public int stacks;

        public float multiplierFR;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public bool isCrit;

        public float multiplierDMG;

        public int increaseCC;
    }

    public Tier1 tier1;
    public Tier21 tier21;
    public Tier22 tier22;
    public Tier23 tier23;
    public Tier24 tier24;
    public Tier31 tier31;
    public Tier32 tier32;
    public Tier33 tier33;
    public Tier34 tier34;
    #endregion

    private float hPThreshold;
    public float multiplierDMG;

    public bool isWork;

    private float currentMDMG;
    private float increaseCrtDMG = 0;
    private float increaseSP = 0;

    [SerializeField] private GameObject effect;

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
        }
        else if (ID == 1)
        {
            tier21.activated = true;

            multiplierDMG += tier21.increaseMDMG;

            if (isWork)
            {
                ps.multiplierVariables.multiplierDMG += tier21.increaseMDMG;
                currentMDMG += tier21.increaseMDMG;
            }
        }
        else if (ID == 2)
        {
            tier22.activated = true;
        }
        else if (ID == 3)
        {
            tier23.activated = true;
        }
        else if (ID == 4)
        {
            tier24.activated = true;

            if (isWork)
            {
                ps.attackVariables.criticalDamage += tier24.incraeseCrtDMG;
                increaseCrtDMG = tier24.incraeseCrtDMG;
            }
        }
        else if (ID == 5)
        {
            tier31.activated = true;

            multiplierDMG += tier31.increaseMDMG;

            if (isWork)
            {
                ps.multiplierVariables.multiplierDMG += tier31.increaseMDMG;
                currentMDMG += tier31.increaseMDMG;

                ps.multiplierVariables.multiplierSP += tier31.multiplierSP;
                increaseSP = tier31.multiplierSP;
            }
        }
        else if (ID == 6)
        {
            tier32.activated = true;
        }
        else if (ID == 7)
        {
            tier33.activated = true;
        }
        else if (ID == 8)
        {
            tier34.activated = true;

            ps.attackVariables.criticalDamageChance += tier34.increaseCC;
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    void Update()
    {
        if (tier1.activated)
        {

            hPThreshold = ps.healthVariables.maxHealth / 2;
            if (ps.healthVariables.health <= hPThreshold && !isWork)
            {
                isWork = true;
                currentMDMG = multiplierDMG;
                ps.multiplierVariables.multiplierDMG += currentMDMG;
                effect.SetActive(true);

                if (tier24.activated)
                {
                    increaseCrtDMG = tier24.incraeseCrtDMG;
                    ps.attackVariables.criticalDamage += increaseCrtDMG;
                }

                if (tier31.activated)
                {
                    increaseSP = tier31.multiplierSP;
                    ps.multiplierVariables.multiplierSP += increaseSP;
                }

                if (tier32.activated)
                {
                    tier32.isUsed = false;
                }
            }
            else if (ps.healthVariables.health > hPThreshold && isWork)
            {
                isWork = false;
                ps.multiplierVariables.multiplierDMG -= currentMDMG;
                effect.SetActive(false);

                if (tier24.activated)
                {
                    ps.attackVariables.criticalDamage -= increaseCrtDMG;
                }

                if (tier31.activated)
                {
                    ps.multiplierVariables.multiplierSP -= increaseSP;
                }
            }

            if (tier21.activated)
            {
                float hpt = ps.healthVariables.maxHealth * tier21.hPThreshold;
                float currentMDMG21 = 0;
                if (ps.healthVariables.health <= hpt && !tier21.isWork)
                {
                    tier21.isWork = true;
                    currentMDMG21 = multiplierDMG;
                    ps.multiplierVariables.multiplierDMG += currentMDMG21;
                    tier21.effect.SetActive(true);
                }
                else if (ps.healthVariables.health > hpt && tier21.isWork)
                {
                    tier21.isWork = false;
                    ps.multiplierVariables.multiplierDMG -= currentMDMG21;
                    tier21.effect.SetActive(false);
                }
            }
        }
    }

    public void EnemyWasHited(EnemyBoosts e)
    {
        if (tier23.activated)
        {
            if (!e.isBloodHarvest)
            {
                e.isBloodHarvest = true;
                e.multiplierDT += tier23.multiplierDMG;
                GameObject m = Instantiate(tier23.markPref, e.transform);
                e.DestroyBHMark(m);

                if (tier33.activated)
                {
                    if (tier33.stacks <= tier33.maxStacks)
                    {
                        tier33.stacks++;

                        ps.multiplierVariables.multiplierFR += tier33.multiplierFR;
                    }
                }
            }
        }
    }

    public void RegisterDestroyMark()
    {
        if (tier33.activated)
        {
            tier33.stacks--;

            ps.multiplierVariables.multiplierFR -= tier33.multiplierFR;
        }
    }

    public void RepelEnemy()
    {
        if (!tier32.isUsed)
        {
            tier32.isUsed = true;
            Collider2D[] enemies = Physics2D.OverlapCircleAll(ps.transform.position, tier32.radius, tier32.enemyLayer);

            foreach (Collider2D enemyCollider in enemies)
            {
                if (enemyCollider.TryGetComponent<EnemyControl>(out var ec))
                {
                    ec.ApplyKnockback(
                        -enemyCollider.transform.up,
                        tier32.force,
                        tier32.duration);
                }
            }

            GameObject wave = Instantiate(tier32.wavePref, ps.transform.position, Quaternion.identity);

            wave.transform.localScale = new Vector2(
                tier32.radius * 2,
                tier32.radius * 2);
            wave.GetComponent<ExplosionAnim>().explosionColor = tier32.waveColor;
        }
    }

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    [SerializeField] private bool gizmosEnable;

    private void OnDrawGizmosSelected()
    {
        if (gizmosEnable)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier32.radius);
        }
    }

    public static BloodHarvest instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
