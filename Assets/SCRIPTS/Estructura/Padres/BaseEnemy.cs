using System.Collections;
using UnityEngine;
public abstract class BaseEnemy : MonoBehaviour, IDamageable, ISlowdownable
{
    #region VARS
    protected abstract EnemyBaseSO Data { get; }
    protected abstract EsbirroSO DataEsbirro { get; }
    protected abstract float VelocidadBase { get; }
    protected Rigidbody2D rb;
    protected EnemyLife vida;
    private SpriteRenderer sprite;
    protected abstract void Atacar();

    [Header("Movimiento del enemigo")]
    [SerializeField] protected Transform jugador;

    [Header("Separación")]
    [SerializeField] private LayerMask capaEnemigos;

    protected float vidaActual;
    protected EnemyStates estadoActual = EnemyStates.Idle;
    private CooldownType cooldownActual = CooldownType.Fast;

    protected float tiempoEnEstado;
    private float tiempoEntreAtaques;
    private float tiempoAcumuladoAtaque;

    [Header("Cooldown de ataques")]
    [SerializeField] private float cooldownFast = 0.5f;
    [SerializeField] private float cooldownMedium = 1f;
    [SerializeField] private float cooldownSlow = 2f;

    [Header("Recuperación (porcentaje por segundo)")]
    protected EnemyRecovery recuperacion;

    [Header("Patrullaje")]
    private float origenPatrullaX;
    private int direccionPatrulla = 1;

    [Header("Suelo")]
    [SerializeField] private Transform pies;
    [SerializeField] private float radioPies = 0.1f;
    [SerializeField] private LayerMask capaSuelo;

    public static event System.Action<bool> IsMoving;
    private Vector2 posicionAnterior;

    [Header("Superficies especiales")]
    [SerializeField] private LayerMask capaColgable;
    [SerializeField] private LayerMask capaPared;

    protected bool colgado;
    protected bool enPared;
    private Vector2 normalPared = Vector2.up;
    private float gravedadOriginal;

    [Header("Caminar por paredes")]
    [SerializeField] private float alturaCentro = 0.5f;

    private int mascaraPared;
    private float ladoActual;

    #endregion VARS

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        vida = GetComponent<EnemyLife>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        vida.OnUpdatePerLife += ActualizarCooldown;
        vida.OnMuerte += Death;
        vida.Inicializar(Data.vida);// la vida máxima sale del SO
        posicionAnterior = rb.position;

        gravedadOriginal = rb.gravityScale;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        mascaraPared = LayerMask.GetMask();

