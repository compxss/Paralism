using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bloodshed_PoolOfBlood : MonoBehaviour
{
    private float damage;
    private AttackTypes atkType;
    private Color32 floatingTextColor;

    public void SetVariables(float dmg, AttackTypes atkT, Color32 ftColor)
    {
        damage = dmg;
        atkType = atkT;
        floatingTextColor = ftColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<EnemyTakeDamage>(out var etd))
        {
            etd.TakeDamage(damage / 2, atkType, floatingTextColor);
        }
    }
}
