
using UnityEngine;

public class SistemaCheckpoint : MonoBehaviour
{
    private static Vector3 posicionCheckpoint;
    private static bool checkpointGuardado = false;

    void Start()
    {
        if (checkpointGuardado == false)
        {
            posicionCheckpoint = transform.position;
            checkpointGuardado = true;
        }
        else
        {
            transform.position = posicionCheckpoint;
        }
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