        recuperacion = GetComponent<EnemyRecovery>();
    }

    protected virtual void Start()
    {
        BuscarJugador();
        SwitchTo(EnemyStates.Idle);
    }
    protected virtual void OnEnable()
    {
        InputManagerController.OnCharacterChanged += AlCambiarPersonaje;
    }

    protected virtual void OnDisable()
    {
        InputManagerController.OnCharacterChanged -= AlCambiarPersonaje;
    }
    private void AlCambiarPersonaje(CharacterType tipo)
    {
        BuscarJugador();
    }

    protected void BuscarJugador()
    {
        GameObject obj = GameObject.FindWithTag("Player");

        if (obj == null)
            obj = GameObject.FindWithTag("Birdbot");

        jugador = obj != null ? obj.transform : null;
    }

    // -------------------SwitchCases--------------------------------

    // Cooldown attack
    protected void SwitchTo(CooldownType current)
    {
        switch (current)
        {
            case CooldownType.Fast: tiempoEntreAtaques = cooldownFast; break;
            case CooldownType.Medium: tiempoEntreAtaques = cooldownMedium; break;
            case CooldownType.Slow: tiempoEntreAtaques = cooldownSlow; break;
        }
    }

    // Estado del Enemigo 
    protected virtual void AlEntrarEstado(EnemyStates estado) { }
    protected void SwitchTo(EnemyStates nuevo_estado)
    {
        if (estadoActual == EnemyStates.OnDeath) return;

        estadoActual = nuevo_estado;
        tiempoEnEstado = 0f;
        AlEntrarEstado(nuevo_estado);
    }

    protected virtual void Death()
    {
        SwitchTo(EnemyStates.OnDeath);
    }

    // -------------------funciones--------------------------------

    protected Vector2 ComprobarMovimiento()
    {
        Vector2 movimiento = rb.position - posicionAnterior;
        posicionAnterior = rb.position;

        if (movimiento != Vector2.zero)
            return movimiento.normalized;

        return Vector2.zero;
    }

    // COOLDOWN SEGUN PORCENTAJE DE VIDA
    private void ActualizarCooldown(float porcentaje)
    {
        if (porcentaje > 0.6f)
            cooldownActual = CooldownType.Fast;    // entre 100% y 60%
        else if (porcentaje > 0.1f)
            cooldownActual = CooldownType.Medium;  // entre 60% y 10%
        else
            cooldownActual = CooldownType.Slow;    // 10% o menos

        SwitchTo(cooldownActual);
    }

    // PERSECUCION COMPARTIDA
    protected void PerseguirJugador()
    {
        Vector2 haciaJugador = (Vector2)jugador.position - rb.position;
        float lado = Vector2.Dot(haciaJugador, transform.right) > 0f ? 1f : -1f;
        //
        Mover(new Vector2(lado, 0f));
    }

    // DISPARO COMPARTIDO
    protected void IntentarAtacar()
    {
        if (jugador == null ) return;

        // El reloj del enemigo avanza mas lento
        // cuando Speed Gear esta activado.
        tiempoAcumuladoAtaque +=
            Time.fixedDeltaTime *
            SpeedGearManager.VelocidadGlobal;

        if (tiempoAcumuladoAtaque < tiempoEntreAtaques)
            return;

        tiempoAcumuladoAtaque = 0f;
        Atacar();
    }

    protected void IniciarPatrulla()
    {
        origenPatrullaX = rb.position.x;
        direccionPatrulla = Random.value < 0.5f ? 1 : -1;
    }

    protected void Patrullar()
    {
        float desplazamiento = rb.position.x - origenPatrullaX;
        Debug.Log("desplazamiento: " + desplazamiento + " | rango: " + DataEsbirro.DistancetoMovearound + " | direccion: " + direccionPatrulla);

        if (desplazamiento >= DataEsbirro.DistancetoMovearound)
            direccionPatrulla = -1;
        else if (desplazamiento <= -DataEsbirro.DistancetoMovearound)
            direccionPatrulla = 1;

        Mover(new Vector2(direccionPatrulla, 0f));
    }

    protected void Girar(float direccionX)
    {
        if (sprite == null) return;

        if (direccionX > 0.01f)
            sprite.flipX = false;
        else if (direccionX < -0.01f)
            sprite.flipX = true;
    }

    protected void Mover(Vector2 direccion)
    {
        if (colgado) Soltarse();

        ladoActual = direccion.x;
        float velocidad = VelocidadBase * SpeedGearManager.VelocidadGlobal;

        if (enPared)
            rb.linearVelocity = (Vector2)transform.right * ladoActual * velocidad - (Vector2)transform.up * 2f;
        else
            rb.linearVelocity = new Vector2(ladoActual * velocidad, rb.linearVelocity.y);

        Girar(ladoActual);
    }

    protected void Detener()
    {
        if (colgado) return;
        if (enPared)
            rb.linearVelocity = Vector2.zero;
        else
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    protected float DistanciaAlJugador()
    {      return Vector2.Distance(rb.position, jugador.position);  }
    protected bool EstaEnSuelo()
    {return Physics2D.OverlapCircle(pies.position, radioPies, capaSuelo);  }

    protected bool SepararseDeOtros()
    {
        float empuje = 0f;
        Collider2D[] vecinos = Physics2D.OverlapCircleAll(rb.position, DataEsbirro.SeparationRadius, capaEnemigos);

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

        Mover(new Vector2(lado * DataEsbirro.SeparationStrength, 0f));
        Girar(jugador.position.x - rb.position.x);
        return true;
    }

    // SPEED GEAR
    public virtual void Slowdown()
    { SwitchTo(cooldownActual);    }

    protected virtual void OnDestroy()
    {
        if (vida == null) return;
        vida.OnUpdatePerLife -= ActualizarCooldown;
        vida.OnMuerte -= Death;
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

    protected void IniciarRecuperacion()
    {
        recuperacion.Iniciar(DataEsbirro.Level);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (EsDeCapa(col.gameObject, capaColgable))
            Colgarse();
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (colgado || col.contactCount == 0 || !EsDeCapa(col.gameObject, capaPared)) return;

        transform.up = col.GetContact(0).normal;
        enPared = true;
        rb.gravityScale = 0f;
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (!EsDeCapa(col.gameObject, capaPared)) return;

        Vector2 pies = rb.position - (Vector2)transform.up * alturaCentro;
        Vector2 atras = -(Vector2)transform.right * ladoActual;
        RaycastHit2D cara = Physics2D.Raycast(pies, atras, alturaCentro * 2f, capaPared);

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
        colgado = true;
        enPared = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    protected void Soltarse()
    {
        colgado = false;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        Enderezarse();
    }

    private void Enderezarse()
    {
        enPared = false;
        rb.gravityScale = gravedadOriginal;
        transform.up = Vector2.up;
    }

}
