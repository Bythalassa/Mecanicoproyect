using System;
using UnityEngine;

[CreateAssetMenu(fileName = "EsbirroSO", menuName = "Scriptable Objects/EsbirroSO")]

public class EsbirroSO : ScriptableObject
{
    [Header("Separación de PLAYER 4 cycleAround")]
    public float DistancetoMovearound = 3f;

    [Header("Separación de grupo entre otros Esbirros")]
    public int SeparationRadius;
    public float SeparationStrength;

    [Header("selección Proyectil")]
    public GameObject prefabAttack1;
    public GameObject prefabAttack2;

    [Header("Recuperación")]
    [Tooltip("Escribe LevelOne, LevelTwo o LevelThree")]
    public RecoveryCases Level;

}


/*
 base values
    public float DistancetoMovearound = 3f;

    public float SeparationRadius = 1f;
    public float SeparationStrength = 1.5f;
 */