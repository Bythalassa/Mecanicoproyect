
using UnityEngine;
using UnityEngine.InputSystem;
using MoreMountains.Feedbacks;

public class VidaPlayer : MonoBehaviour, IDamageable
{
    [Header("Personaje")]
    [SerializeField] private ActualCharacter personaje;

    [Header("Daño")]
    [SerializeField] private float danioPorImpacto = 10f;

    private MMF_Player mmfPlayer;

    private void Awake()
    {
        mmfPlayer = GetComponent<MMF_Player>();
    }

    private void Update()
    {
        // Prueba temporal: presionar T para recibir daño
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
        {
            TakeDamage();
        }
    }

    private void OnEnable()
    {
        ActualizarPersonaje();
    }

    public void ActualizarPersonaje()
    {
        if (GameStatePlayerData.Instance == null) return;
        GameStatePlayerData.Instance.ActualizarCurrent(personaje, transform);
    }

    public void TakeDamage()
    {
        if (GameStatePlayerData.Instance == null)
        {
            Debug.LogError("No se encontro GameStatePlayerData");
            return;
        }

        if (GameStatePlayerData.Instance.ObtenerVida(personaje) <= 0f)
            return;

        if (mmfPlayer != null)
        {
            mmfPlayer.PlayFeedbacks();
        }

        GameStatePlayerData.Instance.RecibirDanio(personaje, danioPorImpacto);
    }
}
