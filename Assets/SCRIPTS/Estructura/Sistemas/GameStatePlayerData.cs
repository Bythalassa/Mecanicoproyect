
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EstadoJuego
{
    Jugando,
    GameOver,
}

public class GameStatePlayerData : MonoBehaviour
{
    public static GameStatePlayerData Instance { get; private set; }

    public static event Action<float> OnVidaCambiada;

    private float Puntaje;

    private string escenaGameOver = "Derrota";
    private string escenaMenu = "GameStart";
    private EstadoJuego Estado = EstadoJuego.Jugando;

    [Header("Vida de los personajes")]
    [SerializeField] private float vidaMaxima = 100f;

    private float vidaClockborg;
    private float vidaClocksiniester;
    private float vidaBirdbot;

    public ActualCharacter PersonajeActivo { get; private set; }
        = ActualCharacter.ActualClockborg;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        vidaClockborg = vidaMaxima;
        vidaClocksiniester = vidaMaxima;
        vidaBirdbot = vidaMaxima;
    }

    public void SeleccionarPersonaje(ActualCharacter personaje)
    {
        PersonajeActivo = personaje;

        Debug.Log("Personaje activo: " + PersonajeActivo);

        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida(personaje));
    }

    public void RecibirDanio(ActualCharacter personaje, float danio)
    {
        if (Estado == EstadoJuego.GameOver || danio <= 0f)
            return;

        switch (personaje)
        {
            case ActualCharacter.ActualClockborg:
                vidaClockborg -= danio;
                if (vidaClockborg < 0f)
                    vidaClockborg = 0f;
                break;

            case ActualCharacter.ActualClocksiniester:
                vidaClocksiniester -= danio;
                if (vidaClocksiniester < 0f)
                    vidaClocksiniester = 0f;
                break;

            case ActualCharacter.ActualBirdbot:
                vidaBirdbot -= danio;
                if (vidaBirdbot < 0f)
                    vidaBirdbot = 0f;
                break;
        }

        Debug.Log("Vida de " + personaje + ": " + ObtenerVida(personaje));

        if (personaje == PersonajeActivo)
        {
            OnVidaCambiada?.Invoke(ObtenerPorcentajeVida(personaje));
        }

        if (ObtenerVida(personaje) <= 0f)
        {
            GameOver();
        }
    }

    public float ObtenerVida(ActualCharacter personaje)
    {
        switch (personaje)
        {
            case ActualCharacter.ActualClockborg:
                return vidaClockborg;

            case ActualCharacter.ActualClocksiniester:
                return vidaClocksiniester;

            case ActualCharacter.ActualBirdbot:
                return vidaBirdbot;
        }

        return 0f;
    }

    public float ObtenerPorcentajeVida(ActualCharacter personaje)
    {
        if (vidaMaxima <= 0f)
            return 0f;

        return ObtenerVida(personaje) / vidaMaxima;
    }

    private void ReiniciarVidas()
    {
        vidaClockborg = vidaMaxima;
        vidaClocksiniester = vidaMaxima;
        vidaBirdbot = vidaMaxima;
    }

    private void GameOver()
    {
        Estado = EstadoJuego.GameOver;
        SceneManager.LoadScene(escenaGameOver);
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        Puntaje = 0;
        Estado = EstadoJuego.Jugando;

        ReiniciarVidas();

        SceneManager.LoadScene("OnboardingLv");
    }

    public void AñadirPuntaje(float puntaje)
    {
        Puntaje += puntaje;
    }

    public void SiguienteNivel()
    {
        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(siguiente);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        Estado = EstadoJuego.Jugando;

        ReiniciarVidas();

        SceneManager.LoadScene(escenaMenu);
    }

    public float PuntajeActual => Puntaje;
}
