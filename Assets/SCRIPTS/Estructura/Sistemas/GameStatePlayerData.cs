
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

    [Header("Vida compartida de los personajes")]
    [SerializeField] private float vidaMaxima = 100f;

    //mandar actual jugador
    public event Action<ActualCharacter, Transform> OnPersonajeActualCambiado;

    private float vidaActual;

    public Transform JugadorTransform { get; private set; }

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

        vidaActual = vidaMaxima;
    }

    public void ActualizarCurrent(ActualCharacter personaje, Transform jugador)
    {
        PersonajeActivo = personaje;
        JugadorTransform = jugador;
        OnPersonajeActualCambiado?.Invoke(personaje,jugador);
    }

    public void SeleccionarPersonaje(ActualCharacter personaje)
    {
        PersonajeActivo = personaje;
        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida(personaje));
    }

    public void RecibirDanio(ActualCharacter personaje, float danio)
    {
        if (Estado == EstadoJuego.GameOver || danio <= 0f)
            return;

        vidaActual -= danio;

        if (vidaActual < 0f)
            vidaActual = 0f;

        Debug.Log("Vida compartida: " + vidaActual);

        OnVidaCambiada?.Invoke(ObtenerPorcentajeVida(personaje));

        if (vidaActual <= 0f)
        {
            GameOver();
        }
    }

    public float ObtenerVida(ActualCharacter personaje)
    {
        return vidaActual;
    }

    public float ObtenerPorcentajeVida(ActualCharacter personaje)
    {
        if (vidaMaxima <= 0f)
            return 0f;

        return vidaActual / vidaMaxima;
    }

    private void ReiniciarVidas()
    {
        vidaActual = vidaMaxima;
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
