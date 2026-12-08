using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    private float time;
    [HideInInspector] public float stopTime;
    private float speed;

    private Rigidbody2D rb;

    private Coroutine infectionStunCoroutine;

    void Update()
    {
        if (!es.control.isStunned) Movement();
        Turning();
        CurrentSpeed();
    }

    #region Control System
    private void Movement()
    {
        transform.position = Vector2.MoveTowards(transform.position, PlayerStats.instance.transform.position, speed * es.multiplier.multiplierSP * Time.deltaTime);
    }

    private void CurrentSpeed()
    {
        if (stopTime <= 0)
        {
            speed = es.control.speed;
        }
        else
        {
            speed = es.control.speed / 2;
            stopTime -= Time.deltaTime;
        }
    }

    private void Turning()
    {
        Vector3 difference = PlayerStats.instance.transform.position - transform.position;
        float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        Quaternion targetRotate = Quaternion.Euler(0f, 0f, rotZ + es.control.offset);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotate, es.control.rotateSpeed * Time.deltaTime);
    }

    #region Knockback System
    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        StartCoroutine(KnockbackRoutine(direction, force, duration));
    }

    IEnumerator KnockbackRoutine(Vector2 direction, float force, float duration)
    {
        float timer = 0;

        enabled = false;

        rb.velocity = direction.normalized * force;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, time / duration);

            yield return null;
        }

        rb.velocity = Vector2.zero;

        enabled = true;
    }
    #endregion
    #region Stun System
    public void ApplyStun(float duration)
    {
        if (es.control.isStunned && infectionStunCoroutine != null)
            StopCoroutine(infectionStunCoroutine);
        infectionStunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        es.control.isStunned = true;

        rb.velocity = Vector2.zero;

        yield return new WaitForSeconds(duration);

        es.control.isStunned = false;
    }
    #endregion
    #endregion

    #region KOHCTAHT's
    private EnemyStats es;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        es = GetComponent<EnemyStats>();
        speed = es.control.speed;
    }
    #endregion
}
