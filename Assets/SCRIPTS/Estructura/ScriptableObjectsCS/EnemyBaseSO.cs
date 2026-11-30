using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBaseSO", menuName = "Scriptable Objects/EnemyBaseSO")]
public class EnemyBaseSO: ScriptableObject
{
    public bool IsBoos;

    public float vida;

    public float FollowDistance;
    public float AttackDistance;
    public float BeforeRepositioningMaxTime;
    public float BeforeAttackMaxTime;
    public float BeforeMovingMaxAttack;

}

/*
bASE Values 
public float vida = 100f;
    public float FollowDistance = 6f;
    public float AttackDistance = 1.2f;
    public float BeforeAttackMaxTime = 0.5f;
    public float BeforeMovingMaxAttack = 3f;
    public float BeforeRepositioningMaxTime = 2f;
 */
