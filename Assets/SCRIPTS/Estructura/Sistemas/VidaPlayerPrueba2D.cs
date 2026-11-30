using System;
using UnityEngine;

public class VidaPlayerPrueba2D : MonoBehaviour, IDamageable
{
    [Header("Vida del jugador")]
    [SerializeField] private float vidaMaxima = 100f;
    [SerializeField] private float danioPorImpacto = 10f;

    private float vidaActual;

    // Evento que avisa cuando cambia la vida
    public static event Action<float> OnVidaCambiada;

    private void Awake()
    {
        vidaActual = vidaMaxima;
    }

    private void Start()
    {
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());
    }

    // Funcion de la interfaz IDamageable
    public void TakeDamage()
    {
        if (vidaActual <= 0f)
            return;

        vidaActual -= danioPorImpacto;
        vidaActual = Mathf.Max(0f, vidaActual);

        Debug.Log(
            "Player recibio daño. Vida restante: " +
            vidaActual
        );

        // Avisamos a los sistemas que escuchan el evento
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());

        if (vidaActual <= 0f)
        {
            Debug.Log("Player derrotado");

            // No destruimos al Player porque
            // estamos realizando una prueba.
        }
    }

    public float ObtenerPorcentajeVida()
    {
        if (vidaMaxima <= 0f)
            return 0f;

        return vidaActual / vidaMaxima;
    }
}