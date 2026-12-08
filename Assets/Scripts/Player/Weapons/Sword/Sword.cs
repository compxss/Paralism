using System.Collections;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] private GameObject swing;

    private float startTimeBtwAttack;
    [SerializeField] private float rot;

    [SerializeField] private AudioClip swingSound;

    #region Sword Swinging
    void Update()
    {
        if (ps.attackVariables.mayAttack)
        {
            SwordSwinging();
        }
    }

    private void SwordSwinging()
    {
        if (startTimeBtwAttack <= 0)
        {
            if (Input.GetMouseButton(0) || ps.attackVariables.isAutoAttack)
            {
                StartCoroutine(Bursts());

                PlayerBoosts.instance.RegisterAttack();

                startTimeBtwAttack = ps.attackVariables.fireRate / ps.multiplierVariables.multiplierFR;
            }
        }
        else
        {
            startTimeBtwAttack -= Time.deltaTime;
        }
    }
    #endregion

    #region Bursts
    IEnumerator Bursts()
    {
        for (int i = 0; i < ps.attackVariables.numberOfBursts; i++)
        {
            float startAngle = 0f;

            if (ps.attackVariables.attackPerShot > 1)
            {
                startAngle = -(rot * (ps.attackVariables.attackPerShot - 1)) / 2f;
            }

            for (int i2 = 0; i2 < ps.attackVariables.attackPerShot; i2++)
            {
                float currentAngle = startAngle + (i2 * rot);
                SpawnSwing(currentAngle);

                if (SupportShield.instance.tier33.isWork)
                {
                    SpawnSwing(currentAngle + 180);
                }
            }

            BlankRound.instance.AddAttacks();

            CamController.cameraShake?.Invoke(3f, 0.1f, 0.1f);
            SFXSystem.instance.PlayUniqueSound(swingSound);
            yield return new WaitForSeconds(ps.attackVariables.timeBetweenBursts);
        }

        if (RapidFireSalvo.instance.tier32.activated)
        {
            if (RapidFireSalvo.instance.tier32.attacks >= RapidFireSalvo.instance.tier32.attacksTo)
            {
                float angleStep = 360 / RapidFireSalvo.instance.tier32.attacksOnSpiral;
                float currentAngle = -20;

                for (int i = 0; i <= RapidFireSalvo.instance.tier32.attacksOnSpiral; i++)
                {
                    SpawnSwing(currentAngle);

                    currentAngle += angleStep;
                }

                RapidFireSalvo.instance.tier32.attacks = 0;
            }
        }
        RapidFireSalvo.instance.AddAttacks();
    }

    private void SpawnSwing(float rotation)
    {
        float randomIndex = Random.Range(-ps.attackVariables.accuracy, ps.attackVariables.accuracy);
        GameObject ss = Instantiate(swing, ps.transform.position, ps.transform.rotation);

        ss.transform.Rotate(0f, 0f, rotation + randomIndex);
        ss.GetComponent<Swing>().pos = ps.transform.position;

        SwordBoosts.instance.IsGoldenBullet(ss);
        SwordBoosts.instance.Infected(ss);
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
        Redirector.instance.attackPref = swing;
    }
    #endregion
}
