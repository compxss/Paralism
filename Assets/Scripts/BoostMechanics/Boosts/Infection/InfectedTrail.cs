using UnityEngine;

public class InfectedTrail : MonoBehaviour
{
    private Infection inf;

    void Start()
    {
        inf = Infection.instance;

        Destroy(gameObject, inf.tier33.trailLifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (collision.TryGetComponent(out EnemyTakeDamage enemy))
            {
                enemy.TakeDamage(inf.tier33.trailDamage, inf.atkType, inf.floatingTextColor);
                enemy.GetComponent<EnemyBoosts>().ActivatedInfectionTimer();
            }
        }
    }
}
