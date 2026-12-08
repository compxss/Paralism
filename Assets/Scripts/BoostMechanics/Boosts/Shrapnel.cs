using System.Collections.Generic;
using UnityEngine;

public class Shrapnel : MonoBehaviour, IBoost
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
        public float increaseMultiplier;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activation;

        public int maxStacks;
        public float stackDuration;
        public float stackMultiplier;

        public List<float> stackExpirations = new List<float>();
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float force;
        public float duration;
        public float increaseSize;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int chance;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activation;

        public int maxStacks;
        public float stackDuration;
        public float stackMultiplier;

        public List<float> stackExpirations = new List<float>();
    }

    [System.Serializable]
    public class Tier32
    {
        public int icnreaseThroughs;
        public float increaseBulletSpeed;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public float explosionDMG;
        public float explosionRadius;

        public Color explosionColor;

        public GameObject explosionPref;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public int shrapnelTo;
        public int shrapnelNow;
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

    public float dmgMultiplier;
    public float szMultiplier;
    public float spMultiplier;
    public int throughsIncrease;

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
        }
        else if (ID == 1)
        {
            dmgMultiplier += tier21.increaseMultiplier;
        }
        else if (ID == 2)
        {
            tier22.activation = true;
        }
        else if (ID == 3)
        {
            tier23.activated = true;
            szMultiplier += tier23.increaseSize;
        }
        else if (ID == 4)
        {
            tier24.activated = true;
        }
        else if (ID == 5)
        {
            tier31.activation = true;
        }
        else if (ID == 6)
        {
            throughsIncrease += tier32.icnreaseThroughs;
            spMultiplier += tier32.increaseBulletSpeed;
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

    #region 22 Stack Mechanics
    public void AddStack22()
    {
        if (tier22.stackExpirations.Count <= tier22.maxStacks)
        {
            float expireTime = Time.time + tier22.stackDuration;
            tier22.stackExpirations.Add(expireTime);
            PlayerStats.instance.multiplierVariables.multiplierFR += tier22.stackMultiplier;
        }
    }
    #endregion

    #region 31 Stack Mechanics
    public float GetCurrentStackMultiplier31() => tier31.stackMultiplier * tier31.stackExpirations.Count;

    public void AddStack31()
    {
        if (tier31.stackExpirations.Count <= tier31.maxStacks)
        {
            float expireTime = Time.time + tier31.stackDuration;
            tier31.stackExpirations.Add(expireTime);
        }
    }
    #endregion

    #region KOHCTAHT's
    void Update()
    {
        if (tier22.stackExpirations.Count > 0)
        {
            if (Time.time >= tier22.stackExpirations[0])
            {
                tier22.stackExpirations.RemoveAt(0);
                PlayerStats.instance.multiplierVariables.multiplierFR -= tier22.stackMultiplier;
            }
        }

        if (tier31.stackExpirations.Count > 0)
        {
            if (Time.time >= tier31.stackExpirations[0])
            {
                tier31.stackExpirations.RemoveAt(0);
            }
        }
    }

    [SerializeField] private bool gizmosEnabled;

    private void OnDrawGizmosSelected()
    {
        if (gizmosEnabled)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier33.explosionRadius);
        }
    }

    public static Shrapnel instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
