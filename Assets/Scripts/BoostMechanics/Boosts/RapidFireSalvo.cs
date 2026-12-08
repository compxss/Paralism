using UnityEngine;

public class RapidFireSalvo : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public float fRMultiplier;
        public float aSPMultiplier;
    }

    [System.Serializable]
    public class Tier21
    {
        public float fRMultiplier;
        public float aSPMultiplier;
        public float dMGDiminisher;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public bool isWork;

        public int baseAttacksTo;
        public int attacksTo;
        public int attacks;

        public int maxStacks;
        public int stacks;

        public float multiplierStackFR;

        public float diminisherDMG;
    }

    [System.Serializable]
    public class Tier23
    {
        public int increaseNOB;
        public float fRDiminisher;
        public float dMGDiminisher;
    }

    [System.Serializable]
    public class Tier24
    {
        public int increaseAPS;

        public float fRDiminisher;
        public float dMGDiminisher;
    }

    [System.Serializable]
    public class Tier31
    {
        public float multiplierFR;
        public float diminisherDMG;

        public float increaseAccu;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public int attacksTo;
        public int attacks;

        public int attacksOnSpiral;
    }

    [System.Serializable]
    public class Tier33
    {
        public int increaseNOB;
        public float fRDiminisher;
        public float dMGDiminisher;
    }

    [System.Serializable]
    public class Tier34
    {
        public int increaseAPS;

        public float fRDiminisher;
        public float dMGDiminisher;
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
            ps.attackVariables.fireRate *= 1 - tier1.fRMultiplier;
            ps.attackVariables.attackSpeed *= tier1.aSPMultiplier;
        }
        else if (ID == 1)
        {
            ps.attackVariables.fireRate *= 1 - tier21.fRMultiplier;
            ps.attackVariables.attackSpeed *= tier21.aSPMultiplier;
            ps.attackVariables.damage *= 1 - tier21.dMGDiminisher;
        }
        else if (ID == 2)
        {
            tier22.activated = true;

            ps.attackVariables.damage *= 1 - tier22.diminisherDMG;
        }
        else if (ID == 3)
        {
            ps.attackVariables.numberOfBursts += tier23.increaseNOB;
            ps.attackVariables.fireRate *= tier23.fRDiminisher;
            ps.attackVariables.damage *= 1 - tier23.dMGDiminisher;
        }
        else if (ID == 4)
        {
            ps.attackVariables.attackPerShot += tier24.increaseAPS;
            ps.attackVariables.fireRate *= tier24.fRDiminisher;
            ps.attackVariables.damage *= 1 - tier24.dMGDiminisher;
        }
        else if (ID == 5)
        {
            ps.attackVariables.fireRate *= 1 - tier31.multiplierFR;
            ps.attackVariables.damage *= 1 - tier31.diminisherDMG;

            ps.attackVariables.accuracy += tier31.increaseAccu;
        }
        else if (ID == 6)
        {
            tier32.activated = true;
        }
        else if (ID == 7)
        {
            ps.attackVariables.numberOfBursts += tier33.increaseNOB;
            ps.attackVariables.fireRate *= tier33.fRDiminisher;
            ps.attackVariables.damage *= 1 - tier33.dMGDiminisher;
        }
        else if (ID == 8)
        {
            ps.attackVariables.attackPerShot += tier34.increaseAPS;
            ps.attackVariables.fireRate *= tier34.fRDiminisher;
            ps.attackVariables.damage *= 1 - tier34.dMGDiminisher;

        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    #region Attacks 22 & 32
    void Update()
    {
        if (tier22.activated)
        {
            if (!ps.attackVariables.isAttackingNow && tier22.attacks > 0)
            {
                tier22.isWork = false;

                ps.multiplierVariables.multiplierFR -= tier22.multiplierStackFR * tier22.stacks;

                tier22.stacks = 0;

                tier22.attacksTo = tier22.baseAttacksTo;

                tier22.attacks = 0;
            }
        }
    }

    public void AddAttacks()
    {
        if (ps.attackVariables.isAttackingNow)
        {
            if (tier22.activated)
            {
                tier22.attacks++;

                if (tier22.attacks >= tier22.attacksTo)
                {
                    if (tier22.stacks < tier22.maxStacks)
                    {
                        tier22.isWork = true;

                        tier22.stacks++;

                        tier22.attacksTo += tier22.baseAttacksTo;

                        ps.multiplierVariables.multiplierFR += tier22.multiplierStackFR;
                    }
                }
            }

            if (tier32.activated)
            {
                tier32.attacks++;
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

    public static RapidFireSalvo instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
