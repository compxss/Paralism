using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vampirism : MonoBehaviour, IBoost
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
        public float increaseVP;
    }

    [System.Serializable]
    public class Tier22
    {
        public bool activated;

        public int maxStacks;

        public float multiplierVPPerEnemyCount;
        public float currentMultiplier;
    }

    [System.Serializable]
    public class Tier23
    {
        public bool activated;

        public float multiplierVP;
    }

    [System.Serializable]
    public class Tier24
    {
        public bool activated;

        public float diminisherEDMG;
    }

    [System.Serializable]
    public class Tier31
    {
        public bool activated;

        public float maxVampirismHP;

        public float duration;

        public List<OverhealthStacks> activeOverhealthStacks = new List<OverhealthStacks>();

        public class OverhealthStacks
        {
            public float amount;
            public Coroutine timerCoroutine;
        }

        public float GetCurrentOverhealth()
        {
            float total = 0;
            foreach (var stack in activeOverhealthStacks)
            {
                total += stack.amount;
            }
            return total;
        }
    }

    [System.Serializable]
    public class Tier32
    {
        public bool activated;

        public float enemyHPThreshold;

        public float multiplierVP;
    }

    [System.Serializable]
    public class Tier33
    {
        public bool activated;
    }

    [System.Serializable]
    public class Tier34
    {
        public bool activated;

        public float diminisherESP;

        public float duration;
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

    public float vampirismPercent;

    #region Upgrade
    public void Upgrade(int ID)
    {
        if (ID == 0)
        {
            tier1.activated = true;
        }
        else if (ID == 1)
        {
            vampirismPercent += tier21.increaseVP;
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
            tier31.activated = true;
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
        if (tier22.activated)
        {
            if (ps.anotherVariables.countOfEnemyOnScreen <= tier22.maxStacks)
            {
                tier22.currentMultiplier = 1 + ps.anotherVariables.countOfEnemyOnScreen * tier22.multiplierVPPerEnemyCount;
            }
            else
            {
                tier22.currentMultiplier = 1 + tier22.maxStacks * tier22.multiplierVPPerEnemyCount;
            }
        }
    }

    public void Vampirisming(EnemyStats e)
    {
        if (tier1.activated)
        {
            float currentVampirism = e.health.maxHealth * (vampirismPercent + tier22.currentMultiplier);

            EnemyBoosts eS = e.GetComponent<EnemyBoosts>();

            if (tier33.activated)
            {
                float currentVPIncrease = ((ps.healthVariables.maxHealth - ps.healthVariables.health) / ps.healthVariables.maxHealth) * 50;

                currentVampirism = e.health.maxHealth * (vampirismPercent + tier22.currentMultiplier + currentVPIncrease);
            }

            if (tier23.activated)
            {
                if (eS.isCrit)
                {
                    currentVampirism *= tier23.multiplierVP;
                }
            }

            if (tier32.activated)
            {
                if (e.health.health <= e.health.maxHealth * tier32.enemyHPThreshold)
                {
                    currentVampirism *= tier32.multiplierVP;
                }
            }

            if (ps.healthVariables.health <= ps.healthVariables.maxHealth)
            {

                ps.healthVariables.health += currentVampirism;

                if (ps.healthVariables.health > ps.healthVariables.maxHealth)
                {
                    if (tier31.activated)
                    {
                        float excess = ps.healthVariables.health - ps.healthVariables.maxHealth;
                        ps.healthVariables.health = ps.healthVariables.maxHealth;
                        AddOverhealth(excess);
                    }
                    else ps.healthVariables.health = ps.healthVariables.maxHealth;
                }

                if (tier24.activated)
                {
                    if (!eS.isDMGDiminished)
                    {
                        eS.isDMGDiminished = true;
                        e.multiplier.multiplierDMG -= tier24.diminisherEDMG;
                    }
                }

                if (tier34.activated)
                {
                    if (!eS.isSPDiminished)
                    {
                        eS.isSPDiminished = true;
                        StartCoroutine(EnemySPDiminisher(e));
                    }
                }
            }
            else if (tier31.activated)
            {
                AddOverhealth(currentVampirism);
            }
        }
    }

    private IEnumerator EnemySPDiminisher(EnemyStats e)
    {
        e.multiplier.multiplierSP -= tier34.diminisherESP;

        yield return new WaitForSeconds(tier34.duration);

        e.multiplier.multiplierSP += tier34.diminisherESP;
    }

    private void AddOverhealth(float amount)
    {
        float currentTotalOverhealth = tier31.GetCurrentOverhealth();
        float maxAllowedOverhealth = ps.healthVariables.maxHealth * tier31.maxVampirismHP;

        if (currentTotalOverhealth >= maxAllowedOverhealth) return;

        if (currentTotalOverhealth + amount >= maxAllowedOverhealth)
            amount = maxAllowedOverhealth - currentTotalOverhealth;

        Tier31.OverhealthStacks newStack = new Tier31.OverhealthStacks();
        newStack.amount = amount;
        newStack.timerCoroutine = StartCoroutine(RemoveStacksAfterTime(newStack, tier31.duration));

        tier31.activeOverhealthStacks.Add(newStack);
    }

    private IEnumerator RemoveStacksAfterTime(Tier31.OverhealthStacks stack, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (tier31.activeOverhealthStacks.Contains(stack))
            tier31.activeOverhealthStacks.Remove(stack);
    }

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
    }

    public static Vampirism instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
