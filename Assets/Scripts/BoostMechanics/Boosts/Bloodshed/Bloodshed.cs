using System.Collections.Generic;
using UnityEngine;

public class Bloodshed : MonoBehaviour, IBoost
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
        public int increaseBC;
        public float multiplierBDMG;
        public float diminisherDMG;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public int maxStacks;

        public float stackMultiplierBDMG;

        public int increaseBC;
        public float multiplierBDMG;
        public float diminisherDMG;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float explosionRadius;

        public Color explosionColor;

        public LayerMask enemy;

        public GameObject explosionPref;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int bloodshedAttacksTo;

        public float hemorrhageDamageMultiplayer;
        public Color32 hemorrhageFloatingTextColor = new Color32(100, 0, 0, 255);
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float multiplierBDMG;
        public int increaseBC;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public GameObject poolOfBloodPref;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public float explosionRadius;

        public Color explosionColor;

        public LayerMask enemy;

        public GameObject explosionPref;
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

    [SerializeField] private AttackTypes atkType = AttackTypes.Bloodshed;

    public int bloodChance;
    public float bloodDamage;
    private Color32 bloodshedFloatingTextColor = new Color32(255, 0, 0, 255);

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
        }
        else if (ID == 1)
        {
            bloodChance += tier21.increaseBC;
            bloodDamage *= tier21.multiplierBDMG;
            PlayerStats.instance.attackVariables.damage *= (1 - tier21.diminisherDMG);
        }
        else if (ID == 2)
        {
            tier22.activated = true;

            bloodChance += tier22.increaseBC;
            bloodDamage *= tier22.multiplierBDMG;
            PlayerStats.instance.attackVariables.damage *= (1 - tier22.diminisherDMG);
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
        }
        else if (ID == 6)
        {
            tier32.activated = true;

            bloodDamage *= tier32.multiplierBDMG;
            bloodChance += tier32.increaseBC;
        }
        else if (ID == 7)
        {
            
        }
        else if (ID == 8)
        {
            
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    public void IsBloodshed(EnemyBoosts e)
    {
        int randomIndex;

        if (tier1.activated)
        {
            randomIndex = Random.Range(0, 100);

            if (randomIndex <= bloodChance)
            {
                float currentBloodshedDamage = bloodDamage;

                if (tier22.activated)
                {
                    if (e.bloodshedAttacks >= tier22.maxStacks)
                    {
                        currentBloodshedDamage *= (1 + tier22.stackMultiplierBDMG * tier22.maxStacks);
                    }
                    else
                    {
                        currentBloodshedDamage *= (1 + tier22.stackMultiplierBDMG * e.bloodshedAttacks);
                    }
                }

                if (currentBloodshedDamage >= e.GetComponent<EnemyStats>().health.health)
                {
                    if (tier23.activated)
                    {
                        Collider2D[] enemies = Physics2D.OverlapCircleAll(e.transform.position, tier23.explosionRadius, tier23.enemy);
                        for (int i = 0; i < enemies.Length; i++)
                        {
                            EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                            if (_eS == e) continue;

                            _eS.TakeDamage(bloodDamage / 2, atkType, bloodshedFloatingTextColor);
                        }

                        GameObject expl = Instantiate(tier23.explosionPref, e.transform.position, Quaternion.identity);

                        expl.transform.localScale = new Vector2(
                            tier23.explosionRadius * 2,
                            tier23.explosionRadius * 2);
                        expl.GetComponent<ExplosionAnim>().explosionColor = tier23.explosionColor;
                    }
                }

                if (tier24.activated && e.hits >= tier24.bloodshedAttacksTo)
                {
                    float currentHemorhageDamage = currentBloodshedDamage * tier24.hemorrhageDamageMultiplayer;

                    if (tier34.activated)
                    {
                        Collider2D[] enemies = Physics2D.OverlapCircleAll(e.transform.position, tier34.explosionRadius, tier34.enemy);
                        for (int i = 0; i < enemies.Length; i++)
                        {
                            EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                            _eS.TakeDamage(currentHemorhageDamage, atkType, tier24.hemorrhageFloatingTextColor);
                        }

                        GameObject expl = Instantiate(tier34.explosionPref, e.transform.position, Quaternion.identity);

                        expl.transform.localScale = new Vector2(
                            tier34.explosionRadius * 2,
                            tier34.explosionRadius * 2);
                        expl.GetComponent<ExplosionAnim>().explosionColor = tier34.explosionColor;
                    }
                    else
                    {
                        e.GetComponent<EnemyTakeDamage>().TakeDamage(currentHemorhageDamage, atkType, tier24.hemorrhageFloatingTextColor);
                    }
                }
                else
                {
                    if (tier32.activated && !e.isBloodsheded)
                    {
                        e.GetComponent<EnemyTakeDamage>().TakeDamage(e.GetComponent<EnemyStats>().health.health * 0.25f, atkType, bloodshedFloatingTextColor);
                    }
                    else
                    {
                        e.GetComponent<EnemyTakeDamage>().TakeDamage(currentBloodshedDamage, atkType, bloodshedFloatingTextColor);
                    }
                }

                if (tier31.activated)
                {
                    List<EnemyBoosts> enemies = GetComponent<Bloodshed_BloodBond>().bloodshededEnemies;

                    for (int i = 0; i < enemies.Count; i++)
                    {
                        if (enemies[i] != e)
                        {
                            enemies[i].GetComponent<EnemyTakeDamage>().TakeDamage(currentBloodshedDamage / 4, atkType, bloodshedFloatingTextColor);
                        }
                    }
                }

                if (tier33.activated)
                {
                    GameObject pob = Instantiate(tier33.poolOfBloodPref, e.transform.position, e.transform.rotation);
                    pob.GetComponent<Bloodshed_PoolOfBlood>().SetVariables(bloodDamage, atkType, bloodshedFloatingTextColor);
                }
            }
        }
    }

    #region KOHCTAHT's
    public static Bloodshed instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
