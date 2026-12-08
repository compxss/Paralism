using UnityEngine;

public class AnotherEnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyStats[] healths;

    public float maxHealth;
    public float health;
    private bool isDead;

    void Start()
    {
        float currentHealths = 0;

        foreach (var h in healths)
        {
            currentHealths += h.health.health;
        }

        maxHealth = currentHealths;
        health = currentHealths;

        BossHealthBar.instance.BossSpawned(this);
    }

    void Update()
    {
        if (isDead) return;

        float currentHealths = 0;

        for (int i = 0; i < healths.Length; i++)
        {
            if (healths[i] != null)
            {
                currentHealths += healths[i].health.health;
            }
        }

        health = currentHealths;

        if (health <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        isDead = true;
        BossHealthBar.instance.BossDied();

        Destroy(gameObject);
    }
}
