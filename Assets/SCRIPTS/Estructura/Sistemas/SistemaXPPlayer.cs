
using System;
using UnityEngine;

public class SistemaXPPlayer : MonoBehaviour
{
    [Header("Experiencia")]
    [SerializeField] private int xpPorEnemigo = 10;

    private int xpActual;

    public static event Action<int> OnXPChanged;

    private void OnEnable()
    {
        BaseEnemy.OnEnemyKilled += SumarXP;
    }

    private void OnDisable()
    {
        BaseEnemy.OnEnemyKilled -= SumarXP;
    }

    private void Start()
    {
        OnXPChanged?.Invoke(xpActual);
    }

    private void SumarXP(BaseEnemy enemigo)
    {
        if (enemigo == null)
            return;

        xpActual += xpPorEnemigo;

        OnXPChanged?.Invoke(xpActual);

        Debug.Log("XP actual: " + xpActual);
    }
}
