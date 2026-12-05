using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoSaltoAereoBirdbot : MonoBehaviour
{
    private MMF_Player efectoSalto;

    private void Awake()
    {
        efectoSalto = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputBirdbotController.Jump += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputBirdbotController.Jump -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoSalto != null)
        {
            efectoSalto.PlayFeedbacks();
        }
    }
}