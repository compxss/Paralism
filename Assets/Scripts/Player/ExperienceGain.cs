using System.Collections;
using UnityEngine;

public class ExperienceGain : MonoBehaviour
{
    [SerializeField] private int experiencePoints;

    private bool go;
    private float acceleration = 0;

    private bool check;

    public void EnterScale(int exp)
    {
        float esz = ps.experienceVariables.expSZ;
        transform.localScale = new Vector3(esz, esz, esz);

        experiencePoints = (int)(exp * ps.multiplierVariables.multiplierEXP);

        if (Collector.instance.tier21.activated)
        {
            int randomIndex = Random.Range(1, 100);

            if (randomIndex <= Collector.instance.tier21.multiplierChance)
            {
                experiencePoints = (int)(experiencePoints * Collector.instance.tier21.multiplierEXP);
            }
        }

        if (experiencePoints >= 10000)
        {
            transform.localScale = new Vector3(esz * 4, esz * 4, esz * 4);
        }
        else if (experiencePoints >= 5000)
        {
            transform.localScale = new Vector3(esz * 2, esz * 2, esz * 2);
        }
    }

    private void Update()
    {
        MoveToPlayer();
    }

    private void MoveToPlayer()
    {
        if (go)
        {
            transform.position = Vector2.MoveTowards(transform.position, ps.transform.position, (ps.experienceVariables.expSP + acceleration) * Time.deltaTime);
            Invoke("Acceleration", 0.1f);
        }
    }

    private void Acceleration()
    {
        acceleration += 0.1f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Experience Collector"))
        {
            go = true;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            if (!check)
            {
                check = true;
                Destroy(gameObject);
                Player.instance.GetExperiencePoints(experiencePoints);

                if (Collector.instance.tier31.activated)
                {
                    Collector.instance.AddStack31();
                }

                if (Vitality.instance.tier23.activated)
                {
                    Vitality.instance.HealFromEXP23();
                }
            }
        }

        if (go)
        {
            if (Collector.instance.tier24.activated)
            {
                if (collision.gameObject.CompareTag("Enemy"))
                {
                    StartCoroutine(EnemySpeedDiminisher(collision));

                    if (Collector.instance.tier34.activated && collision.TryGetComponent<EnemyControl>(out var ec))
                    {
                        ec.ApplyKnockback(-transform.up, Collector.instance.tier34.force, Collector.instance.tier34.duration);
                    }
                }
            }
        }
    }

    private IEnumerator EnemySpeedDiminisher(Collider2D collision)
    {
        EnemyStats es = collision.GetComponent<EnemyStats>();
        float multiplier = es.control.speed * Collector.instance.tier24.diminisherESP;

        es.control.speed -= multiplier;

        yield return new WaitForSeconds(Collector.instance.tier24.despDuration);

        es.control.speed += multiplier;
    }

    public void IsGo()
    {
        go = true;
    }

    #region KOHCTAHT's
    private PlayerStats ps;

    void Awake()
    {
        ps = PlayerStats.instance;
    }
    #endregion
}
