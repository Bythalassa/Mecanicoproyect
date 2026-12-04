
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using MoreMountains.Feedbacks;

public class VidaPlayerPrueba2D : MonoBehaviour, IDamageable
{
    [Header("Vida del jugador")]
    [SerializeField] private float vidaMaxima = 100f;
    [SerializeField] private float danioPorImpacto = 10f;

    private float vidaActual;
    private MMF_Player mmfPlayer;

    public static event Action<float> OnVidaCambiada;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        mmfPlayer = GetComponent<MMF_Player>();
    }

    private void Start()
    {
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());
    }

    public void TakeDamage()
    {
        Debug.Log("TakeDamage se ejecuto");

        if (vidaActual <= 0f)
            return;

        if (mmfPlayer != null)
        {
            mmfPlayer.PlayFeedbacks();
        }
        else
        {
            Debug.LogError("No se encontro MMF_Player en el Player");
        }

        vidaActual -= danioPorImpacto;
        vidaActual = Mathf.Max(0f, vidaActual);

        Debug.Log("Player recibio daño. Vida restante: " + vidaActual);

        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida());

        if (vidaActual <= 0f)
        {
            Debug.Log("Player derrotado");

            SceneManager.LoadScene("Derrota");
        }
    }

    public float ObtenerPorcentajeVida()
    {
        if (vidaMaxima <= 0f)
            return 0f;

        return vidaActual / vidaMaxima;
    }
}
