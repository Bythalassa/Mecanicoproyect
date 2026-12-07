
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
        SpeedGearManager.OnSpeedGearCambiado += ReproducirEfecto;
    }

    private void OnDisable()
    {
        SpeedGearManager.OnSpeedGearCambiado -= ReproducirEfecto;
    }

    private void ReproducirEfecto(bool estaActivo)
    {
        if (!estaActivo)
            return;

        if (efectoSpeedGear != null)
        {
            efectoSpeedGear.PlayFeedbacks();
        }
    }
}
