
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpeedGearManager : MonoBehaviour
{
    [Header("Configuracion Speed Gear")]
    [Range(0.1f, 1f)]
    [SerializeField] private float factorLento = 0.3f;

    [Header("Duracion y cooldown")]
    [Min(0.1f)]
    [SerializeField] private float duracionSpeedGear = 5f;

    [Min(0.1f)]
    [SerializeField] private float cooldownSpeedGear = 8f;

    [Header("Control temporal independiente")]
    [SerializeField] private bool usarClickDerecho = true;

    public static float VelocidadGlobal { get; private set; } = 1f;
    public static bool EstaActivo { get; private set; }
    public static bool EstaEnCooldown { get; private set; }
    public static bool EstaDesbloqueado { get; private set; }

    public static float ProgresoDuracion { get; private set; }
    public static float ProgresoCooldown { get; private set; }

    public static event Action<bool> OnSpeedGearCambiado;
    public static event Action<float> OnProgresoDuracionCambiado;
    public static event Action<float> OnProgresoCooldownCambiado;

    private float tiempoDuracionRestante;
    private float tiempoCooldownRestante;

    private ManagerInputController managerPersonajes;
    private GameObject ultimoPersonaje;
    private bool personajeInicializado;

    private void Update()
    {
        DetectarTransformacion();

        if (EstaActivo)
        {
            tiempoDuracionRestante -= Time.deltaTime;

            if (tiempoDuracionRestante < 0f)
                tiempoDuracionRestante = 0f;

            ProgresoDuracion = 1f -
                (tiempoDuracionRestante / duracionSpeedGear);

            OnProgresoDuracionCambiado?.Invoke(ProgresoDuracion);

            if (tiempoDuracionRestante <= 0f)
            {
                DesactivarSpeedGear();
            }
        }
        else if (EstaEnCooldown)
        {
            tiempoCooldownRestante -= Time.deltaTime;

            if (tiempoCooldownRestante < 0f)
                tiempoCooldownRestante = 0f;

            ProgresoCooldown =
                tiempoCooldownRestante / cooldownSpeedGear;

            OnProgresoCooldownCambiado?.Invoke(ProgresoCooldown);

            if (tiempoCooldownRestante <= 0f)
            {
                EstaEnCooldown = false;
                ProgresoCooldown = 0f;

                OnProgresoCooldownCambiado?.Invoke(ProgresoCooldown);

                Debug.Log("Speed Gear disponible nuevamente");
            }
        }

        if (!EstaDesbloqueado || !usarClickDerecho || Mouse.current == null)
            return;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            AlternarSpeedGear();
        }
    }

    private void DetectarTransformacion()
    {
        if (managerPersonajes == null)
        {
            managerPersonajes = FindFirstObjectByType<ManagerInputController>();
        }

        if (managerPersonajes == null)
            return;

        GameObject personajeActual = managerPersonajes.PersonajeActivo;

        if (personajeActual == null)
            return;

        if (!personajeInicializado)
        {
            ultimoPersonaje = personajeActual;
            personajeInicializado = true;
            return;
        }

        if (personajeActual != ultimoPersonaje)
        {
            ultimoPersonaje = personajeActual;

            if (!EstaDesbloqueado)
            {
                EstaDesbloqueado = true;
                Debug.Log("Speed Gear desbloqueado por primera transformacion");
            }
        }
    }

    public void ActivarSpeedGear()
    {
        if (!EstaDesbloqueado || EstaActivo || EstaEnCooldown)
            return;

        EstaActivo = true;
        VelocidadGlobal = factorLento;

        tiempoDuracionRestante = duracionSpeedGear;
        ProgresoDuracion = 0f;

        OnProgresoDuracionCambiado?.Invoke(ProgresoDuracion);

        ActualizarObjetos();

        OnSpeedGearCambiado?.Invoke(true);

        Debug.Log("Speed Gear activado");
    }

    public void DesactivarSpeedGear()
    {
        if (!EstaActivo)
            return;

        EstaActivo = false;
        VelocidadGlobal = 1f;

        ActualizarObjetos();

        OnSpeedGearCambiado?.Invoke(false);

        EstaEnCooldown = true;
        tiempoCooldownRestante = cooldownSpeedGear;
        ProgresoCooldown = 1f;

        OnProgresoCooldownCambiado?.Invoke(ProgresoCooldown);

        Debug.Log("Speed Gear desactivado. Cooldown iniciado");
    }

    public void AlternarSpeedGear()
    {
        if (!EstaDesbloqueado)
            return;

        if (EstaActivo)
        {
            DesactivarSpeedGear();
        }
        else
        {
            ActivarSpeedGear();
        }
    }

    private void ActualizarObjetos()
    {
        MonoBehaviour[] componentes =
            FindObjectsByType<MonoBehaviour>(
                FindObjectsSortMode.None
            );

        foreach (MonoBehaviour componente in componentes)
        {
            if (componente is ISlowdownable objeto)
            {
                objeto.Slowdown();
            }
        }
    }

    private void OnDestroy()
    {
        EstaActivo = false;
        EstaEnCooldown = false;
        EstaDesbloqueado = false;
        VelocidadGlobal = 1f;

        ProgresoDuracion = 0f;
        ProgresoCooldown = 0f;
    }
}
