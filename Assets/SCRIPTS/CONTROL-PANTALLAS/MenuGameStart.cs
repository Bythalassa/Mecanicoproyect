using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuGameStart : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneManager.LoadScene("OnboardingLevel");
    }

    public void SalirJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}