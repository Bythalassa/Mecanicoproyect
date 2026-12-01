using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyTarget : MonoBehaviour
{
    public Transform Jugador { get; private set; }

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        InputManagerController.OnCharacterChanged += AlCambiarPersonaje;
    }

    private void OnDisable()
    {
        InputManagerController.OnCharacterChanged -= AlCambiarPersonaje;
    }

    public void AlCambiarPersonaje(CharacterType tipo)
    {
        Buscar();
    }

    public void Buscar()
    {

        GameObject obj = GameObject.FindWithTag("Player");

        if (obj == null)
            obj = GameObject.FindWithTag("Birdbot");

        Jugador = obj != null ? obj.transform : null;
    }

    public float Distancia()
    {
        return Vector2.Distance(rb.position, Jugador.position);
    }
}