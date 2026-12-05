using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoAtaqueClocksiniester : MonoBehaviour
{
    private MMF_Player efectoAtaque;

    private void Awake()
    {
        efectoAtaque = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClocksiniesterController.OnAttack += ReproducirEfectoAtaque;
    }

    private void OnDisable()
    {
        InputClocksiniesterController.OnAttack -= ReproducirEfectoAtaque;
    }

    private void ReproducirEfectoAtaque()
    {
        if (efectoAtaque != null)
        {
            efectoAtaque.PlayFeedbacks();
        }
    }
}