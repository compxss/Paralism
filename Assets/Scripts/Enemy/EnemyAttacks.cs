using UnityEngine;

public class EnemyAttacks : MonoBehaviour
{
    private float nextAttackTime;
    private bool isPlayerInRange;

    void Update()
    {
        if (isPlayerInRange && Time.time >= nextAttackTime)
        {
            if (plr != null)
            {
                plr.TakeDamage(es.attack.damage);
            }
            nextAttackTime = Time.time + es.attack.delay;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            collision.TryGetComponent<Player>(out plr);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            plr = null;
        }
    }

    #region KOHCTAHT's
    private EnemyStats es;
    private Player plr;

    void Start()
    {
        es = GetComponent<EnemyStats>();
    }
    #endregion
}
