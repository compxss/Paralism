using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vitality : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public float multiplierHP;
    }

    [System.Serializable]
    public class Tier21
    {
        public bool activated;

        public int timeTo;
        public float time;

        public float increaseHP;
    }

    [System.Serializable]
    public class Tier22
    {
        public float interval;

        public float healPercent;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float healPercent;
    }

    [System.Serializable]
    public class Tier24
    {
        public float diminisherTD;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public int killTo;
        public int kill;

        public float multiplierHP;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float hpThreshold;

        public float multiplierHI;

        public float duration;

        public float increaseHP;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public float increaseHP;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public float maxTD;

        public float diminisherTD;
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

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            ps.healthVariables.maxHealth *= tier1.multiplierHP;
            ps.healthVariables.health *= tier1.multiplierHP;
        }
        else if (ID == 1)
        {
            tier21.activated = true;
        }
        else if (ID == 2)
        {
            Healing22();
        }
        else if (ID == 3)
        {
            tier23.activated = true;
        }
        else if (ID == 4)
        {
            ps.multiplierVariables.diminisherTD -= tier24.diminisherTD;
        }
        else if (ID == 5)
        {
            tier31.activated = true;
        }
        else if (ID == 6)
        {
            tier32.activated = true;

            tier22.healPercent += tier32.increaseHP;
        }
        else if (ID == 7)
        {
            tier33.activated = true;
        }
        else if (ID == 8)
        {
            tier34.activated = true;

            ps.multiplierVariables.diminisherTD -= tier34.diminisherTD;
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    #region HP Increase 21
    private void HPIncrease21()
    {
        tier21.time += Time.deltaTime;

        if (tier21.time >= tier21.timeTo)
        {
            tier21.time = 0;
            ps.healthVariables.maxHealth *= tier21.increaseHP;
            ps.healthVariables.health *= tier21.increaseHP;
        }
    }
    #endregion

    #region Healing 22
    private void Healing22()
    {
        StartCoroutine(HealCoroutine());
    }

    private IEnumerator HealCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(tier22.interval);

            if (ps.healthVariables.health < ps.healthVariables.maxHealth)
            {
                ps.healthVariables.health += ps.healthVariables.maxHealth * tier22.healPercent;

                if (ps.healthVariables.health > ps.healthVariables.maxHealth)
                {
                    ps.healthVariables.health = ps.healthVariables.maxHealth;
                }
            }
        }
    }
    #endregion

    #region Half From EXP 23
    public void HealFromEXP23()
    {
        if (ps.healthVariables.health < ps.healthVariables.maxHealth)
        {
            ps.healthVariables.health += ps.healthVariables.maxHealth * tier23.healPercent;

            if (ps.healthVariables.health > ps.healthVariables.maxHealth)
            {
                ps.healthVariables.health = ps.healthVariables.maxHealth;
            }
        }
    }
    #endregion

    #region Add kill 31
    public void AddKill31()
    {
        tier31.kill++;

        if (tier31.kill >= tier31.killTo)
        {
            tier31.kill = 0;
            ps.healthVariables.maxHealth *= tier31.multiplierHP;
            ps.healthVariables.health *= tier31.multiplierHP;
        }
    }
    #endregion

    #region Extra Heal 32
    public void ExtraHeal32()
    {
        StartCoroutine(ExtraHealCoroutine());
    }

    private IEnumerator ExtraHealCoroutine()
    {
        float currentMultiplier = tier22.interval * tier32.multiplierHI;

        tier22.interval -= currentMultiplier;

        yield return new WaitForSeconds(tier32.duration);

        tier22.interval += currentMultiplier;
    }
    #endregion

    #region Increase HP When Lvl Up 33
    public void IncreaseHPWhenLvlUp33()
    {
        ps.healthVariables.maxHealth *= tier33.increaseHP;
        ps.healthVariables.health *= tier33.increaseHP;
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    void Update()
    {
        if (tier21.activated)
        {
            HPIncrease21();
        }
    }

    public static Vitality instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
