using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [System.Serializable]
    public struct Weapons
    {
        public string weaponName;
        public GameObject weapon;

        public PlayerStats.AttackVariables weaponCharacteristics;
    }
    public Weapons[] weapons;

    private string weapon;

    public void SelectedWeapon()
    {
        weapon = SelectWeapon.weapon;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i].weaponName == weapon)
            {
                weapons[i].weapon.SetActive(true);
                PlayerStats.instance.attackVariables = weapons[i].weaponCharacteristics;
                break;
            }
        }
    }
    
    #region KOHCTAHT's
    public static PlayerWeapon instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
