using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Redirector : MonoBehaviour
{
    public GameObject attackPref;
    private string attackType;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) ps.attackVariables.isAutoAttack = !ps.attackVariables.isAutoAttack;
    }

    public void SpawnShrapnel(Transform trm)
    {
        if (attackType == "bullet")
        {
            GunBoosts.instance.SpawnShrapnel(trm);
        }
        else if (attackType == "slash")
        {
            SwordBoosts.instance.SpawnShrapnel(trm);
        }
    }

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        ps = PlayerStats.instance;

        attackType = SelectWeapon.attackType;
    }

    public static Redirector instance;
    void Awake()
    {
        instance = this;
    }
    #endregion
}
