
using System;
using UnityEngine;
using MoreMountains.Feedbacks;

public class VidaPlayerPrueba2D : MonoBehaviour, IDamageable
{
    [Header("Vida del jugador")]
    [SerializeField] private float vidaMaxima = 100f;
    [SerializeField] private float danioPorImpacto = 10f;

    private float vidaActual;
    private SistemaCheckpoint sistemaCheckpoint;
    private MMF_Player mmfPlayer;

    // Evento que avisa cuando cambia la vida
    public static event Action<float> OnVidaCambiada;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        sistemaCheckpoint = GetComponent<SistemaCheckpoint>();
        mmfPlayer = GetComponent<MMF_Player>();
    }

    private void Start()
    {
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());
    }

    // Funcion de la interfaz IDamageable
    public void TakeDamage()
    {
        Debug.Log("TakeDamage se ejecuto");

        if (vidaActual <= 0f)
            return;

        // Reproducimos los efectos de recibir daño
        if (mmfPlayer != null)
        {
            Debug.Log("MMF_Player encontrado. Reproduciendo feedback...");
            mmfPlayer.PlayFeedbacks();
        }
        else
        {
            Debug.LogError("No se encontro MMF_Player en el Player");
        }

        vidaActual -= danioPorImpacto;
        vidaActual = Mathf.Max(0f, vidaActual);

        Debug.Log(
            "Player recibio daño. Vida restante: " +
            vidaActual
        );

        // Avisamos cuando cambia la vida
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());

        if (vidaActual <= 0f)
        {
            Debug.Log("Player derrotado");

            if (sistemaCheckpoint != null)
            {
                sistemaCheckpoint.Reaparecer();

                vidaActual = vidaMaxima;

                OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());

                Debug.Log("Player reaparecio con vida completa");
            }
        }
    }

    public float ObtenerPorcentajeVida()
    {
        if (vidaMaxima <= 0f)
            return 0f;

        return vidaActual / vidaMaxima;
    }
}
