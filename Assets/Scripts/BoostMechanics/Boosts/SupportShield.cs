using System.Collections;
using UnityEngine;

public class SupportShield : MonoBehaviour, IBoost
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
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public int AtkCount;
        public float degreesCount;

        public float delayBetweenAtk;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public int killsTo;

        public float visionMultiplier;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public int baseKillsTo;
        public int killsTo;

        public int maxStacks;
        public int stacks;

        public float multiplier;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier31
    {
        public int decreaseTime;
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float visionMultiplier;

        public float duration;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;
        
        public int killsTo;

        public bool isWork;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public int baseTimeTo;
        public int timeTo;

        public int maxStacks;
        public int stacks;

        public float icncreaseCritDMG;

        public bool isWork;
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

    public bool shield;
    public int timeToShieldSpawn;
    public float time;

    public int kills;

    public GameObject playerObject;
    public GameObject shieldObject;
    public float radius;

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
            tier22.activated = true;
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
            timeToShieldSpawn -= tier31.decreaseTime;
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

    void Update()
    {
        SupportShieldWork();

        if (tier23.activated)
        {
            VisionMultiplier();
        }

        if (tier24.activated)
        {
            CommonMultiplier();
        }

        if (tier33.activated)
        {
            BackShot();
        }

        if (tier34.activated)
        {
            IncreaseCritDMG();
        }
    }

    #region Shield Work
    private void SupportShieldWork()
    {
        if (tier1.activated)
        {
            if (time >= timeToShieldSpawn && !shield)
            {
                shield = true;
                shieldObject.SetActive(shield);

                if (tier21.activated)
                {
                    AttractingExperience();
                }
            }
            else if (time < timeToShieldSpawn && shield)
            {
                shield = false;
                kills = 0;
                shieldObject.SetActive(shield);

                if (tier22.activated)
                {
                    StartCoroutine(CycloneRoutine());
                }

                if (tier32.activated)
                {
                    StartCoroutine(VisionOnDeactivation());
                }
            }

            shieldObject.transform.position = new Vector2(playerObject.transform.position.x + radius, playerObject.transform.position.y + radius);
        }

        time += Time.deltaTime;
    }
    #endregion

    #region Attracting Experience 21
    private void AttractingExperience()
    {
        ExperienceGain[] allEXP = FindObjectsByType<ExperienceGain>(FindObjectsSortMode.None);

        foreach (ExperienceGain exp in allEXP)
        {
            exp.IsGo();
        }
    }
    #endregion

    #region Attack Cyclone 22
    private IEnumerator CycloneRoutine()
    {
        float angleStep = tier22.degreesCount / tier22.AtkCount;
        float currentAngle = 0;

        for (int i = 0; i < tier22.AtkCount; i++)
        {
            float atkDirX = Mathf.Cos(currentAngle * Mathf.Deg2Rad);
            float atkDirY = Mathf.Sin(currentAngle * Mathf.Deg2Rad);
            Vector2 atkDirection = new Vector2(atkDirX, atkDirY);

            float rotZ = Mathf.Atan2(atkDirection.y, atkDirection.x) * Mathf.Rad2Deg;
            Quaternion atkRot = Quaternion.Euler(0, 0, rotZ);

            GameObject tmpAtk = Instantiate(Redirector.instance.attackPref, PlayerStats.instance.transform.position, atkRot);

            Swing ss = tmpAtk.GetComponent<Swing>();
            if (ss != null) ss.pos = PlayerStats.instance.transform.position;

            currentAngle += angleStep;

            yield return new WaitForSeconds(tier22.delayBetweenAtk);
        }
    }
    #endregion

    #region Vision Multiplier 23
    private void VisionMultiplier()
    {
        if (shield && !tier23.isWork)
        {
            if (kills >= tier23.killsTo)
            {
                tier23.isWork = true;
                PlayerStats.instance.multiplierVariables.multiplierVR += tier23.visionMultiplier;
                PlayerBoosts.instance.SetVisionMultiplier();
            }
        }
        else if (!shield && tier23.isWork)
        {
            tier23.isWork = false;
            PlayerStats.instance.multiplierVariables.multiplierVR -= tier23.visionMultiplier;
            PlayerBoosts.instance.SetVisionMultiplier();
        }
    }
    #endregion

    #region Common Multiplier 24
    private void CommonMultiplier()
    {
        if (shield)
        {
            if (kills >= tier24.killsTo)
            {
                if (tier24.stacks < tier24.maxStacks)
                {
                    tier24.isWork = true;

                    tier24.stacks++;

                    tier24.killsTo += tier24.baseKillsTo;

                    SetMultiplers(tier24.multiplier);
                }
            }
        }
        else if (!shield && tier24.isWork)
        {
            tier24.isWork = false;

            SetMultiplers(-(tier24.multiplier * tier24.stacks));

            tier24.stacks = 0;

            tier24.killsTo = tier24.baseKillsTo;
        }
    }

    private void SetMultiplers(float multiplier)
    {
        PlayerStats.MultiplierVariables psmv = PlayerStats.instance.multiplierVariables;

        psmv.multiplierSP += multiplier;
        psmv.multiplierVR += multiplier;
        psmv.multiplierDMG += multiplier;
        psmv.multiplierFR += multiplier;
        psmv.multiplierASP += multiplier;
        psmv.multiplierASZ += multiplier;
    }
    #endregion

    #region Vision On Deactivation 32
    private IEnumerator VisionOnDeactivation()
    {
        PlayerStats.instance.multiplierVariables.multiplierVR += tier32.visionMultiplier;
        PlayerBoosts.instance.SetVisionMultiplier();

        yield return new WaitForSeconds(tier32.duration);

        PlayerStats.instance.multiplierVariables.multiplierVR -= tier32.visionMultiplier;
        PlayerBoosts.instance.SetVisionMultiplier();
    }
    #endregion

    #region Back Shot 33
    private void BackShot()
    {
        if (shield && !tier33.isWork)
        {
            if (kills >= tier33.killsTo)
            {
                tier33.isWork = true;
            }
        }
        else if (!shield && tier33.isWork)
        {
            tier33.isWork = false;
        }
    }
    #endregion

    #region Increase Crit DMG 34
    private void IncreaseCritDMG()
    {
        if (shield)
        {
            if (time > tier34.timeTo)
            {
                tier34.isWork = true;

                tier34.stacks++;

                tier34.timeTo += tier34.baseTimeTo;

                PlayerStats.instance.attackVariables.criticalDamage += tier34.icncreaseCritDMG;
            }
        }
        else if (!shield && tier34.isWork)
        {
            tier34.isWork = false;

            PlayerStats.instance.attackVariables.criticalDamage -= tier34.icncreaseCritDMG * tier34.stacks;

            tier34.stacks = 0;

            tier34.timeTo = timeToShieldSpawn + tier34.baseTimeTo;
        }
    }
    #endregion

    #region KOHCTAHT's
    public static SupportShield instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
