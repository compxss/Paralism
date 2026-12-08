using UnityEngine;

[System.Serializable]
public struct AttackWave
{
    [Tooltip("List of angeles")]
    public float[] angles;

    [Tooltip("Cooldown befor he next wave")]
    public float delayAfterWave;
}

[CreateAssetMenu(fileName = "NewAttack", menuName = "Boss System/Attack Configuration")]
public class BossAttackConfig : ScriptableObject
{
    [Header("Base")]
    public GameObject telegraphPref;

    public float damage;
    public float chargeDuration;
    public Vector2 size;

    [Header("Unique")]
    public AttackWave[] waves;
}
