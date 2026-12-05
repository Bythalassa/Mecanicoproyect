
using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoPunchImpulseClockborg : MonoBehaviour
{
    private MMF_Player efectoPunch;

    private void Awake()
    {
        efectoPunch = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClocksiniesterController.OnPunchImpulse += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputClocksiniesterController.OnPunchImpulse -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoPunch != null)
        {
            efectoPunch.PlayFeedbacks();
        }
    }
}
