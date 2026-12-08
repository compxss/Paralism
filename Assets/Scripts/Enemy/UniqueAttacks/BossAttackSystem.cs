using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackSystem : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] private float attackDistance;
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform attackPos;
    [SerializeField] private float offset;

    [SerializeField] private List<BossAttackConfig> attacks;
    private bool isAttacking;
    private int lastAttackIndex = -1;

    private BossAttackConfig GetRandomAttackConfig()
    {
        if (attacks.Count <= 1)
        {
            return attacks.Count > 0 ? attacks[0] : null;
        }

        int newIndex;

        do
        {
            newIndex = Random.Range(0, attacks.Count);
        }
        while (newIndex == lastAttackIndex);

        lastAttackIndex = newIndex;
        return attacks[newIndex];
    }

    protected virtual void Update()
    {
        if (isAttacking) return;

        float distanceToPlayer = Vector2.Distance(transform.position, PlayerStats.instance.transform.position);

        if (distanceToPlayer <= attackDistance)
        {
            StartCoroutine(ExecuteRandomAttack());
        }
    }

    private IEnumerator ExecuteRandomAttack()
    {
        isAttacking = true;
        float baseRot = GetComponent<EnemyStats>().control.rotateSpeed;

        GetComponent<EnemyStats>().control.rotateSpeed = baseRot / 2;

        BossAttackConfig attackToExecute = GetRandomAttackConfig();

        if (attackToExecute != null)
        {
            yield return StartCoroutine(ExecuteAttack(attackToExecute));
        }

        yield return new WaitForSeconds(attackCooldown);
        GetComponent<EnemyStats>().control.rotateSpeed = baseRot;
        isAttacking = false;
    }

    public IEnumerator ExecuteAttack(BossAttackConfig config)
    {
        foreach (var wave in config.waves)
        {
            foreach (float angle in wave.angles)
            {
                SpawnTelegraph(config, angle);
            }

            yield return new WaitForSeconds(config.chargeDuration);

            if (wave.delayAfterWave > 0)
            {
                yield return new WaitForSeconds(wave.delayAfterWave);
            }
        }
    }

    private void SpawnTelegraph(BossAttackConfig config, float angleOffset)
    {
        float baseAngle = transform.eulerAngles.z;
        Quaternion rot = Quaternion.Euler(0f, 0f, baseAngle + angleOffset + offset);

        GameObject telegraphObj = Instantiate(config.telegraphPref, attackPos.position, rot, transform);

        if (telegraphObj.TryGetComponent<DamageTelegraph>(out var telegraph))
        {
            telegraph.InitAndStart(config.chargeDuration, config.damage, config.size);
        }
    }
}
