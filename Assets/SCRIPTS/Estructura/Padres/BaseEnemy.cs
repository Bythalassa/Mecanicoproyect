using System.Collections;
using UnityEngine;
public abstract class BaseEnemy : MonoBehaviour, IDamageable, ISlowdownable
{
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
    [SerializeField] private float recuperacionLenta = 0.05f;
    [SerializeField] private float recuperacionMedia = 0.15f;
    private bool recuperando;
    private RecoveryType tipoRecuperacion;
    private int etapa;
    private float tiempoPausa;

    [Header("Patrullaje")]
    private float origenPatrullaX;
    private int direccionPatrulla = 1;

    [Header("Suelo")]
    [SerializeField] private Transform pies;
    [SerializeField] private float radioPies = 0.1f;
    [SerializeField] private LayerMask capaSuelo;

    public static event System.Action<bool> IsMoving;
    private Vector2 posicionAnterior;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        vida = GetComponent<EnemyLife>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        vida.OnUpdatePerLife += ActualizarCooldown;
        vida.OnMuerte += Death;
        vida.Inicializar(Data.vida);// la vida máxima sale del SO
        posicionAnterior = rb.position;

    }

    protected virtual void Start()
    {
        BuscarJugador();
        SwitchTo(EnemyStates.Idle);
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

    // RECUPERACION PENDIENTE
    protected virtual void SwitchTo(RecoveryType current)
    {
        tipoRecuperacion = current;
        etapa = 0;
        tiempoPausa = 0f;
        recuperando = true;
    }

    // -------------------funciones--------------------------------

    protected Vector2 ComprobarMovimiento()
    {
        Vector2 movimiento = rb.position - posicionAnterior;
        posicionAnterior = rb.position;

        if (movimiento.sqrMagnitude > 0.00001f)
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
        float lado = jugador.position.x > rb.position.x ? 1f : -1f;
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
        float velocidad = VelocidadBase * SpeedGearManager.VelocidadGlobal;
        rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);
        Girar(direccion.x);
    }

    protected void Detener()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    protected float DistanciaAlJugador()
    {
        return Vector2.Distance(rb.position, jugador.position);
    }
    protected bool EstaEnSuelo()
    {
        return Physics2D.OverlapCircle(pies.position, radioPies, capaSuelo);
    }

    protected void IniciarRecuperacion()
    {
        switch (DataEsbirro.Level)
        {
            case "LevelOne": SwitchTo(RecoveryType.EasyOut); break;
            case "LevelTwo": SwitchTo(RecoveryType.EasyIn); break;
            case "LevelThree": SwitchTo(RecoveryType.EasyOutEasyIn); break;
        }
    }

    protected void ActualizarRecuperacion()
    {
        if (!recuperando || vida.VidaActual <= 0f) return;

        switch (tipoRecuperacion)
        {
            case RecoveryType.EasyIn:
                if (CurarHasta(0.8f, 0f))
                    recuperando = false;
                break;

            case RecoveryType.EasyOut:
                if (etapa == 0 && CurarHasta(0.5f, recuperacionLenta))
                    etapa = 1;
                else if (etapa == 1 && CurarHasta(0.7f, recuperacionLenta))
                    recuperando = false;
                break;

            case RecoveryType.EasyOutEasyIn:
                if (etapa == 0 && CurarHasta(0.45f, recuperacionMedia))
                {
                    etapa = 1;
                }
                else if (etapa == 1)
                {
                    tiempoPausa += Time.fixedDeltaTime;
                    if (tiempoPausa >= 1f)
                        etapa = 2;
                }
                else if (etapa == 2 && CurarHasta(0.85f, recuperacionMedia))
                {
                    recuperando = false;
                }
                break;
        }
    }
    private bool CurarHasta(float objetivo, float porSegundo)
    {
        float falta = objetivo * vida.VidaMaxima - vida.VidaActual;
        if (falta <= 0f) return true;

        float paso = porSegundo <= 0f
            ? falta
            : vida.VidaMaxima * porSegundo * Time.fixedDeltaTime * SpeedGearManager.VelocidadGlobal;

        vida.Curar(paso < falta ? paso : falta);
        return paso >= falta;
    }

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
    {
        SwitchTo(cooldownActual);
    }
    protected virtual void OnDestroy()
    {
        if (vida == null) return;
        vida.OnUpdatePerLife -= ActualizarCooldown;
        vida.OnMuerte -= Death;
    }

}
