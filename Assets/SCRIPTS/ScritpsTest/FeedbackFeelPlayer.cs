using UnityEngine;
using MoreMountains.Feedbacks;

public class FeedbackFeelPlayer : MonoBehaviour
{
    [Header("Efectos FEEL")]
    [SerializeField] private MMF_Player feedbackSalto;
    [SerializeField] private MMF_Player feedbackMovimiento;
    [SerializeField] private MMF_Player feedbackSonidoDanio;

    private MMF_Player feedbackDanio;
    private PlayerSteampunk2D controladorPlayer;

    private float vidaAnterior;
    private bool primeraLectura = true;

    private void Awake()
    {
        feedbackDanio = GetComponent<MMF_Player>();
        controladorPlayer = GetComponent<PlayerSteampunk2D>();
    }

    private void OnEnable()
    {
        VidaPlayerPrueba2D.OnVidaCambiada += DetectarDanio;

        if (controladorPlayer != null)
        {
            controladorPlayer.OnSalto += ReproducirFeedbackSalto;
            controladorPlayer.OnMovimiento += DetectarMovimiento;
        }
    }

    private void OnDisable()
    {
        VidaPlayerPrueba2D.OnVidaCambiada -= DetectarDanio;

        if (controladorPlayer != null)
        {
            controladorPlayer.OnSalto -= ReproducirFeedbackSalto;
            controladorPlayer.OnMovimiento -= DetectarMovimiento;
        }
    }

    private void DetectarDanio(float vidaActual)
    {
        if (primeraLectura)
        {
            vidaAnterior = vidaActual;
            primeraLectura = false;
            return;
        }

        if (vidaActual < vidaAnterior)
        {
            if (feedbackDanio != null)
                feedbackDanio.PlayFeedbacks();

            if (feedbackSonidoDanio != null)
                feedbackSonidoDanio.PlayFeedbacks();
        }

        vidaAnterior = vidaActual;
    }

    private void ReproducirFeedbackSalto()
    {
        if (feedbackSalto != null)
            feedbackSalto.PlayFeedbacks();
    }

    private void DetectarMovimiento(bool estaMoviendose)
    {
        if (estaMoviendose && feedbackMovimiento != null)
            feedbackMovimiento.PlayFeedbacks();
    }
}
