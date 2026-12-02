
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlPausa : MonoBehaviour
{
    [SerializeField] private GameObject panelPausa;

    public void PausarJuego()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ContinuarJuego()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("OnboardingLv");
    }

    public void VolverMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameStart");
    }
}
