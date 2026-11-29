using UnityEngine;


public class EnemyBaseSO : ScriptableObject
{
    public bool IsBoos;

    public float vida;
    public Transform referenceShootPoint;

    public float FollowDistance;
    public float AttackDistance;
    public float BeforeRepositioningMaxTime;
    public float BeforeAttackgMaxTime;
    public float BeforeMovingMaxAttack;

}