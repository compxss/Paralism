using UnityEngine;

public class Player : MonoBehaviour
{
    #region Experience
    public void GetExperiencePoints(int experiencePoints)
    {
        ps.experienceVariables.exp += experiencePoints;
        LevelUp();
    }

    void LevelUp()
    {
        if (ps.experienceVariables.exp >= ps.experienceVariables.amountOfExpToLevelUp)
        {
            Time.timeScale = 0f;
            ScenesManager.instance.boost = true;
            ScenesManager.instance.gameUIVariables.gameUI.SetActive(false);
            ScenesManager.instance.boostUI.SetActive(true);
            ps.experienceVariables.exp = 0;
            ps.experienceVariables.amountOfExpToLevelUp = (int)ps.experienceVariables.amountOfExpToLevelUp * 1.2f;
            ps.experienceVariables.level++;

            if (Vitality.instance.tier33.activated)
            {
                Vitality.instance.IncreaseHPWhenLvlUp33();
            }

            ps.scoresVariables.levels++;
        }
    }
    #endregion

    #region Take Damage
    public void TakeDamage(float damage)
    {
        BloodHarvest bh = BloodHarvest.instance;
        Vitality vit = Vitality.instance;
        Vampirism.Tier31 vam31 = Vampirism.instance.tier31;

        if (SupportShield.instance.shield)
        {
            SupportShield.instance.time = 0;
        }
        else
        {
            #region Vampirism 31
            if (vam31.activated)
            {
                while (damage > 0 && vam31.activeOverhealthStacks.Count > 0)
                {
                    Vampirism.Tier31.OverhealthStacks oldestStack = vam31.activeOverhealthStacks[0];

                    if (damage >= oldestStack.amount)
                    {
                        damage -= oldestStack.amount;
                        StopCoroutine(oldestStack.timerCoroutine);
                        vam31.activeOverhealthStacks.RemoveAt(0);
                    }
                    else
                    {
                        oldestStack.amount -= damage;
                        damage = 0;
                    }
                }
            }
            #endregion

            if (damage > 0)
            {
                #region BloodHarvest 22
                if (bh.tier22.activated)
                {
                    float currentTD = bh.tier22.dMGThreshold * ps.healthVariables.maxHealth;
                    if (damage >= currentTD)
                    {
                        ps.healthVariables.health -= currentTD;
                    }
                    else
                    {
                        ps.healthVariables.health -= damage * ps.multiplierVariables.diminisherTD;
                    }
                }
                #endregion
                #region Vitality 34
                else if (vit.tier34.activated)
                {
                    float currentTD = vit.tier34.maxTD * ps.healthVariables.maxHealth;
                    if (damage >= currentTD && ps.healthVariables.health > ps.healthVariables.maxHealth - currentTD)
                    {
                        ps.healthVariables.health = ps.healthVariables.maxHealth - currentTD;
                    }
                    else
                    {
                        ps.healthVariables.health -= damage * ps.multiplierVariables.diminisherTD;
                    }
                }
                #endregion
                else
                {
                    ps.healthVariables.health -= damage * ps.multiplierVariables.diminisherTD;
                }

                ScenesManager.instance.End(true);

                #region Blood Harvest 32
                if (BloodHarvest.instance.tier32.activated)
                {
                    if (ps.healthVariables.health <= ps.healthVariables.maxHealth * BloodHarvest.instance.tier32.hPThreshold)
                    {
                        BloodHarvest.instance.RepelEnemy();
                    }
                }
                #endregion
                #region Vitality 32
                if (vit.tier32.activated)
                {
                    if (ps.healthVariables.health <= ps.healthVariables.maxHealth * vit.tier32.hpThreshold)
                    {
                        vit.ExtraHeal32();
                    }
                }
                #endregion
            }
        }

        KillStreak.instance.kills = 0;

        SFXSystem.instance.PlayUniqueSound(ps.anotherVariables.hitSound);
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;

        PlayerWeapon.instance.SelectedWeapon();
    }

    public static Player instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
