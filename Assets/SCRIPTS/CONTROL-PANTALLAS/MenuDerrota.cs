

using UnityEngine;

public class MenuDerrota : MonoBehaviour
{
    public void Reintentar()
    {
        if (GameStatePlayerData.Instance != null)
        {
            GameStatePlayerData.Instance.Reintentar();
        }
        else
        {
            Debug.LogError("No se encontro GameStatePlayerData");
        }
    }

    public void VolverAlMenu()
    {
        if (GameStatePlayerData.Instance != null)
        {
            GameStatePlayerData.Instance.IrAlMenu();
        }
        else
        {
            Debug.LogError("No se encontro GameStatePlayerData");
        }
    }
}
