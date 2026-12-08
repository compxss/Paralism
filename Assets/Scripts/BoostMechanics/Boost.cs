using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boost : MonoBehaviour
{
    public Sprite iconSprite;
    public Color iconcColor;

    [TextArea] public string[] boostInfo;

    public bool[] selectUpgrade;

    public void ApplyUpgrade(int ID)
    {
        IBoost logic = GetComponent<IBoost>();
        logic.Upgrade(ID);
    }
}
