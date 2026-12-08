using UnityEngine;

public class Ricochet : MonoBehaviour, IBoost
{
    #region Tiers
    [System.Serializable]
    public class Tier1
    {
        public bool activated;
        public int aNOR;
    }

    [System.Serializable]
    public class Tier21
    {
        public int increaseRC;

        public int aNOR;
    }

    [System.Serializable]
    public class Tier22
    {
        public float increaseRD;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;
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

        public float multiplierDMG;

        public bool buffingNextAttack;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;

        public int chance;

        public float increaseASP;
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

    public int ricochetChance;

    public float multiplierRD = 1f;
    public float multiplierASZ = 1f;
    public float multiplierASP = 1f;

    public float searchRadius;
    [SerializeField] private LayerMask enemy;

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
            PlayerStats.instance.anotherVariables.allowedNumberOfRicochets = tier1.aNOR;
        }
        else if (ID == 1)
        {
            ricochetChance += tier21.increaseRC;
            PlayerStats.instance.anotherVariables.allowedNumberOfRicochets += tier21.aNOR;
        }
        else if (ID == 2)
        {
            multiplierRD += tier22.increaseRD;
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
        }
        else if (ID == 7)
        {
            tier33.activated = true;

            multiplierASP += tier33.increaseASP;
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

    #region KOHCTAHT's
    [SerializeField] private bool gizmosActivation;

    private void OnDrawGizmosSelected()
    {
        if (gizmosActivation)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0,0,0), searchRadius);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier34.explosionRadius);
        }
    }

    public static Ricochet instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
