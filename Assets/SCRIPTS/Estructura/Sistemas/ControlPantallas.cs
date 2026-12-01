using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlPantallas : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("OnboardingLv");
    }

    public void Continue()
    {
        SceneManager.LoadScene("GameStart");
    }

    public void Retry()
    {
        SceneManager.LoadScene("OnboardingLv");
    }

    public void ReturnMenu()
    {
        SceneManager.LoadScene("GameStart");
    }
}