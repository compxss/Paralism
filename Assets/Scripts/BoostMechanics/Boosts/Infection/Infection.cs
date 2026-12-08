using System.Collections.Generic;
using UnityEngine;

public class Infection : MonoBehaviour, IBoost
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

        public float diminisherESP;

        public float increaseID;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public int increaseIC;

        public GameObject light;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float diminisherII;
        public float diminisherES;
        public float diminisherED;
        public int multiplierInfectingC;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int chance;

        public float radius;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public int hitsTo;

        public float duration;

        public float decreaseII;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public int maxStacks;

        public float multiplierID;

        public float increaseID;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public float multiplierID;

        public float trailDamage;
        public float trailLifeTime;
        public float trailSpawnInterval;
        public GameObject infectionTrail;

        public float explosionDMG;
        public float explosionRadius;
        public Color explosionColor;
        public GameObject explosionPref;

        public float progressingChance;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public float radius;

        public GameObject effect;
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

    public AttackTypes atkType = AttackTypes.Infection;

    public int infectionChance;
    public float infectionDamage;
    public float infectionInterval;
    public float infectionDuration;

    public Color32 floatingTextColor = new Color32(100, 0, 255, 255);

    private GradientColorKey[] colorKeys = new GradientColorKey[2];
    private GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
    public GameObject effect;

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

            infectionDuration += tier21.increaseID;
        }
        else if (ID == 2)
        {
            tier22.activated = true;

            infectionChance += tier22.increaseIC;
        }
        else if (ID == 3)
        {
            tier23.activated = true;
        }
        else if (ID == 4)
        {
            tier24.activated = true;
        }
        else if (ID == 5)
        {
            tier31.activated = true;

            infectionInterval += tier31.decreaseII;
        }
        else if (ID == 6)
        {
            tier32.activated = true;

            infectionDamage += tier32.increaseID;
        }
        else if (ID == 7)
        {
            tier33.activated = true;
        }
        else if (ID == 8)
        {
            tier34.activated = true;
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    public void HitEffect(GameObject ht)
    {
        if (tier1.activated)
        {
            var bbps = ht.GetComponent<ParticleSystem>().main;
            Gradient infectionGradient = new Gradient();
            infectionGradient.SetKeys(colorKeys, alphaKeys);
            bbps.startColor = infectionGradient;
        }
    }

    public void TakeInfectionDamage(EnemyBoosts victim)
    {
        float currentID = infectionDamage;

        if (tier32.activated)
        {
            if (victim.infectionHits <= tier32.maxStacks)
            {
                currentID *= 1 + (tier32.multiplierID * victim.infectionHits);
            }
            else
            {
                currentID *= 1 + (tier32.multiplierID * tier32.maxStacks);
            }
        }


        if (tier33.activated)
            if (victim.thirdStageOfInfection)
                currentID *= tier33.multiplierID;

        victim.GetComponent<EnemyTakeDamage>().TakeDamage(currentID, atkType, floatingTextColor);
        Instantiate(effect, victim.transform.position, Quaternion.identity);

        if (tier31.activated)
            if (victim.infectionHits < tier31.hitsTo && victim.TryGetComponent<EnemyControl>(out var ec))
                ec.ApplyStun(tier31.duration);

        if (tier33.activated)
        {
            int randomIndex = Random.Range(0, 100);
            if (randomIndex <= tier33.progressingChance)
            {
                if (victim.secondStageOfInfection)
                    victim.thirdStageOfInfection = true;

                victim.secondStageOfInfection = true;
            }
        }

        if (tier34.activated)
        {
            int randomIndex = Random.Range(0, 100);
            if (randomIndex <= tier24.chance + victim.increaseInfectingChance)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, tier24.radius, victim.gameObject.layer);

                List<Collider2D> validEnemies = new List<Collider2D>();
                foreach (var col in enemies)
                {
                    if (col != null && col.gameObject != victim.gameObject)
                    {
                        validEnemies.Add(col);
                    }
                }

                if (validEnemies.Count > 0)
                {
                    randomIndex = Random.Range(0, validEnemies.Count);
                    EnemyBoosts _eS = validEnemies[randomIndex].GetComponent<EnemyBoosts>();

                    if (_eS != null)
                    {
                        _eS.ActivatedInfectionTimer();
                        OneOff(_eS);
                    }
                }
            }
        }
    }

    public void OneOff(EnemyBoosts victim)
    {
        if (tier21.activated)
            victim.GetComponent<EnemyStats>().multiplier.multiplierSP -= tier21.diminisherESP;
        if (tier22.activated)
            Instantiate(tier22.light, victim.transform);
    }

    #region KOHCTAHT's
    void Start()
    {
        colorKeys[0].color = new Color32(100, 0, 255, 255); colorKeys[0].time = 0f;
        colorKeys[1].color = new Color32(100, 0, 255, 255); colorKeys[1].time = 1f;

        alphaKeys[0].alpha = 1f; alphaKeys[0].time = 0f;
        alphaKeys[1].alpha = 0f; alphaKeys[1].time = 1f;
    }

    [SerializeField] private bool gizmosEnabled;

    private void OnDrawGizmosSelected()
    {
        if (gizmosEnabled)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier24.radius);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier33.explosionRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier34.radius);
        }
    }

    public static Infection instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
