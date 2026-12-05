using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoSpeedGearClocksiniester : MonoBehaviour
{
    private MMF_Player efectoSpeedGear;

    private void Awake()
    {
        efectoSpeedGear = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClocksiniesterController.OnSpeedGear += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputClocksiniesterController.OnSpeedGear -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoSpeedGear != null)
        {
            efectoSpeedGear.PlayFeedbacks();
        }
    }
}