using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldenBullets : MonoBehaviour, IBoost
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
        public int icnreaseThroughs;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activation;
        public float increaseFR;
        public float duration;
        public bool isIncrease;

        public int increaseChance;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float explosionDMG;
        public float explosionRadius;

        public Color explosionColor;

        public GameObject explosionPref;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public float lightDuration;

        public GameObject lightPref;
    }

    [System.Serializable]
    public class Tier31
    {
        public float multiplierIncrease;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public int increaseChance;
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

        public float lightDuration;

        public GameObject lightPref;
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

    public int goldenBulletChance;
    public float goldenBulletMultiplier;

    public int throughsIncrease;
    public int goldenBulletChanceStacks;

    public int CurrentGoldenBulletChance() => goldenBulletChance + goldenBulletChanceStacks;

    [HideInInspector] public GradientColorKey[] colorKeys = new GradientColorKey[2];
    [HideInInspector] public GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];

    void Start()
    {
        colorKeys[0].color = new Color32(218, 200, 100, 255); colorKeys[0].time = 0f;
        colorKeys[1].color = new Color32(218, 200, 100, 255); colorKeys[1].time = 1f;

        alphaKeys[0].alpha = 1f; alphaKeys[0].time = 0f;
        alphaKeys[1].alpha = 0f; alphaKeys[1].time = 1f;
    }

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
        }
        else if (ID == 1)
        {
            throughsIncrease += tier21.icnreaseThroughs;
        }
        else if (ID == 2)
        {
            tier22.activation = true;
            goldenBulletChance += tier22.increaseChance;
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
            goldenBulletMultiplier += tier31.multiplierIncrease;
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
        }
        else if (ID == 9)
        {

        }
        else if (ID == 10)
        {

        }
    }
    #endregion

    #region increase FireRate 22
    private Coroutine decayCoroutine;

    public void IncreaseFireRate()
    {
        if (!tier22.isIncrease)
        {
            PlayerStats.instance.multiplierVariables.multiplierFR += tier22.increaseFR;
            tier22.isIncrease = true;
        }

        if (decayCoroutine != null)
        {
            StopCoroutine(decayCoroutine);
        }
        decayCoroutine = StartCoroutine(ResetIncreser());
    }

    private IEnumerator ResetIncreser()
    {
        yield return new WaitForSeconds(tier22.duration);
        PlayerStats.instance.multiplierVariables.multiplierFR -= tier22.increaseFR;
        tier22.isIncrease = false;
    }
    #endregion

    #region KOHCTAHT's
    [SerializeField] private bool gizmosEnabled;

    private void OnDrawGizmosSelected()
    {
        if (gizmosEnabled)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier23.explosionRadius);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(new Vector3(0, 0, 0), tier33.explosionRadius);
        }
    }
    public static GoldenBullets instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
