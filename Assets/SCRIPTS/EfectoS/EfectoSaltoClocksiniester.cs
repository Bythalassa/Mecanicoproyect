
using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoSaltoClocksiniester : MonoBehaviour
{
    private MMF_Player efectoSalto;

    private void Awake()
    {
        efectoSalto = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClocksiniesterController.OnCSShortJump += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputClocksiniesterController.OnCSShortJump -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoSalto != null)
        {
            efectoSalto.PlayFeedbacks();
        }
    }
}
