using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    #region Variables
    public GameObject deathEffect;
    public GameObject experience;

    [HideInInspector] public AttackTypes atkType;
    #endregion

    #region Health System
    public void Health()
    {
        Instantiate(deathEffect, transform.position, Quaternion.identity);
        GameObject expP = Instantiate(experience, transform.position, Quaternion.identity);
        ExperienceGain experienceGain = expP.GetComponent<ExperienceGain>();
        experienceGain.EnterScale(es.another.experiencePoints);

        if (TryGetComponent<CentipedeSegment>(out var css))
        {
            css.Die();
        }

        PlayerBoosts.instance.RegisterEnemyKill();


        Redirector.instance.SpawnShrapnel(transform);
        switch (atkType)
        {
            case AttackTypes.Shrapnel:

                Shrapnel.instance.AddStack31();

                break;
        }

        KillStreak.instance.kills++;
        if (SupportShield.instance.shield)
        {
            SupportShield.instance.kills++;
        }

        if (Vitality.instance.tier31.activated)
        {
            Vitality.instance.AddKill31();
        }

        BlankRound.instance.AddKills23();

        if (eb.isInfected)
        {
            if (Infection.instance.tier34.activated)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, Infection.instance.tier34.radius, gameObject.layer);

                for (int i = 0; i < enemies.Length; i++)
                {
                    if (enemies[i] == null) continue;

                    EnemyBoosts _eS = enemies[i].GetComponent<EnemyBoosts>();

                    if (_eS.gameObject == gameObject) continue;

                    _eS.ActivatedInfectionTimer();
                    Infection.instance.OneOff(_eS);
                }

                GameObject expl = Instantiate(Infection.instance.tier34.effect, transform.position, Quaternion.identity);
            }
            else if (Infection.instance.tier24.activated)
            {
                int randomIndex = Random.Range(0, 100);
                if (randomIndex <= Infection.instance.tier24.chance + eb.increaseInfectingChance)
                {
                    Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, Infection.instance.tier24.radius, gameObject.layer);

                    List<Collider2D> validEnemies = new List<Collider2D>();
                    foreach (var col in enemies)
                    {
                        if (col != null && col.gameObject != gameObject)
                        {
                            validEnemies.Add(col);
                        }
                    }

                    if (validEnemies.Count > 0)
                    {
                        randomIndex = Random.Range(0, validEnemies.Count);
                        EnemyBoosts _eS = validEnemies[randomIndex].GetComponent<EnemyBoosts>();

                        if (_eS != null)
                        {
                            _eS.ActivatedInfectionTimer();
                            Infection.instance.OneOff(_eS);
                        }
                    }
                }
            }

            if (Infection.instance.tier33.activated && eb.thirdStageOfInfection)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, Infection.instance.tier33.explosionRadius, gameObject.layer);

                for (int i = 0; i < enemies.Length; i++)
                {
                    EnemyHealth _eS = enemies[i].GetComponent<EnemyHealth>();

                    if (_eS == this) continue;

                    _eS.GetComponent<EnemyTakeDamage>().TakeDamage(Infection.instance.tier33.explosionDMG, Infection.instance.atkType, Infection.instance.floatingTextColor);
                }

                GameObject expl = Instantiate(Infection.instance.tier33.explosionPref, transform.position, Quaternion.identity);

                expl.transform.localScale = new Vector2(
                    Infection.instance.tier33.explosionRadius * 2,
                    Infection.instance.tier33.explosionRadius * 2);
                expl.GetComponent<ExplosionAnim>().explosionColor = Infection.instance.tier33.explosionColor;
            }
        }

        PlayerStats.instance.scoresVariables.kills++;
        if (es.another.isBoss)
        {
            PlayerStats.instance.scoresVariables.bossesKills++;
        }

        Destroy(gameObject);
    }
    #endregion

    #region KOHCTAHT's
    private EnemyStats es;
    private EnemyBoosts eb;

    void Start()
    {
        es = GetComponent<EnemyStats>();
        eb = GetComponent<EnemyBoosts>();

        es.health.maxHealth = es.health.health;
    }
    #endregion
}
