using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStatePlayerData : MonoBehaviour
{
    public static GameStatePlayerData Instance { get; private set; }

     private string escenaGameOver = "DerrotaUNO";
     private string escenaMenu = "StartGameUNO";

    // ... Awake, Puntaje, Vidas, etc. igual que antes

    private void GameOver()
    {
        EstadoJuego Estado = EstadoJuego.GameOver;
        SceneManager.LoadScene(escenaGameOver);
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        Puntaje = 0;
        Vidas = 3;
        Estado = EstadoJuego.Jugando;
        // recarga el nivel actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
}
