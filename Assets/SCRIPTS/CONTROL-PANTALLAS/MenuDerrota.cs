
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuDerrota : MonoBehaviour
{
    public void Reintentar()
    {
        SceneManager.LoadScene("JerenTest");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("GameStart");
    }
}
