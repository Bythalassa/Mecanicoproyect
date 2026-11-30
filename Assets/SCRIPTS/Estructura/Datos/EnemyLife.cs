using System;
using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    public float VidaMaxima { get; private set; }
    public float VidaActual { get; private set; }
    public float Porcentaje => VidaMaxima > 0 ? VidaActual / VidaMaxima : 0f;
    //get { return VidaMaxima > 0 ? VidaActual / VidaMaxima : 0f; }

    public event Action<float> OnUpdatePerLife; // envía el porcentaje (0..1)
    public event Action OnMuerte;

    public void Inicializar(float vidaMax)
    {
        VidaMaxima = vidaMax;
        VidaActual = vidaMax;
        //el 100% DEL 100%
        OnUpdatePerLife?.Invoke(1f);
        //El 1f es 100% y va a devolver el float 100% al inicialziar 
    }

    public void RecibirDanio(float cantidad)
    {
        if (VidaActual <= 0) return;

        VidaActual -= cantidad;
        if (VidaActual < 0f) VidaActual = 0f;

        OnUpdatePerLife?.Invoke(Porcentaje);
        // cada  actualziacíón de vida retorna el porcentaje: VidaActual / VidaMaxima

        if (VidaActual <= 0f) OnMuerte?.Invoke();
    }

    public void Curar(float cantidad)
    {
        if (VidaActual <= 0f || cantidad <= 0f) return;

        VidaActual += cantidad;
        if (VidaActual > VidaMaxima) VidaActual = VidaMaxima;

        OnUpdatePerLife?.Invoke(Porcentaje);
    }

}

