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
    public float FollowDistance = 25f; (de 25 > es un buen número para establecer: 
si el player esta en un radio menor o igual a 25f de distancia seguir)
    public float AttackDistance = 1.2f;
    public float BeforeAttackMaxTime = 0.5f;
    public float BeforeMovingMaxAttack = 3f;
    public float BeforeRepositioningMaxTime = 2f;
 */
