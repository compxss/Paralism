using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Bullet : MonoBehaviour
{
    #region Variables
    public AttackTypes atkType = AttackTypes.Default;

    public float damage;

    public float speed;
    public float multiplierSP = 1f;
    public float multiplierSZ = 1f;

    public int throughs;
    private List<Transform> hitEnemies = new List<Transform>();

    private int enemiesPierced;

    public LayerMask enemy;
    public string targetTag;

    [HideInInspector] public Color32 floatingTextColor = new Color32(255, 255, 255, 255);

    public GameObject hitEffect;


    private Ricochet ric;
    private bool isRicochet;
    private int allowedNumberOfRicochets = 0;
    private Collider2D e;
    private bool isRicochetThroughs;
    private bool garantRicochet;

    [HideInInspector] public bool isShrapnel;
    [HideInInspector] public float shrapnelMultiplier = 1f;

    [HideInInspector] public bool isGoldenBullet;
    public float goldenBulletMultiplier = 1f;

    [HideInInspector] public bool isInfection;
    public GameObject infectionEffect;
    #endregion

    #region On Start
    private void Start()
    {
        ric = Ricochet.instance;

        Destroy(gameObject, PlayerStats.instance.attackVariables.attackLifetime);

        MultiplierActivated();
    }

    private void MultiplierActivated()
    {
        Vector2 bs = transform.localScale;

        transform.localScale = new Vector2(
            PlayerStats.instance.attackVariables.attackSize.x * PlayerStats.instance.multiplierVariables.multiplierASZ * multiplierSZ,
            PlayerStats.instance.attackVariables.attackSize.y * PlayerStats.instance.multiplierVariables.multiplierASZ * multiplierSZ);

        damage = PlayerStats.instance.attackVariables.damage * PlayerStats.instance.multiplierVariables.multiplierDMG;
        speed = PlayerStats.instance.attackVariables.attackSpeed * PlayerStats.instance.multiplierVariables.multiplierASP;
        throughs = PlayerStats.instance.attackVariables.throughs;
        allowedNumberOfRicochets += PlayerStats.instance.anotherVariables.allowedNumberOfRicochets;

        if (ric.tier32.buffingNextAttack) damage *= ric.tier32.multiplierDMG;
        damage *= shrapnelMultiplier * goldenBulletMultiplier;
        speed *= multiplierSP;
    }
    #endregion

    void Update()
    {
        Movement();
        Damaging();
    }

    #region Control
    private void Movement()
    {
        if (isRicochet && e != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, e.transform.position, speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }
    }
    #endregion

    #region Damaging
    private void Damaging()
    {
        Vector2 currentPosition = transform.position;
        Vector2 nextPosition = currentPosition + (Vector2)transform.up * speed * Time.deltaTime;

        Vector2 direction = nextPosition - currentPosition;
        float distance = direction.magnitude;

        RaycastHit2D hitInfo = Physics2D.Raycast(currentPosition, direction.normalized, distance, enemy);
        if (hitInfo.collider != null)
        {
            bool oneshot = false;

            if (hitInfo.collider.CompareTag(targetTag))
            {
                Transform currentEnemy = hitInfo.collider.transform;

                if (!hitEnemies.Contains(currentEnemy))
                {
                    EnemyTakeDamage eS = hitInfo.collider.GetComponent<EnemyTakeDamage>();

                    hitEnemies.Add(currentEnemy);

                    GoldenBulletSet(eS);
                    BlankRoundSet(eS);

                    if (eS.GetComponent<EnemyBoosts>().hits == 0 && damage > eS.GetComponent<EnemyStats>().health.maxHealth)
                    {
                        if (ric.tier24.activated)
                        {
                            garantRicochet = true;
                        }
                    }

                    if (eS.GetComponent<EnemyStats>().health.health <= damage)
                    {
                        if (ric.tier32.activated) if (isRicochet) ric.tier32.buffingNextAttack = true;
                    }

                    eS.TakeDamage(damage, atkType, floatingTextColor);

                    ShrapnelSet(eS);

                    if (hitInfo.collider.GetComponent<EnemyStats>().health.oneShot)
                    {
                        oneshot = true;
                    }

                    if (isRicochetThroughs && hitInfo.collider == e)
                    {
                        isRicochetThroughs = false;
                    }

                    if (!isRicochetThroughs)
                    {
                        isRicochet = false;
                        RicochetActivation(eS);
                    }

                    if (ric.tier34.activated)
                    {
                        if (isRicochet && allowedNumberOfRicochets >= 0)
                        {
                            Collider2D[] enemies = Physics2D.OverlapCircleAll(eS.transform.position, ric.tier34.explosionRadius, enemy);
                            for (int i = 0; i < enemies.Length; i++)
                            {
                                EnemyTakeDamage _eS = enemies[i].GetComponent<EnemyTakeDamage>();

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

                    if (!isRicochet) throughs--;
                    enemiesPierced++;
                }
            }

            if (!isRicochet && throughs <= 0 && !oneshot)
            {
                Destroy(gameObject);
            }
        }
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
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, spl.tier33.explosionRadius, enemy);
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
                        Collider2D[] enemies2 = Physics2D.OverlapCircleAll(_eS.transform.position, gd.tier33.explosionRadius, enemy);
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
                    EnemyHealth _eS = enemies[i].GetComponent<EnemyHealth>();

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
            EnemyBoosts eb = eS.GetComponent<EnemyBoosts>();

            eb.ActivatedInfectionTimer();
            Infection.instance.HitEffect(ht);
            Infection.instance.OneOff(eb);
        }
    }
    #endregion
    #endregion
    #endregion

    #region Ricochet
    #region Ricochet Activation
    private void RicochetActivation(EnemyTakeDamage en)
    {
        int randomIndex = Random.Range(0, 100);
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

                hitEnemies.Clear();
                isRicochet = true;
                e = newEnemy.GetComponent<Collider2D>();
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

                        GameObject atk = Instantiate(Redirector.instance.attackPref, en.transform.position, transform.rotation);
                        atk.GetComponent<Bullet>().ApplysecondRicochetBullet(newEnemy2.GetComponent<Collider2D>(), allowedNumberOfRicochets);
                    }
                }

                return;
            }
        }

        allowedNumberOfRicochets = 0;
    }
    #endregion

    #region Add Ricochet Multipliers
    private void AddRMultiplier()
    {
        Vector2 ls = transform.localScale;

        damage *= ric.multiplierRD;
        transform.localScale = new Vector2(ls.x * ric.multiplierASZ, ls.y * ric.multiplierASZ);
        speed *= ric.multiplierASP;

        if (ric.tier23.activated)
        {
            isRicochetThroughs = true;
        }
    }
    #endregion

    #region Apply Second Ricochet Bullet from tier 31
    public void ApplysecondRicochetBullet(Collider2D enemyCol, int ricochets)
    {
        isRicochet = true;
        e = enemyCol;
        allowedNumberOfRicochets -= PlayerStats.instance.anotherVariables.allowedNumberOfRicochets + ricochets;
    }
    #endregion
    #endregion
}
