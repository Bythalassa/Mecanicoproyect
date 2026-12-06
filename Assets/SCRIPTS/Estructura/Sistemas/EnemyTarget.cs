using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyTarget : MonoBehaviour
{
    /*esbirro tiene buscar y buscar jugador*/

    private Rigidbody2D rb;

    public ActualCharacter JugadorActual { get; private set; }
    public Transform Jugador { get; private set; }
    public bool HayJugador => Jugador != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void Start()
    {
        var gs = GameStatePlayerData.Instance;
        if (gs == null) return;

        JugadorActual = gs.PersonajeActivo;
        Jugador = gs.JugadorTransform;
        gs.OnPersonajeActualCambiado += CambiarJugador;
    }

    private void OnDestroy()
    {
        if (GameStatePlayerData.Instance != null)
            GameStatePlayerData.Instance.OnPersonajeActualCambiado -= CambiarJugador;
    }

    private void CambiarJugador(ActualCharacter personaje, Transform jugador)
    {
        JugadorActual = personaje;
        Jugador = jugador;
        Debug.Log("Enemigo: el jugador actual es " + personaje);
    }

    public float Distancia()
    {
        return Vector2.Distance(rb.position, Jugador.position);
    }
}