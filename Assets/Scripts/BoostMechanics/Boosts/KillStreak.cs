using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillStreak : MonoBehaviour, IBoost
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

        public float speedMultiplier;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier22
    {
        public int decreaseKTE;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float timeToIncrease;
        public float time;

        public float damageIncrease;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public float duration;
        public bool mayAtk;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public float radiusECMultiplier;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier32
    {
        public float increaseMultiplier;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public int multiplierKTE;

        public float damageWhenMiss;

        public bool isWork1;
        public bool isWork21;
        public bool isWork23;
        public bool isWork31;

        public float time23;

        public GameObject effectPref;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool mayAtk;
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

    public int killsToEnhance;
    public int kills;

    public float commonMultiplier = 1;

    public bool isWork;

    public float firerateMultiplier;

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
        }
        else if (ID == 2)
        {
            killsToEnhance -= tier22.decreaseKTE;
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
            commonMultiplier += tier32.increaseMultiplier;
        }
        else if (ID == 7)
        {
            tier33.activated = true;
        }
        else if (ID == 8)
        {
            tier24.mayAtk = tier34.mayAtk;
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    private void Update()
    {
        KillStreakWork();
    }

    private void KillStreakWork()
    {
        if (tier1.activated)
        {
            GivesMultiplier();

            if (tier33.activated)
            {
                GivesMultiplier33();
            }
        }
    }

    #region Base Gives Multiplier
    private void GivesMultiplier()
    {
        if (kills >= killsToEnhance)
        {
            if (!isWork)
            {
                isWork = true;
                ps.multiplierVariables.multiplierFR += firerateMultiplier + commonMultiplier;
                cMFR1 = firerateMultiplier + commonMultiplier;
                ps.GetComponent<TrailRenderer>().enabled = true;
            }

            if (tier21.activated && !tier21.isWork)
            {
                tier21.isWork = true;
                ps.multiplierVariables.multiplierSP += tier21.speedMultiplier + commonMultiplier;
                cMSP1 = tier21.speedMultiplier + commonMultiplier;
            }

            if (tier31.activated && !tier31.isWork)
            {
                tier31.isWork = true;

                ps.multiplierVariables.multiplierREC += tier31.radiusECMultiplier + commonMultiplier;
                PlayerBoosts.instance.SetCollectorMultiplier();
                cMREC1 = tier31.radiusECMultiplier + commonMultiplier;
            }

            tier23.time += Time.deltaTime;
            if (tier23.activated && tier23.time > tier23.timeToIncrease)
            {
                if (!tier23.isWork)
                {
                    ps.multiplierVariables.multiplierDMG += tier23.damageIncrease + commonMultiplier;
                    tier23.isWork = true;
                }
            }
        }
        else if (kills < killsToEnhance)
        {
            if (isWork)
            {
                isWork = false;
                ps.multiplierVariables.multiplierFR -= cMFR1;
                ps.GetComponent<TrailRenderer>().enabled = false;

                if (tier24.activated)
                {
                    PlayerBoosts.instance.ActivatePhantomMode(tier24.duration, tier24.mayAtk);
                }
            }

            if (tier21.activated && tier21.isWork)
            {
                tier21.isWork = false;
                ps.multiplierVariables.multiplierSP -= cMSP1;
            }

            if (tier31.activated && tier31.isWork)
            {
                tier31.isWork = false;
                ps.multiplierVariables.multiplierREC -= cMREC1;
                PlayerBoosts.instance.SetCollectorMultiplier();
            }

            if (tier23.activated && tier23.isWork)
            {
                ps.multiplierVariables.multiplierDMG -= tier23.damageIncrease + commonMultiplier;
                tier23.isWork = false;
            }
        }
    }
    #endregion

    #region Gives Multiplier tier33
    private void GivesMultiplier33()
    {
        if (kills > killsToEnhance * tier33.multiplierKTE)
        {
            if (!tier33.isWork1)
            {
                tier33.isWork1 = true;
                ps.multiplierVariables.multiplierFR += firerateMultiplier + commonMultiplier;
                cMFR33 = firerateMultiplier + commonMultiplier;

                tier33.effectPref.SetActive(true);
            }

            if (tier21.activated && !tier33.isWork21)
            {
                tier33.isWork21 = true;
                ps.multiplierVariables.multiplierSP += tier21.speedMultiplier + commonMultiplier;
                cMSP33 = tier21.speedMultiplier + commonMultiplier;
            }

            if (tier31.activated && !tier33.isWork31)
            {
                tier33.isWork31 = true;
                ps.multiplierVariables.multiplierREC += firerateMultiplier + commonMultiplier;
                PlayerBoosts.instance.SetCollectorMultiplier();
                cMREC33 = tier31.radiusECMultiplier + commonMultiplier;
            }

            tier33.time23 += Time.deltaTime;
            if (tier23.activated && tier33.time23 > tier23.timeToIncrease)
            {
                if (!tier33.isWork23)
                {
                    ps.multiplierVariables.multiplierDMG += tier23.damageIncrease + commonMultiplier;
                    tier33.isWork23 = true;
                }
            }
        }
        else if (kills < killsToEnhance * tier33.multiplierKTE)
        {
            if (tier33.isWork1)
            {
                tier33.isWork1 = false;
                ps.multiplierVariables.multiplierFR -= cMFR33;
                ps.GetComponent<TrailRenderer>().enabled = false;

                ps.healthVariables.health -= ps.healthVariables.health * tier33.damageWhenMiss;
            }

            if (tier21.activated && tier33.isWork21)
            {
                tier33.isWork21 = false;
                ps.multiplierVariables.multiplierSP -= cMSP33;
            }

            if (tier31.activated && tier33.isWork31)
            {
                tier33.isWork31 = false;
                ps.multiplierVariables.multiplierREC -= cMREC33;
                PlayerBoosts.instance.SetCollectorMultiplier();
            }

            if (tier23.activated && tier33.isWork23)
            {
                ps.multiplierVariables.multiplierDMG -= tier23.damageIncrease + commonMultiplier;
                tier33.isWork23 = false;
            }
        }
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    private float cMFR1 = 1;
    private float cMSP1 = 1;
    private float cMREC1 = 1;

    private float cMFR33 = 1;
    private float cMSP33 = 1;
    private float cMREC33 = 1;

    public static KillStreak instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
