using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalMultiplier : MonoBehaviour
{
    public float multiplier = 1f;

    #region KOHCTAHT's
    public static GlobalMultiplier instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
