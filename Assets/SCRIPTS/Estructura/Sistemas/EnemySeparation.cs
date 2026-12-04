using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class EnemySeparation : MonoBehaviour
{
    [SerializeField] private LayerMask capaEnemigos;

    private Rigidbody2D rb;
    private EnemyMotor motor;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        motor = GetComponent<EnemyMotor>();
    }

    public bool Separarse(float radio, float fuerza, float velocidadBase, float jugadorX)
    {
        float empuje = 0f;
        Collider2D[] vecinos = Physics2D.OverlapCircleAll(rb.position, radio, capaEnemigos);

        foreach (Collider2D vecino in vecinos)
        {
            if (vecino.attachedRigidbody == rb) continue;

            if (rb.position.x > vecino.transform.position.x)
                empuje += 1f;
            else
                empuje -= 1f;
        }

        if (empuje == 0f) return false;

        float lado = empuje > 0f ? 1f : -1f;

        motor.Mover(lado * fuerza, velocidadBase);
        motor.Girar(jugadorX - rb.position.x);
        return true;
    }
}