using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Swing : MonoBehaviour
{
    #region Variables
    public AttackTypes atkType = AttackTypes.Default;

    public float multiplierSP = 1f;
    public float multiplierSZ = 1f;

    public float damage;
    private Vector2 attackRange;
    private float angle;
    [HideInInspector] public Vector2 pos;
    public LayerMask enemy;

    private int enemiesPierced;

    private float fadeTime;
    public float fadeSpeed;

    private List<EnemyTakeDamage> hitedEnemy = new List<EnemyTakeDamage>();

    [HideInInspector] public Color32 floatingTextColor = new Color32(255, 255, 255, 255);

    public GameObject hitEffect;

    [SerializeField] private GameObject pref;


    private Ricochet ric;
    [HideInInspector] public bool isRicochet;
    [HideInInspector] public int allowedNumberOfRicochets;
    [HideInInspector] public bool garantRicochet;

    [HideInInspector] public bool isShrapnel;
    [HideInInspector] public float shrapnelMultiplier = 1f;

    [HideInInspector] public bool isGoldenBullet;
    [HideInInspector] public float goldenBulletMultiplier = 1f;

    [HideInInspector] public bool isInfection;
    public GameObject infectionEffect;

    private PlayerStats ps;
    #endregion

    #region OnStart
    void Start()
    {
        ps = PlayerStats.instance;
        ric = Ricochet.instance;

        Calculation();
        Damaging();
        Destroy(gameObject, fadeTime);
    }

    private void Calculation()
    {
        damage = ps.attackVariables.damage * ps.multiplierVariables.multiplierDMG;
        attackRange = new Vector2(
            ps.attackVariables.attackSize.x * ps.multiplierVariables.multiplierASZ * multiplierSZ,
            ps.attackVariables.attackSpeed * ps.multiplierVariables.multiplierASP * multiplierSP);
        angle = ps.transform.rotation.z;
        fadeTime = ps.attackVariables.fireRate / ps.multiplierVariables.multiplierFR - ps.attackVariables.fireRate / ps.multiplierVariables.multiplierFR * fadeSpeed;

        allowedNumberOfRicochets += ps.anotherVariables.allowedNumberOfRicochets;
        if (ric.tier32.buffingNextAttack) damage *= ric.tier32.multiplierDMG;
        damage *= shrapnelMultiplier * goldenBulletMultiplier;
    }
    #endregion

    #region Damaging
    private void Damaging()
    {
        Vector2 lookDirection = transform.up;
        float offsetDistance = (attackRange.y * 0.5f) + 0.2f;
        Vector2 finalAttackCenter = pos + (lookDirection * offsetDistance);

        transform.position = finalAttackCenter;

        Collider2D[] enemies = Physics2D.OverlapCapsuleAll(finalAttackCenter, attackRange, CapsuleDirection2D.Vertical, angle, enemy);

        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyTakeDamage eS = enemies[i].GetComponent<EnemyTakeDamage>();

            if (hitedEnemy.Contains(eS)) continue;
            hitedEnemy.Add(eS);

            GoldenBulletSet(eS);
            BlankRoundSet(eS);

            if (eS.GetComponent<EnemyBoosts>().hits == 0 && damage > eS.GetComponent<EnemyStats>().health.maxHealth)
            {
                if (ric.tier24.activated) garantRicochet = true;
            }

            if (eS.GetComponent<EnemyStats>().health.health <= damage)
            {
                if (ric.tier32.activated) if (isRicochet) ric.tier32.buffingNextAttack = true;
            }

            eS.TakeDamage(damage, atkType, floatingTextColor);

            RicochetActivation(eS);
            ShrapnelSet(eS);

            if (ric.tier34.activated)
            {
                if (isRicochet && allowedNumberOfRicochets >= 0)
                {
                    Collider2D[] enemies2 = Physics2D.OverlapCircleAll(eS.transform.position, ric.tier34.explosionRadius, enemy);
                    for (int i2 = 0; i2 < enemies2.Length; i2++)
                    {
                        EnemyTakeDamage _eS = enemies2[i2].GetComponent<EnemyTakeDamage>();

                        if (_eS == eS) continue;

                        _eS.TakeDamage(damage, atkType, ric.tier34.explosionColor);
                    }

                    GameObject expl = Instantiate(ric.tier34.explosionPref, eS.transform.position, Quaternion.identity);

                    expl.transform.localScale = new Vector2(
                        ric.tier34.explosionRadius * 2,
                        ric.tier34.explosionRadius * 2);
                    expl.GetComponent<ExplosionAnim>().explosionColor = ric.tier34.explosionColor;
                }
            }

            GameObject ht = Instantiate(hitEffect, transform.position, Quaternion.identity);

            InfectionSet(eS, ht);

            enemiesPierced++;
        }
        transform.localScale = attackRange;
        GetComponent<SwingAnim>().SlashAnim(fadeTime);
    }

    #region Boosts
    #region Shrapnel
    private void ShrapnelSet(EnemyTakeDamage eS)
    {
        Shrapnel spl = Shrapnel.instance;

        if (spl.tier22.activation && isShrapnel)
        {
            spl.AddStack22();
        }

        if (spl.tier23.activated && isShrapnel && eS.TryGetComponent<EnemyControl>(out var ec))
        {
            ec.ApplyKnockback(
                transform.up,
                spl.tier23.force,
                spl.tier23.duration);
        }

        if (spl.tier33.activated && isShrapnel)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(eS.transform.position, spl.tier33.explosionRadius, enemy);
            for (int i = 0; i < enemies.Length; i++)
            {
                EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                if (_eS == eS) continue;

                _eS.TakeDamage(spl.tier33.explosionDMG, atkType, floatingTextColor);
            }

            GameObject expl = Instantiate(spl.tier33.explosionPref, transform.position, Quaternion.identity);

            expl.transform.localScale = new Vector2(
                spl.tier33.explosionRadius * 2,
                spl.tier33.explosionRadius * 2);
            expl.GetComponent<ExplosionAnim>().explosionColor = spl.tier33.explosionColor;
        }
    }
    #endregion

    #region Golden Bullet
    private void GoldenBulletSet(EnemyTakeDamage eS)
    {
        GoldenBullets gd = GoldenBullets.instance;

        if (eS.GetComponent<EnemyStats>().health.health <= damage)
        {
            if (gd.tier23.activated && isGoldenBullet)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, gd.tier23.explosionRadius, enemy);
                for (int i = 0; i < enemies.Length; i++)
                {
                    EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                    if (_eS == eS) continue;

                    _eS.TakeDamage(gd.tier23.explosionDMG, atkType, floatingTextColor);

                    if (gd.tier33.activated)
                    {
                        Collider2D[] enemies2 = Physics2D.OverlapCircleAll(transform.position, gd.tier33.explosionRadius, enemy);
                        for (int i2 = 0; i2 < enemies2.Length; i2++)
                        {
                            EnemyTakeDamage _eS2 = enemies2[i2].GetComponent<EnemyTakeDamage>();

                            if (_eS2 == eS) continue;

                            _eS2.TakeDamage(gd.tier33.explosionDMG, atkType, floatingTextColor);
                        }

                        GameObject expl2 = Instantiate(gd.tier33.explosionPref, transform.position, Quaternion.identity);

                        expl2.transform.localScale = new Vector2(
                            gd.tier33.explosionRadius * 2,
                            gd.tier33.explosionRadius * 2);
                        expl2.GetComponent<ExplosionAnim>().explosionColor = gd.tier33.explosionColor;
                    }
                }

                GameObject expl = Instantiate(gd.tier23.explosionPref, transform.position, Quaternion.identity);

                expl.transform.localScale = new Vector2(
                    gd.tier23.explosionRadius * 2,
                    gd.tier23.explosionRadius * 2);
                expl.GetComponent<ExplosionAnim>().explosionColor = gd.tier23.explosionColor;
            }

            if (gd.tier22.activation)
            {
                gd.IncreaseFireRate();
            }
        }

        if (gd.tier24.activated)
        {
            GameObject light = Instantiate(gd.tier24.lightPref, eS.transform.position, eS.transform.rotation);
            Destroy(light, gd.tier24.lightDuration);

            if (gd.tier34.activated)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(eS.transform.position, light.GetComponent<Light2D>().pointLightOuterRadius, enemy);
                for (int i = 0; i < enemies.Length; i++)
                {
                    EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                    GameObject lightPref = Instantiate(gd.tier34.lightPref, _eS.transform);
                    Destroy(lightPref, gd.tier34.lightDuration);
                }
            }
        }
    }
    #endregion

    #region Blank Round
    private void BlankRoundSet(EnemyTakeDamage eS)
    {
        BlankRound br = BlankRound.instance;

        if (br.tier33.activated && eS.TryGetComponent<EnemyControl>(out var ec))
        {
            ec.ApplyKnockback(
                transform.up,
                br.tier33.force,
                br.tier33.duration);
        }

        if (br.tier24.attacks >= br.tier24.attacksTo)
        {
            br.tier24.attacks = 0;

            damage *= br.tier24.increaseDamage;
        }

        if (br.tier32.activated)
        {
            damage *= (1 + br.tier32.multiplierDMG * enemiesPierced);
        }

        if (br.tier34.attacks >= br.tier34.attacksTo)
        {
            br.tier34.attacks = 0;

            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, br.tier34.explosionRadius, enemy);
            for (int i = 0; i < enemies.Length; i++)
            {
                EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

                _eS.TakeDamage(damage / br.tier34.explosionDMGMultiplier, atkType, floatingTextColor);
            }

            GameObject ht = Instantiate(br.tier34.explosionPref, transform.position, Quaternion.identity);
        }
    }
    #endregion

    #region Infection
    private void InfectionSet(EnemyTakeDamage eS, GameObject ht)
    {
        if (isInfection)
        {
            EnemyBoosts esb = eS.GetComponent<EnemyBoosts>();

            esb.ActivatedInfectionTimer();
            Infection.instance.HitEffect(ht);
            Infection.instance.OneOff(esb);
        }
    }
    #endregion
    #endregion
    #endregion

    #region Ricochet
    #region Ricochet Activation
    private void RicochetActivation(EnemyTakeDamage en)
    {
        int randomIndex;

        randomIndex = Random.Range(0, 100);
        if (randomIndex <= ric.ricochetChance || garantRicochet)
        {
            if (ric.tier1.activated)
            {
                if (allowedNumberOfRicochets > 0)
                {
                    FindEnemy(en);
                }
            }
        }
        else
        {
            allowedNumberOfRicochets = 0;
        }
    }
    #endregion

    #region Find Enemy
    private Collider2D[] hitColliders = new Collider2D[20];

    private void FindEnemy(EnemyTakeDamage en)
    {
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, ric.searchRadius, hitColliders, enemy);
        List<Collider2D> enemies = new(Physics2D.OverlapCircleAll(transform.position, ric.searchRadius, enemy));

        if (count > 1)
        {
            List<EnemyTakeDamage> validEnemies = new List<EnemyTakeDamage>();

            for (int i = 0; i < count; i++)
            {
                if (hitColliders[i] == null) continue;

                EnemyTakeDamage candidate = hitColliders[i].GetComponent<EnemyTakeDamage>();

                if (candidate != null && candidate != en)
                {
                    validEnemies.Add(candidate);
                }
            }

            validEnemies = validEnemies.OrderByDescending(e => e.GetComponent<EnemyStats>().health.health).ToList();

            if (validEnemies.Count > 0)
            {
                int randomIndex = Random.Range(0, validEnemies.Count);

                int randomI = Random.Range(0, 100);
                if (ric.tier33.activated && randomI <= ric.tier33.chance) randomIndex = 0;

                EnemyTakeDamage newEnemy = validEnemies[randomIndex];

                AddRMultiplier();

                InstantiateAttack(newEnemy, en);
                allowedNumberOfRicochets--;

                if (ric.tier31.activated)
                {
                    if (validEnemies.Count >= 2)
                    {
                        validEnemies.RemoveAt(randomIndex);

                        randomI = Random.Range(0, 100);
                        if (ric.tier33.activated && randomI <= ric.tier33.chance) randomIndex = 0;

                        randomIndex = Random.Range(0, validEnemies.Count);
                        EnemyTakeDamage newEnemy2 = validEnemies[randomIndex];

                        InstantiateAttack(newEnemy2, en);
                    }
                }

                return;
            }
        }

        allowedNumberOfRicochets = 0;
    }
    #endregion

    #region Add Multipliers
    private void AddRMultiplier()
    {
        Vector2 ls = transform.localScale;

        damage *= ric.multiplierRD;
        transform.localScale = new Vector2(ls.x * ric.multiplierASZ, ls.y * ric.multiplierASP);
    }
    #endregion

    #region Instance Attack
    void InstantiateAttack(EnemyTakeDamage en, EnemyTakeDamage ene)
    {
        Vector3 difference = en.transform.position - transform.position;
        float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        angle = rotZ + -90;

        GameObject newS = Instantiate(pref, ene.transform.position, Quaternion.Euler(0, 0, angle));
        Swing sS = newS.GetComponent<Swing>();

        AddBaseVariables(sS);
        sS.pos = ene.transform.position;
    }

    private void AddBaseVariables(Swing sS)
    {
        sS.allowedNumberOfRicochets = allowedNumberOfRicochets;

        sS.multiplierSP = multiplierSP;
        sS.multiplierSZ = multiplierSZ;
        sS.damage = damage;
        sS.fadeSpeed = fadeSpeed;
        sS.hitedEnemy = hitedEnemy;
        sS.floatingTextColor = floatingTextColor;
        sS.hitEffect = hitEffect;
        sS.isRicochet = true;
        sS.isShrapnel = isShrapnel;
        sS.shrapnelMultiplier = shrapnelMultiplier;
        sS.isGoldenBullet = isGoldenBullet;
        sS.isInfection = isInfection;
    }
    #endregion
    #endregion
}
