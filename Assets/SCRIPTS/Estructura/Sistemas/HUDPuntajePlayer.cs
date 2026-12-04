
using UnityEngine;
using TMPro;

public class HUDPuntajePlayer : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_Text textoPuntaje;

    [Header("Puntaje")]
    [SerializeField] private int puntosPorEnemigo = 100;

    private void OnEnable()
    {
        BaseEnemy.OnEnemyKilled += SumarPuntaje;
        ActualizarTexto();
    }

    private void OnDisable()
    {
        BaseEnemy.OnEnemyKilled -= SumarPuntaje;
    }

    private void SumarPuntaje(BaseEnemy enemigo)
    {
        GameStatePlayerData.Instance.AñadirPuntaje(puntosPorEnemigo);

        ActualizarTexto();

        Debug.Log("Puntaje actual: " + GameStatePlayerData.Instance.PuntajeActual);
    }

    private void ActualizarTexto()
    {
        if (textoPuntaje != null)
        {
            textoPuntaje.text = "SCORE: " + GameStatePlayerData.Instance.PuntajeActual;
        }
    }
}
