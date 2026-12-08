using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoosts : MonoBehaviour
{
    [HideInInspector] public int hits;
    [HideInInspector] public bool isCrit;

    [HideInInspector] public float multiplierDT = 1f;

    [HideInInspector] public bool isBloodHarvest;
    [HideInInspector] public bool withBHMark;

    [HideInInspector] public bool isBloodsheded;
    [HideInInspector] public int bloodshedAttacks;

    [HideInInspector] public bool isDMGDiminished;
    [HideInInspector] public bool isSPDiminished;

    [HideInInspector] public bool isInfected;
    [HideInInspector] public int infectionHits;
    private float infectionTime;
    private Coroutine infectionTimerCoroutine;
    [HideInInspector] public bool secondStageOfInfection;
    [HideInInspector] public bool thirdStageOfInfection;
    [HideInInspector] public int increaseInfectingChance;
    private float infectionTrailTime;
    private Vector2 lastInfectionTrailSpawnPosition;

    void Update()
    {
        if (isInfected)
        {
            InfectionSystem();

            if (thirdStageOfInfection)
            {
                SpawnInfectionTrail();
            }
        }
    }

    #region Boosts
    public void DestroyBHMark(GameObject mark)
    {
        DestroyBHMarkCoroutine(mark);
    }

    private IEnumerator DestroyBHMarkCoroutine(GameObject mark)
    {
        withBHMark = true;

        yield return new WaitForSeconds(BloodHarvest.instance.tier23.duration);

        withBHMark = false;
        Destroy(mark);

        if (BloodHarvest.instance.tier33.activated)
        {
            BloodHarvest.instance.RegisterDestroyMark();
        }
    }

    private void InfectionSystem()
    {
        if (infectionTime <= 0)
        {
            float currentII = Infection.instance.infectionInterval;

            if (secondStageOfInfection)
                currentII *= (1 - Infection.instance.tier23.diminisherII);

            infectionTime = currentII;
            Infection.instance.TakeInfectionDamage(this);
        }
        else
        {
            infectionTime -= Time.deltaTime;
        }
    }

    public void ActivatedInfectionTimer()
    {
        if (infectionTimerCoroutine != null)
        {
            StopCoroutine(infectionTimerCoroutine);
        }
        infectionTimerCoroutine = StartCoroutine(InfectionTimerCoroutine());
    }

    private IEnumerator InfectionTimerCoroutine()
    {
        if (Infection.instance.tier23.activated)
        {
            if (Infection.instance.tier33.activated)
            {
                if (secondStageOfInfection)
                {
                    thirdStageOfInfection = true;
                }
            }

            if (isInfected)
            {
                secondStageOfInfection = true;

                es.multiplier.multiplierSP -= Infection.instance.tier23.diminisherES;
                es.multiplier.multiplierDMG -= Infection.instance.tier23.diminisherED;
                increaseInfectingChance += Infection.instance.tier23.multiplierInfectingC;
            }
        }

        isInfected = true;

        yield return new WaitForSeconds(Infection.instance.infectionDuration);

        isInfected = false;
        secondStageOfInfection = false;
        thirdStageOfInfection = false;
    }

    private void SpawnInfectionTrail()
    {
        if (infectionTrailTime <= 0)
        {
            if (Vector2.Distance(transform.position, lastInfectionTrailSpawnPosition) >= Mathf.Max(transform.localScale.x, transform.localScale.y) / 4)
            {
                infectionTrailTime = Infection.instance.tier33.trailSpawnInterval;
                lastInfectionTrailSpawnPosition = transform.position;

                GameObject trail = Instantiate(Infection.instance.tier33.infectionTrail, transform.position, transform.rotation);
                trail.transform.localScale = transform.localScale;
            }
        }
        else
        {
            infectionTrailTime -= Time.deltaTime;
        }
    }
    #endregion

    #region KOHCTAHT's
    private EnemyStats es;
    private EnemyHealth eh;

    void Start()
    {
        es = GetComponent<EnemyStats>();
        eh = GetComponent<EnemyHealth>();

        lastInfectionTrailSpawnPosition = transform.position;
    }

    void OnDestroy()
    {
        if (withBHMark)
        {
            BloodHarvest.instance.RegisterDestroyMark();
        }
    }
    #endregion
}
