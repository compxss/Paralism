using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerBoosts : MonoBehaviour
{
    #region Phantom Mode
    public void ActivatePhantomMode(float duration, bool mayAttack)
    {
        StartCoroutine(PhantomModeRountine(duration, mayAttack));
    }

    private IEnumerator PhantomModeRountine(float duration, bool mayAttack)
    {
        int plrLayer = LayerMask.NameToLayer("Player");
        int enmLayer = LayerMask.NameToLayer("Enemy");

        ps.healthVariables.isInvulnerable = true;
        Physics2D.IgnoreLayerCollision(plrLayer, enmLayer, true);

        if (!mayAttack)
        {
            ps.attackVariables.mayAttack = false;
        }

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color origColor = sprite.color;
        sprite.color = new Color(origColor.r, origColor.g, origColor.b, 0.5f);

        yield return new WaitForSeconds(duration);

        ps.healthVariables.isInvulnerable = false;
        Physics2D.IgnoreLayerCollision(plrLayer , enmLayer , false);

        if (!mayAttack)
        {
            ps.attackVariables.mayAttack = true;
        }

        sprite.color = origColor;
    }
    #endregion

    #region Set Collector Multiplier
    public void SetCollectorMultiplier()
    {
        float currentREC = ps.zonesVariables.radiusEC * ps.multiplierVariables.multiplierREC;

        GameObject.FindGameObjectWithTag("Experience Collector").GetComponent<CircleCollider2D>().radius = currentREC;
    }
    #endregion

    #region Set Vision Multiplier
    public void SetVisionMultiplier()
    {
        float currentVR = ps.zonesVariables.visionRadius * ps.multiplierVariables.multiplierVR;

        GameObject.FindGameObjectWithTag("Player Light").GetComponent<Light2D>().pointLightOuterRadius = currentVR;
    }
    #endregion

    #region Attacks Register
    [SerializeField] private float attackTimeout;
    private float lastAttackTime;

    public void RegisterAttack()
    {
        ps.attackVariables.isAttackingNow = true;
        lastAttackTime = Time.time;
    }

    private void ResetAttackState()
    {
        float timeout = ps.attackVariables.fireRate + attackTimeout;

        if (ps.attackVariables.isAttackingNow && Time.time - lastAttackTime > timeout)
        {
            ps.attackVariables.isAutoAttack = false;
        }
    }
    #endregion

    #region Kill Register
    [SerializeField] private float notKillTimeout;
    private Coroutine killTimerCoroutine;

    public void RegisterEnemyKill()
    {
        if (ps.attackVariables.isPeacefulTime)
        {
            ps.attackVariables.isPeacefulTime = false;
        }

        ResetKillTimer();
    }

    private void ResetKillTimer()
    {
        if (killTimerCoroutine != null)
        {
            StopCoroutine(killTimerCoroutine);
        }
        killTimerCoroutine = StartCoroutine(NotKillRoutine());
    }

    private IEnumerator NotKillRoutine()
    {
        yield return new WaitForSeconds(notKillTimeout);

        ps.attackVariables.isPeacefulTime = true;

        killTimerCoroutine = null;
    }
    #endregion

    #region Enemy On Screen Counter
    private Camera mainCamera;

    private void EnemyOnScreenCounter()
    {
        EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCamera);

        int visibleCount = 0;

        foreach (EnemyHealth enemy in allEnemies)
        {
            if (enemy == null) continue;

            Collider2D enemyCollider = enemy.GetComponent<Collider2D>();

            if (enemyCollider != null)
            {
                if (GeometryUtility.TestPlanesAABB(planes, enemyCollider.bounds))
                {
                    visibleCount++;
                }
            }
        }

        ps.anotherVariables.countOfEnemyOnScreen = visibleCount;
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;

        mainCamera = Camera.main;
    }

    void Update()
    {
        ResetAttackState();
        EnemyOnScreenCounter();
    }

    public static PlayerBoosts instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
