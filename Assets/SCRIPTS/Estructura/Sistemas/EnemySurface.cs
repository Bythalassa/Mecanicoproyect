using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemySurface : MonoBehaviour
{
    [Header("Suelo")]
    [SerializeField] private Transform pies;
    [SerializeField] private float radioPies = 0.1f;
    [SerializeField] private LayerMask capaSuelo;

    [Header("Superficies especiales")]
    [SerializeField] private LayerMask capaColgable;
    [SerializeField] private LayerMask capaPared;
    [SerializeField] private float alturaCentro = 0.5f;

    public bool Colgado { get; private set; }
    public bool EnPared { get; private set; }
    public float Lado { get; set; }

    private Rigidbody2D rb;
    private float gravedadOriginal;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gravedadOriginal = rb.gravityScale;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public bool EstaEnSuelo()
    {
        return Physics2D.OverlapCircle(pies.position, radioPies, capaSuelo);
    }

    private bool EsDeCapa(GameObject obj, LayerMask capa)
    {
        return (capa.value & (1 << obj.layer)) != 0;
        /* Cuando dos colliders se tocan, Unity calcula uno o
--  más puntos de contacto: los lugares exactos donde se tocan. col.GetContact(0) te da el primero de esos puntos.
--  normal : Es una flecha de largo 1 que sale perpendicular a la superficie, apuntando hacia afuera de la plataforma,
--  hacia el robot. Por ejemplo:
--  {el robot toca } el suelo, desde arriba    (0, 1), {normal} hacia arriba */
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (EsDeCapa(col.gameObject, capaColgable))
            Colgarse();
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (Colgado || col.contactCount == 0 || !EsDeCapa(col.gameObject, capaPared)) return;

        transform.up = col.GetContact(0).normal;
        EnPared = true;
        rb.gravityScale = 0f;
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (!EsDeCapa(col.gameObject, capaPared)) return;

        Vector2 puntoPies = rb.position - (Vector2)transform.up * alturaCentro;
        Vector2 atras = -(Vector2)transform.right * Lado;
        RaycastHit2D cara = Physics2D.Raycast(puntoPies, atras, alturaCentro * 2f, capaPared);

        if (cara)
        {
            transform.up = cara.normal;
            rb.position = cara.point + cara.normal * alturaCentro;
            return;
        }

        Enderezarse();
    }

    private void Colgarse()
    {
        Colgado = true;
        EnPared = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    public void Soltarse()
    {
        Colgado = false;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        Enderezarse();
    }

    private void Enderezarse()
    {
        EnPared = false;
        rb.gravityScale = gravedadOriginal;
        transform.up = Vector2.up;
    }
}