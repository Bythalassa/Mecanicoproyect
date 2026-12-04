using UnityEngine;

[RequireComponent(typeof(EnemyLife))]
public class EnemyAttackTimer : MonoBehaviour
{
    [Header("Cooldown de ataques")]
    [SerializeField] private float cooldownFast = 0.5f;
    [SerializeField] private float cooldownMedium = 1f;
    [SerializeField] private float cooldownSlow = 2f;

    private EnemyLife vida;
    private float tiempoEntreAtaques;
    private float tiempoAcumulado;

    private void Awake()
    {
        vida = GetComponent<EnemyLife>();
        tiempoEntreAtaques = cooldownFast;
        vida.OnUpdatePerLife += ActualizarCooldown;
    }

    private void Start()
    {
        ActualizarCooldown(vida.Porcentaje);
    }

    private void OnDestroy()
    {
        if (vida != null)
            vida.OnUpdatePerLife -= ActualizarCooldown;
    }


    // COOLDOWN SEGUN PORCENTAJE DE VIDA
    private void ActualizarCooldown(float porcentaje)
    {
        if (porcentaje > 0.6f)
            tiempoEntreAtaques = cooldownFast;
        else if (porcentaje > 0.1f)
            tiempoEntreAtaques = cooldownMedium;
        else
            tiempoEntreAtaques = cooldownSlow;
    }

    public bool ListoParaAtacar()
    {
        tiempoAcumulado += Time.fixedDeltaTime * SpeedGearManager.VelocidadGlobal;

        if (tiempoAcumulado < tiempoEntreAtaques)
            return false;

        tiempoAcumulado = 0f;
        return true;
    }
}