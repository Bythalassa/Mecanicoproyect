
using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoRollClocksiniester : MonoBehaviour
{
    private MMF_Player efectoRoll;

    private void Awake()
    {
        efectoRoll = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        ClocksiniesterInputController.OnCSSpin += ReproducirEfecto;
    }

    private void OnDisable()
    {
        ClocksiniesterInputController.OnCSSpin -= ReproducirEfecto;
    }

    private void ReproducirEfecto(bool girando)
    {
        if (girando && efectoRoll != null)
        {
            efectoRoll.PlayFeedbacks();
        }
    }
}
