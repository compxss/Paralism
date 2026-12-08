using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    public Transform shotPoint;

    private float startTimeBtwShots;
    [SerializeField] private float rot;

    [SerializeField] private AudioClip shootSound;

    #region Shotting
    void Update()
    {
        if (ps.attackVariables.mayAttack)
        {
            Shotting();
        }
    }

    private void Shotting()
    {
        if (startTimeBtwShots <= 0)
        {
            if (Input.GetMouseButton(0) || ps.attackVariables.isAutoAttack)
            {
                StartCoroutine(Bursts());

                PlayerBoosts.instance.RegisterAttack();

                startTimeBtwShots = ps.attackVariables.fireRate / ps.multiplierVariables.multiplierFR;
            }
        }
        else
        {
            startTimeBtwShots -= Time.deltaTime;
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
                SpawnBullet(currentAngle);

                if (SupportShield.instance.tier33.isWork)
                {
                    SpawnBullet(currentAngle + 180);
                }
            }

            BlankRound.instance.AddAttacks();

            CamController.cameraShake?.Invoke(3f, 0.1f, 0.1f);
            SFXSystem.instance.PlayUniqueSound(shootSound);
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
                    SpawnBullet(currentAngle);

                    currentAngle += angleStep;
                }

                RapidFireSalvo.instance.tier32.attacks = 0;
            }
        }
        RapidFireSalvo.instance.AddAttacks();
    }

    private void SpawnBullet(float rotation)
    {
        float randomIndex = Random.Range(-ps.attackVariables.accuracy, ps.attackVariables.accuracy);
        GameObject b = Instantiate(bullet, shotPoint.position, transform.rotation);

        b.transform.Rotate(0f, 0f, rotation + randomIndex);

        GunBoosts.instance.IsGoldenBullet(b);
        GunBoosts.instance.Infected(b);
    }
    #endregion

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;
        Redirector.instance.attackPref = bullet;
    }
    #endregion
}
