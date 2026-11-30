using UnityEngine;
using UnityEngine.UI;

public class HUDVidaPlayer : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image barraVida;

    private void OnEnable()
    {
        VidaPlayerPrueba2D.OnVidaCambiada += ActualizarBarra;
    }

    private void OnDisable()
    {
        VidaPlayerPrueba2D.OnVidaCambiada -= ActualizarBarra;
    }

    private void ActualizarBarra(float porcentajeVida)
    {
        if (barraVida != null)
        {
            barraVida.fillAmount = porcentajeVida;
        }
    }
}