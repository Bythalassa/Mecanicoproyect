using UnityEngine;
using MoreMountains.Feedbacks;

public class EfectoLlamarBirdbot : MonoBehaviour
{
    private MMF_Player efectoBirdbot;

    private void Awake()
    {
        efectoBirdbot = GetComponent<MMF_Player>();
    }

    private void OnEnable()
    {
        InputClockborgController.OnCallBirdbot += ReproducirEfecto;
    }

    private void OnDisable()
    {
        InputClockborgController.OnCallBirdbot -= ReproducirEfecto;
    }

    private void ReproducirEfecto()
    {
        if (efectoBirdbot != null)
        {
            efectoBirdbot.PlayFeedbacks();
        }
    }
}