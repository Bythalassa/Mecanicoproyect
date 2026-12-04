
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyLife))]
[RequireComponent(typeof(EnemyTarget))]
[RequireComponent(typeof(EnemyRecovery))]
[RequireComponent(typeof(EnemyAttackTimer))]
[RequireComponent(typeof(EnemySurface))]
[RequireComponent(typeof(EnemyMotor))]
[RequireComponent(typeof(EnemyPatrol))]
[RequireComponent(typeof(EnemySeparation))]

public abstract class BaseEnemy : MonoBehaviour, IDamageable, ISlowdownable
{
    #region VARS

    protected abstract EnemyBaseSO Data { get; }
    protected abstract EsbirroSO DataEsbirro { get; }
    protected abstract float VelocidadBase { get; }

    protected Rigidbody2D rb;
    protected EnemyLife vida;

    protected abstract void Atacar();

    // Evento que avisa cuando un enemigo ataca
    public static event Action<BaseEnemy> OnEnemyAttacked;

    protected float vidaActual;
    protected EnemyStates estadoActual = EnemyStates.Idle;
    protected float tiempoEnEstado;

    protected Transform jugador => objetivo.Jugador;
    protected bool colgado => superficie.Colgado;
    protected bool enPared => superficie.EnPared;

    [Header("Fetched Functions")]
    protected EnemyTarget objetivo;
    protected EnemyAttackTimer temporizadorAtaque;
    protected EnemySurface superficie;
    protected EnemyMotor motor;
    protected EnemyPatrol patrulla;
    protected EnemySeparation separacion;

    [Header("Recuperación (porcentaje por segundo)")]
    protected EnemyRecovery recuperacion;

    [Header("Suelo")]
    [SerializeField] private Transform pies;
    [SerializeField] private float radioPies = 0.1f;
    [SerializeField] private LayerMask capaSuelo;

    public static event System.Action<bool> IsMoving;

    // Evento que avisa qué enemigo murió
    public static event Action<BaseEnemy> OnEnemyKilled;

    #endregion VARS

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        vida = GetComponent<EnemyLife>();
        recuperacion = GetComponent<EnemyRecovery>();
        objetivo = GetComponent<EnemyTarget>();
        temporizadorAtaque = GetComponent<EnemyAttackTimer>();
        superficie = GetComponent<EnemySurface>();
        motor = GetComponent<EnemyMotor>();
        patrulla = GetComponent<EnemyPatrol>();
        separacion = GetComponent<EnemySeparation>();

        vida.OnMuerte += Death;
        vida.Inicializar(Data.vida);
    }

    protected virtual void Start()
    {
        // BuscarJugador();
        SwitchTo(EnemyStates.Idle);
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

    // -------------------funciones--------------------------------

    protected virtual void Death()
    {
        SwitchTo(EnemyStates.OnDeath);
        OnEnemyKilled?.Invoke(this);
    }

    protected void IntentarAtacar()
    {
        if (jugador != null && temporizadorAtaque.ListoParaAtacar())
        {
            Atacar();

            // Avisamos que el enemigo acaba de atacar
            OnEnemyAttacked?.Invoke(this);
        }
    }

    // SPEED GEAR
    public virtual void Slowdown() { }

    protected virtual void OnDestroy()
    {
        if (vida != null)
            vida.OnMuerte -= Death;
    }

    protected void BuscarJugador(CharacterType characterType)
    {
        objetivo.AlCambiarPersonaje(characterType);
    }

    protected float DistanciaAlJugador() => objetivo.Distancia();
    protected void PerseguirJugador() => motor.PerseguirA(jugador.position, VelocidadBase);
    protected void Mover(Vector2 direccion) => motor.Mover(direccion.x, VelocidadBase);
    protected void Detener() => motor.Detener();
    protected void Girar(float direccionX) => motor.Girar(direccionX);
    protected Vector2 ComprobarMovimiento() => motor.ComprobarMovimiento();
    protected void IniciarPatrulla() => patrulla.Iniciar();
    protected void Patrullar() => patrulla.Patrullar(DataEsbirro.DistancetoMovearound, VelocidadBase);
    protected bool EstaEnSuelo() => superficie.EstaEnSuelo();
    protected void Soltarse() => superficie.Soltarse();

    protected void IniciarRecuperacion() =>
        recuperacion.Iniciar(DataEsbirro.Level);

    protected bool SepararseDeOtros() =>
        separacion.Separarse(DataEsbirro.SeparationRadius, DataEsbirro.SeparationStrength, VelocidadBase, jugador.position.x);
}
