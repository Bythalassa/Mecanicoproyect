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

    private float Puntaje;

    private string escenaGameOver = "DerrotaUNO";
    private string escenaMenu = "StartGameUNO";
    private EstadoJuego Estado = EstadoJuego.Jugando;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ... Awake, Puntaje, Vidas, etc. igual que antes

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
        // recarga el nivel actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
        SceneManager.LoadScene(escenaMenu);
    }

    public float PuntajeActual => Puntaje;
}
