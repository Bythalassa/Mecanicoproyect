using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private EnemyMotor motor;
    private float origenX;
    private int direccion = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        motor = GetComponent<EnemyMotor>();
    }

    public void Iniciar()
    { 

        origenX = rb.position.x;
        direccion = Random.value < 0.5f ? 1 : -1;
    }

    public void Patrullar(float rango, float velocidadBase)
    {
        float desplazamiento = rb.position.x - origenX;

        if (desplazamiento >= rango)
            direccion = -1;
        else if (desplazamiento <= -rango)
            direccion = 1;

        motor.Mover(direccion, velocidadBase);
    }
}