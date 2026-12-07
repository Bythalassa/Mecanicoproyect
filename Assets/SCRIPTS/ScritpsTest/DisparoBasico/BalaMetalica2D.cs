using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BalaMetalica2D : MonoBehaviour
{
    [Header("Configuracion de la bala")]
    [SerializeField] private float velocidad = 12f;
    [SerializeField] private float danio = 10f;
    [SerializeField] private float tiempoVida = 3f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    public void Inicializar(float direccion)
    {
        rb.linearVelocity = new Vector2(
            Mathf.Sign(direccion) * velocidad,
            0f
        );
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log($"[BalaMetalica] Tocó: {otro.name} | capa: {LayerMask.LayerToName(otro.gameObject.layer)}");

        // No dañar al player
        if (otro.GetComponentInParent<VidaPlayer>() != null)
            return;

        IDamageable objetivo = otro.GetComponentInParent<IDamageable>();
        if (objetivo == null) return;

        Debug.Log($"[BalaMetalica] Daño {danio} a {otro.name}");
        objetivo.TakeDamage(danio);
        Destroy(gameObject);
    }
}
