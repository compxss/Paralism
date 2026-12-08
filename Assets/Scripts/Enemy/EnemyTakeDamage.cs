using TMPro;
using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    public GameObject floatingText;

    #region Take Damage
    public void TakeDamage(float damage, AttackTypes atkTypes, Color32 floatingTextColor)
    {
        if (BloodHarvest.instance.tier34.activated)
        {
            if (BloodHarvest.instance.tier34.isCrit)
            {
                BloodHarvest.instance.tier34.isCrit = false;
                damage *= BloodHarvest.instance.tier34.multiplierDMG;
            }
        }

        int randomIndex = Random.Range(1, 100);
        if (randomIndex <= PlayerStats.instance.attackVariables.criticalDamageChance)
        {
            damage *= (PlayerStats.instance.attackVariables.criticalDamage);
            eb.isCrit = true;

            if (BloodHarvest.instance.tier34.activated)
            {
                BloodHarvest.instance.tier34.isCrit = true;
            }
        }

        if (ec != null)
        {
            ec.stopTime = es.control.startStopTime;
        }
        eh.atkType = atkTypes;

        damage *= eb.multiplierDT;
        es.health.health -= damage;

        ShowFLoatingDamage((int)damage, floatingTextColor);

        switch (atkTypes)
        {
            case AttackTypes.Default:

                eb.hits++;
                BloodHarvest.instance.EnemyWasHited(eb);
                Bloodshed.instance.IsBloodshed(eb);
                Vampirism.instance.Vampirisming(GetComponent<EnemyStats>());

                break;

            case AttackTypes.Bloodshed:

                eb.isBloodsheded = true;
                eb.bloodshedAttacks++;

                break;

            case AttackTypes.Infection:

                eb.infectionHits++;

                break;

        }

        if (es.health.health <= 0)
        {
            eh.Health();
        }

        SFXSystem.instance.PlayEnemySound();
    }

    private void ShowFLoatingDamage(int damage, Color32 floatingTextColor)
    {
        GameObject ft = Instantiate(floatingText, new Vector3(transform.position.x + Random.Range(Random.Range(Random.Range(0.5f, 0.375f), Random.Range(0.25f, 0.375f)), -Random.Range(Random.Range(0.5f, 0.375f), Random.Range(0.25f, 0.375f))), transform.position.y, transform.position.z), Quaternion.identity);
        ft.transform.rotation = Quaternion.identity;

        ft.GetComponentInChildren<TextMeshPro>().text = damage.ToString();
        ft.GetComponentInChildren<TextMeshPro>().color = floatingTextColor;
    }
    #endregion

    #region KOHCTAHT's
    private EnemyStats es;
    private EnemyHealth eh;
    private EnemyControl ec;
    private EnemyBoosts eb;

    void Start()
    {
        es = GetComponent<EnemyStats>();
        eh = GetComponent<EnemyHealth>();
        ec = GetComponent<EnemyControl>();
        eb = GetComponent<EnemyBoosts>();
    }
    #endregion
}
