
using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoAtaqueClockborg : MonoBehaviour
{
    private MMF_Player efectoAtaque;

    private void Awake()
    {
        efectoAtaque = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClockborgController.OnCBPunchImpulse += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputClockborgController.OnCBPunchImpulse -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoAtaque != null)
        {
            efectoAtaque.PlayFeedbacks();
        }
    }
}
