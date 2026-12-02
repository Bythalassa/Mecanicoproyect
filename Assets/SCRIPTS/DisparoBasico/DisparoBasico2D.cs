using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoBasico2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private BalaMetalica2D balaPrefab;
    [SerializeField] private Transform puntoDisparo;

    [Header("Disparo")]
    [SerializeField] private float tiempoEntreDisparos = 0.3f;

    [Header("Municion")]
    [SerializeField] private int municionInicial = 5;
    [SerializeField] private int municionMaxima = 10;

    private int municionActual;
    private float siguienteDisparo;

    // Evento que avisa cuando cambia la municion
    public static event Action<int, int> OnMunicionCambiada;

    private void Awake()
     {
        municionMaxima = Mathf.Max(1, municionMaxima);
        municionActual = Mathf.Clamp(municionInicial, 0, municionMaxima);
    }

    private void Start()
    {
        // Avisamos la municion inicial
        OnMunicionCambiada?.Invoke(municionActual, municionMaxima);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            Disparar();
        }
    }

    private void Disparar()
    {
        if (Time.time < siguienteDisparo) return;
        if (balaPrefab == null || puntoDisparo == null) return;

        if (municionActual <= 0)
        {
            Debug.Log("Sin municion");
            return;
        }

        float direccion = Mathf.Sign(transform.localScale.x);

        BalaMetalica2D nuevaBala = Instantiate(
            balaPrefab,
            puntoDisparo.position,
            Quaternion.identity
        );

        nuevaBala.Inicializar(direccion);

        municionActual--;
        siguienteDisparo = Time.time + tiempoEntreDisparos;

        // Avisamos que cambio la municion
        OnMunicionCambiada?.Invoke(municionActual, municionMaxima);
    }

    public void RecogerMunicion(int cantidad)
    {
        if (cantidad <= 0) return;

        municionActual = Mathf.Min(
            municionActual + cantidad,
            municionMaxima
        );

        // Avisamos que cambio la municion
        OnMunicionCambiada?.Invoke(municionActual, municionMaxima);
    }
}