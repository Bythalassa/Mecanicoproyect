using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MiniBot : BaseEnemy
{
    [Header("Componentes")]
    [SerializeField] private EnemyBaseSO datos;
    [SerializeField] private EsbirroSO datosEsbirro; 
    protected override EnemyBaseSO Data => datos;
    protected override EsbirroSO DataEsbirro => datosEsbirro;
    private BaseStats stats;

    [Header("Ataque")]
    protected float ataquesRealizados;
    /*Los dos prefabs, prefabAttack1 y prefabAttack2, tienen que llevar ProyectilEnemigoSpeedGear2D*/

    [SerializeField] private Transform puntoDisparo;
    protected override float VelocidadBase => stats.BaseSpeed;
    
    [Header("Salto")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float alturaParaSaltar = 1f;
    [SerializeField] private float tiempoEntreSaltos = 0.5f;
    private float tiempoDesdeSalto;

    //[Header("Actions")]
    public  event System.Action OnIdle;
    public event System.Action OnJump;
    public event System.Action<Vector2> MiniBotIsMoving;

    protected override void Awake()
    {
        stats = new BaseStats(3);
        base.Awake();
    }

    private void FixedUpdate()
    {
        Vector2 movimiento = ComprobarMovimiento();
        if (movimiento != Vector2.zero)
            MiniBotIsMoving?.Invoke(movimiento);
        IniciarRecuperacion();

        /*
         *debug porque no lo detecta 
Debugear el enlance que genera esa llamada


1) MiniBot 
2) BaseEnemy toma el script de objetivo = GetComponent<EnemyTarget>(); y de ahí accede al método Buscar en el script Enemy Target
3) y la función buscar se da 
recomendacion es hacer que el manager sea conciente de quien es el player actualmente y guarde ese dato
*/

        if (jugador == null)
        {
           // BuscarJugador(characterType); aqui hay error
            return;
        }

        tiempoEnEstado += Time.fixedDeltaTime;
        float distancia = DistanciaAlJugador();
        // ------------- sWITCHcASES

        switch (estadoActual)
        {
            case EnemyStates.Idle:
                Detener();
                OnIdle?.Invoke();  
                if (distancia <= Data.FollowDistance)
                    SwitchTo(EnemyStates.Born);
                break;

            case EnemyStates.Born:
                if (distancia > Data.FollowDistance)
                {
                    SwitchTo(EnemyStates.CycleAround);
                    Detener();
                    break;
                }

                if (distancia <= Data.AttackDistance)
                {
                    SwitchTo(EnemyStates.FoundPlayer);
                    break;
                }
                PerseguirJugador();
                IntentarSaltar();
                break;

            case EnemyStates.FoundPlayer:
                if (distancia > Data.AttackDistance)
                {
                    SwitchTo(EnemyStates.CycleAround);
                    Detener();
                    break;
                }

                if (tiempoEnEstado >= Data.BeforeAttackMaxTime)
                    IntentarAtacar();
                break;

            case EnemyStates.CycleAround:
                if (distancia > Data.FollowDistance)
                {
                    SwitchTo(EnemyStates.Idle);
                    break;
                }

                Patrullar();

                if (tiempoEnEstado >= Data.BeforeRepositioningMaxTime)
                    SwitchTo(EnemyStates.Born);
                break;
        }
    }
    protected override void Start() 
    { 
        base.Start();
        
    }

    protected override void AlEntrarEstado(EnemyStates estado)
    {
        switch (estado)
        {
            case EnemyStates.Idle:
                Debug.Log("MiniBot en espera");
                break;

            case EnemyStates.Born:
                Debug.Log("MiniBot persiguiendo al Player");
                break;

            case EnemyStates.FoundPlayer:
                Debug.Log("MiniBot encontro al Player");
                break;

            case EnemyStates.CycleAround:
                IniciarPatrulla();
                Debug.Log("MiniBot patrullando");
                break;

            case EnemyStates.TakeDamage:
                break;

            case EnemyStates.OnDeath:
                Debug.Log("MiniBot destruido");
                Destroy(gameObject);
                break;
        }
    }


    // ------------- FUNCIONES

    protected override void Atacar()
    {
        GameObject prefab = Random.value < 0.5f ? DataEsbirro.prefabAttack1 : DataEsbirro.prefabAttack2;
        if (prefab == null) return;

        Vector2 origen = puntoDisparo != null ? (Vector2)puntoDisparo.position : rb.position;

        GameObject bala = Instantiate(prefab, origen, Quaternion.identity);
        Destroy(bala, 5f);


        //el script del proyectil que compara el tag de player y hace daño y respeta el tiempo de speedgear
        ProyectilEnemigoSpeedGear2D proyectil = bala.GetComponent<ProyectilEnemigoSpeedGear2D>();
        if (proyectil != null)
        {
            Vector2 direccion = (Vector2)jugador.position - origen;
            if (direccion.sqrMagnitude < 0.001f)
                direccion = Vector2.left;

            proyectil.Inicializar(direccion.normalized);
        }

        ataquesRealizados++;
        Debug.Log(name + " disparo su ataque");
    }

    private void IntentarSaltar()
    {
        if (colgado || enPared) return;

        tiempoDesdeSalto += Time.fixedDeltaTime;

        if (!EstaEnSuelo()) return;
        if (tiempoDesdeSalto < tiempoEntreSaltos) return;
        if (jugador.position.y - rb.position.y < alturaParaSaltar) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        tiempoDesdeSalto = 0f;
        OnJump?.Invoke();
    }


}
