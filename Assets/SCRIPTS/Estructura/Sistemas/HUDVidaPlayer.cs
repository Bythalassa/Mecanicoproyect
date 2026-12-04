using UnityEngine;
using UnityEngine.UI;

public class HUDVidaPlayer : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image barraVida;


    /*VidaPlayerPrueba2D tiene que ser un script que maneje el take damage de los tres personajes.
     * GameManager (Script :GameStatePlayerData)
     * Un Case Switch que sepa que personaje esta activo y que vida tiene cada uno de ellos. 
     * El enum ActualCharacter se va a llamar desde el GameManager y va a tener que saber que personaje esta activo.
     * El valor de Vida se llama desde el objeto del PLayer (Cloborg/Clocksiniester/Birdbot) y se queda con esa referencia de vida  
     *  el game manager guarda la referencia de vida global y esto se pasa al canvas ui (barra de vida)
     */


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