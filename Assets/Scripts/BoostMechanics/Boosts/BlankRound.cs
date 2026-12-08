using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BlankRound : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public float multiplierDMG;
        public float multiplierASZ;
    }

    [System.Serializable]
    public class Tier21
    {
        public float multiplierDMG;
        public float multiplierASZ;
        public float diminisherFR;
    }

    [System.Serializable]
    public class Tier22
    {
        public int increaseT;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public int baseKillsTo;
        public int killsTo;
        public int kills;

        public int maxStacks;
        public int stacks;

        public float stackMultiplierDMG;

        public float multiplierASZ;
        public float diminisherFR;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int attacksTo;
        public int attacks;

        public float increaseDamage;
    }

    [System.Serializable]
    public class Tier31
    {
        public float multiplierDMG;
        public float multiplierASP;
        public float diminisherFR;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float multiplierDMG;

        public int increaseT;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public float force;
        public float duration;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public int attacksTo;
        public int attacks;

        public float explosionDMGMultiplier;
        public float explosionRadius;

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

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            ps.attackVariables.damage *= tier1.multiplierDMG;
            ps.multiplierVariables.multiplierASZ += tier1.multiplierASZ;
        }
        else if (ID == 1)
        {
            ps.attackVariables.damage *= tier21.multiplierDMG;
            ps.multiplierVariables.multiplierASZ += tier21.multiplierASZ;
            ps.attackVariables.fireRate *= tier21.diminisherFR;
        }
        else if (ID == 2)
        {
            ps.attackVariables.throughs += tier22.increaseT;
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
            ps.attackVariables.damage *= tier31.multiplierDMG;
            ps.multiplierVariables.multiplierASP += tier31.multiplierASP;
            ps.attackVariables.fireRate *= tier31.diminisherFR;
        }
        else if (ID == 6)
        {
            tier32.activated = true;

            ps.attackVariables.throughs += tier32.increaseT;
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

    #region Add Kills 23
    void Update()
    {
        if (tier23.activated)
        {
            if (ps.attackVariables.isPeacefulTime && tier23.kills > 0)
            {
                ps.multiplierVariables.multiplierDMG -= tier23.stackMultiplierDMG * tier23.stacks;

                tier23.stacks = 0;

                tier23.killsTo = tier23.baseKillsTo;

                tier23.kills = 0;
            }
        }
    }

    public void AddKills23()
    {
        if (tier23.activated)
        {
            tier23.kills++;

            if (tier23.kills >= tier23.killsTo)
            {
                tier23.stacks++;

                tier23.killsTo += tier23.baseKillsTo;

                ps.multiplierVariables.multiplierDMG += tier23.stackMultiplierDMG;
            }
        }
    }
    #endregion

    #region Add Attacks 24 & 34
    public void AddAttacks()
    {
        if (tier24.activated)
        {
            tier24.attacks++;
        }

        if (tier34.activated)
        {
            tier34.attacks++;
        }
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    [SerializeField] private bool gizmosEnabled;

    private void OnDrawGizmosSelected()
    {
        if (gizmosEnabled)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier34.explosionRadius);
        }
    }

    public static BlankRound instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
