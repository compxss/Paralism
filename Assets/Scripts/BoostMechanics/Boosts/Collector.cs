using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Collector : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public float multiplierREC;
        public float multiplierSP;
    }

    [System.Serializable]
    public class Tier21
    {
        public bool activated;

        public int multiplierChance;

        public float multiplierEXP;
    }

    [System.Serializable]
    public class Tier22
    {
        public float multiplierREC;
        public float multiplierVR;
        public float diminisherSP;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float mltSPWhenAtk;

        public bool isWork;

        public float multiplierSP;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public float diminisherESP;

        public float despDuration;

        public float multiplierEnASZ;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public int maxStack;
        public float stackDuration;
        public float stackMultiplier;

        public List<float> stackExpirations = new List<float>();

        public float multiplierEXP;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float mltRECWhenAtk;

        public bool isWork;

        public float multiplierREC;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        [HideInInspector] public float multipier;

        public bool isWork;

        public float multiplierSP;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public int kbChance;

        public float force;
        public float duration;

        public float multiplierEnASP;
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
            ps.zonesVariables.radiusEC *= tier1.multiplierREC;
            PlayerBoosts.instance.SetCollectorMultiplier();

            ps.movementVariables.speed *= tier1.multiplierSP;
        }
        else if (ID == 1)
        {
            tier21.activated = true;
        }
        else if (ID == 2)
        {
            ps.zonesVariables.radiusEC *= tier22.multiplierREC;
            PlayerBoosts.instance.SetCollectorMultiplier();

            ps.zonesVariables.visionRadius *= tier22.multiplierVR;
            PlayerBoosts.instance.SetVisionMultiplier();

            ps.movementVariables.speed *= 1 - tier22.diminisherSP;
        }
        else if (ID == 3)
        {
            tier23.activated = true;

            ps.movementVariables.speed *= tier23.multiplierSP;

        }
        else if (ID == 4)
        {
            tier24.activated = true;

            ps.experienceVariables.expSZ *= tier24.multiplierEnASZ;
            ps.attackVariables.attackSize *= tier24.multiplierEnASZ;
        }
        else if (ID == 5)
        {
            tier31.activated = true;

            ps.multiplierVariables.multiplierEXP += tier31.multiplierEXP;
        }
        else if (ID == 6)
        {
            tier32.activated = true;

            ps.zonesVariables.radiusEC *= tier32.multiplierREC;
        }
        else if (ID == 7)
        {
            tier33.activated = true;

            ps.movementVariables.speed *= tier33.multiplierSP;
        }
        else if (ID == 8)
        {
            tier34.activated = true;

            ps.experienceVariables.expSP *= tier34.multiplierEnASP;
            ps.attackVariables.attackSpeed *= tier34.multiplierEnASP;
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
        if (tier23.activated)
        {
            MultiplierSPWhenAttack23();
        }

        if (tier31.stackExpirations.Count > 0)
        {
            if (Time.time >= tier31.stackExpirations[0])
            {
                tier31.stackExpirations.RemoveAt(0);
                SetMultiplier31(-tier31.stackMultiplier);
            }
        }

        if (tier32.activated)
        {
            MultiplierRECWhenAttack32();
        }

        if (tier33.activated)
        {
            MultiplierDMGWhenMove33();
        }
    }

    #region Multiplier Speed When Attack 23
    private void MultiplierSPWhenAttack23()
    {
        if (!ps.attackVariables.isAttackingNow && !tier23.isWork)
        {
            tier23.isWork = true;
            ps.multiplierVariables.multiplierSP += tier23.mltSPWhenAtk;
        }
        else if (ps.attackVariables.isAttackingNow && tier23.isWork)
        {
            tier23.isWork = false;
            ps.multiplierVariables.multiplierSP -= tier23.mltSPWhenAtk;
        }
    }
    #endregion

    #region Add Stack 31
    public void AddStack31()
    {
        if (tier31.stackExpirations.Count <= tier31.maxStack)
        {
            float expireTime = Time.time + tier31.stackDuration;
            tier31.stackExpirations.Add(expireTime);
            SetMultiplier31(tier31.stackMultiplier);
        }
    }

    private void SetMultiplier31(float multiplier)
    {
        ps.multiplierVariables.multiplierDMG += multiplier;
        ps.multiplierVariables.multiplierASP += multiplier;
        ps.multiplierVariables.multiplierASZ += multiplier;
    }
    #endregion

    #region Multiplier RadiusEC When Attack 32
    private void MultiplierRECWhenAttack32()
    {
        if (ps.attackVariables.isAttackingNow && !tier32.isWork)
        {
            tier32.isWork = true;
            ps.multiplierVariables.multiplierREC += tier32.mltRECWhenAtk;
            PlayerBoosts.instance.SetCollectorMultiplier();
        }
        else if (!ps.attackVariables.isAttackingNow && tier32.isWork)
        {
            tier32.isWork = false;
            ps.multiplierVariables.multiplierREC -= tier32.mltRECWhenAtk;
            PlayerBoosts.instance.SetCollectorMultiplier();
        }
    }
    #endregion

    #region Multiplier Damage When Move 33
    private void MultiplierDMGWhenMove33()
    {
        if (ps.movementVariables.isMoving && !tier33.isWork)
        {
            tier33.isWork = true;
            ps.multiplierVariables.multiplierDMG += ps.multiplierVariables.multiplierSP / 2;
            tier33.multipier = ps.multiplierVariables.multiplierSP / 2;
        }
        else if (!ps.movementVariables.isMoving && tier33.isWork)
        {
            tier33.isWork = false;
            ps.multiplierVariables.multiplierDMG -= tier33.multipier;
        }
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    public static Collector instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
