
using UnityEngine;

public class SistemaCheckpoint : MonoBehaviour
{
    private Vector3 posicionCheckpoint;

    void Start()
    {
        posicionCheckpoint = transform.position;
    }

    public void GuardarCheckpoint(Vector3 nuevaPosicion)
    {
        posicionCheckpoint = nuevaPosicion;

        Debug.Log("Checkpoint guardado");
    }

    public void Reaparecer()
    {
        transform.position = posicionCheckpoint;

        Debug.Log("Jugador reaparecio en el checkpoint");
    }
}
