using UnityEngine;

[RequireComponent(typeof(EnemyLife))]
public class EnemyRecovery : MonoBehaviour
{

    [SerializeField] private float recuperacionLenta = 0.05f;
    [SerializeField] private float recuperacionMedia = 0.15f;

    private EnemyLife vida;
    private bool recuperando;
    private RecoveryType tipo;
    private RecoveryCases RecoveryCases;
    private int etapa;
    private float tiempoPausa;

    private void Awake()
    {
        vida = GetComponent<EnemyLife>();
    }

   // Debug.StartupLog()
    public void Iniciar(RecoveryCases currentRecCase)
    {
        switch (currentRecCase)
        {        
            case RecoveryCases.LevelUno: Empezar(RecoveryType.EasyOut);break;
            case RecoveryCases.LevelDos : Empezar(RecoveryType.EasyIn); break;
            case RecoveryCases.LevelTres: Empezar(RecoveryType.EasyOutEasyIn); break;     
        }
    }

    private void Empezar(RecoveryType nuevo)
    {
        tipo = nuevo;
        etapa = 0;
        tiempoPausa = 0f;
        recuperando = true;
    }

    private void FixedUpdate()
    {
        if (!recuperando || vida.VidaActual <= 0f) return;

        switch (tipo)
        {
            case RecoveryType.EasyIn:
                if (CurarHasta(0.8f, 0f)) recuperando = false;
                break;

            case RecoveryType.EasyOut:
                if (etapa == 0 && CurarHasta(0.5f, recuperacionLenta)) etapa = 1;
                else if (etapa == 1 && CurarHasta(0.7f, recuperacionLenta)) recuperando = false;
                break;

            case RecoveryType.EasyOutEasyIn:
                if (etapa == 0 && CurarHasta(0.45f, recuperacionMedia)) etapa = 1;
                else if (etapa == 1)
                {
                    tiempoPausa += Time.fixedDeltaTime;
                    if (tiempoPausa >= 1f) etapa = 2;
                }
                else if (etapa == 2 && CurarHasta(0.85f, recuperacionMedia)) recuperando = false;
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
}