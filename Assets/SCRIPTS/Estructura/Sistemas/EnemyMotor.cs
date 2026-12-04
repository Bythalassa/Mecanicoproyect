using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemySurface))]
public class EnemyMotor : MonoBehaviour
{
    [SerializeField] private float fuerzaPegado = 2f;

    private Rigidbody2D rb;
    private EnemySurface superficie;
    private SpriteRenderer sprite;
    private Vector2 posicionAnterior;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        superficie = GetComponent<EnemySurface>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        posicionAnterior = rb.position;
    }

    public void Mover(float lado, float velocidadBase)
    {
        if (superficie.Colgado) superficie.Soltarse();

        superficie.Lado = lado;
        float velocidad = velocidadBase * SpeedGearManager.VelocidadGlobal;

        if (superficie.EnPared)
            rb.linearVelocity = (Vector2)transform.right * lado * velocidad - (Vector2)transform.up * fuerzaPegado;
        else
            rb.linearVelocity = new Vector2(lado * velocidad, rb.linearVelocity.y);

        Girar(lado);
    }

    public void PerseguirA(Vector2 objetivo, float velocidadBase)
    {
        Vector2 hacia = objetivo - rb.position;
        float lado = Vector2.Dot(hacia, transform.right) > 0f ? 1f : -1f;
        Mover(lado, velocidadBase);
    }

    public void Detener()
    {
        if (superficie.Colgado) return;

        if (superficie.EnPared)
            rb.linearVelocity = Vector2.zero;
        else
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public void Girar(float direccionX)
    {
        if (sprite == null) return;

        if (direccionX > 0.01f)
            sprite.flipX = false;
        else if (direccionX < -0.01f)
            sprite.flipX = true;
    }

    public Vector2 ComprobarMovimiento()
    {
        Vector2 movimiento = rb.position - posicionAnterior;
        posicionAnterior = rb.position;

        if (movimiento != Vector2.zero)
            return movimiento.normalized;

        return Vector2.zero;
    }
}